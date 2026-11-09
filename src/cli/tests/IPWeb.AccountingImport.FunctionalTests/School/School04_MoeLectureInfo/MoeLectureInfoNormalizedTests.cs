using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.ReportImport.Cli.School;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.FunctionalTests;
public sealed class MoeLectureInfoNormalizedTests
{
    private static readonly string[] Fields=["學年度","學期","學校統計處代碼","學校名稱","學制班別","科目類別","必選修","每學期課程開課數","上課人數達100至199人","上課人數達200人以上"];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
    [Theory]
    [InlineData("value",2)]
    [InlineData("missing",2)]
    [InlineData("duplicate",1)]
    [InlineData("filtered",1)]
    [InlineData("mixed",2)]
    [InlineData("passthrough",2)]
    public void Fixed_projection_preserves_business_counts_current_dedup_period_and_literal(string mode,int count)
    {
        var sink=new Sink();var u=KnownUniversities.Create();
        var schools=Substitute.For<IMoeLectureInfoCurrentSchoolQueryService>();schools.IsCurrent(Arg.Any<string>()).Returns(true);
        if(mode=="filtered")schools.IsCurrent("0001").Returns(false);
        // Duplicate means same school + same course; it previously passed only because both schools resolved to an empty key.
        if(mode=="duplicate")u.GetUniversityKey("0002").Returns(new UniversityKeyDto("UNI-0001","fixture"));
        var periods=Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>();
        periods.GetKey("114","1").Returns(new SirdAssistancesForStudentReportMasterKeyDto("P1141"));
        periods.GetKey("113","2").Returns(new SirdAssistancesForStudentReportMasterKeyDto("P1132"));
        var result=new MoeLectureInfoImporter(u,schools,periods,sink).Import(Fixture(mode));
        Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(3,result.SourceRowCount);
        Assert.Equal(count,sink.Plan!.Rows.Count);
        Assert.All(sink.Plan.Rows,r=>Assert.Equal(mode=="filtered"?"P1132":"P1141",r.PeriodKey));
        Assert.All(sink.Plan.Rows,r=>Assert.Equal(mode=="passthrough"?"五專(日間部)":"4R",r.SystemId));
        Assert.Equal(mode=="missing"?0:mode=="filtered"?20:10,sink.Plan.Rows[0].EachSemesterCount);
        Assert.Equal(mode=="mixed",result.Issues.Any(x=>x.Code=="WarningMixedPeriod"));
    }
    [Fact]
    public void Explicit_blank_count_stays_business_error()
    {
        var schools=Substitute.For<IMoeLectureInfoCurrentSchoolQueryService>();schools.IsCurrent(Arg.Any<string>()).Returns(true);
        var r=new MoeLectureInfoImporter(KnownUniversities.Create(),schools,Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>(),new Sink()).Import(Fixture("blank"));
        Assert.False(r.Success);Assert.Contains(r.Issues,x=>x.Code=="InvalidCount");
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
        var u=KnownUniversities.Create();var schools=Substitute.For<IMoeLectureInfoCurrentSchoolQueryService>();var periods=Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>();var sink=new Sink();
        var result=new MoeLectureInfoImporter(u,schools,periods,sink).Import(req);
        Assert.False(result.Success);Assert.Contains(result.Issues,x=>x.Code=="InvalidNormalizedInput");Assert.Null(sink.Plan);Assert.Empty(u.ReceivedCalls());Assert.Empty(schools.ReceivedCalls());Assert.Empty(periods.ReceivedCalls());
    }
    private static ImportRequest Fixture(string mode)
    {
        string[] rawHeaders=[..Fields,"unused"];
        string[] Values(int i)=>[i==1&&(mode=="mixed"||mode=="filtered")?"113":"114",i==1&&(mode=="mixed"||mode=="filtered")?"2":"1",i==0?"0001":"0002",i==0?"校一":"校二",mode=="passthrough"?"五專(日間部)":"學士班(日間)","專業科目",i==0||mode=="duplicate"?"必修":"選修",i==0?(mode=="blank"?"":"10"):"20","1","0","raw-unused"];
        var rawRows=new[]{Values(0),Values(1)};
        var source=TestWorkbookFactory.CreateWorkbook("高教-source.xlsx","Data",[rawHeaders,..rawRows]);
        var orders=rawRows.Select((_,i)=>Enumerable.Range(0,rawHeaders.Length).Where(j=>j!=7||mode!="missing"||i!=0).ToList()).ToArray();
        using(var doc=SpreadsheetDocument.Open(source,true))
        {
            var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var rows=sheet.Descendants<Row>().Skip(1).ToArray();
            for(var i=0;i<2;i++)
            {
                var cells=rows[i].Elements<Cell>().Select(c=>(Cell)c.CloneNode(true)).ToArray();rows[i].RemoveAllChildren();rows[i].RowIndex=(uint)(i==0?2:4);
                foreach(var j in orders[i]){var c=cells[j];c.CellReference=$"{(char)('A'+j)}{(i==0?2:4)}";if(i==0&&j==7&&mode=="blank"){c.RemoveAllChildren();c.DataType=null;}rows[i].Append(c);}
            }
            sheet.GetFirstChild<SheetData>()!.Append(new Row(){RowIndex=6});sheet.Save();
        }
        var flat=rawRows.Select((values,i)=>new[]{(i==0?2:4).ToString(),i.ToString()}.Concat(Fields.Select((_,j)=>i==0&&j==7&&mode=="missing"?"":values[j])).Append(JsonSerializer.Serialize(orders[i].Where(j=>j<Fields.Length).Select(j=>Fields[j]))).ToArray()).ToArray();
        var output=TestWorkbookFactory.CreateWorkbook("normalized.xlsx","Data",[Headers,..flat]);
        var profile="finite-int32-integer";
        var policy=new{columns=Fields.Select((h,i)=>new{sourceColumn=i+1,targetHeader=h}),sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="reject",blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,string>{{"0",profile}}};
        var mapping=new{id="school-moe-lecture-info-hedb-11401",fileNamePattern=".*",sheetName="Data",sourceHeaders=new[]{rawHeaders},headers=Headers,physicalProjection=policy};
        var config=output+".config.json";File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var ledger=new List<object>();
        for(var i=0;i<2;i++)
        {
            var n=i==0?2:4;var values=rawRows[i];var order=orders[i];
            ledger.Add(new{sourceRow=n,sourceRowOrdinal=i,sourceValues=values,sourceCells=order.Select(j=>new{coordinate=$"{(char)('A'+j)}{n}",column=j+1,value=values[j],rawValue=values[j],physicalBlank=i==0&&j==7&&mode=="blank",numberFormatId=0,type="inlineStr"}).ToArray(),outputs=order.Where(j=>j<Fields.Length).Select(j=>new{outputRow=i+2,targetHeader=Fields[j],sourceCoordinate=$"{(char)('A'+j)}{n}",value=values[j]}).ToArray(),omittedCells=new[]{new{coordinate=$"K{n}",reason="not-selected-column"}}});
        }
        ledger.Add(new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),outputs=Array.Empty<object>(),omittedCells=Array.Empty<object>()});
        var manifest=output+".manifest.json";File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=source,sourceSha256=Hash(source),sourceSheet="Data",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=output,outputSha256=Hash(output),outputSheet="Data",headers=Headers,dataRowCount=2,sourceRowCount=3,sourceLastRowNumber=6,sourcePhysicalRowNumbers=new[]{1,2,4,6},sourceRowLedger=ledger,excludedRows=new[]{new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),reason="after-first-physical-blank-row"}}}));
        return new(output,"Data",true,"json",manifest);
    }
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
    private sealed class Sink:IMoeLectureInfoPersistence
    {
        public MoeLectureInfoWritePlan? Plan{get;private set;}
        public MoeLectureInfoPersistenceResult Commit(MoeLectureInfoWritePlan plan,ImportRequest req){Plan=plan;return new("recording",plan.Rows.Count,0,null,false);}
    }
}
