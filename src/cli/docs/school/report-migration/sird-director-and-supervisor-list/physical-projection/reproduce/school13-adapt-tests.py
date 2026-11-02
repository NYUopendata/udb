from pathlib import Path
s=Path('src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SirdDirectorAndSupervisorListNormalizedTests.cs').read_text();headers=s[s.index('    private static readonly string[] Fields'):s.index('    [Theory]')];methods=s[s.index('    private static string Column'):s.index('    private sealed class Sink')];methods=methods.replace('private static ImportRequest Fixture(string mode,bool reverse=false)','public static ImportRequest Create(string originalName="技專-source.xlsx",string mode="value",bool reverse=false)').replace('TestWorkbookFactory.CreateWorkbook','WriteWorkbook').replace('"技專-source.xlsx","工作表2"','originalName,"工作表2"')
methods=methods.replace('i==0?"法人":""','i==0?(mode=="formatted-text"?"100":"法人"):""').replace('mode=="missing"&&j==9','mode=="missing"&&j==9 || i==0&&mode=="missingblank"&&j==6').replace('j==9&&mode=="blank"','j==7&&mode=="missingblank"').replace('i==0&&h==Fields[^1]&&mode=="missing"','i==0&&((h==Fields[^1]&&mode=="missing")||(h==Fields[6]&&mode=="missingblank"))')
methods=methods.replace('        return new(output,"工作表2",true,"json",manifest);','''        if(mode is "formula" or "merged" or "numericformat")
        {
            using var doc=SpreadsheetDocument.Open(output,true);var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;
            if(mode=="merged")sheet.Append(new MergeCells(new MergeCell{Reference="A2:B2"}));
            else {var cell=sheet.Descendants<Row>().ElementAt(1).Elements<Cell>().ElementAt(6);if(mode=="formula")cell.CellFormula=new CellFormula("1+1");else{cell.RemoveAllChildren();cell.DataType=CellValues.Number;cell.CellValue=new CellValue("1");}}sheet.Save();
        }
        return new(output,"工作表2",true,"json",manifest);
''')
b=Path('src/cli/tests/Shared/School12NormalizedFixture.cs').read_text();writer=b[b.index('    private static string WriteWorkbook'):b.rindex('}')]
Path('src/cli/tests/Shared/School13NormalizedFixture.cs').write_text('''using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.Tests;
internal static class School13NormalizedFixture
{
'''+headers+methods+writer+'}\n')
for project in ['UnitTests','IntegrationTests']:
 p=Path(f'src/cli/tests/IPWeb.AccountingImport.{project}/IPWeb.AccountingImport.{project}.csproj');s=p.read_text().replace('</Project>','  <ItemGroup>\n    <Compile Include="../Shared/School13NormalizedFixture.cs" Link="School13NormalizedFixture.cs" />\n  </ItemGroup>\n</Project>');p.write_text(s)
p=Path('src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdDirectorAndSupervisorListTests.cs');s=p.read_text();a=s.index('    internal ImportRequest Workbook(');z=s.index('    public void Dispose()',a);s=s[:a]+'''    internal ImportRequest Workbook(string originalName,string mode="value") => IPWeb.AccountingImport.Tests.School13NormalizedFixture.Create(originalName,mode);
'''+s[z:];s=s.replace('Assert.Single(source.Rows);','Assert.Equal(2,source.Rows.Count);').replace('var row = Assert.Single(new SirdDirectorAndSupervisorListReadSourceStage(new(q)).Execute(q).Rows);','var row = new SirdDirectorAndSupervisorListReadSourceStage(new(q)).Execute(q).Rows[0];').replace('Assert.True(Assert.Single(row.Cells.Where(c => c.Column == 7)).IsBlank);','Assert.Equal("",Assert.Single(row.Cells.Where(c => c.Column == 7)).Value);').replace('Numeric_General_exponent_uses_integer_display_value','Normalized_text_does_not_apply_numeric_display').replace('"exponent"','"formatted-text"').replace('Assert.Single(new SirdDirectorAndSupervisorListReadSourceStage(new(q)).Execute(q).Rows);','Assert.Equal(2,new SirdDirectorAndSupervisorListReadSourceStage(new(q)).Execute(q).Rows.Count);').replace('var link = Path.Combine(dir, "linked.xlsx");','Directory.CreateDirectory(dir); var link = Path.Combine(dir, "linked.xlsx");');p.write_text(s)
p=Path('src/cli/tests/IPWeb.AccountingImport.IntegrationTests/SirdDirectorAndSupervisorListImporterTests.cs');s=p.read_text();a=s.index('        var file =');z=s.index('        try',a);s=s[:a]+'''        var request=IPWeb.AccountingImport.Tests.School13NormalizedFixture.Create("高教.xlsx",allFiltered?"all-filtered":"value");var file=request.FilePath;
'''+s[z:];s=s.replace('var manifest = Manifest(file);','').replace('q.GetUniversityKey("0001")','q.GetUniversityKey(Arg.Any<string>())').replace('new(file + ".copy.xlsx", null, true, "json", manifest, ReportPersistenceTarget.Json, "out.json")','request').replace('Assert.Equal(2, result.SourceRowCount);','Assert.Equal(3, result.SourceRowCount);').replace('q.Received(2).GetUniversityKey("0001")','q.Received(2).GetUniversityKey(Arg.Any<string>())').replace('d.SourceRowNumber == 3','d.SourceRowNumber == 4')
a=s.index('        var headers =');z=s.index('        try',a);s=s[:a]+'''        var request=IPWeb.AccountingImport.Tests.School13NormalizedFixture.Create("高教.xlsx",mode=="structure"?"missing":mode=="year"?"bad-filter-year":"value");var file=request.FilePath;
'''+s[z:];s=s.replace('else q.Received(1).GetUniversityKey("0001");','else q.Received(mode=="year"?2:1).GetUniversityKey(Arg.Any<string>());');a=s.index('    private static string Manifest');s=s[:a]+'}\n';p.write_text(s)
