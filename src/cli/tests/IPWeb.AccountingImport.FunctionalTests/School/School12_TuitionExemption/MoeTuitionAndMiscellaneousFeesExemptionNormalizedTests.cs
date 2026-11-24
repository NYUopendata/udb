using IPWeb.ReportImport.Cli.Accounting;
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
public sealed class MoeTuitionAndMiscellaneousFeesExemptionNormalizedTests
{
    private static readonly string[] Items=["低收入戶學生人數","中低收入戶學生人數","身心障礙學生及身心障礙人士子女人數","特殊境遇家庭之子女人數","原住民學生人數"];
    private static readonly string[] Fields=["學年度","學期","學校代碼","名稱",..Items];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Fixed_12_columns_preserve_five_kinds_mixed_period_and_physical_order(bool reverse)
    {
        var sink=new Sink();var q=Substitute.For<IMoeTuitionAndMiscellaneousFeesExemptionQueryService>();q.GetUniversityKey(Arg.Any<string>()).Returns(c=>"U"+c.ArgAt<string>(0));q.GetReportMasterKey("113",Arg.Any<string>()).Returns(c=>"M"+c.ArgAt<string>(1));
        var result=new MoeTuitionAndMiscellaneousFeesExemptionImporter(q,sink,"ministry").Import(Fixture("value",reverse));
        Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(3,result.SourceRowCount);Assert.Equal(10,sink.Plan!.Rows.Count);
        Assert.Equal(reverse?5:1,sink.Plan.Rows[0].Count);Assert.Equal(reverse?1:5,sink.Plan.Rows[4].Count);
        Assert.Equal(reverse?"Native":"Low-Income",sink.Plan.Rows[0].Kind);Assert.Equal(reverse?"Low-Income":"Native",sink.Plan.Rows[4].Kind);
        Assert.Equal("U1195",sink.Plan.Rows[0].UniversityKey);Assert.Equal("U1085",sink.Plan.Rows[5].UniversityKey);
        Assert.Equal("M1",sink.Plan.Rows[0].ReportMasterKey);Assert.Equal("M2",sink.Plan.Rows[5].ReportMasterKey);Assert.All(sink.Plan.Rows,r=>Assert.Equal("TVEDB",r.DataSource));
    }
    [Theory]
    [InlineData("missing","IncompleteItemProfile")]
    [InlineData("blank","InvalidInteger")]
    public void Missing_item_is_not_zero_and_explicit_blank_remains_error(string mode,string code)
    {
        var r=new MoeTuitionAndMiscellaneousFeesExemptionImporter(Substitute.For<IMoeTuitionAndMiscellaneousFeesExemptionQueryService>(),new Sink(),"ministry").Import(Fixture(mode));
        Assert.False(r.Success);Assert.Contains(r.Issues,x=>x.Code==code);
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
                    else row.Elements<Cell>().Last().CellReference=mutation=="invalid-coordinate"?"[2":"K2";
                    sheet.Save();
                }
                root["outputSha256"]=Hash(req.FilePath);break;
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
        var u=Substitute.For<IMoeTuitionAndMiscellaneousFeesExemptionQueryService>();var sink=new Sink();
        var result=new MoeTuitionAndMiscellaneousFeesExemptionImporter(u,sink,"ministry").Import(req);
        Assert.False(result.Success);Assert.Contains(result.Issues,x=>x.Code=="InvalidNormalizedInput");Assert.Null(sink.Plan);Assert.Empty(u.ReceivedCalls());
    }
    [Fact]
    public void Historical_bytecopy_manifest_is_rejected()
    {
        var fixedInput=Fixture("value");var old=JsonNode.Parse(File.ReadAllText(fixedInput.SourceManifestPath!))!;var original=old["sourcePath"]!.GetValue<string>();var output=original+".copy.xlsx";File.Copy(original,output);var manifest=output+".manifest.json";
        File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.tuition-and-miscellaneous-fees-exemption.source-manifest.v1",sourcePath=original,sourceSha256=Hash(original),outputPath=output,outputSha256=Hash(output)}));
        var request=new ImportRequest(output,null,true,"json",manifest);var error=Assert.Throws<AccountingImportException>(()=>new MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage(new AccountingSeedPipelineContext(request), new MoeTuitionAndMiscellaneousFeesExemptionSourceProfile("ministry")).Execute(request));Assert.Contains(error.Issues,x=>x.Code=="InvalidNormalizedInput");
    }
    private static string Column(int zero)
    {var result="";for(var n=zero+1;n>0;n/=26){n--;result=(char)('A'+n%26)+result;}return result;}
    private static ImportRequest Fixture(string mode,bool reverse=false)
    {
        string[] rawHeaders=["學年度","學期","設立別","類別","學校代碼","名稱",..Items];
        string[] Values(int i)=>["113",(i+1).ToString(),"公立","技專",i==0?"1195":"1085","校"+(i+1),(i*100+1).ToString(),(i*100+2).ToString(),(i*100+3).ToString(),(i*100+4).ToString(),i==0&&mode=="blank"?"":(i*100+5).ToString()];
        var rawRows=new[]{Values(0),Values(1)};
        var source=TestWorkbookFactory.CreateWorkbook("技專-source.xlsx","工作表1",[rawHeaders,..rawRows]);
        var orders=rawRows.Select((_,i)=>Enumerable.Range(0,11).Where(j=>!(i==0&&mode=="missing"&&j==10)).ToList()).ToArray();
        if(reverse)foreach(var o in orders){var itemColumns=o.Where(j=>j>=6).Reverse().ToArray();o.RemoveAll(j=>j>=6);o.AddRange(itemColumns);}
        using(var doc=SpreadsheetDocument.Open(source,true))
        {
            var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var rows=sheet.Descendants<Row>().Skip(1).ToArray();
            for(var i=0;i<2;i++)
            {
                var cells=rows[i].Elements<Cell>().Select(c=>(Cell)c.CloneNode(true)).ToArray();rows[i].RemoveAllChildren();rows[i].RowIndex=(uint)(i==0?2:4);
                foreach(var j in orders[i]){var c=cells[j];c.CellReference=$"{Column(j)}{(i==0?2:4)}";if(i==0&&j==10&&mode=="blank"){c.RemoveAllChildren();c.DataType=null;}rows[i].Append(c);}
            }
            sheet.GetFirstChild<SheetData>()!.Append(new Row(){RowIndex=6});sheet.Save();
        }
        bool Selected(int j)=>j==0||j==1||j>=4;
        var flat=rawRows.Select((values,i)=>new[]{(i==0?2:4).ToString(),i.ToString()}.Concat(Fields.Select(h=>i==0&&h==Items[^1]&&mode=="missing"?"":values[Array.IndexOf(rawHeaders,h)])).Append(JsonSerializer.Serialize(orders[i].Where(Selected).Select(j=>rawHeaders[j]))).ToArray()).ToArray();
        var output=TestWorkbookFactory.CreateWorkbook("normalized.xlsx","工作表1",[Headers,..flat]);
        var policy=new{columns=Enumerable.Range(0,11).Where(Selected).Select(j=>new{sourceColumn=j+1,targetHeader=rawHeaders[j]}),sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="declared-header-only",headerRows=new[]{1},headerMergedRanges=Array.Empty<string>(),blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,string>{{"0","finite-int32-integer"}}};
        var mapping=new{id="school-tuition-fees-exemption-tvedb-113",fileNamePattern=".*",sheetName="工作表1",sourceHeaders=new[]{rawHeaders},headers=Headers,physicalProjection=policy};
        var config=output+".config.json";File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var ledger=new List<object>();
        for(var i=0;i<2;i++)
        {
            var n=i==0?2:4;var values=rawRows[i];var order=orders[i];
            ledger.Add(new{sourceRow=n,sourceRowOrdinal=i,sourceValues=values,sourceCells=order.Select(j=>new{coordinate=$"{Column(j)}{n}",column=j+1,value=values[j],rawValue=values[j],physicalBlank=i==0&&j==10&&mode=="blank",numberFormatId=0,type="inlineStr"}).ToArray(),outputs=order.Where(Selected).Select(j=>new{outputRow=i+2,targetHeader=rawHeaders[j],sourceCoordinate=$"{Column(j)}{n}",value=values[j]}).ToArray(),omittedCells=new[]{2,3}.Select(j=>new{coordinate=$"{Column(j)}{n}",reason="not-selected-column"}).ToArray()});
        }
        ledger.Add(new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),outputs=Array.Empty<object>(),omittedCells=Array.Empty<object>()});
        var manifest=output+".manifest.json";File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=source,sourceSha256=Hash(source),sourceSheet="工作表1",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=output,outputSha256=Hash(output),outputSheet="工作表1",headers=Headers,dataRowCount=2,sourceRowCount=3,sourceHeaderRows=new[]{1},sourceDataStartRow=2,sourceHeaderMergedRanges=Array.Empty<string>(),sourceHeaderLedger=new[]{new{sourceRow=1,sourceValues=rawHeaders,sourceCells=rawHeaders.Select((v,j)=>new{coordinate=$"{Column(j)}1",column=j+1,value=v,rawValue=v,physicalBlank=false,numberFormatId=0,type="inlineStr"}).ToArray()}},sourceLastRowNumber=6,sourcePhysicalRowNumbers=new[]{1,2,4,6},sourceRowLedger=ledger,excludedRows=new[]{new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),reason="after-first-physical-blank-row"}}}));
        return new(output,"工作表1",true,"json",manifest);
    }
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
    private sealed class Sink:IMoeTuitionAndMiscellaneousFeesExemptionPersistence
    {
        public MoeTuitionAndMiscellaneousFeesExemptionWritePlan? Plan{get;private set;}
        public MoeTuitionAndMiscellaneousFeesExemptionPersistenceResult Commit(MoeTuitionAndMiscellaneousFeesExemptionWritePlan plan,ImportRequest req){Plan=plan;return new("recording",plan.Rows.Count,0,null,false);}
    }
}
