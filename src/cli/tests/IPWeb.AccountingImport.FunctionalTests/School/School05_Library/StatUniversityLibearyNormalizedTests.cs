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
public sealed class StatUniversityLibearyNormalizedTests
{
    private static readonly string[] Items=["總類", "哲學類", "宗教類", "自然科學類", "應用科學類", "社會科學類", "史地類(含世界史地類)", "語言文學類", "藝術類", "外文圖書", "期刊合訂本(含未以圖書編目/冊數)", "線上資料庫(種)", "光碟及其他類型資料庫(種)", "電子期刊(種)", "電子書(種)", "視聽資料(件)", "報紙(種)", "期刊中日文(種)", "期刊西文(種)", "圖書閱覽座位數", "借書(含視聽資料及其他館藏)人次", "圖書(含視聽資料及其他館藏)借閱冊數", "線上及光碟資料庫(含電子書及電子期刊)人次"];
    private static readonly string[] Fields=["學年度","學校代碼",..Items];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Fixed_28_columns_cross_Z_AA_AB_preserve_all_23_items_and_physical_order(bool reverse)
    {
        var sink=new Sink();var u=Substitute.For<IStatUniversityLibearyQueryService>();u.GetUniversityKey("0001").Returns("U1");u.GetUniversityKey("0002").Returns("U2");
        var result=new StatUniversityLibearyImporter(u,sink).Import(Fixture("value",reverse));
        Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(3,result.SourceRowCount);Assert.Equal(46,sink.Plan!.Rows.Count);
        Assert.Equal(reverse?23:1,sink.Plan.Rows[0].Count);Assert.Equal(reverse?1:23,sink.Plan.Rows[22].Count);
        Assert.Equal(reverse?"S4":"C1",sink.Plan.Rows[0].Midea);Assert.Equal(reverse?"C1":"S4",sink.Plan.Rows[22].Midea);
        Assert.Equal("U1",sink.Plan.Rows[0].UniversityKey);Assert.Equal("U2",sink.Plan.Rows[23].UniversityKey);
        Assert.All(sink.Plan.Rows,r=>Assert.Equal("STAT",r.DataSource));u.Received(1).GetUniversityKey("0001");
    }
    [Theory]
    [InlineData("missing","IncompleteItemProfile")]
    [InlineData("blank","InvalidCount")]
    public void Missing_item_is_not_zero_and_explicit_blank_remains_error(string mode,string code)
    {
        var r=new StatUniversityLibearyImporter(Substitute.For<IStatUniversityLibearyQueryService>(),new Sink()).Import(Fixture(mode));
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
    [InlineData("cross-z-coordinate")]
    [InlineData("duplicate-ref")]
    [InlineData("missing-cell")]
    public void Invalid_binding_is_rejected_before_references(string mutation)
    {
        var req=Fixture("value");var root=JsonNode.Parse(File.ReadAllText(req.SourceManifestPath!))!;
        switch(mutation)
        {
            case "cross-z-coordinate":case "duplicate-ref":case "missing-cell":
                using(var doc=SpreadsheetDocument.Open(req.FilePath,true))
                {
                    var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var row=sheet.Descendants<Row>().ElementAt(1);
                    if(mutation=="missing-cell")row.Elements<Cell>().Last().Remove();
                    else row.Elements<Cell>().Last().CellReference=mutation=="cross-z-coordinate"?"[2":"AA2";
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
        var result=new StatUniversityLibearyImporter(u,sink).Import(req);
        Assert.False(result.Success);Assert.Contains(result.Issues,x=>x.Code=="InvalidNormalizedInput");Assert.Null(sink.Plan);Assert.Empty(u.ReceivedCalls());
    }
    private static string Column(int zero)
    {var result="";for(var n=zero+1;n>0;n/=26){n--;result=(char)('A'+n%26)+result;}return result;}
    private static ImportRequest Fixture(string mode,bool reverse=false)
    {
        string[] rawHeaders=["學年度","設立別","學校類別","學校代碼","學校名稱",..Items];
        string[] Values(int i)=>["114","公立","一般",(i+1).ToString(),"校"+(i+1),..Items.Select((_,j)=>i==0&&j==22&&mode=="blank"?"":(i*100+j+1).ToString())];
        var rawRows=new[]{Values(0),Values(1)};
        var source=TestWorkbookFactory.CreateWorkbook("統計處-source.xlsx","Data",[rawHeaders,..rawRows]);
        var orders=rawRows.Select((_,i)=>Enumerable.Range(0,28).Where(j=>!(i==0&&mode=="missing"&&j==27)).ToList()).ToArray();
        if(reverse)foreach(var o in orders){var itemColumns=o.Where(j=>j>=5).Reverse().ToArray();o.RemoveAll(j=>j>=5);o.AddRange(itemColumns);}
        using(var doc=SpreadsheetDocument.Open(source,true))
        {
            var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var rows=sheet.Descendants<Row>().Skip(1).ToArray();
            for(var i=0;i<2;i++)
            {
                var cells=rows[i].Elements<Cell>().Select(c=>(Cell)c.CloneNode(true)).ToArray();rows[i].RemoveAllChildren();rows[i].RowIndex=(uint)(i==0?2:4);
                foreach(var j in orders[i]){var c=cells[j];c.CellReference=$"{Column(j)}{(i==0?2:4)}";if(i==0&&j==27&&mode=="blank"){c.RemoveAllChildren();c.DataType=null;}rows[i].Append(c);}
            }
            sheet.GetFirstChild<SheetData>()!.Append(new Row(){RowIndex=6});sheet.Save();
        }
        bool Selected(int j)=>j==0||j==3||j>=5;
        var flat=rawRows.Select((values,i)=>new[]{(i==0?2:4).ToString(),i.ToString()}.Concat(Fields.Select(h=>i==0&&h==Items[^1]&&mode=="missing"?"":values[Array.IndexOf(rawHeaders,h)])).Append(JsonSerializer.Serialize(orders[i].Where(Selected).Select(j=>rawHeaders[j]))).ToArray()).ToArray();
        var output=TestWorkbookFactory.CreateWorkbook("normalized.xlsx","Data",[Headers,..flat]);
        using(var doc=SpreadsheetDocument.Open(output,false))
        {Assert.Equal(new[]{"Z2","AA2","AB2"},doc.WorkbookPart!.WorksheetParts.Single().Worksheet.Descendants<Row>().ElementAt(1).Elements<Cell>().Skip(25).Select(c=>c.CellReference!.Value).ToArray());}
        var policy=new{columns=Enumerable.Range(0,28).Where(Selected).Select(j=>new{sourceColumn=j+1,targetHeader=rawHeaders[j]}),sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="reject",blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,string>{{"0","finite-int32-integer"}}};
        var mapping=new{id="school-stat-university-libeary-stat-114",fileNamePattern=".*",sheetName="Data",sourceHeaders=new[]{rawHeaders},headers=Headers,physicalProjection=policy};
        var config=output+".config.json";File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var ledger=new List<object>();
        for(var i=0;i<2;i++)
        {
            var n=i==0?2:4;var values=rawRows[i];var order=orders[i];
            ledger.Add(new{sourceRow=n,sourceRowOrdinal=i,sourceValues=values,sourceCells=order.Select(j=>new{coordinate=$"{Column(j)}{n}",column=j+1,value=values[j],rawValue=values[j],physicalBlank=i==0&&j==27&&mode=="blank",numberFormatId=0,type="inlineStr"}).ToArray(),outputs=order.Where(Selected).Select(j=>new{outputRow=i+2,targetHeader=rawHeaders[j],sourceCoordinate=$"{Column(j)}{n}",value=values[j]}).ToArray(),omittedCells=new[]{1,2,4}.Select(j=>new{coordinate=$"{Column(j)}{n}",reason="not-selected-column"}).ToArray()});
        }
        ledger.Add(new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),outputs=Array.Empty<object>(),omittedCells=Array.Empty<object>()});
        var manifest=output+".manifest.json";File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=source,sourceSha256=Hash(source),sourceSheet="Data",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=output,outputSha256=Hash(output),outputSheet="Data",headers=Headers,dataRowCount=2,sourceRowCount=3,sourceLastRowNumber=6,sourcePhysicalRowNumbers=new[]{1,2,4,6},sourceRowLedger=ledger,excludedRows=new[]{new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),reason="after-first-physical-blank-row"}}}));
        return new(output,"Data",true,"json",manifest);
    }
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
    private sealed class Sink:IStatUniversityLibearyPersistence
    {
        public StatUniversityLibearyWritePlan? Plan{get;private set;}
        public StatUniversityLibearyPersistenceResult Commit(StatUniversityLibearyWritePlan plan,ImportRequest req){Plan=plan;return new("recording",plan.Rows.Count,0,null,false);}
    }
}
