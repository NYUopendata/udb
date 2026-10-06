using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class TeacherTeachingRatioProjectionManifestTests
{
    [Theory]
    [InlineData("高教", "HEDB")]
    [InlineData("技職司", "TVEDB")]
    public void Generic_projection_manifest_restores_source_row_and_original_path(string prefix, string sector)
    {
        using var f = new Fixture(prefix);
        var error = Record.Exception(() => new TeacherTeachingRatioWorksheetReader().Read(f.Request()));
        Assert.Null(error);
        var result = new TeacherTeachingRatioWorksheetReader().Read(f.Request());
        Assert.Equal(f.Source, result.FilePath);
        Assert.Equal(59, Assert.Single(result.Rows).RowNumber);
        Assert.Equal("1195", result.Rows[0].Cells[2]);
        Assert.Equal(sector, TeacherTeachingRatioValueParser.InferDataSource(result.FilePath));
    }

    [Theory]
    [InlineData("config-hash", "Config SHA mismatch")]
    [InlineData("config-mapping", "Config mapping mismatch")]
    [InlineData("config-target", "Config target mismatch")]
    [InlineData("config-id", "Config mapping not found")]
    [InlineData("config-symlink", "Symlinks")]
    [InlineData("source-hash", "Source and normalized SHA mismatch")]
    [InlineData("output-hash", "Source and normalized SHA mismatch")]
    [InlineData("source-rows-count", "Source row mapping mismatch")]
    [InlineData("source-rows-order", "Source row mapping mismatch")]
    [InlineData("source-rows-before-header", "Source row mapping mismatch")]
    [InlineData("output-count", "Output row count mismatch")]
    [InlineData("headers", "Output headers mismatch")]
    [InlineData("sheet", "Output sheet mismatch")]
    [InlineData("projection-version", "Projection version mismatch")]
    [InlineData("actual-headers", "Fixed rows require nine contiguous cells")]
    public void Projection_metadata_tampering_is_rejected_with_specific_reason(string mode, string expected)
    {
        using var f = new Fixture("高教");
        f.Corrupt(mode);
        var error = Assert.Throws<SchoolImportException>(() => new TeacherTeachingRatioWorksheetReader().Read(f.Request()));
        Assert.Contains(error.Issues, issue => issue.Code == "InvalidSourceManifest" && issue.Message.Contains(expected));
    }

    private sealed class Fixture : IDisposable
    {
        private static readonly string[] Headers = ["學年度", "學期", "學校代碼", "專任教師授課數必修", "專任教師授課數選修", "兼任教師授課數必修", "兼任教師授課數選修", "專任教師授課比率", "兼任教師授課比率"];
        private string Folder { get; } = Path.Combine(Path.GetTempPath(), "s17-projection-" + Guid.NewGuid());
        public string Source { get; }
        private string Output { get; }
        private string Config { get; }
        private string Manifest { get; }
        private Dictionary<string, object> Mapping { get; }
        private Dictionary<string, object> Data { get; }
        public Fixture(string prefix)
        {
            Directory.CreateDirectory(Folder);
            Source = TestWorkbookFactory.CreateWorkbook(prefix + "-專兼任-" + Guid.NewGuid() + ".xlsx", "Original", Enumerable.Range(1,58).Select(_ => (IReadOnlyList<string>)new[]{"Original header"}).Append(new[]{"113", "下", "1195", "1", "2", "3", "4", ".3", ".7"}).ToArray());
            Output = TestWorkbookFactory.CreateWorkbook("projection-" + Guid.NewGuid() + ".xlsx", "Data", [Headers, ["113", "下", "1195", "1", "2", "3", "4", ".3", ".7"]]);
            Config = Path.Combine(Folder, "mapping.json"); Manifest = Path.Combine(Folder, "manifest.json");
            Mapping = new() { ["id"] = "school17-higher-raw-113-2", ["sheetName"] = "Original", ["headers"] = Headers, ["target"] = new { table = "SIRD_REGULAR_ADJUNCT_TEACHER_RATIO" }, ["projection"] = new { ledgerPolicy = "all-physical-cells-v1", outputColumns = Enumerable.Range(1,9).ToArray() } };
            WriteConfig();
            Data = new() { ["schema"] = "ipweb.school.normalized-sheet.v1", ["projectionVersion"] = 1, ["configId"] = Mapping["id"], ["configMapping"] = Mapping, ["configPath"] = Config, ["configSha256"] = Hash(Config), ["sourcePath"] = Source, ["sourceSha256"] = Hash(Source), ["outputPath"] = Output, ["outputSha256"] = Hash(Output), ["sourceSheet"] = "Original", ["outputSheet"] = "Data", ["headers"] = Headers, ["dataRowCount"] = 1, ["sourceHeaderRows"] = Enumerable.Range(1,58).ToArray(), ["sourceDataStartRow"] = 59, ["sourceDataEndRow"] = 59, ["sourceRowNumbers"] = new[] { 59 }, ["excludedRows"] = Array.Empty<object>(), ["formulaChecks"] = Array.Empty<object>() };
            var physical = Enumerable.Range(1,59).Select(n => new { sourceRow=n, cells=(n==59?new[]{"113","下","1195","1","2","3","4",".3",".7"}:new[]{"Original header"}).Select((v,c) => new Dictionary<string,object?> { ["coordinate"]=$"{(char)('A'+c)}{n}", ["rawValue"]=v, ["type"]="inlineStr", ["cachedValue"]=null, ["formula"]="", ["formulaPresent"]=false, ["formulaAttributes"]=new{}, ["styleIndex"]=0, ["numberFormatCode"]="General", ["disposition"]=n==59?"retained-output":"header" }.Concat(n==59?new[]{new KeyValuePair<string,object?>("outputColumn",c+1)}:Array.Empty<KeyValuePair<string,object?>>()).ToDictionary(x=>x.Key,x=>x.Value)).ToArray() }).ToArray();
            Data["sourceWorksheetLedger"]=new { version=1, physicalCellCount=67, physicalRows=physical, dataRows=new[]{new{sourceRow=59,kind="retained",outputRow=2}}, merges=Array.Empty<string>() };
            Data["scopeExcluded"]=Array.Empty<object>();
            Write();
        }
        private static string Hash(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant();
        private void WriteConfig() => File.WriteAllText(Config, JsonSerializer.Serialize(new { schema = "ipweb.school.normalization-config.v1", mappings = new[] { Mapping } }));
        private void Write() => File.WriteAllText(Manifest, JsonSerializer.Serialize(Data));
        public TeacherTeachingRatioImportRequest Request() => new(Output, null, true, "json", SourceManifestPath: Manifest);
        public void Corrupt(string mode)
        {
            switch (mode)
            {
                case "config-hash": Data["configSha256"] = new string('0', 64); break;
                case "config-mapping": Data["configMapping"] = new { id = "different" }; break;
                case "config-target": Mapping["target"] = new { table = "OTHER" }; WriteConfig(); Data["configSha256"] = Hash(Config); break;
                case "config-id": Data["configId"] = "school17-unknown"; break;
                case "config-symlink": var link = Path.Combine(Folder, "link.json"); File.CreateSymbolicLink(link, Config); Data["configPath"] = link; break;
                case "source-hash": Data["sourceSha256"] = new string('0', 64); break;
                case "output-hash": Data["outputSha256"] = new string('0', 64); break;
                case "source-rows-count": Data["sourceRowNumbers"] = Array.Empty<int>(); break;
                case "source-rows-order": Data["sourceRowNumbers"] = new[] { 59, 59 }; break;
                case "source-rows-before-header": Data["sourceRowNumbers"] = new[] { 2 }; break;
                case "output-count": Data["dataRowCount"] = 2; break;
                case "headers": Data["headers"] = new[] { "wrong" }; break;
                case "sheet": Data["outputSheet"] = "Wrong"; break;
                case "projection-version": Data["projectionVersion"] = 99; break;
                case "actual-headers":
                    var replacement = TestWorkbookFactory.CreateWorkbook("wrong-" + Guid.NewGuid() + ".xlsx", "Data", [["Unknown"], ["1195"]]);
                    File.Copy(replacement, Output, true); File.Delete(replacement); Data["outputSha256"] = Hash(Output); break;
            }
            Write();
        }
        public void Dispose() { File.Delete(Source); File.Delete(Output); Directory.Delete(Folder, true); }
    }
}
