using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Encodings.Web;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Teacher;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class StatTeacherIntegrationImporterTests
{
    private static readonly string[] Headers = ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "科系代號", "系所名稱", "專兼任", "國籍代碼", "國籍", "編制內外", "年齡組", "學歷別", "教師類別", "聘書職級", "性別", "人數"];

    [Theory]
    [InlineData("valid")]
    [InlineData("late-year")]
    [InlineData("late-width")]
    public void Workbook_is_one_shared_Seed_plan_or_late_failure_without_commit(string mode)
    {
        string[] first = ["114", "公立", "一般大學", "0001", "School", "", "Department", "專任", "TW", "臺灣", "編制內", "25歲至未滿30歲", "博士", "一般教師", "副教授", "M", "3"];
        string[] second = [.. first]; second[3] = "1R02"; second[14] = "助理教授"; second[15] = "F"; second[16] = "-1";
        if (mode == "late-year") second[0] = "invalid";
        if (mode == "late-width") second = [.. second, "must-not-be-truncated"];
        var source = TestWorkbookFactory.CreateWorkbook([Headers, first, second], "data", "統計處-source.xlsx");
        var dir = Path.GetDirectoryName(source)!;
        try
        {
            var normalized = Path.Combine(dir, "normalized.xlsx"); File.Copy(source, normalized);
            var manifest = Path.Combine(dir, "manifest.json");
            string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
            var config = Path.Combine(dir, "fixture-normalization.json");
            File.WriteAllText(config, JsonSerializer.Serialize(new
            {
                schema = "ipweb.teacher.normalization-config.v1",
                id = "stat-teacher-integration-114", sheetName = "data",
                headers = Headers, columnMapping = Enumerable.Range(1, Headers.Length).ToArray()
            }));
            var checksum = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
                new[] { first, second }, new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping })));
            // Keep the fixture provenance valid so late-row cases reach the original pipeline checks.
            // ReadSource also requires a passing normalization validation report bound by hash to the manifest.
            var report = Path.Combine(dir, "validation-report.json");
            File.WriteAllText(report, JsonSerializer.Serialize(new
            {
                schema = "ipweb.teacher.normalization-validation.v1", success = true,
                manifestPath = manifest, sourcePath = source, sourceSheet = "data", configSha256 = Hash(config),
                checks = new[] { "source_file_unchanged", "data_row_count_preserved", "data_cell_checksum_preserved",
                    "source_data_rows_match_allowed_transforms", "source_data_checksum_recorded", "single_header_row",
                    "definition_sections_removed" }.Select(name => new { name, passed = true }).ToArray()
            }));
            File.WriteAllText(manifest, JsonSerializer.Serialize(new
            {
                validationReportSha256 = Hash(report),
                schema = "ipweb.teacher.normalized-sheet.v1", configId = "stat-teacher-integration-114",
                sourcePath = source, sourceSha256 = Hash(source), sourceSheet = "data",
                sourceHeaderRows = new[] { 1 }, sourceDataStartRow = 2, sourceDataEndRow = 3,
                sourceDataChecksum = checksum, dataChecksum = checksum, expectedDataChecksum = checksum,
                configSha256 = Hash(config), outputPath = normalized, outputSha256 = Hash(normalized),
                headers = Headers, columnMapping = Enumerable.Range(1, Headers.Length).ToArray(),
                allowedDataRowTransforms = Array.Empty<string>(), appliedDataRowTransforms = Array.Empty<string>(),
                sourceRowMapping = new { kind = "contiguous", outputStartRow = 2, sourceStartRow = 2, count = 2 },
                dataRowCount = 2
            }));
            var queries = new Queries(); var persistence = new Persistence();
            var result = new StatTeacherIntegrationImporter(new(), queries, queries, persistence).Import(new(normalized, "data", true, "json", manifest, OutputPath: Path.Combine(dir, "new.json")));
            Assert.Equal(mode == "valid", result.Success);
            Assert.Equal(2, queries.SchoolCalls); Assert.Equal(1, queries.PeriodCalls);
            if (mode != "valid")
            {
                Assert.Equal(0, persistence.Calls);
                Assert.DoesNotContain(result.StageTraces, t => t.Stage == "Commit");
                if (mode == "late-width") Assert.Equal("InvalidRowWidth", Assert.Single(result.Issues).Code);
                return;
            }
            Assert.Equal(1, persistence.Calls); Assert.Equal(2, result.SourceRowCount); Assert.Equal(2, result.PreparedRowCount);
            Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], result.StageTraces.Select(t => t.Stage));
            Assert.Equal(["AP", "Asst Prof"], persistence.Plan!.Rows.Select(r => r.Data.Rank));
            Assert.Equal([3, -1], persistence.Plan.Rows.Select(r => r.Data.Count));
            Assert.Equal(["UT-0001", "UT-1R02"], persistence.Plan.Rows.Select(r => r.Data.UniversityKey));
            Assert.All(persistence.Plan.Rows, r =>
            {
                Assert.Equal("STAT", r.Data.DataSource); Assert.Equal("P11400000001", r.Data.PeriodKey);
                Assert.Equal("N/A", r.Data.DepartmentId); Assert.Equal("Full", r.Data.Employment);
                Assert.Equal("Y", r.HaveData); Assert.Equal("N", r.Active); Assert.Equal("Robot", r.User);
                Assert.Equal(1, r.Serial); Assert.Equal(1, r.UserSerial);
            });
        }
        finally { Directory.Delete(dir, true); }
    }

    private sealed class Queries : IUniversityQueryService, IStatTeacherIntegrationPeriodQueryService
    {
        public int SchoolCalls { get; private set; }
        public int PeriodCalls { get; private set; }
        public UniversityKeyDto? GetUniversityKey(string id) { SchoolCalls++; return new("UT-" + id, "School"); }
        public UniversityKeyDto? GetUniversityKeyByNormalizedId(string id) => throw new InvalidOperationException("Historical bypass forbidden.");
        public IReadOnlyList<StatTeacherIntegrationPeriod> ReadPeriods() { PeriodCalls++; return [new("P11400000001", "114", "1")]; }
    }

    private sealed class Persistence : IStatTeacherIntegrationPersistence
    {
        public int Calls { get; private set; }
        public StatTeacherIntegrationWritePlan? Plan { get; private set; }
        public StatTeacherIntegrationPersistenceResult Commit(StatTeacherIntegrationWritePlan plan, ImportRequest request)
        { Calls++; Plan = plan; return new("test", plan.Rows.Count, 0, false); }
    }
}
