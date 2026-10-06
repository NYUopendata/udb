using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;
using NSubstitute;
namespace IPWeb.AccountingImport.FunctionalTests;
public sealed class School10NormalizedTests
{
    private static readonly string[] Fields=["學年度","學期","學校代碼","學校名稱","助學措施類別","補助人數(次)男","補助人數(次)女","教育部補助經費(A)男","教育部補助經費(A)女","學校自籌經費(B)男","學校自籌經費(B)女"];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
    private static readonly string[] OriginalHeaders=["學年度","設立別","學校類別","學校代碼","學校名稱","助學措施類別","補助人數(次)男","補助人數(次)女"];
    private static readonly string[] Raw=["113","公立","技專","0001","校名","A","2","3"];
    [Fact]
    public void Fixed_A_details_aggregate_before_male_female_expansion_and_missing_money_stays_zero()
    {
        var u=Substitute.For<IUniversityKeyResolver>();u.Resolve(Arg.Any<string>(),Arg.Any<int>()).Returns("U");
        var report=Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>();report.GetKey("113","1").Returns(new SirdAssistancesForStudentReportMasterKeyDto("M"));var sink=new Sink();
        var result=new SirdAssistancesForStudentImporter(new OpenXmlWorksheetReader(),u,report,sink).Import(Fixture());
        Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(2,result.SourceRowCount);Assert.Equal(2,sink.Plan!.Rows.Count);Assert.Equal(new[]{4,6},sink.Plan.Rows.Select(r=>r.Count));Assert.All(sink.Plan.Rows,r=>{Assert.Equal(0m,r.MoeDollar);Assert.Equal(0m,r.SchoolDollar);Assert.Equal("TVEDB",r.DataSource);});
    }
    [Fact]
    public void Bare_JSON_requires_explicit_profile()
    {
        var f=Fixture();var error=Assert.Throws<AccountingImportException>(()=>new SirdAssistancesForStudentReadSourceStage(new OpenXmlWorksheetReader()).Execute(f with{SourceProfile=null,SourceManifestPath=null}));
        Assert.Contains(error.Issues,x=>x.Code=="SourceProfileRequired");
    }
    [Fact]
    public void Command_requires_profile_before_resolver_creation()
    {
        using var output=new StringWriter();using var error=new StringWriter();var code=IPWeb.AccountingImport.Cli.CommandLine.SirdAssistancesForStudentCommand.Run(["student-sird-assistances-for-student","import","--file","missing.xlsx","--data-source","HEDB","--target","json","--output","out.json","--university-lookup","invalid"],output,error);
        Assert.Equal(2,code);Assert.Contains("SourceProfileRequired",output.ToString());
    }
    [Theory]
    [InlineData("configSha256")][InlineData("configMapping")][InlineData("wrong-profile")][InlineData("headers")][InlineData("outputSheet")][InlineData("dataRowCount")][InlineData("sourceRowCount")][InlineData("sourceLastRowNumber")][InlineData("physical-inventory")][InlineData("ordinal")][InlineData("ledger-value")][InlineData("ledger-drop")][InlineData("ledger-duplicate")][InlineData("presence-order")][InlineData("presence-constant")][InlineData("missing-manifest")][InlineData("sheet-override")][InlineData("invalid-coordinate")][InlineData("missing-cell")][InlineData("header-ledger")][InlineData("derived-value")][InlineData("derived-drop")][InlineData("derived-coordinate")][InlineData("missing-reason")][InlineData("missing-drop")]
    public void Invalid_fixed_provenance_fails_before_queries(string mutation)
    {
        var req=Fixture();var root=JsonNode.Parse(File.ReadAllText(req.SourceManifestPath!))!;
        switch(mutation)
        {
            case "configSha256":root[mutation]="bad";break;
            case "configMapping":root[mutation]=new JsonObject();break;
            case "wrong-profile":root["configId"]="school-sird-assistances-higher-a-113-1";break;
            case "headers":root[mutation]=new JsonArray("bad");break;
            case "outputSheet":root[mutation]="bad";break;
            case "dataRowCount":case "sourceRowCount":root[mutation]=1;break;
            case "sourceLastRowNumber":root[mutation]=100;break;
            case "physical-inventory":root["sourcePhysicalRowNumbers"]=new JsonArray(1,2,9);break;
            case "ordinal":root["sourceRowLedger"]![1]!["sourceRowOrdinal"]=9;break;
            case "ledger-value":root["sourceRowLedger"]![0]!["outputs"]![0]!["value"]="wrong";break;
            case "ledger-drop":root["sourceRowLedger"]![0]!["outputs"]!.AsArray().RemoveAt(0);break;
            case "ledger-duplicate":root["sourceRowLedger"]![0]!["outputs"]!.AsArray().Add(root["sourceRowLedger"]![0]!["outputs"]![0]!.DeepClone());break;
            case "header-ledger":root["sourceHeaderLedger"]!.AsArray().Clear();break;
            case "derived-value":root["sourceRowLedger"]![0]!["derivedColumns"]![0]!["value"]="2";break;
            case "derived-drop":root["sourceRowLedger"]![0]!["derivedColumns"]!.AsArray().Clear();break;
            case "derived-coordinate":root["sourceRowLedger"]![0]!["derivedColumns"]![0]!["sourceCoordinate"]="A2";break;
            case "missing-reason":root["sourceRowLedger"]![0]!["missingColumns"]![0]!["reason"]="";break;
            case "missing-drop":root["sourceRowLedger"]![0]!["missingColumns"]!.AsArray().RemoveAt(0);break;
            case "invalid-coordinate":case "missing-cell":case "presence-order":case "presence-constant":
                using(var doc=SpreadsheetDocument.Open(req.FilePath,true))
                {
                    var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var cell=sheet.Descendants<Row>().ElementAt(1).Elements<Cell>().Last();
                    if(mutation=="missing-cell")cell.Remove();else if(mutation=="invalid-coordinate")cell.CellReference="[2";
                    else{var items=root["sourceRowLedger"]![0]!["outputs"]!.AsArray().Select(x=>x!["targetHeader"]!.GetValue<string>()).ToList();if(mutation=="presence-order")items.Reverse();else items.Add("學期");cell.RemoveAllChildren();cell.DataType=CellValues.InlineString;cell.InlineString=new InlineString(new Text(JsonSerializer.Serialize(items)));}sheet.Save();
                }
                root["outputSha256"]=Hash(req.FilePath);break;
        }
        File.WriteAllText(req.SourceManifestPath!,root.ToJsonString());if(mutation=="missing-manifest")req=req with{SourceManifestPath=null};if(mutation=="sheet-override")req=req with{SheetName="wrong"};
        var u=Substitute.For<IUniversityKeyResolver>();var report=Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>();var sink=new Sink();var result=new SirdAssistancesForStudentImporter(new OpenXmlWorksheetReader(),u,report,sink).Import(req);
        Assert.False(result.Success);Assert.Contains(result.Issues,x=>x.Code=="InvalidNormalizedInput");Assert.Empty(u.ReceivedCalls());Assert.Empty(report.ReceivedCalls());Assert.Null(sink.Plan);
    }
    [Fact]
    public void Non_A_v2_historical_profile_is_now_rejected_by_school11_contract()
    {
        string[] values=["113","1","0001","校","B","2","3","4","5","6","7"];
        var source=TestWorkbookFactory.CreateWorkbook("source.xlsx","工作表1",[Fields,values]);var output=TestWorkbookFactory.CreateWorkbook("normalized.xlsx","工作表1",[Fields,values]);var manifest=output+".manifest.json";
        File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.assistances.source-manifest.v2",profile="higher-non-a",dataSource="HEDB",sourcePath=source,sourceSha256=Hash(source).ToLowerInvariant(),outputPath=output,outputSha256=Hash(output).ToLowerInvariant(),period=new{year="113",semester="1"}}));
        var error=Assert.Throws<AccountingImportException>(()=>new SirdAssistancesForStudentReadSourceStage(new OpenXmlWorksheetReader()).Execute(new(output,"工作表1","HEDB",SourceProfile:"higher-non-a",SourceManifestPath:manifest)));Assert.Contains(error.Issues,x=>x.Code=="InvalidNormalizedInput");
    }
    private static SirdAssistancesForStudentImportRequest Fixture()
    {
        var source=TestWorkbookFactory.CreateWorkbook("technical-source.xlsx","工作表1",[OriginalHeaders,Raw,Raw]);var present=OriginalHeaders.Where(Fields.Contains).ToArray();string[] values=["113","1","0001","校名","A","2","3","","","",""];
        var flat=Enumerable.Range(0,2).Select(i=>new[]{(i+2).ToString(),i.ToString()}.Concat(values).Append(JsonSerializer.Serialize(present)).ToArray()).ToArray();var output=TestWorkbookFactory.CreateWorkbook("normalized.xlsx","工作表1",[Headers,..flat]);
        var constants=new[]{new{targetHeader="學期",value="1",reason="profile-metadata"}};var absent=Fields.Skip(7).ToArray();
        var columns=OriginalHeaders.Select((h,i)=>new{sourceColumn=i+1,targetHeader=h}).Where(x=>Fields.Contains(x.targetHeader)).ToArray();
        var policy=new{columns,sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="declared-header-only",headerRows=new[]{1},headerMergedRanges=Array.Empty<string>(),blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,object>{{"0",new{policy="finite-raw-lexeme",formatCode="General"}}},constantColumns=constants,absentColumns=absent};
        var mapping=new{id="school-sird-assistances-technical-a-113-1",fileNamePattern=".*",sheetName="工作表1",sourceHeaders=new[]{OriginalHeaders},headers=Headers,physicalProjection=policy};var config=output+".config.json";File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        object[] Cells(string[] row,int n)=>row.Select((v,j)=>(object)new{coordinate=$"{(char)('A'+j)}{n}",column=j+1,rawValue=v,value=v,physicalBlank=false,numberFormatId=0,numberFormatCode="General",type="inlineStr"}).ToArray();
        var ledger=Enumerable.Range(0,2).Select(i=>new{sourceRow=i+2,sourceRowOrdinal=i,sourceValues=Raw,sourceCells=Cells(Raw,i+2),outputs=columns.Select(c=>new{outputRow=i+2,targetHeader=c.targetHeader,sourceCoordinate=$"{(char)('A'+c.sourceColumn-1)}{i+2}",value=Raw[c.sourceColumn-1]}).ToArray(),omittedCells=new[]{new{coordinate=$"B{i+2}",reason="not-selected-column"},new{coordinate=$"C{i+2}",reason="not-selected-column"}},derivedColumns=constants.Select(c=>new{outputRow=i+2,c.targetHeader,c.value,c.reason}).ToArray(),missingColumns=absent.Select(h=>new{targetHeader=h,reason="source-column-absent"}).ToArray()}).ToArray();
        var manifest=output+".manifest.json";File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=source,sourceSha256=Hash(source),sourceSheet="工作表1",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=output,outputSha256=Hash(output),outputSheet="工作表1",headers=Headers,dataRowCount=2,sourceRowCount=2,sourceHeaderRows=new[]{1},sourceHeaderLedger=new[]{new{sourceRow=1,sourceValues=OriginalHeaders,sourceCells=Cells(OriginalHeaders,1)}},sourceHeaderMergedRanges=Array.Empty<string>(),sourceDataStartRow=2,sourceLastRowNumber=3,sourcePhysicalRowNumbers=new[]{1,2,3},sourceRowLedger=ledger,excludedRows=Array.Empty<object>()}));
        return new(output,"工作表1","TVEDB",SourceProfile:"technical-a",SourceManifestPath:manifest);
    }
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
    private sealed class Sink:ISirdAssistancesForStudentPersistence
    {
        public SirdAssistancesForStudentWritePlan? Plan{get;private set;}
        public SirdAssistancesForStudentPersistenceResult Commit(SirdAssistancesForStudentWritePlan plan,SirdAssistancesForStudentImportRequest req){Plan=plan;return new("recording",plan.Rows.Count,0,false);}
    }
}
