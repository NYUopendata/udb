using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.Tests;
internal static class School15NormalizedFixture
{
    private static readonly string[] Fields=["學年度","學校代碼","學校名稱","新制學系代碼","學系名稱","學制代碼","學制名稱","授課語言","本國學生男","本國學生女","境外學生男","境外學生女","專任師資","兼任師資"];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
    private static string Column(int zero)
    {var result="";for(var n=zero+1;n>0;n/=26){n--;result=(char)('A'+n%26)+result;}return result;}
    public static ImportRequest Create(string originalName="高教-source.xlsx",string mode="value",bool technical=false)
    {
        string[] rawHeaders=technical?Fields.Take(5).Concat([Fields[6]]).Concat(Fields.Skip(7).Take(5)).ToArray():Fields.Take(6).Concat(["學制班別名稱"]).Concat(Fields.Skip(7)).ToArray();
        var absent=Fields.Except(rawHeaders).ToArray();
        string[] Values(int i)=>rawHeaders.Select(h=>h switch{"學年度"=>"113","學校代碼"=>i==0?"1195":"1085","學校名稱"=>"校一","新制學系代碼"=>mode=="formatted-text"?"100":"12345678","學系名稱"=>mode=="encoding"?"𠀀":mode=="missingblank"&&i==0?"":i==0?"理工大數據":"學系二","學制代碼"=>mode=="missingblank"&&i==0?"":"RB1","學制名稱"=>"博士班","學制班別名稱"=>" 不可當成學制名稱 ","授課語言"=>"英文","專任師資"=>"5","兼任師資"=>"6",_=>mode=="count"?"bad":"2"}).ToArray();
        var rawRows=new[]{Values(0),Values(1)};
        var source=WriteWorkbook(originalName,"工作表1",[rawHeaders,..rawRows]);
        var orders=rawRows.Select((_,i)=>Enumerable.Range(0,rawHeaders.Length).Where(j=>!(i==0&&mode=="missing"&&j==rawHeaders.Length-1 || i==0&&mode=="missingblank"&&j==4)).ToList()).ToArray();
        using(var doc=SpreadsheetDocument.Open(source,true))
        {
            var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;var rows=sheet.Descendants<Row>().Skip(1).ToArray();
            for(var i=0;i<2;i++)
            {
                var cells=rows[i].Elements<Cell>().Select(c=>(Cell)c.CloneNode(true)).ToArray();rows[i].RemoveAllChildren();rows[i].RowIndex=(uint)(i==0?2:4);
                foreach(var j in orders[i]){var c=cells[j];c.CellReference=$"{Column(j)}{(i==0?2:4)}";if(i==0&&j==5&&mode=="missingblank"){c.RemoveAllChildren();c.DataType=null;}rows[i].Append(c);}
            }
            sheet.GetFirstChild<SheetData>()!.Append(new Row(){RowIndex=6});sheet.Save();
        }
        bool Selected(int j)=>Fields.Contains(rawHeaders[j]);
        var flat=rawRows.Select((values,i)=>new[]{(i==0?2:4).ToString(),i.ToString()}.Concat(Fields.Select(h=>Array.IndexOf(rawHeaders,h)<0||i==0&&(h==rawHeaders[^1]&&mode=="missing"||h==rawHeaders[4]&&mode=="missingblank")?"":values[Array.IndexOf(rawHeaders,h)])).Append(JsonSerializer.Serialize(orders[i].Where(Selected).Select(j=>rawHeaders[j]))).ToArray()).ToArray();
        var output=WriteWorkbook("normalized.xlsx","工作表1",[Headers,..flat]);
        var policy=new{columns=Enumerable.Range(0,rawHeaders.Length).Where(Selected).Select(j=>new{sourceColumn=j+1,targetHeader=rawHeaders[j]}),sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="declared-header-only",headerRows=new[]{1},headerMergedRanges=Array.Empty<string>(),blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=technical?new Dictionary<string,string>():new Dictionary<string,string>{{"0","finite-int32-integer"}},constantColumns=Array.Empty<object>(),absentColumns=absent};
        var mapping=new{id=technical?"school-foreign-language-teacher-and-student-tvedb-113":"school-foreign-language-teacher-and-student-hedb-113",fileNamePattern=".*",sheetName="工作表1",sourceHeaders=new[]{rawHeaders},headers=Headers,physicalProjection=policy};
        var config=output+".config.json";File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var ledger=new List<object>();
        for(var i=0;i<2;i++)
        {
            var n=i==0?2:4;var values=rawRows[i];var order=orders[i];var sourceValues=values.ToArray();if(i==0&&mode=="missing")sourceValues[^1]="";
            ledger.Add(new{sourceRow=n,sourceRowOrdinal=i,sourceValues=sourceValues,derivedColumns=Array.Empty<object>(),missingColumns=absent.Select(h=>new{targetHeader=h,reason="source-column-absent"}).ToArray(),sourceCells=order.Select(j=>new{coordinate=$"{Column(j)}{n}",column=j+1,value=values[j],rawValue=values[j],physicalBlank=i==0&&j==5&&mode=="missingblank",numberFormatId=0,type="inlineStr"}).ToArray(),outputs=order.Where(Selected).Select(j=>new{outputRow=i+2,targetHeader=rawHeaders[j],sourceCoordinate=$"{Column(j)}{n}",value=values[j]}).ToArray(),omittedCells=order.Where(j=>!Selected(j)).Select(j=>new{coordinate=$"{Column(j)}{n}",reason="not-selected-column"}).ToArray()});
        }
        ledger.Add(new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),derivedColumns=Array.Empty<object>(),missingColumns=absent.Select(h=>new{targetHeader=h,reason="source-column-absent"}).ToArray(),sourceCells=Array.Empty<object>(),outputs=Array.Empty<object>(),omittedCells=Array.Empty<object>()});
        var manifest=output+".manifest.json";File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=source,sourceSha256=Hash(source),sourceSheet="工作表1",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=output,outputSha256=Hash(output),outputSheet="工作表1",headers=Headers,dataRowCount=2,sourceRowCount=3,sourceHeaderRows=new[]{1},sourceDataStartRow=2,sourceHeaderMergedRanges=Array.Empty<string>(),sourceHeaderLedger=new[]{new{sourceRow=1,sourceValues=rawHeaders,sourceCells=rawHeaders.Select((v,j)=>new{coordinate=$"{Column(j)}1",column=j+1,value=v,rawValue=v,physicalBlank=false,numberFormatId=0,type="inlineStr"}).ToArray()}},sourceLastRowNumber=6,sourcePhysicalRowNumbers=new[]{1,2,4,6},sourceRowLedger=ledger,excludedRows=new[]{new{sourceRow=6,sourceRowOrdinal=2,sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),reason="after-first-physical-blank-row"}}}));
        if(mode is "formula" or "merged" or "numericformat")
        {
            using var doc=SpreadsheetDocument.Open(output,true);var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;
            if(mode=="merged")sheet.Append(new MergeCells(new MergeCell{Reference="A2:B2"}));
            else {var cell=sheet.Descendants<Row>().ElementAt(1).Elements<Cell>().ElementAt(6);if(mode=="formula")cell.CellFormula=new CellFormula("1+1");else{cell.RemoveAllChildren();cell.DataType=CellValues.Number;cell.CellValue=new CellValue("1");}}sheet.Save();
        }
        return new(output,"工作表1",true,"json",manifest);
    }
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
    private static string WriteWorkbook(string name,string sheetName,IReadOnlyList<string[]> rows)
    {
        var dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());Directory.CreateDirectory(dir);var path=Path.Combine(dir,name);
        using var doc=SpreadsheetDocument.Create(path,DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook);var book=doc.AddWorkbookPart();book.Workbook=new Workbook();var part=book.AddNewPart<WorksheetPart>();var data=new SheetData();part.Worksheet=new Worksheet(data);
        for(var i=0;i<rows.Count;i++){var row=new Row{RowIndex=(uint)(i+1)};for(var j=0;j<rows[i].Length;j++)row.Append(new Cell{CellReference=$"{Column(j)}{i+1}",DataType=CellValues.InlineString,InlineString=new InlineString(new Text(rows[i][j]))});data.Append(row);}
        book.Workbook.Append(new Sheets(new Sheet{Name=sheetName,Id=book.GetIdOfPart(part),SheetId=1}));book.Workbook.Save();return path;
    }
}
