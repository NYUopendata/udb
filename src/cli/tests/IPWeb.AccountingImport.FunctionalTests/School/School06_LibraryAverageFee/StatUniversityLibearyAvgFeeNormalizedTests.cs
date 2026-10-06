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
public sealed class StatUniversityLibearyAvgFeeNormalizedTests
{
    private static readonly string[] Items=["CURRENT_BOOK_FEE", "CURRENT_STUDENT_COUNT", "CURRENT_STUDENT_AVG_FEE", "NEARLY_1_BOOK_FEE", "NEARLY_1_STUDENT_COUNT", "NEARLY_1_STUDENT_AVG_FEE", "NEARLY_2_BOOK_FEE", "NEARLY_2_STUDENT_COUNT", "NEARLY_2_STUDENT_AVG_FEE", "NEARLY_3_BOOK_FEE"];
    private static readonly string[] RawItems=["110學年度購買圖書經費", "110學年度學生數", "110學年度每生平均圖書經費", "111學年度購買圖書經費", "111學年度學生數", "111學年度每生平均圖書經費", "112學年度購買圖書經費", "112學年度學生數", "112學年度每生平均圖書經費", "近3學年度圖書經費之平均"];
    private static readonly string[] SourceTargets=[..Items.Skip(6).Take(3),..Items.Skip(3).Take(3),..Items.Take(3),Items[9]];
    private static readonly string[] Fields=["學年度","學校代碼",..Items];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Fixed_fields_bind_112_current_111_nearly1_110_nearly2_and_preserve_original_order(bool reverse)
    {
        var sink=new Sink();var u=Substitute.For<IStatUniversityLibearyQueryService>();u.GetUniversityKey("0001").Returns("U1");u.GetUniversityKey("0002").Returns("U2");
        var result=new StatUniversityLibearyAvgFeeImporter(u,sink).Import(Fixture("value",reverse));
        Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(3,result.SourceRowCount);Assert.Equal(2,sink.Plan!.Rows.Count);
        var row=sink.Plan.Rows[0];Assert.Equal(7m,row.CurrentBookFee);Assert.Equal(8,row.CurrentStudentCount);Assert.Equal(9m,row.CurrentStudentAvgFee);
        Assert.Equal(4m,row.Nearly1BookFee);Assert.Equal(5,row.Nearly1StudentCount);Assert.Equal(6m,row.Nearly1StudentAvgFee);
        Assert.Equal(1m,row.Nearly2BookFee);Assert.Equal(2,row.Nearly2StudentCount);Assert.Equal(3m,row.Nearly2StudentAvgFee);Assert.Equal(10m,row.Nearly3BookFee);
        Assert.Equal("U1",row.UniversityKey);Assert.Equal("U2",sink.Plan.Rows[1].UniversityKey);Assert.Equal(107m,sink.Plan.Rows[1].CurrentBookFee);
        Assert.All(sink.Plan.Rows,r=>Assert.Equal("STAT",r.DataSource));u.Received(1).GetUniversityKey("0001");
    }
    [Fact]
    public void Missing_numeric_cell_preserves_default_zero()
    {
        var sink=new Sink();var result=new StatUniversityLibearyAvgFeeImporter(Substitute.For<IStatUniversityLibearyQueryService>(),sink).Import(Fixture("missing"));
        Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(0m,sink.Plan!.Rows[0].Nearly3BookFee);Assert.Equal(7m,sink.Plan.Rows[0].CurrentBookFee);
    }
    [Theory]
    [InlineData("blank","InvalidFee")]
    [InlineData("wrong-year","InvalidYear")]
    public void Explicit_blank_and_year_profile_mismatch_fail(string mode,string code)
    {
        var r=new StatUniversityLibearyAvgFeeImporter(Substitute.For<IStatUniversityLibearyQueryService>(),new Sink()).Import(Fixture(mode));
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
                    else row.Elements<Cell>().Last().CellReference=mutation=="invalid-coordinate"?"[2":"N2";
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
        var u=Substitute.For<IStatUniversityLibearyQueryService>();var sink=new Sink();
        var result=new StatUniversityLibearyAvgFeeImporter(u,sink).Import(req);
        Assert.False(result.Success);Assert.Contains(result.Issues,x=>x.Code=="InvalidNormalizedInput");Assert.Null(sink.Plan);Assert.Empty(u.ReceivedCalls());
    }
    private static string Column(int zero)
    {var result="";for(var n=zero+1;n>0;n/=26){n--;result=(char)('A'+n%26)+result;}return result;}
    private static ImportRequest Fixture(string mode,bool reverse=false)
    {
        string[] rawHeaders=["學年度","設立別","學校類別","學校代碼","學校名稱",..RawItems];
        string[] Values(int i)=>[mode=="wrong-year"?"113":"114","公立","一般",(i+1).ToString(),"校"+(i+1),..Items.Select((_,j)=>i==0&&j==9&&mode=="blank"?"":(i*100+j+1).ToString())];
        var rawRows=new[]{Values(0),Values(1)};
        var source=TestWorkbookFactory.CreateWorkbook("統計處-source.xlsx","Data",[rawHeaders,..rawRows]);
        var orders=rawRows.Select((_,i)=>Enumerable.Range(0,15).Where(j=>!(i==0&&mode=="missing"&&j==14)).ToList()).ToArray();
        if(reverse)foreach(var o in orders){var itemColumns=o.Where(j=>j>=5).Reverse().ToArray();o.RemoveAll(j=>j>=5);o.AddRange(itemColumns);}
        using(var doc=SpreadsheetDocument.Open(source,true))
        {
            var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var rows=sheet.Descendants<Row>().Skip(1).ToArray();
            for(var i=0;i<2;i++)
            {
                var cells=rows[i].Elements<Cell>().Select(c=>(Cell)c.CloneNode(true)).ToArray();rows[i].RemoveAllChildren();rows[i].RowIndex=(uint)(i==0?2:4);
                foreach(var j in orders[i]){var c=cells[j];c.CellReference=$"{Column(j)}{(i==0?2:4)}";if(i==0&&j==14&&mode=="blank"){c.RemoveAllChildren();c.DataType=null;}rows[i].Append(c);}
            }
            sheet.GetFirstChild<SheetData>()!.Append(new Row(){RowIndex=6});sheet.Save();
        }
        bool Selected(int j)=>j==0||j==3||j>=5;
        var flat=rawRows.Select((values,i)=>new[]{(i==0?2:4).ToString(),i.ToString()}.Concat(Fields.Select(h=>i==0&&h==Items[^1]&&mode=="missing"?"":values[h=="學年度"?0:h=="學校代碼"?3:5+Array.IndexOf(SourceTargets,h)])).Append(JsonSerializer.Serialize(orders[i].Where(Selected).Select(j=>j>=5?SourceTargets[j-5]:rawHeaders[j]))).ToArray()).ToArray();
        var output=TestWorkbookFactory.CreateWorkbook("normalized.xlsx","Data",[Headers,..flat]);
        var policy=new{columns=Enumerable.Range(0,15).Where(Selected).Select(j=>new{sourceColumn=j+1,targetHeader=j>=5?SourceTargets[j-5]:rawHeaders[j]}),sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="reject",blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,string>{{"0","finite-int32-integer"}}};
        var mapping=new{id="school-stat-university-libeary-avg-fee-stat-114",fileNamePattern=".*",sheetName="Data",sourceHeaders=new[]{rawHeaders},headers=Headers,physicalProjection=policy};
        var config=output+".config.json";File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var ledger=new List<object>();
        for(var i=0;i<2;i++)
        {
            var n=i==0?2:4;var values=rawRows[i];var order=orders[i];
            ledger.Add(new{sourceRow=n,sourceRowOrdinal=i,sourceValues=values,sourceCells=order.Select(j=>new{coordinate=$"{Column(j)}{n}",column=j+1,value=values[j],rawValue=values[j],physicalBlank=i==0&&j==14&&mode=="blank",numberFormatId=0,type="inlineStr"}).ToArray(),outputs=order.Where(Selected).Select(j=>new{outputRow=i+2,targetHeader=j>=5?SourceTargets[j-5]:rawHeaders[j],sourceCoordinate=$"{Column(j)}{n}",value=values[j]}).ToArray(),omittedCells=new[]{1,2,4}.Select(j=>new{coordinate=$"{Column(j)}{n}",reason="not-selected-column"}).ToArray()});
        }
        ledger.Add(new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),outputs=Array.Empty<object>(),omittedCells=Array.Empty<object>()});
        var manifest=output+".manifest.json";File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=source,sourceSha256=Hash(source),sourceSheet="Data",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=output,outputSha256=Hash(output),outputSheet="Data",headers=Headers,dataRowCount=2,sourceRowCount=3,sourceLastRowNumber=6,sourcePhysicalRowNumbers=new[]{1,2,4,6},sourceRowLedger=ledger,excludedRows=new[]{new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),reason="after-first-physical-blank-row"}}}));
        return new(output,"Data",true,"json",manifest);
    }
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
    private sealed class Sink:IStatUniversityLibearyAvgFeePersistence
    {
        public StatUniversityLibearyAvgFeeWritePlan? Plan{get;private set;}
        public StatUniversityLibearyAvgFeePersistenceResult Commit(StatUniversityLibearyAvgFeeWritePlan plan,ImportRequest req){Plan=plan;return new("recording",plan.Rows.Count,0,null,false);}
    }
}
