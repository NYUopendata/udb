using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Research;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.ResearchImport.ResearchAuthorization.Tests;
public sealed class ResearchAuthorizationPipelineTests
{
 [Fact]
 public void Workbook_to_new_json_artifact_preserves_all_seven_stages()
 {using var f=new Fixture();var r=new ResearchAuthorizationImporter(new Query(),new JsonResearchAuthorizationPersistence(),()=>new(2026,10,5,1,2,3)).Import(f.Request());Assert.True(r.Success,string.Join(';',r.Issues.Select(i=>i.Message)));Assert.Equal(1,r.SourceRowCount);Assert.Equal(7,r.PreparedRowCount);Assert.Empty(r.Warnings);Assert.Equal(new[]{"ReadSource","Validate","ApplyBusinessRules","ShapeTarget","PrepareWrite","Commit","ProjectResult"},r.StageTraces.Select(x=>x.Stage));using var j=JsonDocument.Parse(File.ReadAllText(f.Output));Assert.Equal(7,j.RootElement.GetProperty("writePlan").GetProperty("Rows").GetArrayLength());}
 [Theory]
 [InlineData(" 1.0 ","text")][InlineData("1.0000000000000001","numeric")][InlineData("-0.00000000000000000000000000001","numeric")]
 public void Invalid_count_public_json_keeps_raw_file_row_column_and_writes_nothing(string raw,string kind)
 {using var f=new Fixture();f.Change("E2",raw,kind);var p=new Port();var r=new ResearchAuthorizationImporter(new Query(),p).Import(f.Request());Assert.False(r.Success);Assert.Equal(0,p.Calls);Assert.False(File.Exists(f.Output));using var j=JsonDocument.Parse(JsonSerializer.Serialize(r,new JsonSerializerOptions(JsonSerializerDefaults.Web)));var issue=j.RootElement.GetProperty("issues")[0];Assert.Equal("InvalidCount",issue.GetProperty("code").GetString());Assert.Equal(f.Original,issue.GetProperty("sourceFile").GetString());Assert.Equal(2,issue.GetProperty("sourceRow").GetInt32());Assert.Equal(5,issue.GetProperty("sourceColumn").GetInt32());Assert.Equal(ResearchAuthorizationBehaviorTests.Headers[4],issue.GetProperty("field").GetString());Assert.Equal(raw,issue.GetProperty("rawValue").GetString());}
 [Fact]
 public void Late_invalid_row_rejects_all_earlier_valid_rows()
 {using var f=new Fixture();f.AppendRow();f.Change("K3","bad");var p=new Port();var r=new ResearchAuthorizationImporter(new Query(),p).Import(f.Request());Assert.False(r.Success);Assert.Equal(0,p.Calls);var e=Assert.Single(r.Issues);Assert.Equal(3,e.SourceRow);Assert.Equal(11,e.SourceColumn);Assert.Equal("bad",e.RawValue);}
 [Fact]
 public void Reused_importer_does_not_leak_prior_diagnostics()
 {using var a=new Fixture();using var b=new Fixture();a.Change("E2","bad");var importer=new ResearchAuthorizationImporter(new Query(),new Port());Assert.Single(importer.Import(a.Request()).Issues);var r=importer.Import(b.Request());Assert.True(r.Success);Assert.Empty(r.Issues);Assert.Empty(r.Warnings);}
 [Fact]
 public void Unknown_school_still_prepares_seven_dash_rows()
 {using var f=new Fixture();var p=new Port();var r=new ResearchAuthorizationImporter(new Query{Empty=true},p).Import(f.Request());Assert.True(r.Success);Assert.All(p.Plan!.Rows,x=>Assert.Equal("-",x.UNIVERSITY_KEY));}
 [Theory]
 [InlineData(true)][InlineData(false)]
 public void Tampered_file_fails_before_school_query(bool original)
 {using var f=new Fixture();File.AppendAllText(original?f.Original:f.Normalized,"tamper");var q=new Query();var r=new ResearchAuthorizationImporter(q,new Port()).Import(f.Request());Assert.False(r.Success);Assert.Contains(r.Issues,x=>x.Code=="InvalidSourceManifest");Assert.Equal(0,q.Calls);}
 [Theory]
 [InlineData("formula")][InlineData("boolean")][InlineData("error")][InlineData("date")][InlineData("merged")][InlineData("percentage")]
 public void Unsupported_cell_fails_before_query(string kind)
 {using var f=new Fixture();f.Change("E2","1",kind);var q=new Query();var r=new ResearchAuthorizationImporter(q,new Port()).Import(f.Request());Assert.False(r.Success);Assert.Contains(r.Issues,x=>x.Code=="UnsupportedCellRepresentation");Assert.Equal(0,q.Calls);}
 [Fact]
 public void Different_normalized_cell_type_is_not_hidden_by_same_text()
 {using var f=new Fixture();f.Change("E2","1","numeric",normalizedOnly:true);var q=new Query();var r=new ResearchAuthorizationImporter(q,new Port()).Import(f.Request());Assert.False(r.Success);Assert.Contains(r.Issues,x=>x.Code=="SourceCellMismatch");Assert.Equal(0,q.Calls);}
 [Fact]
 public void Original_numeric_integral_may_be_normalized_to_equal_lexical_text()
 {using var f=new Fixture();f.Change("E2","1.0","numeric");f.Change("E2","1.0","text",normalizedOnly:true);var p=new Port();Assert.True(new ResearchAuthorizationImporter(new Query(),p).Import(f.Request()).Success);Assert.Equal(1,p.Plan!.Rows[0].COUNT);}
 [Theory]
 [InlineData("1.0000000000000001")][InlineData("-0.00000000000000000000001")]
 public void Original_numeric_fraction_carried_as_text_still_has_exact_located_InvalidCount(string raw)
 {using var f=new Fixture();f.Change("E2",raw,"numeric");f.Change("E2",raw,"text",normalizedOnly:true);var p=new Port();var r=new ResearchAuthorizationImporter(new Query(),p).Import(f.Request());Assert.False(r.Success);var i=Assert.Single(r.Issues);Assert.Equal("InvalidCount",i.Code);Assert.Equal(raw,i.RawValue);Assert.Equal(f.Original,i.SourceFile);Assert.Equal(2,i.SourceRow);Assert.Equal(5,i.SourceColumn);Assert.Null(p.Plan);}
 [Fact]
 public void Numeric_integral_cell_is_accepted_but_text_decimal_is_not()
 {using var f=new Fixture();f.Change("E2","1.0","numeric");var p=new Port();Assert.True(new ResearchAuthorizationImporter(new Query(),p).Import(f.Request()).Success);Assert.Equal(1,p.Plan!.Rows[0].COUNT);}
 [Theory]
 [InlineData("source")][InlineData("normalized")][InlineData("manifest")][InlineData("existing")]
 public void Output_collision_never_changes_existing_bytes(string choice)
 {using var f=new Fixture();File.WriteAllText(f.Output,"keep");var path=choice=="source"?f.Original:choice=="normalized"?f.Normalized:choice=="manifest"?f.Manifest:f.Output;var before=File.ReadAllBytes(path);var q=new Query();var r=new ResearchAuthorizationImporter(q,new JsonResearchAuthorizationPersistence()).Import(f.Request() with {OutputPath=path});Assert.False(r.Success);Assert.Contains(r.Issues,x=>x.Code=="OutputInputCollision");Assert.Equal(before,File.ReadAllBytes(path));Assert.Equal(0,q.Calls);}
 [Theory]
 [InlineData("source")][InlineData("normalized")][InlineData("manifest")]
 public void Removed_input_still_cannot_be_json_output(string choice)
 {using var f=new Fixture();var p=new Port();Assert.True(new ResearchAuthorizationImporter(new Query(),p).Import(f.Request()).Success);var path=choice=="source"?f.Original:choice=="normalized"?f.Normalized:f.Manifest;File.Delete(path);var ex=Assert.Throws<AccountingImportException>(()=>new JsonResearchAuthorizationPersistence().Commit(p.Plan!,f.Request() with {OutputPath=path}));Assert.Contains(ex.Issues,x=>x.Code=="OutputInputCollision");Assert.False(File.Exists(path));}
 [Fact]
 public void Sparse_count_cell_does_not_shift_following_columns()
 {using var f=new Fixture();f.RemoveCell("F2");var r=new ResearchAuthorizationImporter(new Query(),new Port()).Import(f.Request());Assert.False(r.Success);var e=Assert.Single(r.Issues);Assert.Equal("InvalidCount",e.Code);Assert.Equal(6,e.SourceColumn);Assert.Equal(ResearchAuthorizationBehaviorTests.Headers[5],e.Field);Assert.Equal("",e.RawValue);}
 [Fact]
 public void Physical_blank_row_terminates_before_later_values()
 {using var f=new Fixture();f.AppendRow(blank:true);f.AppendRow();var r=new ResearchAuthorizationImporter(new Query(),new Port()).Import(f.Request());Assert.True(r.Success);Assert.Equal(1,r.SourceRowCount);}
 [Fact]
 public void Whitespace_only_row_is_data_and_is_rejected()
 {using var f=new Fixture();foreach(var c in Enumerable.Range(0,11))f.Change($"{(char)('A'+c)}2"," ");var r=new ResearchAuthorizationImporter(new Query(),new Port()).Import(f.Request());Assert.False(r.Success);Assert.Equal(1,r.SourceRowCount);}
 [Fact]
 public void Command_dryrun_mssql_rejects_before_settings()
 {using var output=new StringWriter();Assert.Equal(2,ResearchAuthorizationCommand.Run([ResearchAuthorizationCommand.Name,"import","--target","mssql","--dry-run"],output,new StringWriter()));Assert.Contains("DryRunTargetConflict",output.ToString());}
 [Fact]
 public void Public_command_matches_contract()=>Assert.Equal("research-authorization",ResearchAuthorizationCommand.Name);
 internal sealed class Query : IResearchAuthorizationUniversityQueryService
 {public int Calls;public bool Empty;public ImmutableArray<ResearchAuthorizationUniversity> LoadSnapshot(){Calls++;return Empty?[]:[ResearchAuthorizationBehaviorTests.School()];}}
 internal sealed class Port : IResearchAuthorizationPersistence
 {public int Calls;public ResearchAuthorizationWritePlan? Plan;public ResearchAuthorizationPersistenceResult Commit(ResearchAuthorizationWritePlan p,ImportRequest r){Calls++;Plan=p;return new("capture",p.Rows.Length,0,null,false);}}
 internal sealed class Fixture : IDisposable
 {
  private readonly string dir=Path.Combine(Path.GetTempPath(),"research-authorization-"+Guid.NewGuid());public string Original=>Path.Combine(dir,"高教-研3.專利新品種授權件數.xlsx");public string Normalized=>Path.Combine(dir,"normalized.xlsx");public string Manifest=>Path.Combine(dir,"manifest.json");public string Output=>Path.Combine(dir,"artifact.json");
  public Fixture()
  {Directory.CreateDirectory(dir);string[][] rows=[ResearchAuthorizationBehaviorTests.Headers,["113","0001","測試大學","代表單位甲","1","2","3","4","5","6","7"]];using(var d=SpreadsheetDocument.Create(Original,SpreadsheetDocumentType.Workbook)){var b=d.AddWorkbookPart();b.Workbook=new Workbook();var s=b.AddNewPart<WorksheetPart>();var data=new SheetData();s.Worksheet=new Worksheet(data);for(int r=0;r<rows.Length;r++){var row=new Row{RowIndex=(uint)(r+1)};for(int c=0;c<rows[r].Length;c++)row.Append(new Cell{CellReference=$"{(char)('A'+c)}{r+1}",DataType=CellValues.InlineString,InlineString=new InlineString(new Text(rows[r][c]))});data.Append(row);}b.Workbook.Append(new Sheets(new Sheet{Id=b.GetIdOfPart(s),SheetId=1,Name="Sheet1"}));b.Workbook.Save();s.Worksheet.Save();}File.Copy(Original,Normalized);Refresh();}
  public ImportRequest Request()=>new(Normalized,null,true,"json",Manifest,ReportPersistenceTarget.Json,Output);
  public void Change(string reference,string value,string kind="text",bool normalizedOnly=false)
  {foreach(var path in normalizedOnly?new[]{Normalized}:new[]{Original,Normalized}){using var d=SpreadsheetDocument.Open(path,true);var s=d.WorkbookPart!.WorksheetParts.Single();var c=s.Worksheet.Descendants<Cell>().Single(c=>c.CellReference!.Value==reference);c.InlineString=null;c.CellValue=null;c.CellFormula=null;if(kind=="percentage"){var styles=d.WorkbookPart!.AddNewPart<WorkbookStylesPart>();styles.Stylesheet=new Stylesheet(new CellFormats(new CellFormat{NumberFormatId=10}));styles.Stylesheet.Save();c.DataType=CellValues.Number;c.CellValue=new CellValue("0.25");c.StyleIndex=0;}else if(kind=="merged"){s.Worksheet.Append(new MergeCells(new MergeCell{Reference="D2:E2"}));}else if(kind=="date"){c.DataType=CellValues.Date;c.CellValue=new CellValue("2026-10-05");}else if(kind=="formula"){c.CellFormula=new CellFormula("1+1");c.CellValue=new CellValue("2");}else if(kind=="numeric"||kind=="boolean"||kind=="error"){c.DataType=kind=="numeric"?CellValues.Number:kind=="boolean"?CellValues.Boolean:CellValues.Error;c.CellValue=new CellValue(value);}else{c.DataType=CellValues.InlineString;c.InlineString=new InlineString(new Text(value));}s.Worksheet.Save();}Refresh();}
  public void RemoveCell(string reference)
  {foreach(var path in new[]{Original,Normalized}){using var d=SpreadsheetDocument.Open(path,true);var s=d.WorkbookPart!.WorksheetParts.Single();s.Worksheet.Descendants<Cell>().Single(c=>c.CellReference!.Value==reference).Remove();s.Worksheet.Save();}Refresh();}
  public void AppendRow(bool blank=false)
  {foreach(var path in new[]{Original,Normalized}){using var d=SpreadsheetDocument.Open(path,true);var s=d.WorkbookPart!.WorksheetParts.Single();var data=s.Worksheet.GetFirstChild<SheetData>()!;var row=(Row)data.Elements<Row>().ElementAt(1).CloneNode(true);var index=(uint)(data.Elements<Row>().Count()+1);row.RowIndex=index;foreach(var cell in row.Elements<Cell>()){cell.CellReference=cell.CellReference!.Value![..1]+index;if(blank){cell.InlineString=null;cell.CellValue=null;cell.CellFormula=null;}}data.Append(row);s.Worksheet.Save();}Refresh();}
  private void Refresh()=>File.WriteAllText(Manifest,JsonSerializer.Serialize(new{sourcePath=Original,sourceSha256=Hash(Original),outputSha256=Hash(Normalized)}));
  private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
  public void Dispose()=>Directory.Delete(dir,true);
 }
}
