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
namespace IPWeb.ResearchImport.Cooperative.Tests;
public sealed class CooperativePipelineTests
{
 [Fact,Trait("BDD","G12")]
 public void Actual_workbook_to_json_uses_seven_stages_and_both_arrays()
 {using var f=new Fixture();var r=new CooperativeImporter(new Query(),new JsonSpinOutPersistence(),()=>new(2026,10,5,1,2,3)).Import(f.Request());Assert.True(r.Success,string.Join(';',r.Issues.Select(x=>x.Message)));Assert.Equal(1,r.SourceRowCount);Assert.Equal(5,r.PreparedRowCount);Assert.Equal(new[]{"ReadSource","Validate","ApplyBusinessRules","ShapeTarget","PrepareWrite","Commit","ProjectResult"},r.StageTraces.Select(x=>x.Stage));using var j=JsonDocument.Parse(File.ReadAllText(f.Output));var p=j.RootElement.GetProperty("writePlan");Assert.Single(p.GetProperty("Main").EnumerateArray());Assert.Equal(4,p.GetProperty("Employees").GetArrayLength());Assert.False(r.Persistence!.HasDatabaseSideEffects);}
 [Fact,Trait("BDD","G06")]
 public void Unknown_school_has_exact_public_source_location_and_no_write()
 {using var f=new Fixture();var p=new Port();var r=new CooperativeImporter(new Query{Empty=true},p).Import(f.Request());Assert.False(r.Success);var e=Assert.Single(r.Issues);Assert.Equal("UniversityNotFound",e.Code);Assert.Equal(2,e.SourceRowNumber);Assert.Equal("學校代碼",e.Field);Assert.Contains("0001",e.Message);Assert.Equal(0,p.Calls);}
 [Theory,Trait("BDD","G14")]
 [InlineData(true)][InlineData(false)]
 public void Tampered_file_is_rejected_before_query(bool original)
 {using var f=new Fixture();File.AppendAllText(original?f.Original:f.Normalized,"tamper");var q=new Query();var p=new Port();var r=new CooperativeImporter(q,p).Import(f.Request());Assert.False(r.Success);Assert.Contains(r.Issues,i=>i.Code=="InvalidSourceManifest");Assert.Equal(0,q.Calls);Assert.Equal(0,p.Calls);}
 [Theory,Trait("BDD","G14")]
 [InlineData("formula")][InlineData("boolean")][InlineData("error")][InlineData("date")][InlineData("merged")][InlineData("percentage")]
 public void Unsupported_original_cell_fails_before_snapshot(string kind)
 {using var f=new Fixture();f.Change("D2","1",kind);var q=new Query();var r=new CooperativeImporter(q,new Port()).Import(f.Request());Assert.False(r.Success);Assert.Contains(r.Issues,i=>i.Code=="UnsupportedCellRepresentation");Assert.Equal(0,q.Calls);}
 [Fact,Trait("BDD","G14")]
 public void Manifest_hashes_cannot_hide_changed_normalized_value()
 {using var f=new Fixture();f.Change("D2","77",normalizedOnly:true);var q=new Query();var r=new CooperativeImporter(q,new Port()).Import(f.Request());Assert.False(r.Success);Assert.Contains(r.Issues,i=>i.Code=="SourceCellMismatch");Assert.Equal(0,q.Calls);}
 [Theory,Trait("BDD","G12")]
 [InlineData("source")][InlineData("normalized")][InlineData("manifest")][InlineData("existing")]
 public void Output_collision_preserves_existing_bytes(string target)
 {using var f=new Fixture();File.WriteAllText(f.Output,"keep");var path=target=="source"?f.Original:target=="normalized"?f.Normalized:target=="manifest"?f.Manifest:f.Output;var before=File.ReadAllBytes(path);var q=new Query();var r=new CooperativeImporter(q,new JsonSpinOutPersistence()).Import(f.Request() with {OutputPath=path});Assert.False(r.Success);Assert.Contains(r.Issues,i=>i.Code=="OutputInputCollision");Assert.Equal(before,File.ReadAllBytes(path));Assert.Equal(0,q.Calls);}
 [Theory,Trait("BDD","G12")]
 [InlineData("original")][InlineData("normalized")][InlineData("manifest")]
 public void Provider_rejects_source_path_even_if_removed_after_read(string target)
 {using var f=new Fixture();var port=new Port();Assert.True(new CooperativeImporter(new Query(),port).Import(f.Request()).Success);var path=target=="original"?f.Original:target=="normalized"?f.Normalized:f.Manifest;File.Delete(path);var ex=Assert.Throws<AccountingImportException>(()=>new JsonSpinOutPersistence().Commit(port.Plan!,f.Request() with {OutputPath=path}));Assert.Contains(ex.Issues,i=>i.Code=="OutputInputCollision");Assert.False(File.Exists(path));}
 [Fact]
 public void Public_command_name_matches_locked_contract()=>Assert.Equal("cooperative",CooperativeCommand.Name);
 [Fact,Trait("BDD","G07")]
 public void Warning_survives_later_persistence_failure()
 {using var f=new Fixture();f.Change("D2","bad");var p=new Port{Fail=true};var r=new CooperativeImporter(new Query(),p).Import(f.Request());Assert.False(r.Success);Assert.Equal(1,p.Calls);Assert.Equal("InvalidCountZeroed",Assert.Single(r.Warnings).Code);}
 [Fact,Trait("BDD","G07")]
 public void Warning_survives_later_numeric_failure_in_same_rules_stage()
 {using var f=new Fixture();f.Change("D2","bad");f.Change("E2","nonnumeric");var r=new CooperativeImporter(new Query(),new Port()).Import(f.Request());Assert.False(r.Success);Assert.Equal("InvalidCountZeroed",Assert.Single(r.Warnings).Code);}
 [Fact,Trait("BDD","G07")]
 public void Reusing_importer_does_not_leak_previous_warnings()
 {using var a=new Fixture();using var b=new Fixture();a.Change("D2","bad");var importer=new CooperativeImporter(new Query(),new Port());Assert.Single(importer.Import(a.Request()).Warnings);Assert.Empty(importer.Import(b.Request()).Warnings);}
 [Fact,Trait("BDD","G13")]
 public void Dryrun_mssql_is_rejected_before_source_read_or_query()
 {var q=new Query();var r=new CooperativeImporter(q,new Port()).Import(new("/missing",null,true,"json",null,ReportPersistenceTarget.Mssql));Assert.False(r.Success);Assert.Contains(r.Issues,i=>i.Code=="DryRunTargetConflict");Assert.Equal(0,q.Calls);}
 [Fact,Trait("BDD","G13")]
 public void Command_rejects_dryrun_mssql_before_settings_or_adapter_construction()
 {using var w=new StringWriter();var exit=CooperativeCommand.Run([CooperativeCommand.Name,"import","--target","mssql","--dry-run"],w,new StringWriter());Assert.Equal(2,exit);Assert.Contains("DryRunTargetConflict",w.ToString());}
 [Theory,Trait("BDD","G14")]
 [InlineData(true)][InlineData(false)]
 public void Original_numeric_and_text_preserve_fractional_money(bool numeric)
 {using var f=new Fixture();f.Change("E2","1.25",numeric?"numeric":"text");var p=new Port();var r=new CooperativeImporter(new Query(),p).Import(f.Request());Assert.True(r.Success);Assert.Equal(1.25m,p.Plan!.Main[0].feedback_fund);}
 internal sealed class Query : ISpinOutUniversityQueryService
 {public int Calls;public bool Empty;public ImmutableArray<SpinOutUniversity> LoadSnapshot(){Calls++;return Empty?[]:[CooperativeBehaviorTests.School()];}}
 internal sealed class Port : ISpinOutPersistence
 {public int Calls;public bool Fail;public SpinOutWritePlan? Plan;public SpinOutPersistenceResult Commit(SpinOutWritePlan p,ImportRequest r){Calls++;Plan=p;if(Fail)throw new AccountingImportException([new("CommitRejected","fixture",null,null)]);return new("capture",p.Main.Length+p.Employees.Length,0,null,false);}}
 internal sealed class Fixture : IDisposable
 {
  private readonly string dir=Path.Combine(Path.GetTempPath(),"cooperative-"+Guid.NewGuid());public string Original=>Path.Combine(dir,"高教-研7.學校合作企業新事業部門.xlsx");public string Normalized=>Path.Combine(dir,"normalized.xlsx");public string Manifest=>Path.Combine(dir,"manifest.json");public string Output=>Path.Combine(dir,"artifact.json");
  public Fixture()
  {Directory.CreateDirectory(dir);string[][] rows=[CooperativeBehaviorTests.Headers,["111","0001","測試大學","2","5","0","1","2","3"]];using(var d=SpreadsheetDocument.Create(Original,SpreadsheetDocumentType.Workbook)){var b=d.AddWorkbookPart();b.Workbook=new Workbook();var s=b.AddNewPart<WorksheetPart>();var data=new SheetData();s.Worksheet=new Worksheet(data);for(int r=0;r<rows.Length;r++){var row=new Row{RowIndex=(uint)(r+1)};for(int c=0;c<rows[r].Length;c++)row.Append(new Cell{CellReference=$"{(char)('A'+c)}{r+1}",DataType=CellValues.InlineString,InlineString=new InlineString(new Text(rows[r][c]))});data.Append(row);}b.Workbook.Append(new Sheets(new Sheet{Id=b.GetIdOfPart(s),SheetId=1,Name="Sheet1"}));b.Workbook.Save();s.Worksheet.Save();}File.Copy(Original,Normalized);Refresh();}
  public ImportRequest Request()=>new(Normalized,null,true,"json",Manifest,ReportPersistenceTarget.Json,Output);
  public void Change(string reference,string value,string kind="text",bool normalizedOnly=false)
  {foreach(var path in normalizedOnly?new[]{Normalized}:new[]{Original,Normalized}){using var d=SpreadsheetDocument.Open(path,true);var s=d.WorkbookPart!.WorksheetParts.Single();var c=s.Worksheet.Descendants<Cell>().Single(c=>c.CellReference!.Value==reference);c.InlineString=null;c.CellValue=null;c.CellFormula=null;if(kind=="percentage"){var styles=d.WorkbookPart!.AddNewPart<WorkbookStylesPart>();styles.Stylesheet=new Stylesheet(new CellFormats(new CellFormat{NumberFormatId=10}));styles.Stylesheet.Save();c.DataType=CellValues.Number;c.CellValue=new CellValue("0.25");c.StyleIndex=0;}else if(kind=="merged"){s.Worksheet.Append(new MergeCells(new MergeCell{Reference="D2:E2"}));}else if(kind=="date"){c.DataType=CellValues.Date;c.CellValue=new CellValue("2026-10-05");}else if(kind=="formula"){c.CellFormula=new CellFormula("1+1");c.CellValue=new CellValue("2");}else if(kind=="numeric"||kind=="boolean"||kind=="error"){c.DataType=kind=="numeric"?CellValues.Number:kind=="boolean"?CellValues.Boolean:CellValues.Error;c.CellValue=new CellValue(value);}else{c.DataType=CellValues.InlineString;c.InlineString=new InlineString(new Text(value));}s.Worksheet.Save();}Refresh();}
  private void Refresh()=>File.WriteAllText(Manifest,JsonSerializer.Serialize(new{sourcePath=Original,sourceSha256=Hash(Original),outputSha256=Hash(Normalized)}));
  private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
  public void Dispose()=>Directory.Delete(dir,true);
 }
}
