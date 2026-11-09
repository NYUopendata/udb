using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using NSubstitute;
namespace IPWeb.AccountingImport.FunctionalTests;
public sealed class School9NormalizedTests
{
    private static readonly string[] Fields=["學年度", "設立別", "學校類別", "學校名稱", "縣市名稱", "申請學校宿舍人數", "自有宿舍住宿人數小計", "自有宿舍住宿人數男", "自有宿舍住宿人數女", "學校租賃宿舍住宿人數小計", "學校租賃宿舍住宿人數男", "學校租賃宿舍住宿人數女", "學生校外租屋人數小計", "學生校外租屋人數男", "學生校外租屋人數女", "學校提供住宿之比例", "學校代碼"];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
    [Fact]
    public void Fixed_twenty_columns_preserve_all_values_and_original_inventory()
    {
        var sink=new Sink();var u=Substitute.For<IUniversityKeyResolver>();u.Resolve(Arg.Any<string>(),Arg.Any<int>()).Returns("U");
        var refs=Substitute.For<IStatAccommodationStatusReferenceQueryService>();refs.GetReportMasterKey("114","1").Returns(new StatAccommodationStatusReportMasterKeyDto("M"));refs.GetCountyId("臺北市").Returns(new StatAccommodationStatusCountyIdDto(" C "));
        var result=new StatAccommodationStatusImporter(new OpenXmlWorksheetReader(),u,refs,sink).Import(Fixture());
        Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(3,result.SourceRowCount);Assert.Equal(2,sink.Plan!.Rows.Count);
        var row=sink.Plan.Rows[0];Assert.Equal(20,row.NumberOfApplicants);Assert.Equal(66.7m,row.ResidencePercent);Assert.Equal(" C ",row.CountyId);Assert.Equal("1",row.Grade);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Command_requires_grade1_manifest_before_creating_resolvers(bool combined)
    {
        using var output=new StringWriter();using var error=new StringWriter();
        string[] args=combined?["student-stat-accommodation-status","import","--semester","1","--freshman-file","fresh.xlsx","--target","json","--output","out.json"]:["student-stat-accommodation-status","import","--semester","1","--file","absent.xlsx","--grade","1","--target","json","--output","out.json"];
        var exit=IPWeb.ReportImport.Cli.CommandLine.StatAccommodationStatusCommand.Run(args,output,error);
        Assert.Equal(2,exit);Assert.Contains("InvalidNormalizedInput",output.ToString());
    }
    [Fact]
    public void Raw_grade1_input_is_rejected_before_lookups()
    {
        var path=TestWorkbookFactory.CreateWorkbook("fresh.xlsx","Data",[Fields,Values(0)]);
        var error=Assert.Throws<AccountingImportException>(()=>new StatAccommodationStatusReadSourceStage(new OpenXmlWorksheetReader()).Execute(new([new(path,"Data","1")])));
        Assert.NotNull(error);
    }
    [Theory]
    [InlineData("configSha256")]
    [InlineData("wrong-profile")]
    [InlineData("header-ledger")]
    [InlineData("header-inventory")]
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
        var req=Fixture();var root=JsonNode.Parse(File.ReadAllText(req.Files[0].SourceManifestPath!))!;
        switch(mutation)
        {
            case "invalid-coordinate":case "duplicate-ref":case "missing-cell":
                using(var doc=SpreadsheetDocument.Open(req.Files[0].FilePath,true))
                {
                    var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var row=sheet.Descendants<Row>().ElementAt(1);
                    if(mutation=="missing-cell")row.Elements<Cell>().Last().Remove();
                    else row.Elements<Cell>().Last().CellReference=mutation=="invalid-coordinate"?"[2":"K2";
                    sheet.Save();
                }
                root["outputSha256"]=Hash(req.Files[0].FilePath);break;
            case "wrong-profile":root["configId"]="student-stat-accommodation-status-freshmen";break;
            case "header-ledger":root["sourceHeaderLedger"]!.AsArray().RemoveAt(0);break;
            case "header-inventory":root["sourceHeaderRows"]=new JsonArray(1,2);break;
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
                using(var doc=SpreadsheetDocument.Open(req.Files[0].FilePath,true))
                {
                    var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var cell=sheet.Descendants<Row>().ElementAt(1).Elements<Cell>().Last();
                    cell.RemoveAllChildren();cell.DataType=CellValues.InlineString;cell.InlineString=new InlineString(new Text(mutation=="presence-unknown"?"[\"bad\"]":JsonSerializer.Serialize(outputs.Select(x=>x["targetHeader"]!.GetValue<string>()))));sheet.Save();
                }
                root["outputSha256"]=Hash(req.Files[0].FilePath);break;
        }
        File.WriteAllText(req.Files[0].SourceManifestPath!,root.ToJsonString());
        if(mutation=="missing-manifest")req=req with{Files=[req.Files[0] with{SourceManifestPath=null}]};
        if(mutation=="sheet-override")req=req with{Files=[req.Files[0] with{SheetName="wrong"}]};
        var u=Substitute.For<IUniversityKeyResolver>();var counties=Substitute.For<IStatAccommodationStatusReferenceQueryService>();var sink=new Sink();
        var result=new StatAccommodationStatusImporter(new OpenXmlWorksheetReader(),u,counties,sink).Import(req);
        Assert.False(result.Success);Assert.Contains(result.Issues,x=>x.Code=="InvalidNormalizedInput");Assert.Null(sink.Plan);Assert.Empty(u.ReceivedCalls());Assert.Empty(counties.ReceivedCalls());
    }
    [Fact]
    public void Grade1_cannot_use_gradeN_manifest_even_when_workbook_matches()
    {
        var source=Fixture("N"); source=source with{Files=[source.Files[0] with{Grade="1"}]};
        Assert.Throws<AccountingImportException>(()=>new StatAccommodationStatusReadSourceStage(new OpenXmlWorksheetReader()).Execute(source));
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Combined_sources_bind_independent_manifests_and_commit_once(bool damageSecond)
    {
        var all=Fixture("N");var freshman=Fixture();
        if(damageSecond)File.WriteAllText(freshman.Files[0].SourceManifestPath!,"{}");
        var request=new StatAccommodationStatusImportRequest([all.Files[0],freshman.Files[0]]);
        var sink=new Sink();var u=Substitute.For<IUniversityKeyResolver>();u.Resolve(Arg.Any<string>(),Arg.Any<int>()).Returns("U");
        var refs=Substitute.For<IStatAccommodationStatusReferenceQueryService>();refs.GetReportMasterKey("114","1").Returns(new StatAccommodationStatusReportMasterKeyDto("M"));refs.GetCountyId("臺北市").Returns(new StatAccommodationStatusCountyIdDto("C"));
        var result=new StatAccommodationStatusImporter(new OpenXmlWorksheetReader(),u,refs,sink).Import(request);
        if(damageSecond){Assert.False(result.Success);Assert.Contains(result.Issues,x=>x.Code=="InvalidNormalizedInput");Assert.Null(sink.Plan);Assert.Empty(u.ReceivedCalls());Assert.Empty(refs.ReceivedCalls());}
        else{Assert.True(result.Success);Assert.Equal(6,result.SourceRowCount);Assert.Equal(new[]{"N","N","1","1"},sink.Plan!.Rows.Select(x=>x.Grade));Assert.Equal(1,sink.Calls);}
    }
    private static string Column(int zero){var name="";for(var n=zero+1;n>0;n/=26){n--;name=(char)('A'+n%26)+name;}return name;}
    private static string[] Values(int i)=>["114","公立","一般","學校","01-臺北市","20","777","3","4","888","5","6","999","7","8","66.7",i==0?"0001":"0002"];
    private static StatAccommodationStatusImportRequest Fixture(string grade = "1")
    {
        var sheetName=grade=="N"?"校8 ":"校9";
        var profileId=grade=="N"?"school-stat-accommodation-status-all-114":"school-stat-accommodation-status-freshmen-114";
        var sourceHeaders=Enumerable.Range(1,5).Select(n=>n==5?Fields:Enumerable.Repeat("header"+n,17).ToArray()).ToArray();
        var values=new[]{Values(0),Values(1)};
        var source=TestWorkbookFactory.CreateWorkbook("統計處-source.xlsx",sheetName,[..sourceHeaders,..values]);
        using(var doc=SpreadsheetDocument.Open(source,true))
        {var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var row=sheet.Descendants<Row>().Last();row.RowIndex=8;foreach(var cell in row.Elements<Cell>())cell.CellReference=cell.CellReference!.Value![..^1]+"8";sheet.GetFirstChild<SheetData>()!.Append(new Row(){RowIndex=10});sheet.Save();}
        var flat=values.Select((row,i)=>new[]{i==0?"6":"8",i.ToString()}.Concat(row).Append(JsonSerializer.Serialize(Fields)).ToArray()).ToArray();
        var output=TestWorkbookFactory.CreateWorkbook("normalized.xlsx",sheetName,[Headers,..flat]);
        var policy=new{columns=Fields.Select((h,i)=>new{sourceColumn=i+1,targetHeader=h}),sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="declared-header-only",headerRows=new[]{1,2,3,4,5},headerMergedRanges=Array.Empty<string>(),blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,object>{{"0",new{policy="finite-raw-lexeme",formatCode="General"}}}};
        var mapping=new{id=profileId,fileNamePattern=".*",sheetName=sheetName,sourceHeaders,headers=Headers,physicalProjection=policy};
        var config=output+".config.json";File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        object[] Cells(string[] row,int n)=>row.Select((v,j)=>(object)new{coordinate=$"{Column(j)}{n}",column=j+1,rawValue=v,value=v,physicalBlank=false,numberFormatId=0,numberFormatCode="General",type="inlineStr"}).ToArray();
        var ledger=new List<object>();
        for(var i=0;i<2;i++){var n=i==0?6:8;ledger.Add(new{sourceRow=n,sourceRowOrdinal=i,sourceValues=values[i],sourceCells=Cells(values[i],n),outputs=Fields.Select((h,j)=>new{outputRow=i+2,targetHeader=h,sourceCoordinate=$"{Column(j)}{n}",value=values[i][j]}).ToArray(),omittedCells=Array.Empty<object>()});}
        ledger.Add(new{sourceRow=10,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),outputs=Array.Empty<object>(),omittedCells=Array.Empty<object>()});
        var headerLedger=sourceHeaders.Select((row,i)=>new{sourceRow=i+1,sourceValues=row,sourceCells=Cells(row,i+1)}).ToArray();
        var manifest=output+".manifest.json";File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=source,sourceSha256=Hash(source),sourceSheet=sheetName,configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=output,outputSha256=Hash(output),outputSheet=sheetName,headers=Headers,dataRowCount=2,sourceRowCount=3,sourceHeaderRows=new[]{1,2,3,4,5},sourceHeaderLedger=headerLedger,sourceHeaderMergedRanges=Array.Empty<string>(),sourceDataStartRow=6,sourceLastRowNumber=10,sourcePhysicalRowNumbers=new[]{1,2,3,4,5,6,8,10},sourceRowLedger=ledger,excludedRows=new[]{new{sourceRow=10,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),reason="after-first-physical-blank-row"}}}));
        return new([new(output,sheetName,grade,"1",manifest)]);
    }
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
    private sealed class Sink:IStatAccommodationStatusPersistence
    {
        public StatAccommodationStatusWritePlan? Plan{get;private set;}
        public int Calls{get;private set;}
        public StatAccommodationStatusPersistenceResult Commit(StatAccommodationStatusWritePlan plan,StatAccommodationStatusImportRequest req){Calls++;Plan=plan;return new("recording",plan.Rows.Count,0,false);}
    }
}
