using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
using System.Security.Cryptography;
using System.Text.Json;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class MoePartTimeStudentAssistantImplementationImporterFunctionalTests
{
    [Fact]
    public void Import_manifest_backed_long_profile_keeps_one_detail_per_source_row_and_requires_lookup()
    {
        var sheet = "Arbitrary normalized sheet";
        var sourcePath = TestWorkbookFactory.CreateWorkbook("source.xlsx", sheet, [["source"]]);
        var outputPath = TestWorkbookFactory.CreateWorkbook(
            "canonical.xlsx",
            sheet,
            [
                LongHeaders,
                ["114", "0001", "工讀助學金", "勞僱型", "4", "5000", "8.50"],
                ["114", "0002", "生活助學金", "純助學型", "2", "0", "0"],
            ]);
        var manifestPath = WriteLongManifest(sourcePath, outputPath, sheet, 2);
        var persistence = new RecordingMoePartTimeStudentAssistantImplementationPersistence();
        var resolver = new ResolvedUniversityKeyResolver(new Dictionary<string, string>
        {
            ["0001"] = "UNI-0001",
            ["0002"] = "UNI-0002",
        });

        var outcome = MoePartTimeStudentAssistantImplementationImporter.CreateDefault(persistence, resolver)
            .Import(new MoePartTimeStudentAssistantImplementationImportRequest(
                outputPath, sheet, true, "json", SourceProfile: "moe-long-v1", DataSource: "TVEDB", SourceManifestPath: manifestPath));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.SourceRowCount);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal(
            [("工讀助學金", "勞僱型", 4, 5000m, 8.5m, "TVEDB", "UNI-0001"),
             ("生活助學金", "純助學型", 2, 0m, 0m, "TVEDB", "UNI-0002")],
            persistence.LastWritePlan!.Rows.Select(static row => (row.Category, row.Type, row.Count, row.NT, row.Hour, row.DataSource, row.UniversityKey)).ToArray());

        var unresolved = MoePartTimeStudentAssistantImplementationImporter.CreateDefault(
                new RecordingMoePartTimeStudentAssistantImplementationPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new MoePartTimeStudentAssistantImplementationImportRequest(
                outputPath, sheet, true, "json", SourceProfile: "moe-long-v1", DataSource: "TVEDB", SourceManifestPath: manifestPath));
        Assert.False(unresolved.Success);
        Assert.Contains(unresolved.Issues, issue => issue.Code == "UniversityLookupNotFound");

        var missingSource = MoePartTimeStudentAssistantImplementationImporter.CreateDefault(
                new RecordingMoePartTimeStudentAssistantImplementationPersistence(),
                resolver)
            .Import(new MoePartTimeStudentAssistantImplementationImportRequest(
                outputPath, sheet, true, "json", SourceProfile: "moe-long-v1", SourceManifestPath: manifestPath));
        Assert.False(missingSource.Success);
        Assert.Contains(missingSource.Issues, issue => issue.Code == "DataSourceRequired");
    }

    [Fact]
    public void Import_manifest_backed_long_profile_rejects_blank_measure_even_if_manifest_claims_passed()
    {
        var sheet = "Another arbitrary sheet";
        var sourcePath = TestWorkbookFactory.CreateWorkbook("source.xlsx", sheet, [["source"]]);
        var outputPath = TestWorkbookFactory.CreateWorkbook(
            "canonical.xlsx",
            sheet,
            [
                LongHeaders,
                ["114", "0001", "工讀助學金", "勞僱型", "4", "", "8.50"],
            ]);
        var manifestPath = WriteLongManifest(sourcePath, outputPath, sheet, 1);
        var persistence = new RecordingMoePartTimeStudentAssistantImplementationPersistence();

        var outcome = MoePartTimeStudentAssistantImplementationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }))
            .Import(new MoePartTimeStudentAssistantImplementationImportRequest(
                outputPath, sheet, true, "json", SourceProfile: "moe-long-v1", DataSource: "HEDB", SourceManifestPath: manifestPath));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Field == "Amount" && issue.Code is ("MissingCellValue" or "InvalidAmount"));
        Assert.Null(persistence.LastWritePlan);
    }

    private static string WriteLongManifest(string sourcePath, string outputPath, string sheet, int rowCount)
    {
        var headers = LongHeaders;
        var sourceRowStart = 2;
        var payload = new
        {
            schema = "ipweb.student.normalized-sheet.v1",
            configId = "an-explicit-normalizer-mapping",
            sourcePath,
            sourceSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(sourcePath))).ToLowerInvariant(),
            sourceSheet = sheet,
            outputSheet = sheet,
            sourceDataStartRow = sourceRowStart,
            sourceDataEndRow = sourceRowStart + rowCount - 1,
            dataRowCount = rowCount,
            outputPath,
            outputSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(outputPath))).ToLowerInvariant(),
            headers,
            targetTable = "MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION",
            normalizationSuccess = true,
            inputContractStatus = "passed",
            inputContract = new { requiredNonEmptyFields = headers },
            sourceRowMapping = new { kind = "contiguous", outputStartRow = 2, sourceStartRow = sourceRowStart, count = rowCount },
            appliedDataRowTransforms = Array.Empty<string>(),
        };
        var path = Path.Combine(Path.GetDirectoryName(outputPath)!, "manifest.json");
        File.WriteAllText(path, JsonSerializer.Serialize(payload));
        return path;
    }

    private static string[] LongHeaders =>
    [
        "學年度", "學校代碼", "助學金類別", "助學方式", "參與人數", "領取金額", "服務(工作)時數",
    ];

    [Fact]
    public void Import_flat_headers_fills_forward_year_and_skips_total_row()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教司-學18.normalized.xlsx",
            "學18",
            [
                MoePartTimeStudentAssistantImplementationHeaderMapBuilder.LegacyHeaders.ToArray(),
                ["113", "公立", "一般大學", "0001", "國立政治大學", "NULL", "NULL", "NULL", "4227", "9592", "42", "4272", "11673", "51", "NULL", "NULL", "NULL", "341", "7613", "18"],
                ["", "公立", "一般大學", "0002", "國立清華大學", "NULL", "NULL", "NULL", "1327", "15483", "82", "NULL", "NULL", "NULL", "NULL", "NULL", "NULL", "26", "6000", "15"],
                ["113", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", ""],
                [],
            ]);

        var persistence = new RecordingMoePartTimeStudentAssistantImplementationPersistence();
        var outcome = MoePartTimeStudentAssistantImplementationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>
                {
                    ["0001"] = "UNI-0001",
                    ["0002"] = "UNI-0002",
                }))
            .Import(new MoePartTimeStudentAssistantImplementationImportRequest(path, "學18", true, "json", MoePartTimeStudentAssistantImplementationPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.SourceRowCount);
        Assert.Equal(10, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        Assert.Equal(outcome.SourceRowCount, Assert.Single(outcome.StageTraces.Where(trace => trace.Stage == "ApplyBusinessRules")).OutputCount);
        Assert.Equal(outcome.SourceRowCount, Assert.Single(outcome.StageTraces.Where(trace => trace.Stage == "ShapeTarget")).InputCount);
        Assert.Equal(outcome.PreparedRowCount, Assert.Single(outcome.StageTraces.Where(trace => trace.Stage == "ShapeTarget")).OutputCount);
        Assert.Equal(outcome.PreparedRowCount, Assert.Single(outcome.StageTraces.Where(trace => trace.Stage == "PrepareWrite")).InputCount);

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal("MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION", writePlan.TableName);
        Assert.Equal(10, writePlan.Rows.Count);
        Assert.Equal("UNI-0002", writePlan.Rows[5].UniversityKey);
        Assert.Equal(113, writePlan.Rows[5].Year);
        Assert.Equal("工讀助學金", writePlan.Rows[5].Category);
        Assert.Equal("勞僱型", writePlan.Rows[6].Type);
        Assert.Equal(26, writePlan.Rows[9].Count);
        Assert.Equal(6000m, writePlan.Rows[9].NT);
        Assert.Equal(15m, writePlan.Rows[9].Hour);
    }

    [Fact]
    public void Import_does_not_fill_forward_year_from_skipped_aggregate_row()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技職司-學18.normalized.xlsx",
            "學18",
            [
                MoePartTimeStudentAssistantImplementationHeaderMapBuilder.LegacyHeaders.ToArray(),
                ["112", "公立", "技專校院", "0021", "國立雲林科技大學", "1", "10", "0", "2", "20", "0", "3", "30", "0", "4", "40", "0", "5", "50", "0"],
                ["113", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty],
                [string.Empty, "私立", "技專校院", "0022", "明新科技大學", "6", "60", "0", "7", "70", "0", "8", "80", "0", "9", "90", "0", "10", "100", "0"],
                [],
            ]);

        var persistence = new RecordingMoePartTimeStudentAssistantImplementationPersistence();
        var outcome = MoePartTimeStudentAssistantImplementationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>
                {
                    ["0021"] = "UNI-0021",
                    ["0022"] = "UNI-0022",
                }))
            .Import(new MoePartTimeStudentAssistantImplementationImportRequest(path, "學18", true, "json", MoePartTimeStudentAssistantImplementationPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.SourceRowCount);
        Assert.Equal(10, outcome.PreparedRowCount);

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal(112, writePlan.Rows[0].Year);
        Assert.Equal(112, writePlan.Rows[5].Year);
        Assert.Equal("UNI-0022", writePlan.Rows[5].UniversityKey);
    }

    [Fact]
    public void Import_raw_grouped_header_block_reads_legacy_shape_and_skips_total_row()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx",
            "學18",
            [
                ["學18.學校執行工讀及生活助學金情形-以「校」統計"],
                ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "工讀助學金", "", "", "工讀助學金", "", "", "工讀助學金", "", "", "生活助學金", "", "", "生活助學金", "", ""],
                ["", "", "", "", "", "純助學型", "", "", "勞僱型", "", "", "附服務負擔型", "", "", "純助學型", "", "", "附服務負擔型", "", ""],
                ["", "", "", "", "", "人數", "金額", "時數", "人數", "金額", "時數", "人數", "金額", "時數", "人數", "金額", "時數", "人數", "金額", "時數"],
                ["113", "公立", "技專校院", "0022", "國立臺灣科技大學", "", "", "", "", "", "", "", "", "", "63", "3000", "0", "", "", ""],
                ["113", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", ""],
                [],
                ["統計說明", "footer"],
            ]);

        var persistence = new RecordingMoePartTimeStudentAssistantImplementationPersistence();
        var outcome = MoePartTimeStudentAssistantImplementationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }))
            .Import(new MoePartTimeStudentAssistantImplementationImportRequest(path, "學18", true, "json", MoePartTimeStudentAssistantImplementationPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(5, outcome.PreparedRowCount);
        Assert.Equal(
            [
                ("工讀助學金", "純助學型", 0, 0m, 0m, "TVEDB", "UNI-0022"),
                ("工讀助學金", "勞僱型", 0, 0m, 0m, "TVEDB", "UNI-0022"),
                ("工讀助學金", "附服務負擔型", 0, 0m, 0m, "TVEDB", "UNI-0022"),
                ("生活助學金", "純助學型", 63, 3000m, 0m, "TVEDB", "UNI-0022"),
                ("生活助學金", "附服務負擔型", 0, 0m, 0m, "TVEDB", "UNI-0022"),
            ],
            persistence.LastWritePlan!.Rows.Select(static row => (row.Category, row.Type, row.Count, row.NT, row.Hour, row.DataSource, row.UniversityKey)).ToArray());
    }

    [Fact]
    public void Import_missing_required_header_halts_before_prepare_write()
    {
        var headers = MoePartTimeStudentAssistantImplementationHeaderMapBuilder.LegacyHeaders.ToArray();
        headers[6] = string.Empty;
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學18-missing-header.xlsx",
            "工作表1",
            [
                headers,
                ["113", "公立", "一般大學", "0001", "國立政治大學", "15", "1000", "10", "27", "9592", "42", "18", "2000", "9", "3", "800", "0", "4", "1200", "6"],
            ]);

        var outcome = MoePartTimeStudentAssistantImplementationImporter.CreateDefault(
                new RecordingMoePartTimeStudentAssistantImplementationPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new MoePartTimeStudentAssistantImplementationImportRequest(path, "工作表1", true, "json", MoePartTimeStudentAssistantImplementationPersistenceTarget.Json));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceAmount.ToString());
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    [Theory]
    [InlineData(6, "9999999999.5", "AmountOutOfRange", "WorkStudyPureAssistanceAmount")]
    [InlineData(7, "99999999.995", "HourOutOfRange", "WorkStudyPureAssistanceHour")]
    public void Late_decimal_storage_failure_stops_before_shape_and_persistence(int index, string raw, string code, string field)
    {
        string[] first = ["113", "公立", "一般大學", "0001", "A", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1"];
        var second = first.ToArray();
        second[index] = raw;
        var path = TestWorkbookFactory.CreateWorkbook("高教司-學18-late-overflow.xlsx", "學18", [MoePartTimeStudentAssistantImplementationHeaderMapBuilder.LegacyHeaders.ToArray(), first, second]);
        var persistence = new RecordingMoePartTimeStudentAssistantImplementationPersistence();
        var outcome = MoePartTimeStudentAssistantImplementationImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }))
            .Import(new(path, "學18", true, "json"));
        Assert.False(outcome.Success);
        var issue = Assert.Single(outcome.Issues);
        Assert.Equal(code, issue.Code);
        Assert.Equal(field, issue.Field);
        Assert.Equal(3, issue.SourceRowNumber);
        Assert.Null(persistence.LastWritePlan);
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage is "ShapeTarget" or "PrepareWrite" or "Commit");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingMoePartTimeStudentAssistantImplementationPersistence : IMoePartTimeStudentAssistantImplementationPersistence
    {
        public MoePartTimeStudentAssistantImplementationWritePlan? LastWritePlan { get; private set; }

        public MoePartTimeStudentAssistantImplementationPersistenceResult Commit(
            MoePartTimeStudentAssistantImplementationWritePlan writePlan,
            MoePartTimeStudentAssistantImplementationImportRequest request)
        {
            LastWritePlan = writePlan;
            return new MoePartTimeStudentAssistantImplementationPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
