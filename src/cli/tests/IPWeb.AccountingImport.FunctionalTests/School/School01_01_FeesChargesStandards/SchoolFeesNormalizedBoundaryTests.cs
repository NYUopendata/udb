using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SchoolFeesNormalizedBoundaryTests
{
    private static readonly string[] Headers = ["學年度", "學校代碼", "學校名稱", "學系代碼", "學系名稱", "學制代碼", "學制班別", "學費收費基準", "雜費收費基準", "備註"];
    private static readonly string[] Values = ["114", "1R03", "測試校", "0211", "設計系", "RB1", "日間", "20075~26340", "NULL", ""];

    [Theory]
    [InlineData("schema")]
    [InlineData("configPath")]
    [InlineData("configSha256")]
    [InlineData("configId")]
    [InlineData("configMapping")]
    [InlineData("sourceSheet")]
    [InlineData("outputPath")]
    [InlineData("outputSheet")]
    [InlineData("headers")]
    [InlineData("dataRowCount")]
    public void Rejects_manifest_binding_mismatch(string binding)
    {
        var request = Fixture();
        var payload = JsonNode.Parse(File.ReadAllText(request.SourceManifestPath!))!.AsObject();
        payload[binding] = binding switch
        {
            "configMapping" => new JsonObject { ["id"] = "different" },
            "headers" => new JsonArray("wrong"),
            "dataRowCount" => JsonValue.Create(2),
            _ => JsonValue.Create("wrong")
        };
        File.WriteAllText(request.SourceManifestPath!, payload.ToJsonString());
        Assert.Throws<FormatException>(() => new SchoolFeesWorksheetReader().Read(request));
    }

    [Theory]
    [InlineData("header-order")]
    [InlineData("header-extra")]
    [InlineData("header-row-index")]
    [InlineData("formula")]
    [InlineData("merged")]
    [InlineData("row-extra-cell")]
    [InlineData("row-gap")]
    [InlineData("duplicate-cell")]
    [InlineData("blank-truncation")]
    public void Rejects_non_normalized_worksheet(string mutation)
    {
        var request = Fixture();
        using (var doc = SpreadsheetDocument.Open(request.FilePath, true))
        {
            var sheet = doc.WorkbookPart!.WorksheetParts.Single().Worksheet;
            var rows = sheet.Descendants<Row>().ToArray();
            if (mutation == "header-order")
            {
                var cells = rows[0].Elements<Cell>().ToArray();
                cells[0].InlineString = new InlineString(new Text(Headers[1]));
                cells[1].InlineString = new InlineString(new Text(Headers[0]));
            }
            if (mutation == "header-extra") rows[0].Append(new Cell { CellReference = "K1", DataType = CellValues.InlineString, InlineString = new InlineString(new Text("extra")) });
            if (mutation == "header-row-index") rows[0].RowIndex = 5;
            if (mutation == "formula") rows[1].Elements<Cell>().First().CellFormula = new CellFormula("114");
            if (mutation == "row-extra-cell") rows[1].Append(new Cell { CellReference = "K2", DataType = CellValues.InlineString, InlineString = new InlineString(new Text("lost")) });
            if (mutation == "row-gap") rows[1].RowIndex = 3;
            if (mutation == "duplicate-cell") rows[1].Append(rows[1].Elements<Cell>().First().CloneNode(true));
            if (mutation == "blank-truncation") foreach (var cell in rows[1].Elements<Cell>()) { cell.RemoveAllChildren(); cell.DataType = null; }
            if (mutation == "merged") sheet.Append(new MergeCells(new MergeCell { Reference = "A2:B2" }));
            sheet.Save();
        }
        var payload = JsonNode.Parse(File.ReadAllText(request.SourceManifestPath!))!.AsObject();
        payload["outputSha256"] = Hash(request.FilePath);
        File.WriteAllText(request.SourceManifestPath!, payload.ToJsonString());
        Assert.Throws<FormatException>(() => new SchoolFeesWorksheetReader().Read(request));
    }

    [Fact]
    public void Valid_bound_normalized_profile_is_readable()
    {
        var result = new SchoolFeesWorksheetReader().Read(Fixture());
        Assert.Equal(Headers, result.Headers);
        Assert.Single(result.Rows);
    }

    [Fact]
    public void Command_requires_manifest_before_settings_or_database_access()
    {
        using var output = new StringWriter();
        var exit = SchoolFeesCommand.Run(["school-fees-charges-standards", "import", "--file", "/missing.xlsx"], output, TextWriter.Null);
        Assert.Equal(2, exit);
        Assert.Contains("MissingSourceManifest", output.ToString());
    }

    [Fact]
    public void Requested_sheet_must_match_manifest()
    {
        var request = Fixture() with { SheetName = "other" };
        Assert.Throws<FormatException>(() => new SchoolFeesWorksheetReader().Read(request));
    }

    private static ImportRequest Fixture()
    {
        var source = TestWorkbookFactory.CreateWorkbook("高教-source.xlsx", "工作表1", [Headers, Values]);
        var output = Path.Combine(Path.GetDirectoryName(source)!, "normalized.xlsx");
        File.Copy(source, output);
        var config = output + ".config.json";
        var mapping = new { id = "school-fees-charges-standards-hedb", fileNamePattern = ".*", sheetName = "工作表1", sourceHeaders = new[] { Headers }, headers = Headers, stopBefore = Array.Empty<string>() };
        File.WriteAllText(config, JsonSerializer.Serialize(new { schema = "ipweb.school.normalization-config.v1", mappings = new[] { mapping } }));
        var manifest = output + ".manifest.json";
        File.WriteAllText(manifest, JsonSerializer.Serialize(new {
            schema = "ipweb.school.normalized-sheet.v1", sourcePath = source, sourceSha256 = Hash(source),
            configPath = config, configSha256 = Hash(config), configId = mapping.id, configMapping = mapping,
            sourceSheet = "工作表1", outputPath = output, outputSha256 = Hash(output), outputSheet = "工作表1",
            headers = Headers, dataRowCount = 1
        }));
        return new(output, "工作表1", true, "json", manifest);
    }
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
}
