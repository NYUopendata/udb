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
public sealed class School11NormalizedTests
{
    private static readonly string[] Fields=["學年度","學期","學校代碼","學校名稱","助學措施類別","補助人數(次)男","補助人數(次)女","教育部補助經費(A)男","教育部補助經費(A)女","學校自籌經費(B)男","學校自籌經費(B)女"];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
    private static readonly string[] TechnicalHeaders=["學年度","學校代碼","學校名稱","系所","學制","助學措施類別","補助人數(次)-男","補助人數(次)-女","教育部補助經費-男","教育部補助經費-女","學校自籌經費-男","學校自籌經費-女","經費總和-男","經費總和-女"];
    [Theory]
    [InlineData(false)][InlineData(true)]
    public void Fixed_non_A_details_aggregate_and_A_exclusion_preserves_source_count(bool higher)
    {
        var u=Substitute.For<IUniversityKeyResolver>();u.Resolve(Arg.Any<string>(),Arg.Any<int>()).Returns("U");
        var report=Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>();report.GetKey("113","1").Returns(new SirdAssistancesForStudentReportMasterKeyDto("M"));var sink=new Sink();
        var result=new SirdAssistancesForStudentImporter(new OpenXmlWorksheetReader(),u,report,sink).Import(Fixture(higher));
        Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(higher?2:3,result.SourceRowCount);Assert.Equal(2,sink.Plan!.Rows.Count);Assert.Equal(new[]{4,6},sink.Plan.Rows.Select(r=>r.Count));Assert.All(sink.Plan.Rows,r=>{Assert.Equal("B",r.MeasuresKind);Assert.Equal(higher?"HEDB":"TVEDB",r.DataSource);});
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
    [InlineData("configSha256")][InlineData("configMapping")][InlineData("wrong-profile")][InlineData("headers")][InlineData("outputSheet")][InlineData("dataRowCount")][InlineData("sourceRowCount")][InlineData("sourceLastRowNumber")][InlineData("physical-inventory")][InlineData("ordinal")][InlineData("ledger-value")][InlineData("ledger-drop")][InlineData("ledger-duplicate")][InlineData("presence-order")][InlineData("presence-constant")][InlineData("missing-manifest")][InlineData("sheet-override")][InlineData("invalid-coordinate")][InlineData("missing-cell")][InlineData("header-ledger")][InlineData("derived-value")][InlineData("derived-drop")][InlineData("derived-coordinate")][InlineData("omitted-drop")][InlineData("omitted-duplicate")]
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
            case "omitted-drop":root["sourceRowLedger"]![0]!["omittedCells"]!.AsArray().RemoveAt(0);break;
            case "omitted-duplicate":root["sourceRowLedger"]![0]!["omittedCells"]!.AsArray().Add(root["sourceRowLedger"]![0]!["omittedCells"]![0]!.DeepClone());break;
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
    public void Non_A_v2_profile_is_rejected_even_with_matching_hashes()
    {
        string[] values=["113","1","0001","校","B","2","3","4","5","6","7"];
        var source=TestWorkbookFactory.CreateWorkbook("source.xlsx","工作表1",[Fields,values]);var output=TestWorkbookFactory.CreateWorkbook("normalized.xlsx","工作表1",[Fields,values]);var manifest=output+".manifest.json";
        File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.assistances.source-manifest.v2",profile="higher-non-a",dataSource="HEDB",sourcePath=source,sourceSha256=Hash(source).ToLowerInvariant(),outputPath=output,outputSha256=Hash(output).ToLowerInvariant(),period=new{year="113",semester="1"}}));
        var error=Assert.Throws<AccountingImportException>(()=>new SirdAssistancesForStudentReadSourceStage(new OpenXmlWorksheetReader()).Execute(new(output,"工作表1","HEDB",SourceProfile:"higher-non-a",SourceManifestPath:manifest)));Assert.Contains(error.Issues,x=>x.Code=="InvalidNormalizedInput");
    }
    private static SirdAssistancesForStudentImportRequest Fixture(bool higher=false)
    {
        var originalHeaders=higher?Fields.Concat(new[]{"經費總和(C=A+B)男","經費總和(C=A+B)女"}).ToArray():TechnicalHeaders;
        string[] raw=higher?["113","1","0001","校名","B","2","3","4","5","6","7","10","12"]:["113","0001","校名","系所甲","學制甲","生活助學金","2","3","4","5","6","7","10","12"];
        var rawRows=new List<string[]>{raw,raw.ToArray()};if(!higher){rawRows[1][3]="系所乙";rawRows[1][4]="學制乙";var excluded=raw.ToArray();excluded[5]="大專校院弱勢學生助學金";rawRows.Add(excluded);}
        var sheetName=higher?"工作表1":"工作表2";var profile=higher?"higher-non-a":"technical-non-a";
        var source=TestWorkbookFactory.CreateWorkbook("original.xlsx",sheetName,[originalHeaders,..rawRows]);
        var columns=(higher?Enumerable.Range(1,11).Select(n=>new{sourceColumn=n,targetHeader=Fields[n-1]}):new[]{new{sourceColumn=1,targetHeader=Fields[0]},new{sourceColumn=2,targetHeader=Fields[2]},new{sourceColumn=3,targetHeader=Fields[3]}}.Concat(Enumerable.Range(6,7).Select(n=>new{sourceColumn=n,targetHeader=Fields[n-2]}))).ToArray();
        var present=columns.Select(c=>c.targetHeader).ToArray();
        var constants=higher?Array.Empty<object>():new object[]{new{targetHeader="學期",value="1",reason="profile-metadata"}};
        var flat=rawRows.Select((row,i)=>{var values=Fields.Select(h=>h=="學期"&&!higher?"1":row[columns.Single(c=>c.targetHeader==h).sourceColumn-1]);return new[]{(i+2).ToString(),i.ToString()}.Concat(values).Append(JsonSerializer.Serialize(present)).ToArray();}).ToArray();
        var output=TestWorkbookFactory.CreateWorkbook("normalized.xlsx",sheetName,[Headers,..flat]);
        var policy=new{columns,sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="declared-header-only",headerRows=new[]{1},headerMergedRanges=Array.Empty<string>(),blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,object>{{"0",new{policy="finite-raw-lexeme",formatCode="General"}}},constantColumns=constants,absentColumns=Array.Empty<string>()};
        var mapping=new{id="school-sird-assistances-"+profile+"-113-1",fileNamePattern=".*",sheetName,sourceHeaders=new[]{originalHeaders},headers=Headers,physicalProjection=policy};var config=output+".config.json";File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        object[] Cells(string[] row,int n)=>row.Select((v,j)=>(object)new{coordinate=$"{(char)('A'+j)}{n}",column=j+1,rawValue=v,value=v,physicalBlank=false,numberFormatId=0,numberFormatCode="General",type="inlineStr"}).ToArray();
        var ledger=rawRows.Select((row,i)=>new{sourceRow=i+2,sourceRowOrdinal=i,sourceValues=row,sourceCells=Cells(row,i+2),outputs=columns.Select(c=>new{outputRow=i+2,targetHeader=c.targetHeader,sourceCoordinate=$"{(char)('A'+c.sourceColumn-1)}{i+2}",value=row[c.sourceColumn-1]}).ToArray(),omittedCells=Enumerable.Range(1,row.Length).Where(n=>!columns.Any(c=>c.sourceColumn==n)).Select(n=>new{coordinate=$"{(char)('A'+n-1)}{i+2}",reason="not-selected-column"}).ToArray(),derivedColumns=higher?Array.Empty<object>():new object[]{new{outputRow=i+2,targetHeader="學期",value="1",reason="profile-metadata"}},missingColumns=Array.Empty<object>()}).ToArray();
        var manifest=output+".manifest.json";File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=source,sourceSha256=Hash(source),sourceSheet=sheetName,configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=output,outputSha256=Hash(output),outputSheet=sheetName,headers=Headers,dataRowCount=rawRows.Count,sourceRowCount=rawRows.Count,sourceHeaderRows=new[]{1},sourceHeaderLedger=new[]{new{sourceRow=1,sourceValues=originalHeaders,sourceCells=Cells(originalHeaders,1)}},sourceHeaderMergedRanges=Array.Empty<string>(),sourceDataStartRow=2,sourceLastRowNumber=rawRows.Count+1,sourcePhysicalRowNumbers=Enumerable.Range(1,rawRows.Count+1).ToArray(),sourceRowLedger=ledger,excludedRows=Array.Empty<object>()}));
        return new(output,sheetName,higher?"HEDB":"TVEDB",SourceProfile:profile,SourceManifestPath:manifest);
    }
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
    private sealed class Sink:ISirdAssistancesForStudentPersistence
    {
        public SirdAssistancesForStudentWritePlan? Plan{get;private set;}
        public SirdAssistancesForStudentPersistenceResult Commit(SirdAssistancesForStudentWritePlan plan,SirdAssistancesForStudentImportRequest req){Plan=plan;return new("recording",plan.Rows.Count,0,false);}
    }
}
