using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.ReportImport.Cli.School;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.FunctionalTests;
public sealed class CompulsoryCourseCreditsNormalizedTests
{
    private static readonly string[] Fields = ["學年度", "學期", "學校代碼", "學院名稱", "學系代碼(舊制統計處)", "學系代碼", "學系名稱", "學制名稱", "學制代碼", "專業必修學分數", "專業選修學分數"];
    private static readonly string[] Headers = ["原始列號", .. Fields, "存在欄位順序"];
    [Theory]
    [InlineData("value", false, false)]
    [InlineData("missing", false, false)]
    [InlineData("value", true, false)]
    [InlineData("value", false, true)]
    public void Fixed_projection_preserves_presence_order_and_reference_business(string mode, bool reverse, bool missingUniversity)
    {
        var request = Fixture(mode, reverse); var sink = new Sink();
        var u = KnownUniversities.Create();
        u.GetUniversityKey("0001").Returns(missingUniversity ? null : new UniversityKeyDto("UNI-0001", "fixture"));
        var systems = Substitute.For<ISchoolFeesSystemQueryService>();
        systems.ByName("日間學士").Returns(new SchoolFeesSystemDto("NAME"));
        systems.ByCode("B").Returns(new SchoolFeesSystemDto("CODE"));
        var masters = Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>();
        var outcome = new CompulsoryCourseCreditsImporter(u, systems, masters, sink).Import(request);
        if (missingUniversity)
        {
            // Unresolved schools are rejected instead of persisting an empty UNIVERSITY_KEY.
            Assert.False(outcome.Success);
            Assert.Contains(outcome.Issues, x => x.Code == "UniversityLookupNotFound" && x.SourceRowNumber is not null);
            Assert.Null(sink.Plan);
            return;
        }
        Assert.True(outcome.Success, JsonSerializer.Serialize(outcome.Issues));
        var row = Assert.Single(sink.Plan!.Rows);
        Assert.Equal(mode == "missing" ? 0m : 1.25m, row.CompulsoryCredits);
        Assert.Equal(2.50m, row.ElectiveCredits);
        Assert.Equal(reverse ? "NAME" : "CODE", row.SystemId);
        Assert.Equal(missingUniversity ? "-" : "123", row.IscedId);
        Assert.Null(row.DepartmentId); Assert.Equal("學院理", row.CollageName);
    }
    [Fact]
    public void Explicit_empty_credit_reaches_business_error()
    {
        var result = new CompulsoryCourseCreditsImporter(KnownUniversities.Create(), Substitute.For<ISchoolFeesSystemQueryService>(), Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>(), new Sink()).Import(Fixture("blank"));
        Assert.False(result.Success); Assert.Contains(result.Issues, x => x.Code == "InvalidCredit");
    }
    [Theory]
    [InlineData("configSha256")]
    [InlineData("configMapping")]
    [InlineData("outputSheet")]
    [InlineData("headers")]
    [InlineData("sourceRowCount")]
    [InlineData("dataRowCount")]
    [InlineData("ledger-value")]
    [InlineData("ledger-drop")]
    [InlineData("ledger-duplicate")]
    [InlineData("missing-manifest")]
    [InlineData("sheet-override")]
    [InlineData("presence-duplicate")]
    [InlineData("presence-unknown")]
    public void Rejects_invalid_binding_before_all_reference_queries(string mutation)
    {
        var req = Fixture("value"); var root = JsonNode.Parse(File.ReadAllText(req.SourceManifestPath!))!;
        switch (mutation)
        {
            case "configSha256": root[mutation] = "bad"; break;
            case "configMapping": root[mutation] = new JsonObject(); break;
            case "outputSheet": root[mutation] = "other"; break;
            case "headers": root[mutation] = new JsonArray("wrong"); break;
            case "sourceRowCount": case "dataRowCount": root[mutation] = 2; break;
            case "ledger-value": root["sourceRowLedger"]![0]!["outputs"]![0]!["value"] = "wrong"; break;
            case "ledger-drop": root["sourceRowLedger"]![0]!["outputs"]!.AsArray().RemoveAt(0); break;
            case "ledger-duplicate": root["sourceRowLedger"]![0]!["outputs"]!.AsArray().Add(root["sourceRowLedger"]![0]!["outputs"]![0]!.DeepClone()); break;
            case "presence-duplicate": case "presence-unknown":
                using (var doc = DocumentFormat.OpenXml.Packaging.SpreadsheetDocument.Open(req.FilePath, true))
                {
                    var sheet = doc.WorkbookPart!.WorksheetParts.Single().Worksheet;
                    var cell = sheet.Descendants<DocumentFormat.OpenXml.Spreadsheet.Row>().Last().Elements<DocumentFormat.OpenXml.Spreadsheet.Cell>().Last();
                    cell.RemoveAllChildren(); cell.DataType = DocumentFormat.OpenXml.Spreadsheet.CellValues.InlineString;
                    cell.InlineString = new DocumentFormat.OpenXml.Spreadsheet.InlineString(new DocumentFormat.OpenXml.Spreadsheet.Text(mutation == "presence-unknown" ? "[\"unknown\"]" : "[\"學年度\",\"學年度\"]")); sheet.Save();
                }
                root["outputSha256"] = Hash(req.FilePath); break;
        }
        File.WriteAllText(req.SourceManifestPath!, root.ToJsonString());
        if (mutation == "missing-manifest") req = req with { SourceManifestPath = null };
        if (mutation == "sheet-override") req = req with { SheetName = "other" };
        var u = KnownUniversities.Create(); var systems = Substitute.For<ISchoolFeesSystemQueryService>(); var masters = Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>(); var sink = new Sink();
        var result = new CompulsoryCourseCreditsImporter(u, systems, masters, sink).Import(req);
        Assert.False(result.Success); Assert.Contains(result.Issues, x => x.Code == "InvalidNormalizedInput"); Assert.Null(sink.Plan);
        Assert.Empty(u.ReceivedCalls()); Assert.Empty(systems.ReceivedCalls()); Assert.Empty(masters.ReceivedCalls());
    }
    [Fact]
    public void Excluded_original_row_retains_source_count_without_lookup_or_write_rows()
    {
        var req = Fixture("value");
        using (var doc = DocumentFormat.OpenXml.Packaging.SpreadsheetDocument.Open(req.FilePath, true))
        {
            var sheet = doc.WorkbookPart!.WorksheetParts.Single().Worksheet;
            sheet.Descendants<DocumentFormat.OpenXml.Spreadsheet.Row>().Last().Remove(); sheet.Save();
        }
        var root = JsonNode.Parse(File.ReadAllText(req.SourceManifestPath!))!;
        var row = root["sourceRowLedger"]![0]!;
        var originalPath = root["sourcePath"]!.GetValue<string>();
        using (var doc = DocumentFormat.OpenXml.Packaging.SpreadsheetDocument.Open(originalPath, true))
        {
            var sheet = doc.WorkbookPart!.WorksheetParts.Single().Worksheet;
            foreach (var c in sheet.Descendants<DocumentFormat.OpenXml.Spreadsheet.Row>().Last().Elements<DocumentFormat.OpenXml.Spreadsheet.Cell>()) { c.RemoveAllChildren(); c.DataType = null; }
            sheet.Save();
        }
        root["sourceSha256"] = Hash(originalPath);
        row["sourceValues"] = new JsonArray(row["sourceValues"]!.AsArray().Select(_ => (JsonNode)JsonValue.Create("")!).ToArray());
        foreach (var c in row["sourceCells"]!.AsArray()) { c!["value"]=""; c["rawValue"]=""; c["physicalBlank"]=true; c["type"]=null; }

        row["outputs"] = new JsonArray();
        row["omittedCells"] = new JsonArray(row["sourceCells"]!.AsArray().Select(c => (JsonNode)new JsonObject { ["coordinate"] = c!["coordinate"]!.DeepClone(), ["reason"] = "after-first-physical-blank-row" }).ToArray());
        root["excludedRows"] = new JsonArray(new JsonObject { ["sourceRow"] = 2, ["sourceValues"] = row["sourceValues"]!.DeepClone(), ["sourceCells"] = row["sourceCells"]!.DeepClone(), ["reason"] = "after-first-physical-blank-row" });
        root["dataRowCount"] = 0; root["outputSha256"] = Hash(req.FilePath);
        File.WriteAllText(req.SourceManifestPath!, root.ToJsonString());
        var u=KnownUniversities.Create();var systems=Substitute.For<ISchoolFeesSystemQueryService>();var masters=Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>();var sink=new Sink();
        var result=new CompulsoryCourseCreditsImporter(u,systems,masters,sink).Import(req);
        Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));
        Assert.Equal(1,result.SourceRowCount); Assert.Empty(sink.Plan!.Rows);
        Assert.Empty(u.ReceivedCalls());Assert.Empty(systems.ReceivedCalls());Assert.Empty(masters.ReceivedCalls());
    }
    [Fact]
    public void Cannot_reorder_presence_and_ledger_outputs_against_original_cell_order()
    {
        var req=Fixture("value"); var root=JsonNode.Parse(File.ReadAllText(req.SourceManifestPath!))!;
        var outputs=root["sourceRowLedger"]![0]!["outputs"]!.AsArray();
        var reversed=outputs.Reverse().Select(x=>x!.DeepClone()).ToArray();
        root["sourceRowLedger"]![0]!["outputs"]=new JsonArray(reversed);
        var presence=JsonSerializer.Serialize(reversed.Select(x=>x["targetHeader"]!.GetValue<string>()).ToArray());
        using(var doc=DocumentFormat.OpenXml.Packaging.SpreadsheetDocument.Open(req.FilePath,true))
        {
            var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;
            var cell=sheet.Descendants<DocumentFormat.OpenXml.Spreadsheet.Row>().Last().Elements<DocumentFormat.OpenXml.Spreadsheet.Cell>().Last();
            cell.RemoveAllChildren();cell.DataType=DocumentFormat.OpenXml.Spreadsheet.CellValues.InlineString;
            cell.InlineString=new DocumentFormat.OpenXml.Spreadsheet.InlineString(new DocumentFormat.OpenXml.Spreadsheet.Text(presence));sheet.Save();
        }
        root["outputSha256"]=Hash(req.FilePath);File.WriteAllText(req.SourceManifestPath!,root.ToJsonString());
        var u=KnownUniversities.Create();var systems=Substitute.For<ISchoolFeesSystemQueryService>();var masters=Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>();var sink=new Sink();
        var result=new CompulsoryCourseCreditsImporter(u,systems,masters,sink).Import(req);
        Assert.False(result.Success);Assert.Contains(result.Issues,x=>x.Code=="InvalidNormalizedInput");
        Assert.Empty(u.ReceivedCalls());Assert.Empty(systems.ReceivedCalls());Assert.Empty(masters.ReceivedCalls());
    }
    private static ImportRequest Fixture(string mode, bool reverse = false)
    {
        string[] sourceHeaders = ["學年度", "學期", "學校代碼", "學院名稱", "學系代碼", "學系名稱", "學制名稱", "學制代碼", "專業必修學分數", "專業選修學分數", "保留"];
        string[] values = ["113", "上", "1", "學院理", "123", "系", "日間學士", "B", mode == "value" ? "1.25" : "", "2.50", "raw-unused"];
        var source = TestWorkbookFactory.CreateWorkbook("高教-source.xlsx", "Data", [sourceHeaders, values]);
        var order = Enumerable.Range(0, sourceHeaders.Length).Where(i => i != 8 || mode != "missing").ToList();
        if (reverse) { order.Remove(6); order.Insert(order.IndexOf(7)+1, 6); }
        using (var doc = DocumentFormat.OpenXml.Packaging.SpreadsheetDocument.Open(source, true))
        {
            var sheet = doc.WorkbookPart!.WorksheetParts.Single().Worksheet;
            var row = sheet.Descendants<DocumentFormat.OpenXml.Spreadsheet.Row>().Last();
            var originals = row.Elements<DocumentFormat.OpenXml.Spreadsheet.Cell>().Select(c => (DocumentFormat.OpenXml.Spreadsheet.Cell)c.CloneNode(true)).ToArray();
            row.RemoveAllChildren();
            foreach (var i in order)
            {
                var c = originals[i];
                if (i == 8 && mode == "blank") { c.RemoveAllChildren(); c.DataType = null; }
                row.Append(c);
            }
            sheet.Save();
        }
        var presence = order.Where(i => i != 10).Select(i => sourceHeaders[i]).ToArray();
        var flat = Fields.Select(f => Array.IndexOf(sourceHeaders, f) is var i && i >= 0 ? values[i] : "").ToArray();
        var output = TestWorkbookFactory.CreateWorkbook("normalized.xlsx", "Data", [Headers, ["2", .. flat, JsonSerializer.Serialize(presence)]]);
        var columns = sourceHeaders.Take(10).Select((h,i) => new { sourceColumn = i+1, targetHeader = h }).ToArray();
        var policy = new { columns, sourceRowHeader = "原始列號", presenceHeader = "存在欄位順序", formulaPolicy = "reject", mergedPolicy = "reject", blankRowPolicy = "stop-and-report-remainder", blankTailPolicy = "stop-when-blank-column-index-exceeds-physical-cell-count", numericFormats = new Dictionary<string,string>{{"0","invariant-general"},{"49","text"}} };
        var mapping = new { id = "school-compulsory-course-credits-hedb", fileNamePattern = ".*", sheetName = "Data", sourceHeaders = new[]{sourceHeaders}, headers = Headers, stopBefore = Array.Empty<string>(), physicalProjection = policy };
        var config = output+".config.json"; File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var cells = order.Select(i => new {coordinate=((char)('A'+i))+"2",column=i+1,value=values[i],rawValue=values[i],physicalBlank= i==8 && mode=="blank",numberFormatId=0,type="inlineStr"}).ToArray();
        var outputs = order.Where(i=>i!=10).Select(i => new { outputRow=2, targetHeader=sourceHeaders[i], sourceCoordinate=((char)('A'+i))+"2", value=values[i]}).ToArray();
        var ledger = new[]{new{sourceRow=2,sourceValues=values,sourceCells=cells,outputs,omittedCells=new[]{new{coordinate="K2",reason="not-selected-column"}}}};
        var manifest=output+".manifest.json";File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=source,sourceSha256=Hash(source),sourceSheet="Data",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=output,outputSha256=Hash(output),outputSheet="Data",headers=Headers,dataRowCount=1,sourceRowCount=1,sourceRowLedger=ledger,excludedRows=Array.Empty<object>()}));
        return new(output,"Data",true,"json",manifest);
    }
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
    private sealed class Sink:ICompulsoryCourseCreditsPersistence
    {
        public CompulsoryCourseCreditsWritePlan? Plan {get;private set;}
        public CompulsoryCourseCreditsPersistenceResult Commit(CompulsoryCourseCreditsWritePlan plan,ImportRequest request){Plan=plan;return new("recording",plan.Rows.Count,0,null,false);}
    }
}
