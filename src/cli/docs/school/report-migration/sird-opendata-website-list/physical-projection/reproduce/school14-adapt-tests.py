from pathlib import Path
s=Path('src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SirdOpenDataWebsiteListNormalizedTests.cs').read_text();headers=s[s.index('    private static readonly string[] Fields'):s.index('    [Theory]')];methods=s[s.index('    private static string Column'):s.index('    private sealed class Checker')];methods=methods.replace('private static ImportRequest Fixture(string mode,bool seven=false)','public static ImportRequest Create(string originalName="高教-source.xlsx",string mode="value",bool seven=false)').replace('TestWorkbookFactory.CreateWorkbook','WriteWorkbook').replace('"高教-source.xlsx","工作表1"','originalName,"工作表1"')
a=methods.index('        string[] Values');z=methods.index('        var rawRows',a);methods=methods[:a]+'''        string[] Values(int i)=>rawHeaders.Select(h=>h switch{"學年度"=>mode=="bad-year"&&i==0?"bad":i==0?"114":"113","學校代碼"=>i==0?"1":"2","學校名稱"=>i==0?" 校一 ":"校二","課程資訊公開網址"=>mode=="formatted-text"?"100":i==0?"https://例子.invalid/a b?q=甲&x=1":"c","採購案件公告網址"=>i==0?"":"p","採購案件公告網址2"=>"",_=>mode=="missingblank"&&i==0?"":"ir"}).ToArray();
'''+methods[z:]
methods=methods.replace('mode=="missing"&&j==rawHeaders.Length-1','mode=="missing"&&j==rawHeaders.Length-1 || i==0&&mode=="missingblank"&&j==4').replace('j==rawHeaders.Length-1&&mode=="blank"','j==5&&mode=="missingblank"').replace('i==0&&h==rawHeaders[^1]&&mode=="missing"','i==0&&(h==rawHeaders[^1]&&mode=="missing"||h==rawHeaders[4]&&mode=="missingblank")')
methods=methods.replace('        return new(output,"工作表1",true,"json",manifest);','''        if(mode is "formula" or "merged" or "numericformat")
        {
            using var doc=SpreadsheetDocument.Open(output,true);var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;
            if(mode=="merged")sheet.Append(new MergeCells(new MergeCell{Reference="A2:B2"}));
            else {var cell=sheet.Descendants<Row>().ElementAt(1).Elements<Cell>().ElementAt(6);if(mode=="formula")cell.CellFormula=new CellFormula("1+1");else{cell.RemoveAllChildren();cell.DataType=CellValues.Number;cell.CellValue=new CellValue("1");}}sheet.Save();
        }
        return new(output,"工作表1",true,"json",manifest);
''')
b=Path('src/cli/tests/Shared/School13NormalizedFixture.cs').read_text();writer=b[b.index('    private static string WriteWorkbook'):b.rindex('}')];Path('src/cli/tests/Shared/School14NormalizedFixture.cs').write_text('''using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.Tests;
internal static class School14NormalizedFixture
{
'''+headers+methods+writer+'}\n')
for project in ['UnitTests','IntegrationTests']:
 p=Path(f'src/cli/tests/IPWeb.AccountingImport.{project}/IPWeb.AccountingImport.{project}.csproj');s=p.read_text().replace('</Project>','  <ItemGroup>\n    <Compile Include="../Shared/School14NormalizedFixture.cs" Link="School14NormalizedFixture.cs" />\n  </ItemGroup>\n</Project>');p.write_text(s)
p=Path('src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdOpenDataWebsiteListTests.cs');s=p.read_text();a=s.index('    internal ImportRequest Workbook(');z=s.index('    public void Dispose()',a);s=s[:a]+'''    internal ImportRequest Workbook(string originalName,string mode="value") => IPWeb.AccountingImport.Tests.School14NormalizedFixture.Create(originalName,mode);
'''+s[z:];s=s.replace('Assert.Single(source.Rows);','Assert.Equal(2,source.Rows.Count);').replace('var row = Assert.Single(new SirdOpenDataWebsiteListReadSourceStage(new(q)).Execute(q).Rows);','var row = new SirdOpenDataWebsiteListReadSourceStage(new(q)).Execute(q).Rows[0];').replace('Assert.True(Assert.Single(row.Cells.Where(c => c.Column == 5)).IsBlank);','Assert.Equal("",Assert.Single(row.Cells.Where(c => c.Column == 5)).Value);').replace('Numeric_General_exponent_uses_integer_display_value','Normalized_text_does_not_apply_numeric_display').replace('"exponent"','"formatted-text"').replace('Assert.Single(new SirdOpenDataWebsiteListReadSourceStage(new(q)).Execute(q).Rows);','Assert.Equal(2,new SirdOpenDataWebsiteListReadSourceStage(new(q)).Execute(q).Rows.Count);').replace('var link = Path.Combine(dir, "linked.xlsx");','Directory.CreateDirectory(dir); var link = Path.Combine(dir, "linked.xlsx");');p.write_text(s)
p=Path('src/cli/tests/IPWeb.AccountingImport.IntegrationTests/SirdOpenDataWebsiteListImporterTests.cs');s=p.read_text();a=s.index('var file = TestWorkbookFactory');z=s.index(' try',a);s=s[:a]+'''var request=IPWeb.AccountingImport.Tests.School14NormalizedFixture.Create("高教.xlsx");var file=request.FilePath;'''+s[z:];a=s.index('var file = TestWorkbookFactory');z=s.index(' try',a);s=s[:a]+'''var request=IPWeb.AccountingImport.Tests.School14NormalizedFixture.Create("高教.xlsx",mode=="structure"?"missing":"bad-year");var file=request.FilePath;'''+s[z:];s=s.replace('var manifest = Manifest(file);','').replace('new(file + ".copy.xlsx", null, true, "json", manifest, ReportPersistenceTarget.Json, "out.json")','request').replace('Assert.Equal(2, result.SourceRowCount);','Assert.Equal(3, result.SourceRowCount);');a=s.index('    private static string Manifest');s=s[:a]+'}\n';p.write_text(s)
