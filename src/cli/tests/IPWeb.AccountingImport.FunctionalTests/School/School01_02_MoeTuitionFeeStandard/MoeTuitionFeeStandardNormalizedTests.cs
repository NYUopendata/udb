using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class MoeTuitionFeeStandardNormalizedTests
{
    private const string Classification = "日間學制學士班學雜費收費基準醫學系";
    private static readonly string[] Headers = ["原始列號", "學年度", "學校代碼", "來源分類欄名", "費用"];

    [Theory]
    [InlineData("12~34")]
    [InlineData("")]
    [InlineData("NULL")]
    [InlineData("1,234")]
    public void Shared_unpivot_preserves_fee_and_zero_output_original_row(string fee)
    {
        var request = Fixture(fee);
        var sink = new Sink();
        var outcome = new MoeTuitionFeeStandardImporter(new Universities(), sink).Import(request);
        Assert.True(outcome.Success, JsonSerializer.Serialize(outcome.Issues));
        Assert.Equal(2, outcome.SourceRowCount);
        var row = Assert.Single(sink.Plan!.Rows);
        Assert.Equal("DB1", row.Classification);
        Assert.Equal(fee, row.Fee);
        Assert.Equal("UNI-0001", row.UniversityKey);
    }

    [Theory]
    [InlineData("configSha256")]
    [InlineData("configMapping")]
    [InlineData("outputSheet")]
    [InlineData("headers")]
    [InlineData("dataRowCount")]
    [InlineData("sourceRowCount")]
    [InlineData("ledger-fee")]
    [InlineData("ledger-row")]
    [InlineData("ledger-duplicate-output")]
    public void Rejects_invalid_normalized_binding_before_lookup(string mutation)
    {
        var request = Fixture("12");
        var metadata = JsonNode.Parse(File.ReadAllText(request.SourceManifestPath!))!.AsObject();
        switch (mutation)
        {
            case "configSha256": metadata[mutation] = "bad"; break;
            case "configMapping": metadata[mutation] = new JsonObject(); break;
            case "outputSheet": metadata[mutation] = "other"; break;
            case "headers": metadata[mutation] = new JsonArray("wrong"); break;
            case "dataRowCount": metadata[mutation] = 2; break;
            case "sourceRowCount": metadata[mutation] = 1; break;
            case "ledger-fee": metadata["sourceRowLedger"]![0]!["outputs"]![0]!["value"] = "13"; break;
            case "ledger-row": metadata["sourceRowLedger"]![0]!["outputs"]![0]!["outputRow"] = 3; break;
            case "ledger-duplicate-output":
                var outputs = metadata["sourceRowLedger"]![0]!["outputs"]!.AsArray();
                outputs.Add(outputs[0]!.DeepClone()); break;
        }
        File.WriteAllText(request.SourceManifestPath!, metadata.ToJsonString());
        var sink = new Sink();
        var queries = new NoQueries();
        var outcome = new MoeTuitionFeeStandardImporter(queries, sink).Import(request);
        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "InvalidNormalizedInput");
        Assert.Null(sink.Plan);
        Assert.Equal(0, queries.Calls);
    }

    [Fact]
    public void Cannot_drop_original_fee_cell_by_deleting_flat_row_and_rehashing()
    {
        var request = Fixture("12");
        using (var doc = DocumentFormat.OpenXml.Packaging.SpreadsheetDocument.Open(request.FilePath, true))
        {
            var sheet = doc.WorkbookPart!.WorksheetParts.Single().Worksheet;
            sheet.Descendants<DocumentFormat.OpenXml.Spreadsheet.Row>().Last().Remove();
            sheet.Save();
        }
        var metadata = JsonNode.Parse(File.ReadAllText(request.SourceManifestPath!))!.AsObject();
        metadata["sourceRowLedger"]![0]!["outputs"] = new JsonArray();
        metadata["dataRowCount"] = 0;
        metadata["outputSha256"] = Hash(request.FilePath);
        File.WriteAllText(request.SourceManifestPath!, metadata.ToJsonString());
        var queries = new NoQueries();
        var outcome = new MoeTuitionFeeStandardImporter(queries, new Sink()).Import(request);
        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "InvalidNormalizedInput");
        Assert.Equal(0, queries.Calls);
    }

    private static ImportRequest Fixture(string fee)
    {
        string[] rawHeaders = ["學年度", "學校代碼", "保留欄", Classification];
        var source = TestWorkbookFactory.CreateWorkbook("高教-source.xlsx", "Data", [rawHeaders, ["114", "0001", "keep", fee], ["114", "0002", "zero"]]);
        var output = TestWorkbookFactory.CreateWorkbook("normalized.xlsx", "Data", [Headers, ["2", "114", "0001", Classification, fee]]);
        var config = output + ".config.json";
        var unpivot = new { idColumns = new[] { 1, 2 }, valueColumns = new[] { 4 }, formulaPolicy = "reject", mergedPolicy = "reject", blankTailPolicy = "stop-when-blank-column-index-exceeds-physical-cell-count", numericFormats = new Dictionary<string, string> { ["0"] = "invariant-general", ["3"] = "integer-grouped", ["49"] = "text" } };
        var mapping = new { id = "school-moe-tuition-fee-standard-hedb", fileNamePattern = ".*", sheetName = "Data", sourceHeaders = new[] { rawHeaders }, headers = Headers, stopBefore = Array.Empty<string>(), unpivot };
        File.WriteAllText(config, JsonSerializer.Serialize(new { schema = "ipweb.school.normalization-config.v1", mappings = new[] { mapping } }));
        var ledger = new object[] {
            new { sourceRow = 2, idValues = new[] { "114", "0001" }, sourceValues = new[] { "114", "0001", "keep", fee },
                sourceCells = new object[] { new { coordinate = "A2", column = 1, value = "114", physicalBlank = false }, new { coordinate = "B2", column = 2, value = "0001", physicalBlank = false }, new { coordinate = "C2", column = 3, value = "keep", physicalBlank = false }, new { coordinate = "D2", column = 4, value = fee, physicalBlank = false } },
                outputs = new[] { new { outputRow = 2, sourceColumn = 4, sourceHeader = Classification, value = fee } }, omittedCells = new[] { new { coordinate = "A2", reason = "identity-column" }, new { coordinate = "B2", reason = "identity-column" }, new { coordinate = "C2", reason = "not-selected-value-column" } } },
            new { sourceRow = 3, idValues = new[] { "114", "0002" }, sourceValues = new[] { "114", "0002", "zero" },
                sourceCells = new object[] { new { coordinate = "A3", column = 1, value = "114", physicalBlank = false }, new { coordinate = "B3", column = 2, value = "0002", physicalBlank = false }, new { coordinate = "C3", column = 3, value = "zero", physicalBlank = false } },
                outputs = Array.Empty<object>(), omittedCells = new[] { new { coordinate = "A3", reason = "identity-column" }, new { coordinate = "B3", reason = "identity-column" }, new { coordinate = "C3", reason = "not-selected-value-column" } } }
        };
        var manifest = output + ".manifest.json";
        File.WriteAllText(manifest, JsonSerializer.Serialize(new {
            schema = "ipweb.school.normalized-sheet.v1", normalizationMode = "unpivot", sourcePath = source, sourceSha256 = Hash(source), sourceSheet = "Data",
            configPath = config, configSha256 = Hash(config), configId = mapping.id, configMapping = mapping,
            outputPath = output, outputSha256 = Hash(output), outputSheet = "Data", headers = Headers, dataRowCount = 1,
            sourceRowCount = 2, sourceRowLedger = ledger
        }));
        return new(output, "Data", true, "json", manifest);
    }
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
    private sealed class Universities : IUniversityQueryService
    {
        public UniversityKeyDto? GetUniversityKey(string id) => new("UNI-" + id, "Fixture");
        public UniversityKeyDto? GetUniversityKeyByNormalizedId(string id) => throw new InvalidOperationException("Wrong query path");
    }
    private sealed class NoQueries : IUniversityQueryService
    {
        public int Calls { get; private set; }
        public UniversityKeyDto? GetUniversityKey(string id) { Calls++; return null; }
        public UniversityKeyDto? GetUniversityKeyByNormalizedId(string id) => throw new InvalidOperationException("Unexpected query");
    }
    private sealed class Sink : IMoeTuitionFeeStandardPersistence
    {
        public MoeTuitionFeeStandardWritePlan? Plan { get; private set; }
        public MoeTuitionFeeStandardPersistenceResult Commit(MoeTuitionFeeStandardWritePlan plan, ImportRequest request)
        { Plan = plan; return new("recording", plan.Rows.Count, 0, null, false); }
    }
}
