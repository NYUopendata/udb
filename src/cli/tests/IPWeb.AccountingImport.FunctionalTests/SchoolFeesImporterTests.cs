using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using System.Security.Cryptography;
using System.Text.Json;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SchoolFeesImporterTests
{
    private static string[] Headers => ["學年度", "學校代碼", "學校名稱", "學系代碼", "學系名稱", "學制代碼", "學制班別", "學費收費基準", "雜費收費基準", "備註"];
    private static string[] Row => ["114", "1R03", "測試校", "0211", "設計系", "RB1", "日間", "20075~26340", "NULL", ""];

    [Fact]
    public void Successful_import_runs_seven_stages_and_preserves_fee_text()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教-校1-1.xlsx", "工作表1", [Headers, Row]);
        var sink = new Sink();
        var outcome = Create(sink).Import(Request(path));
        Assert.True(outcome.Success);
        Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], outcome.StageTraces.Select(t => t.Stage));
        Assert.Equal("20075~26340", Assert.Single(sink.Plan!.Rows).SchoolFees);
    }

    [Fact]
    public void Reader_rejects_physical_blank_instead_of_truncating()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教-校1-1.xlsx", "工作表1", [Headers, Row, ["", ""], Row]);
        using (var doc = DocumentFormat.OpenXml.Packaging.SpreadsheetDocument.Open(path, true))
        {
            var sheet = doc.WorkbookPart!.WorksheetParts.Single().Worksheet!;
            foreach (var cell in sheet.Descendants<DocumentFormat.OpenXml.Spreadsheet.Row>().ElementAt(2).Elements<DocumentFormat.OpenXml.Spreadsheet.Cell>())
            { cell.RemoveAllChildren(); cell.DataType = null; }
            sheet.Save();
        }
        Assert.Throws<FormatException>(() => new SchoolFeesWorksheetReader().Read(Request(path)));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Reader_does_not_stop_on_explicit_blank_text(string text)
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教.xlsx", "工作表1", [Headers, Row, Enumerable.Repeat(text, Headers.Length).ToArray(), Row]);
        Assert.Equal(3, new SchoolFeesWorksheetReader().Read(Request(path)).Rows.Count);
    }

    [Fact]
    public void Reader_rejects_formula_without_cached_value()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教.xlsx", "工作表1", [Headers, Row, [""], Row]);
        using (var doc = DocumentFormat.OpenXml.Packaging.SpreadsheetDocument.Open(path, true))
        {
            var sheet = doc.WorkbookPart!.WorksheetParts.Single().Worksheet!;
            var cell = sheet.Descendants<DocumentFormat.OpenXml.Spreadsheet.Row>().ElementAt(2).Elements<DocumentFormat.OpenXml.Spreadsheet.Cell>().Single();
            cell.RemoveAllChildren(); cell.DataType = null;
            cell.CellFormula = new DocumentFormat.OpenXml.Spreadsheet.CellFormula("\"\""); sheet.Save();
        }
        Assert.Throws<FormatException>(() => new SchoolFeesWorksheetReader().Read(Request(path)));
    }

    [Fact]
    public void Extra_system_header_is_rejected_by_fixed_profile()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教-校1-1.xlsx", "工作表1", [[.. Headers, "學制名稱"], [.. Row, "missing"]]);
        var sink = new Sink();
        Assert.False(Create(sink).Import(Request(path)).Success);
        Assert.Null(sink.Plan);
    }

    [Fact]
    public void Reversed_system_header_is_rejected_by_fixed_profile()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教-校1-1.xlsx", "工作表1", [["學制名稱", .. Headers], ["missing", .. Row]]);
        var sink = new Sink();
        Assert.False(Create(sink).Import(Request(path)).Success);
        Assert.Null(sink.Plan);
    }

    [Fact]
    public void Missing_header_stops_before_commit()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教-校1-1.xlsx", "工作表1", [["學年度", "學校代碼"], ["114", "1R03"]]);
        var sink = new Sink();
        var outcome = Create(sink).Import(Request(path));
        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, i => i.Code == "UnexpectedImportError");
        Assert.Null(sink.Plan);
    }

    [Fact]
    public void Invalid_year_stops_before_commit()
    {
        var bad = Row; bad[0] = "wrong";
        var path = TestWorkbookFactory.CreateWorkbook("高教-校1-1.xlsx", "工作表1", [Headers, bad]);
        var sink = new Sink();
        Assert.False(Create(sink).Import(Request(path)).Success);
        Assert.Null(sink.Plan);
    }

    [Fact]
    public void Json_provider_writes_separate_artifact_with_no_database_effect()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教-校1-1.xlsx", "工作表1", [Headers, Row]);
        var output = Path.ChangeExtension(path, ".json");
        var outcome = new SchoolFeesImporter(new(), new Universities(), new Systems(), new JsonSchoolFeesPersistence())
            .Import(Request(path) with { OutputPath = output });
        Assert.True(outcome.Success);
        Assert.False(outcome.Persistence!.HasDatabaseSideEffects);
        using var artifact = System.Text.Json.JsonDocument.Parse(File.ReadAllText(output));
        Assert.Equal("20075~26340", artifact.RootElement.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("schoolFees").GetString());
    }

    [Fact]
    public void Dry_run_mssql_conflict_precedes_source_and_settings()
    {
        using var output = new StringWriter();
        var exit = SchoolFeesCommand.Run(["school-fees-charges-standards", "import", "--file", "/missing.xlsx", "--dry-run", "--target", "mssql"], output, TextWriter.Null);
        Assert.Equal(2, exit);
        Assert.Contains("DryRunTargetConflict", output.ToString());
    }

    [Fact]
    public void Missing_manifest_fails_before_lookup()
    {
        var path = TestWorkbookFactory.CreateWorkbook("normalized.xlsx", "工作表1", [Headers, Row]);
        var outcome = new SchoolFeesImporter(new(), new NoQueries(), new Systems(), new Sink())
            .Import(new(path, "工作表1", true, "json", null));
        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, i => i.Message.Contains("manifest", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Tampered_normalized_workbook_is_rejected_before_lookup()
    {
        var path = TestWorkbookFactory.CreateWorkbook("normalized.xlsx", "工作表1", [Headers, Row]);
        var request = Request(path);
        File.AppendAllText(path, "tampered");
        var outcome = new SchoolFeesImporter(new(), new NoQueries(), new Systems(), new Sink()).Import(request);
        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, i => i.Message.Contains("hash", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Classification_uses_verified_original_path_not_normalized_name()
    {
        var original = TestWorkbookFactory.CreateWorkbook("高教.xlsx", "工作表1", [Headers, Row]);
        var normalized = Path.Combine(Path.GetDirectoryName(original)!, "normalized.xlsx");
        File.Copy(original, normalized);
        var request = Request(normalized, original);
        var sink = new Sink();
        Assert.True(Create(sink).Import(request).Success);
        Assert.Equal("HEDB", Assert.Single(sink.Plan!.Rows).DataSource);
    }

    [Fact]
    public void Original_source_tamper_is_rejected_when_output_is_unchanged()
    {
        var original = TestWorkbookFactory.CreateWorkbook("source.xlsx", "工作表1", [Headers, Row]);
        var normalized = Path.Combine(Path.GetDirectoryName(original)!, "normalized.xlsx");
        File.Copy(original, normalized);
        var request = Request(normalized, original);
        File.AppendAllText(original, "tampered");
        var outcome = new SchoolFeesImporter(new(), new NoQueries(), new Systems(), new Sink()).Import(request);
        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, i => i.Message.Contains("hash", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Missing_original_source_fails_before_lookup()
    {
        var original = TestWorkbookFactory.CreateWorkbook("source.xlsx", "工作表1", [Headers, Row]);
        var normalized = Path.Combine(Path.GetDirectoryName(original)!, "normalized.xlsx");
        File.Copy(original, normalized);
        var request = Request(normalized, original);
        File.Delete(original);
        var outcome = new SchoolFeesImporter(new(), new NoQueries(), new Systems(), new Sink()).Import(request);
        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, i => i.Message.Contains("readable", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Malformed_manifest_fails_before_lookup()
    {
        var source = TestWorkbookFactory.CreateWorkbook("source.xlsx", "工作表1", [Headers, Row]);
        var request = Request(source);
        File.WriteAllText(request.SourceManifestPath!, "{");
        var outcome = new SchoolFeesImporter(new(), new NoQueries(), new Systems(), new Sink()).Import(request);
        Assert.False(outcome.Success);
        Assert.DoesNotContain(outcome.Issues, i => i.Message.Contains("Unexpected query"));
    }

    [Fact]
    public void Original_parent_directory_alone_classifies_source()
    {
        var normalized = TestWorkbookFactory.CreateWorkbook("normalized.xlsx", "工作表1", [Headers, Row]);
        var originalDirectory = Path.Combine(Path.GetDirectoryName(normalized)!, "高教");
        Directory.CreateDirectory(originalDirectory);
        var original = Path.Combine(originalDirectory, "unknown.xlsx");
        File.Copy(normalized, original);
        var sink = new Sink();
        Assert.True(Create(sink).Import(Request(normalized, original)).Success);
        Assert.Equal("HEDB", Assert.Single(sink.Plan!.Rows).DataSource);
    }

    [Fact]
    public void Prepared_json_row_has_all_seventeen_persistence_fields()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教.xlsx", "工作表1", [Headers, Row]);
        var output = path + ".json";
        Assert.True(new SchoolFeesImporter(new(), new Universities(), new Systems(), new JsonSchoolFeesPersistence())
            .Import(Request(path) with { OutputPath = output }).Success);
        using var artifact = JsonDocument.Parse(File.ReadAllText(output));
        var row = artifact.RootElement.GetProperty("writePlan").GetProperty("rows")[0];
        Assert.Equal(17, row.EnumerateObject().Count());
    }

    [Fact]
    public void Existing_output_is_rejected_before_lookup()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教.xlsx", "工作表1", [Headers, Row]);
        var before = SHA256.HashData(File.ReadAllBytes(path));
        var request = Request(path) with { OutputPath = path };
        var outcome = new SchoolFeesImporter(new(), new NoQueries(), new Systems(), new JsonSchoolFeesPersistence()).Import(request);
        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, i => i.Message.Contains("output", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(before, SHA256.HashData(File.ReadAllBytes(path)));
    }

    private static ImportRequest Request(string path, string? original = null)
    {
        original ??= path;
        var manifest = path + ".manifest.json";
        var config = path + ".config.json";
        var mapping = new { id = "school-fees-charges-standards-hedb", fileNamePattern = ".*", sheetName = "工作表1", sourceHeaders = new[] { Headers }, headers = Headers, stopBefore = Array.Empty<string>() };
        File.WriteAllText(config, JsonSerializer.Serialize(new { schema = "ipweb.school.normalization-config.v1", mappings = new[] { mapping } }));
        int rowCount;
        using (var doc = DocumentFormat.OpenXml.Packaging.SpreadsheetDocument.Open(path, false))
            rowCount = doc.WorkbookPart!.WorksheetParts.Single().Worksheet.Descendants<DocumentFormat.OpenXml.Spreadsheet.Row>().Count() - 1;
        File.WriteAllText(manifest, JsonSerializer.Serialize(new {
            schema = "ipweb.school.normalized-sheet.v1",
            sourcePath = original, sourceSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(original))),
            configPath = config, configSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(config))), configId = mapping.id, configMapping = mapping,
            sourceSheet = "工作表1", outputPath = path, outputSheet = "工作表1", headers = Headers, dataRowCount = rowCount,
            outputSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))) }));
        return new(path, "工作表1", true, "json", manifest);
    }
    private sealed class NoQueries : IUniversityQueryService
    {
        public UniversityKeyDto? GetUniversityKey(string id) => throw new InvalidOperationException("Unexpected query");
        public UniversityKeyDto? GetUniversityKeyByNormalizedId(string id) => throw new InvalidOperationException("Unexpected query");
    }
    private static SchoolFeesImporter Create(Sink sink) => new(new(), new Universities(), new Systems(), sink);
    private sealed class Universities : IUniversityQueryService
    {
        public UniversityKeyDto? GetUniversityKey(string id) => id == "1R03" ? new("UNI-1R03", "測試校") : null;
        public UniversityKeyDto? GetUniversityKeyByNormalizedId(string id) => throw new InvalidOperationException("Wrong query path.");
    }
    private sealed class Systems : ISchoolFeesSystemQueryService
    {
        public SchoolFeesSystemDto? ByCode(string code) => code == "RB1" ? new("SYS-RB1") : null;
        public SchoolFeesSystemDto? ByName(string name) => null;
    }
    private sealed class Sink : ISchoolFeesPersistence
    {
        public SchoolFeesWritePlan? Plan { get; private set; }
        public SchoolFeesPersistenceResult Commit(SchoolFeesWritePlan plan, ImportRequest request)
        { Plan = plan; return new("recording", plan.Rows.Count, 0, null, false); }
    }
}
