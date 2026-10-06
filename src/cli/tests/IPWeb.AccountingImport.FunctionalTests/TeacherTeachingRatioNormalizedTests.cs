using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class TeacherTeachingRatioNormalizedTests
{
    [Theory]
    [InlineData("missing-manifest")]
    [InlineData("old-bytecopy")]
    [InlineData("missing-ledger")]
    [InlineData("missing-policy")]
    [InlineData("unknown-policy")]
    [InlineData("unknown-profile")]
    [InlineData("physical-count")]
    [InlineData("physical-cell-loss")]
    [InlineData("duplicate-cell")]
    [InlineData("unknown-disposition")]
    [InlineData("output-binding-loss")]
    [InlineData("output-binding-duplicate")]
    [InlineData("output-value")]
    [InlineData("original-row-loss")]
    [InlineData("original-row-duplicate")]
    [InlineData("excluded-row-loss")]
    [InlineData("excluded-reason")]
    [InlineData("scope-hash")]
    [InlineData("scope-selected-sheet")]
    [InlineData("numeric-cell")]
    [InlineData("formula-cell")]
    [InlineData("extra-cell")]
    [InlineData("duplicate-coordinate")]
    [InlineData("noncontiguous-row")]
    public void Fixed_contract_rejects_incomplete_or_unbound_inputs(string mode)
    {
        using var f=new Fixture();f.Corrupt(mode);
        var e=Assert.Throws<SchoolImportException>(()=>new TeacherTeachingRatioWorksheetReader().Read(f.Request(mode=="missing-manifest")));
        Assert.Contains(e.Issues,i=>i.Code=="InvalidSourceManifest");
    }
    [Fact]
    public void Full_source_count_includes_explicitly_excluded_original_rows()
    {
        using var f=new Fixture();var w=new TeacherTeachingRatioWorksheetReader().Read(f.Request());
        Assert.Equal(3,typeof(TeacherTeachingRatioSourceWorkbook).GetProperty("OriginalSourceRowCount")?.GetValue(w));
        Assert.Equal(4,Assert.Single(w.Rows).RowNumber);Assert.Equal("1195",w.Rows[0].Cells[2]);
    }
    [Fact]
    public void Valid_fixed_nine_is_existing_projection_control()
    {
        using var f=new Fixture();var w=new TeacherTeachingRatioWorksheetReader().Read(f.Request());
        Assert.Equal(9,w.Headers.Count);Assert.Equal(".3",Assert.Single(w.Rows).Cells[7]);
    }
    internal sealed class Fixture:IDisposable
    {
        readonly string dir=Path.Combine(Path.GetTempPath(),"s17-fixed-"+Guid.NewGuid());
        readonly string source,output,config,manifest;
        readonly JsonObject data,mapping;
        static readonly string[] Headers=["學年度","學期","學校代碼","專任教師授課數必修","專任教師授課數選修","兼任教師授課數必修","兼任教師授課數選修","專任教師授課比率","兼任教師授課比率"];
        static readonly int[] Columns=[1,2,5,7,8,9,10,11,12];
        static JsonNode N(object value)=>JsonSerializer.SerializeToNode(value)!;
        static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant();
        public Fixture()
        {
            Directory.CreateDirectory(dir);
            string[][] h=[["學年度","學期","設立別","學校類別","學校統計處代碼","學校名稱","全校課程數","全校課程數","全校課程數","全校課程數","全校課程數","全校課程數"],["學年度","學期","設立別","學校類別","學校統計處代碼","學校名稱","專任教師授課數","專任教師授課數","兼任教師授課數","兼任教師授課數","由專任教師授課比率(%)","由兼任教師授課比率(%)"],["學年度","學期","設立別","學校類別","學校統計處代碼","學校名稱","必修","選修","必修","選修","由專任教師授課比率(%)","由兼任教師授課比率(%)"]];
            string[][] rows=[..h,["113","下","私立","技專校院","1195","原校","1","2","3","4",".3",".7"],["113","下","私立","一般大學","0002","另校","1","2","3","4",".3",".7"],["114","上","私立","技專校院","1148","大漢技術學院（停辦）","","","","","#DIV/0!","#DIV/0!"]];
            source=TestWorkbookFactory.CreateWorkbook("技職-專兼任-"+Guid.NewGuid()+".xlsx","校17",rows);
            output=TestWorkbookFactory.CreateWorkbook("fixed-"+Guid.NewGuid()+".xlsx","Data",[Headers,Columns.Select(c=>rows[3][c-1]).ToArray()]);
            config=Path.Combine(dir,"mapping.json");manifest=Path.Combine(dir,"manifest.json");
            mapping=(JsonObject)N(new {id="school17-technical-raw",fileNamePattern=".*",sheetName="校17",sourceHeaders=h,headers=Headers,stopBefore=Array.Empty<string>(),target=new{table="SIRD_REGULAR_ADJUNCT_TEACHER_RATIO"},projection=new{ledgerPolicy="all-physical-cells-v1",sourceColumns=Enumerable.Range(1,12),outputColumns=Columns,expectedPeriods=new[]{new[]{"113","下"},new[]{"114","上"}},formulaPolicy="cached-value-required",requiredNumericColumns=Enumerable.Range(7,6),rowSelection=new{column=4,values=new[]{"技專校院"}},ratioChecks=new[]{new{column=11,numeratorColumns=new[]{7,8},denominatorColumns=new[]{7,8,9,10},percentageDecimalPlaces=2},new{column=12,numeratorColumns=new[]{9,10},denominatorColumns=new[]{7,8,9,10},percentageDecimalPlaces=2}},rowExclusions=new[]{new{key=new Dictionary<string,string>{{"1","114"},{"2","上"},{"5","1148"}},expectedValues=rows[5].Select((v,i)=>(v,i)).ToDictionary(x=>(x.i+1).ToString(),x=>x.v),reason="Approved exact missing-count row"}}}});
            var physical=new JsonArray();for(int i=0;i<rows.Length;i++)
            {
                var cells=new JsonArray();for(int c=0;c<12;c++)
                {var outputColumn=Array.IndexOf(Columns,c+1)+1;var disposition=i<3?"header":i==4?"selection":i==5?"approved-problem":outputColumn>0?"retained-output":"source-column-not-selected";
                    var cell=(JsonObject)N(new{coordinate=$"{(char)('A'+c)}{i+1}",rawValue=rows[i][c],type="inlineStr",cachedValue="",formula="",formulaPresent=false,formulaAttributes=new{},styleIndex=0,numberFormatCode="General",disposition});if(i==3&&outputColumn>0)cell["outputColumn"]=outputColumn;cells.Add(cell);}
                physical.Add(new JsonObject{["sourceRow"]=i+1,["cells"]=cells});
            }
            var excluded=new[]{new{sourceRow=5,sourceValues=rows[4],projectedSourceValues=rows[4],kind="selection",reason="Source classification is outside the configured values: 一般大學"},new{sourceRow=6,sourceValues=rows[5],projectedSourceValues=rows[5],kind="approved-problem",reason="Approved exact missing-count row"}};
            data=(JsonObject)N(new{schema="ipweb.school.normalized-sheet.v1",projectionVersion=1,configId="school17-technical-raw",sourcePath=source,sourceSha256=Hash(source),outputPath=output,outputSha256=Hash(output),configPath=config,sourceSheet="校17",outputSheet="Data",headers=Headers,dataRowCount=1,sourceHeaderRows=new[]{1,2,3},sourceDataStartRow=4,sourceDataEndRow=6,sourceRowNumbers=new[]{4},excludedRows=excluded,formulaChecks=Array.Empty<object>(),scopeExcluded=Array.Empty<object>()});
            data["sourceWorksheetLedger"]=new JsonObject{["version"]=1,["physicalCellCount"]=72,["physicalRows"]=physical,["merges"]=new JsonArray(),["dataRows"]=new JsonArray(new JsonObject{["sourceRow"]=4,["kind"]="retained",["outputRow"]=2},new JsonObject{["sourceRow"]=5,["kind"]="excluded",["reason"]=excluded[0].reason},new JsonObject{["sourceRow"]=6,["kind"]="excluded",["reason"]=excluded[1].reason})};Write();
        }
        void Write(){File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));data["configSha256"]=Hash(config);data["configMapping"]=mapping.DeepClone();File.WriteAllText(manifest,data.ToJsonString());}
        public TeacherTeachingRatioImportRequest Request(bool missing=false)=>new(output,null,true,"json",SourceManifestPath:missing?null:manifest);
        public void Corrupt(string mode)
        {
            var ledger=data["sourceWorksheetLedger"]!;var cells=ledger["physicalRows"]![3]!["cells"]!.AsArray();var inventory=ledger["dataRows"]!.AsArray();
            switch(mode)
            {
                case "old-bytecopy":File.Copy(output,source,true);data["schema"]="ipweb.school.teacher-teaching-ratio.source-manifest.v1";data["sourceSha256"]=Hash(source);break;
                case "missing-ledger":data.Remove("sourceWorksheetLedger");break;
                case "missing-policy":mapping["projection"]!.AsObject().Remove("ledgerPolicy");break;
                case "unknown-policy":mapping["projection"]!["ledgerPolicy"]="unknown";break;
                case "unknown-profile":mapping["id"]="school17-unknown";data["configId"]="school17-unknown";break;
                case "physical-count":ledger["physicalCellCount"]=71;break;
                case "physical-cell-loss":cells.RemoveAt(2);break;
                case "duplicate-cell":cells.Add(cells[2]!.DeepClone());ledger["physicalCellCount"]=73;break;
                case "unknown-disposition":cells[2]!["disposition"]="discard";break;
                case "output-binding-loss":cells[0]!.AsObject().Remove("outputColumn");break;
                case "output-binding-duplicate":cells[1]!["outputColumn"]=1;break;
                case "output-value":cells[0]!["rawValue"]="114";break;
                case "original-row-loss":inventory.RemoveAt(1);break;
                case "original-row-duplicate":inventory.Add(inventory[0]!.DeepClone());break;
                case "excluded-row-loss":data["excludedRows"]!.AsArray().RemoveAt(0);break;
                case "excluded-reason":inventory[1]!["reason"]="";break;
                case "scope-hash":data["scopeExcluded"]=N(new[]{new{sheetName="Other",sourceSha256=new string('0',64),reason="not-selected-worksheet"}});break;
                case "scope-selected-sheet":data["scopeExcluded"]=N(new[]{new{sheetName="校17",sourceSha256=Hash(source),reason="not-selected-worksheet"}});break;
                case "numeric-cell":case "formula-cell":case "extra-cell":case "duplicate-coordinate":case "noncontiguous-row":
                    using(var doc=SpreadsheetDocument.Open(output,true)){var sheet=doc.WorkbookPart!.WorksheetParts.Single();var row=sheet.Worksheet.GetFirstChild<SheetData>()!.Elements<Row>().Last();var cell=row.Elements<Cell>().ElementAt(3);
                    if(mode=="numeric-cell"){cell.DataType=CellValues.Number;cell.InlineString=null;cell.CellValue=new CellValue("1");}
                    if(mode=="formula-cell")cell.CellFormula=new CellFormula("1");
                    if(mode=="extra-cell")row.Append(new Cell{CellReference="J2",DataType=CellValues.InlineString,InlineString=new InlineString(new Text("extra"))});
                    if(mode=="duplicate-coordinate")row.Append(cell.CloneNode(true));
                    if(mode=="noncontiguous-row"){row.RowIndex=3;foreach(var c in row.Elements<Cell>())c.CellReference=c.CellReference!.Value!.Replace("2","3");}sheet.Worksheet.Save();}data["outputSha256"]=Hash(output);break;
            }
            Write();
        }
        public void Dispose(){File.Delete(source);File.Delete(output);Directory.Delete(dir,true);}
    }
}
