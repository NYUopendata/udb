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
public sealed class GraduateCreditStructureNormalizedTests
{
    private static readonly string[] Credits=["畢業專業學分數必修","畢業專業學分數選修","畢業通識/共同學分數必修","畢業通識/共同學分數選修","畢業實習學分數校內必修","畢業實習學分數校內選修","畢業實習學分數校外必修","畢業實習學分數校外選修","其他畢業學分數","畢業總學分數"];
    private static readonly string[] Fields=["學年度","學校代碼","學院名稱","學系代碼(舊制統計處)","學系代碼(新制統計處代碼)","學系名稱","學制名稱","學制代碼",..Credits];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
    [Theory]
    [InlineData("value",false,20)]
    [InlineData("missing",false,19)]
    [InlineData("value",true,20)]
    [InlineData("center",false,10)]
    public void Fixed_projection_preserves_AREA_budget_ordinals_filter_and_credit_rows(string mode,bool reverse,int count)
    {
        var req=Fixture(mode,reverse);var sink=new Sink();var u=Substitute.For<IUniversityQueryService>();
        var systems=Substitute.For<ISchoolFeesSystemQueryService>();systems.ByCode("B").Returns(new SchoolFeesSystemDto("CODE"));systems.ByName("學士").Returns(new SchoolFeesSystemDto("NAME"));
        var result=new GraduateCreditStructureImporter(u,systems,sink).Import(req);
        Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(3,result.SourceRowCount);
        Assert.Equal(5,sink.Plan!.AreaAllocationCount);Assert.Equal(count,sink.Plan.Rows.Count);
        Assert.All(sink.Plan.Rows,r=>Assert.Equal(reverse?"NAME":"CODE",r.SystemId));
        Assert.All(sink.Plan.Rows,r=>Assert.Equal("I",r.IscedId));
        Assert.Equal(mode=="center"?new[]{0}:new[]{0,1},sink.Plan.Rows.Select(r=>r.AreaOrdinal).Distinct().ToArray());
        if(mode!="missing")Assert.Equal(154.2m,sink.Plan.Rows[0].Credits);
    }
    [Fact]
    public void Explicit_blank_credit_stays_business_error()
    {
        var r=new GraduateCreditStructureImporter(Substitute.For<IUniversityQueryService>(),Substitute.For<ISchoolFeesSystemQueryService>(),new Sink()).Import(Fixture("blank"));
        Assert.False(r.Success);Assert.Contains(r.Issues,x=>x.Code=="InvalidCredit");
    }
    [Theory]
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
    public void Invalid_binding_is_rejected_before_references(string mutation)
    {
        var req=Fixture("value");var root=JsonNode.Parse(File.ReadAllText(req.SourceManifestPath!))!;
        switch(mutation)
        {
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
        var u=Substitute.For<IUniversityQueryService>();var systems=Substitute.For<ISchoolFeesSystemQueryService>();var sink=new Sink();
        var result=new GraduateCreditStructureImporter(u,systems,sink).Import(req);
        Assert.False(result.Success);Assert.Contains(result.Issues,x=>x.Code=="InvalidNormalizedInput");Assert.Null(sink.Plan);Assert.Empty(u.ReceivedCalls());Assert.Empty(systems.ReceivedCalls());
    }
    private static ImportRequest Fixture(string mode,bool reverse=false)
    {
        string[] rawHeaders=[..Fields,"unused"];
        string[] Values(int i)=>["114","1","院","","I",i==0?"學系":mode=="center"?"中心":"普通零","學士","B",..Credits.Select((_,j)=>i==1?"0":j==0?mode=="blank"?"":"154.2":"1"),"raw-unused"];
        var rawRows=new[]{Values(0),Values(1)};
        var source=TestWorkbookFactory.CreateWorkbook("高教-source.xlsx","Data",[rawHeaders,..rawRows]);
        var orders=rawRows.Select((_,i)=>Enumerable.Range(0,rawHeaders.Length).Where(j=>j!=8||mode!="missing"||i!=0).ToList()).ToArray();
        if(reverse)foreach(var o in orders){o.Remove(6);o.Insert(o.IndexOf(7)+1,6);}
        using(var doc=SpreadsheetDocument.Open(source,true))
        {
            var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var rows=sheet.Descendants<Row>().Skip(1).ToArray();
            for(var i=0;i<2;i++)
            {
                var cells=rows[i].Elements<Cell>().Select(c=>(Cell)c.CloneNode(true)).ToArray();rows[i].RemoveAllChildren();rows[i].RowIndex=(uint)(i==0?2:4);
                foreach(var j in orders[i]){var c=cells[j];c.CellReference=$"{(char)('A'+j)}{(i==0?2:4)}";if(i==0&&j==8&&mode=="blank"){c.RemoveAllChildren();c.DataType=null;}rows[i].Append(c);}
            }
            sheet.GetFirstChild<SheetData>()!.Append(new Row(){RowIndex=6});sheet.Save();
        }
        var flat=rawRows.Select((values,i)=>new[]{(i==0?2:4).ToString(),i.ToString()}.Concat(Fields.Select((_,j)=>i==0&&j==8&&mode=="missing"?"":values[j])).Append(JsonSerializer.Serialize(orders[i].Where(j=>j<Fields.Length).Select(j=>Fields[j]))).ToArray()).ToArray();
        var output=TestWorkbookFactory.CreateWorkbook("normalized.xlsx","Data",[Headers,..flat]);
        var profile="binary64-g15-finite-abs-lt-1e8-scale-lte-2";
        var policy=new{columns=Fields.Select((h,i)=>new{sourceColumn=i+1,targetHeader=h}),sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="reject",blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,string>{{"0",profile},{"49",profile}}};
        var mapping=new{id="school-graduate-credit-structure-hedb",fileNamePattern=".*",sheetName="Data",sourceHeaders=new[]{rawHeaders},headers=Headers,physicalProjection=policy};
        var config=output+".config.json";File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var ledger=new List<object>();
        for(var i=0;i<2;i++)
        {
            var n=i==0?2:4;var values=rawRows[i];var order=orders[i];
            ledger.Add(new{sourceRow=n,sourceRowOrdinal=i,sourceValues=values,sourceCells=order.Select(j=>new{coordinate=$"{(char)('A'+j)}{n}",column=j+1,value=values[j],rawValue=values[j],physicalBlank=i==0&&j==8&&mode=="blank",numberFormatId=0,type="inlineStr"}).ToArray(),outputs=order.Where(j=>j<Fields.Length).Select(j=>new{outputRow=i+2,targetHeader=Fields[j],sourceCoordinate=$"{(char)('A'+j)}{n}",value=values[j]}).ToArray(),omittedCells=new[]{new{coordinate=$"S{n}",reason="not-selected-column"}}});
        }
        ledger.Add(new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),outputs=Array.Empty<object>(),omittedCells=Array.Empty<object>()});
        var manifest=output+".manifest.json";File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=source,sourceSha256=Hash(source),sourceSheet="Data",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=output,outputSha256=Hash(output),outputSheet="Data",headers=Headers,dataRowCount=2,sourceRowCount=3,sourceLastRowNumber=6,sourcePhysicalRowNumbers=new[]{1,2,4,6},sourceRowLedger=ledger,excludedRows=new[]{new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),reason="after-first-physical-blank-row"}}}));
        return new(output,"Data",true,"json",manifest);
    }
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
    private sealed class Sink:IGraduateCreditStructurePersistence
    {
        public GraduateCreditStructureWritePlan? Plan{get;private set;}
        public GraduateCreditStructurePersistenceResult Commit(GraduateCreditStructureWritePlan plan,ImportRequest req){Plan=plan;return new("recording",plan.Rows.Count,0,null,false);}
    }
}
