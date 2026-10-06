using IPWeb.AccountingImport.Cli.Accounting;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.FunctionalTests;
public sealed class MemberOfTheBoardRelativesByBloodNormalizedTests
{
    private static readonly string[] Fields=["學年度","學校代碼","人數"];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Fixed_6_preserves_original_rows_and_count_business(bool mixed)
    {
        var sink=new Sink();var q=Substitute.For<IMemberOfTheBoardRelativesByBloodQueryService>();q.FindUniversity(Arg.Any<string>()).Returns(new MemberOfTheBoardRelativesByBloodUniversityRow("U","1195",false,null));
        var result=new MemberOfTheBoardRelativesByBloodImporter(q,sink).Import(Fixture("value",mixed));Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(3,result.SourceRowCount);Assert.Equal(2,sink.Plan!.Rows.Count);Assert.Equal("MOE",sink.Plan.Rows[0].DataSource);Assert.Equal(mixed?114:113,sink.Plan.Rows[0].Year);Assert.Equal(0,sink.Plan.Rows[0].Count);Assert.Equal(-2,sink.Plan.Rows[1].Count);Assert.Equal(new[]{0,1},sink.Plan.Rows.Select(r=>r.RptSeq));
    }
    [Fact]
    public void Missing_physical_count_is_legacy_zero_after_school_lookup()
    {
        var q=Substitute.For<IMemberOfTheBoardRelativesByBloodQueryService>();q.FindUniversity(Arg.Any<string>()).Returns(new MemberOfTheBoardRelativesByBloodUniversityRow("U","1195",false,null));var sink=new Sink();var r=new MemberOfTheBoardRelativesByBloodImporter(q,sink).Import(Fixture("missing"));Assert.True(r.Success,JsonSerializer.Serialize(r.Issues));Assert.Equal(0,sink.Plan!.Rows[0].Count);q.Received(2).FindUniversity(Arg.Any<string>());
    }
    [Theory]
    [InlineData("report-raw-value")]
    [InlineData("report-raw-width")]
    [InlineData("header-raw-value")]
    [InlineData("configSha256")]
    [InlineData("configMapping")]
    [InlineData("headers")]
    [InlineData("outputSheet")]
    [InlineData("dataRowCount")]
    [InlineData("sourceRowCount")]
    [InlineData("sourceLastRowNumber")]
    [InlineData("physical-inventory")]
    [InlineData("ordinal")]
    [InlineData("ledger-value")]
    [InlineData("ledger-drop")]
    [InlineData("ledger-duplicate")]
    [InlineData("presence-order")]
    [InlineData("presence-unknown")]
    [InlineData("missing-manifest")]
    [InlineData("sheet-override")]
    [InlineData("invalid-coordinate")]
    [InlineData("duplicate-ref")]
    [InlineData("missing-cell")]
    public void Invalid_binding_is_rejected_before_references(string mutation)
    {
        var req=Fixture("value");var root=JsonNode.Parse(File.ReadAllText(req.SourceManifestPath!))!;
        switch(mutation)
        {
            case "invalid-coordinate":case "duplicate-ref":case "missing-cell":
                using(var doc=SpreadsheetDocument.Open(req.FilePath,true))
                {
                    var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var row=sheet.Descendants<Row>().ElementAt(1);
                    if(mutation=="missing-cell")row.Elements<Cell>().Last().Remove();
                    else row.Elements<Cell>().Last().CellReference=mutation=="invalid-coordinate"?"[2":"E2";
                    sheet.Save();
                }
                root["outputSha256"]=Hash(req.FilePath);break;
            case "report-raw-value":root["sourceRowLedger"]![0]!["sourceValues"]![2]="changed report text";break;
            case "report-raw-width":root["sourceRowLedger"]![0]!["sourceValues"]!.AsArray().Add("extra");break;
            case "absent-reason":root["sourceRowLedger"]![0]!["missingColumns"]![0]!["reason"]="unspecified";break;
            case "absent-duplicate":root["sourceRowLedger"]![0]!["missingColumns"]!.AsArray().Add(root["sourceRowLedger"]![0]!["missingColumns"]![0]!.DeepClone());break;
            case "header-raw-value":root["sourceHeaderLedger"]![0]!["sourceCells"]![0]!["rawValue"]="changed";break;
            case "configSha256":root[mutation]="bad";break;
            case "configMapping":root[mutation]=new JsonObject();break;
            case "headers":root[mutation]=new JsonArray("wrong");break;
            case "outputSheet":root[mutation]="wrong";break;
            case "dataRowCount":root[mutation]=1;break;
            case "sourceRowCount":root[mutation]=2;break;
            case "sourceLastRowNumber":root[mutation]=99999;break;
            case "physical-inventory":root["sourcePhysicalRowNumbers"]=new JsonArray(1,2,3,4,5,6);break;
            case "ordinal":root["sourceRowLedger"]![1]!["sourceRowOrdinal"]=3;break;
            case "ledger-value":root["sourceRowLedger"]![0]!["outputs"]![0]!["value"]="wrong";break;
            case "ledger-drop":root["sourceRowLedger"]![0]!["outputs"]!.AsArray().RemoveAt(0);break;
            case "ledger-duplicate":root["sourceRowLedger"]![0]!["outputs"]!.AsArray().Add(root["sourceRowLedger"]![0]!["outputs"]![0]!.DeepClone());break;
            case "presence-order":case "presence-unknown":
                var outputs=root["sourceRowLedger"]![0]!["outputs"]!.AsArray().Reverse().Select(x=>x!.DeepClone()).ToArray();
                root["sourceRowLedger"]![0]!["outputs"]=new JsonArray(outputs);
                using(var doc=SpreadsheetDocument.Open(req.FilePath,true))
                {
                    var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var cell=sheet.Descendants<Row>().ElementAt(1).Elements<Cell>().Last();
                    cell.RemoveAllChildren();cell.DataType=CellValues.InlineString;cell.InlineString=new InlineString(new Text(mutation=="presence-unknown"?"[\"bad\"]":JsonSerializer.Serialize(outputs.Select(x=>x["targetHeader"]!.GetValue<string>()))));sheet.Save();
                }
                root["outputSha256"]=Hash(req.FilePath);break;
        }
        File.WriteAllText(req.SourceManifestPath!,root.ToJsonString());
        if(mutation=="missing-manifest")req=req with{SourceManifestPath=null};
        if(mutation=="sheet-override")req=req with{SheetName="wrong"};
        var u=Substitute.For<IMemberOfTheBoardRelativesByBloodQueryService>();var sink=new Sink();
        var result=new MemberOfTheBoardRelativesByBloodImporter(u,sink).Import(req);
        Assert.False(result.Success);Assert.Contains(result.Issues,x=>x.Code=="InvalidNormalizedInput");Assert.Null(sink.Plan);Assert.Empty(u.ReceivedCalls());
    }
    [Fact]
    public void Historical_bytecopy_manifest_is_rejected()
    {
        var fixedInput=Fixture("value");var old=JsonNode.Parse(File.ReadAllText(fixedInput.SourceManifestPath!))!;var original=old["sourcePath"]!.GetValue<string>();var output=original+".copy.xlsx";File.Copy(original,output);var manifest=output+".manifest.json";
        File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.member-of-the-board-relatives-by-blood.source-manifest.v1",sourcePath=original,sourceSha256=Hash(original),outputPath=output,outputSha256=Hash(output),legacyDefaultFields=Array.Empty<string>()}));
        var request=new ImportRequest(output,null,true,"json",manifest);var error=Assert.Throws<AccountingImportException>(()=>new MemberOfTheBoardRelativesByBloodReadSourceStage(new AccountingSeedPipelineContext(request)).Execute(request));Assert.Contains(error.Issues,x=>x.Code=="InvalidNormalizedInput");
    }
    private static string Column(int zero)
    {var result="";for(var n=zero+1;n>0;n/=26){n--;result=(char)('A'+n%26)+result;}return result;}
    private static ImportRequest Fixture(string mode,bool technical=false)
    {
        string[] rawHeaders=["學年度","設立別","學校類別","學校代碼","學校名稱","人數"];
        var absent=Array.Empty<string>();
        string[] Values(int i)=>rawHeaders.Select(h=>h switch{"學年度"=>technical?"114":"113","學校代碼"=>i==0?"1195":"1085","學校名稱"=>" 校一 ","設立別"=>"私立","學校類別"=>"一般大學",_=>i==0?"1,000":"-2"}).ToArray();
        var rawRows=new[]{Values(0),Values(1)};
        var source=TestWorkbookFactory.CreateWorkbook(technical?"技專-source.xlsx":"高教-source.xlsx","工作表1",[rawHeaders,..rawRows]);
        var orders=rawRows.Select((_,i)=>Enumerable.Range(0,rawHeaders.Length).Where(j=>!(i==0&&mode=="missing"&&j==rawHeaders.Length-1)).ToList()).ToArray();
        using(var doc=SpreadsheetDocument.Open(source,true))
        {
            var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var rows=sheet.Descendants<Row>().Skip(1).ToArray();
            for(var i=0;i<2;i++)
            {
                var cells=rows[i].Elements<Cell>().Select(c=>(Cell)c.CloneNode(true)).ToArray();rows[i].RemoveAllChildren();rows[i].RowIndex=(uint)(i==0?2:4);
                foreach(var j in orders[i]){var c=cells[j];c.CellReference=$"{Column(j)}{(i==0?2:4)}";if(i==0&&j==rawHeaders.Length-1&&mode=="blank"){c.RemoveAllChildren();c.DataType=null;}rows[i].Append(c);}
            }
            sheet.GetFirstChild<SheetData>()!.Append(new Row(){RowIndex=6});sheet.Save();
        }
        bool Selected(int j)=>Fields.Contains(rawHeaders[j]);
        var flat=rawRows.Select((values,i)=>new[]{(i==0?2:4).ToString(),i.ToString()}.Concat(Fields.Select(h=>Array.IndexOf(rawHeaders,h)<0||i==0&&h==rawHeaders[^1]&&mode=="missing"?"":values[Array.IndexOf(rawHeaders,h)])).Append(JsonSerializer.Serialize(orders[i].Where(Selected).Select(j=>rawHeaders[j]))).ToArray()).ToArray();
        var output=TestWorkbookFactory.CreateWorkbook("normalized.xlsx","工作表1",[Headers,..flat]);
        var policy=new{columns=Enumerable.Range(0,rawHeaders.Length).Where(Selected).Select(j=>new{sourceColumn=j+1,targetHeader=rawHeaders[j]}),sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="declared-header-only",headerRows=new[]{1},headerMergedRanges=Array.Empty<string>(),blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=technical?new Dictionary<string,string>{{"0","finite-int32-integer"},{"3","integer-grouped"}}:new Dictionary<string,string>{{"0","finite-int32-integer"}},constantColumns=Array.Empty<object>(),absentColumns=absent};
        var mapping=new{id=technical?"school-member-of-the-board-relatives-by-blood-mixed-114":"school-member-of-the-board-relatives-by-blood-hedb-113",fileNamePattern=".*",sheetName="工作表1",sourceHeaders=new[]{rawHeaders},headers=Headers,physicalProjection=policy};
        var config=output+".config.json";File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var ledger=new List<object>();
        for(var i=0;i<2;i++)
        {
            var n=i==0?2:4;var values=rawRows[i];var order=orders[i];var sourceValues=values.ToArray();if(i==0&&mode=="missing")sourceValues[^1]="";
            ledger.Add(new{sourceRow=n,sourceRowOrdinal=i,sourceValues=sourceValues,derivedColumns=Array.Empty<object>(),missingColumns=absent.Select(h=>new{targetHeader=h,reason="source-column-absent"}).ToArray(),sourceCells=order.Select(j=>new{coordinate=$"{Column(j)}{n}",column=j+1,value=values[j],rawValue=values[j],physicalBlank=i==0&&j==rawHeaders.Length-1&&mode=="blank",numberFormatId=0,type="inlineStr"}).ToArray(),outputs=order.Where(Selected).Select(j=>new{outputRow=i+2,targetHeader=rawHeaders[j],sourceCoordinate=$"{Column(j)}{n}",value=values[j]}).ToArray(),omittedCells=order.Where(j=>!Selected(j)).Select(j=>new{coordinate=$"{Column(j)}{n}",reason="not-selected-column"}).ToArray()});
        }
        ledger.Add(new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),derivedColumns=Array.Empty<object>(),missingColumns=absent.Select(h=>new{targetHeader=h,reason="source-column-absent"}).ToArray(),sourceCells=Array.Empty<object>(),outputs=Array.Empty<object>(),omittedCells=Array.Empty<object>()});
        var manifest=output+".manifest.json";File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=source,sourceSha256=Hash(source),sourceSheet="工作表1",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=output,outputSha256=Hash(output),outputSheet="工作表1",headers=Headers,dataRowCount=2,sourceRowCount=3,sourceHeaderRows=new[]{1},sourceDataStartRow=2,sourceHeaderMergedRanges=Array.Empty<string>(),sourceHeaderLedger=new[]{new{sourceRow=1,sourceValues=rawHeaders,sourceCells=rawHeaders.Select((v,j)=>new{coordinate=$"{Column(j)}1",column=j+1,value=v,rawValue=v,physicalBlank=false,numberFormatId=0,type="inlineStr"}).ToArray()}},sourceLastRowNumber=6,sourcePhysicalRowNumbers=new[]{1,2,4,6},sourceRowLedger=ledger,excludedRows=new[]{new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),reason="after-first-physical-blank-row"}}}));
        return new(output,"工作表1",true,"json",manifest);
    }
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
    private sealed class Sink:IMemberOfTheBoardRelativesByBloodPersistence
    {
        public MemberOfTheBoardRelativesByBloodWritePlan? Plan{get;private set;}
        public MemberOfTheBoardRelativesByBloodPersistenceResult Commit(MemberOfTheBoardRelativesByBloodWritePlan plan,ImportRequest req){Plan=plan;return new("recording",plan.Rows.Count,0,null,false);}
    }
}
