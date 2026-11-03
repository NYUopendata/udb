using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatTeacherIntegrationProvenanceTests
{
    private static readonly string[] Headers = ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "科系代號", "系所名稱", "專兼任", "國籍代碼", "國籍", "編制內外", "年齡組", "學歷別", "教師類別", "聘書職級", "性別", "人數"];

    [Theory]
    [InlineData("schema")]
    [InlineData("configId")]
    [InlineData("outputPath")]
    [InlineData("headers")]
    [InlineData("columnMapping")]
    [InlineData("sourceRowMapping")]
    [InlineData("reportMissing")]
    [InlineData("reportHash")]
    [InlineData("reportSchema")]
    [InlineData("reportFailed")]
    [InlineData("reportManifest")]
    [InlineData("reportSource")]
    [InlineData("reportSheet")]
    [InlineData("reportConfig")]
    [InlineData("checksMissing")]
    [InlineData("checkFailed")]
    [InlineData("checkDuplicate")]
    [InlineData("reportMalformed")]
    [InlineData("valid")]
    [InlineData("validNamedReport")]
    public void Normalization_report_and_manifest_are_verified_before_lookup(string broken)
    {
        var dir = Directory.CreateTempSubdirectory("teacher-normalization-boundary-").FullName;
        try
        {
            var source = Path.Combine(dir, "source.xlsx");
            var normalized = Path.Combine(dir, "normalized.xlsx");
            var manifest = Path.Combine(dir, broken == "validNamedReport" ? "source.manifest.json" : "manifest.json");
            File.WriteAllText(source, "source");
            WriteWorkbook(normalized);
            string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
            var reportPath = Path.Combine(dir, broken == "validNamedReport" ? "source.validation-report.json" : "validation-report.json");
            var checkNames = new[] { "source_file_unchanged", "data_row_count_preserved", "data_cell_checksum_preserved",
                "source_data_rows_match_allowed_transforms", "source_data_checksum_recorded", "single_header_row", "definition_sections_removed" };
            var report = new JsonObject
            {
                ["schema"] = broken == "reportSchema" ? "unknown" : "ipweb.teacher.normalization-validation.v1",
                ["success"] = broken != "reportFailed",
                ["manifestPath"] = broken == "reportManifest" ? source : manifest,
                ["sourcePath"] = broken == "reportSource" ? normalized : source,
                ["sourceSheet"] = broken == "reportSheet" ? "other" : "工作表1",
                ["configSha256"] = new string(broken == "reportConfig" ? 'c' : 'b', 64),
                ["checks"] = new JsonArray(checkNames.Select(name => (JsonNode)new JsonObject
                { ["name"] = name, ["passed"] = !(name == "source_file_unchanged" && broken is "checkFailed" or "reportFailed") }).ToArray()),
            };
            if (broken == "checksMissing") report["checks"]!.AsArray().RemoveAt(0);
            if (broken == "checkDuplicate") report["checks"]!.AsArray().Add(report["checks"]![0]!.DeepClone());
            File.WriteAllText(reportPath, broken == "reportMalformed" ? "{" : report.ToJsonString());
            var reportHash = Hash(reportPath);
            if (broken == "reportMissing") File.Delete(reportPath);
            File.WriteAllText(manifest, JsonSerializer.Serialize(new
            {
                validationReportSha256 = broken == "reportHash" ? new string('0', 64) : reportHash,
                schema = broken == "schema" ? "unknown" : "ipweb.teacher.normalized-sheet.v1",
                configId = broken == "configId" ? "other" : "stat-teacher-integration-114",
                sourcePath = source,
                sourceSha256 = Hash(source),
                sourceSheet = "工作表1",
                sourceHeaderRows = new[] { 1 },
                sourceDataStartRow = 2,
                sourceDataEndRow = 2,
                sourceDataChecksum = new string('a', 64),
                dataChecksum = new string('a', 64),
                expectedDataChecksum = new string('a', 64),
                configSha256 = new string('b', 64),
                outputPath = broken == "outputPath" ? source : normalized,
                outputSha256 = Hash(normalized),
                headers = broken == "headers" ? new[] { "錯誤表頭" } : Headers,
                columnMapping = broken == "columnMapping" ? new[] { 2 } : Enumerable.Range(1, 17).ToArray(),
                allowedDataRowTransforms = Array.Empty<string>(),
                appliedDataRowTransforms = Array.Empty<string>(),
                sourceRowMapping = broken == "sourceRowMapping"
                    ? new { kind = "unknown", outputStartRow = 2, sourceStartRow = 2, count = 1 }
                    : new { kind = "contiguous", outputStartRow = 2, sourceStartRow = 2, count = 1 },
                dataRowCount = 1,
            }));
            var lookup = new Lookup();
            if (broken is "valid" or "validNamedReport")
            {
                Assert.Throws<InvalidOperationException>(() => new StatTeacherIntegrationReadSourceStage(new(), lookup, lookup)
                    .Execute(new(normalized, "工作表1", true, "json", manifest, OutputPath: Path.Combine(dir, "out.json"))));
                Assert.Equal(1, lookup.Calls);
                return;
            }
            var error = Assert.Throws<AccountingImportException>(() =>
                new StatTeacherIntegrationReadSourceStage(new(), lookup, lookup)
                    .Execute(new(normalized, "工作表1", true, "json", manifest, OutputPath: Path.Combine(dir, "out.json"))));
            Assert.Equal("SourceProvenanceMismatch", Assert.Single(error.Issues).Code);
            Assert.Equal(0, lookup.Calls);
        }
        finally { Directory.Delete(dir, true); }
    }

    private static void WriteWorkbook(string path)
    {
        using var doc = SpreadsheetDocument.Create(path, SpreadsheetDocumentType.Workbook);
        var book = doc.AddWorkbookPart(); book.Workbook = new Workbook();
        var sheet = book.AddNewPart<WorksheetPart>();
        var data = new SheetData(); sheet.Worksheet = new Worksheet(data);
        data.Append(new Row(Headers.Select((value, index) => Text(index + 1, 1, value))) { RowIndex = 1 });
        data.Append(new Row(Headers.Select((_, index) => Text(index + 1, 2, index == 3 ? "0001" : "x"))) { RowIndex = 2 });
        book.Workbook.Append(new Sheets(new Sheet { Id = book.GetIdOfPart(sheet), SheetId = 1, Name = "工作表1" }));
        book.Workbook.Save(); sheet.Worksheet.Save();
    }
    private static Cell Text(int column, int row, string value)
        => new(new InlineString(new Text(value)))
        { CellReference = $"{(char)('A' + column - 1)}{row}", DataType = CellValues.InlineString };

    [Fact]
    public void Existing_output_is_rejected_before_lookup_and_its_bytes_are_unchanged()
    {
        var dir = Directory.CreateTempSubdirectory("teacher-existing-output-").FullName;
        try
        {
            var source = Path.Combine(dir, "raw.xlsx"); var normalized = Path.Combine(dir, "normalized.xlsx"); var manifest = Path.Combine(dir, "manifest.json");
            File.WriteAllText(source, "raw"); File.WriteAllText(normalized, "normalized");
            string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
            File.WriteAllText(manifest, JsonSerializer.Serialize(new { sourcePath = source, sourceSha256 = Hash(source), outputSha256 = Hash(normalized) }));
            var lookup = new Lookup();
            var error = Assert.Throws<AccountingImportException>(() => new StatTeacherIntegrationReadSourceStage(new(), lookup, lookup).Execute(new(normalized, null, true, "json", manifest, OutputPath: source)));
            Assert.Equal("OutputPathAlreadyExists", Assert.Single(error.Issues).Code); Assert.Equal(0, lookup.Calls); Assert.Equal("raw", File.ReadAllText(source));
        }
        finally { Directory.Delete(dir, true); }
    }
    [Theory]
    [InlineData("manifest", "SourceManifestUnavailable")]
    [InlineData("source", "SourceProvenanceMismatch")]
    [InlineData("sourceHash", "SourceProvenanceMismatch")]
    [InlineData("outputHash", "SourceProvenanceMismatch")]
    [InlineData("relativePath", "SourceProvenanceMismatch")]
    public void Invalid_provenance_stops_before_any_reference_lookup(string broken, string code)
    {
        var dir = Directory.CreateTempSubdirectory("teacher-provenance-").FullName;
        try
        {
            var source = Path.Combine(dir, "raw.xlsx"); var normalized = Path.Combine(dir, "normalized.xlsx"); var manifest = Path.Combine(dir, "manifest.json");
            File.WriteAllText(source, "raw"); File.WriteAllText(normalized, "normalized");
            string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
            File.WriteAllText(manifest, JsonSerializer.Serialize(new { sourcePath = broken == "relativePath" ? Path.GetRelativePath(Environment.CurrentDirectory, source) : source, sourceSha256 = broken == "sourceHash" ? "bad" : Hash(source), outputSha256 = broken == "outputHash" ? "bad" : Hash(normalized) }));
            if (broken == "source") File.Delete(source);
            if (broken == "manifest") File.Delete(manifest);
            var lookup = new Lookup();
            var error = Assert.Throws<AccountingImportException>(() => new StatTeacherIntegrationReadSourceStage(new(), lookup, lookup).Execute(new(normalized, null, true, "json", manifest, OutputPath: Path.Combine(dir, "out.json"))));
            Assert.Equal(code, Assert.Single(error.Issues).Code); Assert.Equal(0, lookup.Calls);
        }
        finally { Directory.Delete(dir, true); }
    }
    private sealed class Lookup : IUniversityQueryService, IStatTeacherIntegrationPeriodQueryService
    {
        public int Calls { get; private set; }
        public UniversityKeyDto? GetUniversityKey(string id) { Calls++; throw new InvalidOperationException(); }
        public UniversityKeyDto? GetUniversityKeyByNormalizedId(string id) { Calls++; throw new InvalidOperationException(); }
        public IReadOnlyList<StatTeacherIntegrationPeriod> ReadPeriods() { Calls++; throw new InvalidOperationException(); }
    }
}
