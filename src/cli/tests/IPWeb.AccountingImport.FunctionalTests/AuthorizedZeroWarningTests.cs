using IPWeb.ReportImport.Cli.Accounting;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.FunctionalTests;
public class AuthorizedZeroWarningTests
{
 sealed class Resolver:IUniversityKeyResolver { public string Mode=>"test";public string Resolve(string code,int row)=>"U0001"; }
 sealed class P17:IMoePartTimeStudentAssistantPersistence {
 public bool Fail; public MoePartTimeStudentAssistantWritePlan? Plan;
 public MoePartTimeStudentAssistantPersistenceResult Commit(MoePartTimeStudentAssistantWritePlan plan,MoePartTimeStudentAssistantImportRequest request) {Plan=plan;if(Fail)throw new InvalidOperationException("failure");return new("json",plan.TableName,plan.Rows.Count,0,null,false);}}
 sealed class P19:IMoePartTimeStudentAssistantAvgSalaryPersistence {
 public bool Fail; public MoePartTimeStudentAssistantAvgSalaryWritePlan? Plan;
 public MoePartTimeStudentAssistantAvgSalaryPersistenceResult Commit(MoePartTimeStudentAssistantAvgSalaryWritePlan plan,MoePartTimeStudentAssistantAvgSalaryImportRequest request) {Plan=plan;if(Fail)throw new InvalidOperationException("failure");return new("json",plan.TableName,plan.Rows.Count,0,null,false);}}
 [Theory][InlineData(false)][InlineData(true)]
 public void Student17_warning_survives_commit_failure_and_does_not_leak(bool fail) {
 var p=new P17{Fail=fail};var importer=MoePartTimeStudentAssistantImporter.CreateDefault(p,new Resolver());
 string File(string raw)=>TestWorkbookFactory.CreateWorkbook("高教-zero-"+Guid.NewGuid()+".xlsx","sheet",[["學年度","學校代碼","獎助生人數","勞僱型學生兼任助理人數"],["114","0001",raw,"7"]]);
 var result=importer.Import(new(File("NULL"),"sheet",true,"json"));Assert.Equal(!fail,result.Success);var warning=Assert.Single(result.Warnings);Assert.Equal("NULL",warning.RawValue);Assert.Equal(0,warning.ReplacementValue);Assert.Equal(4,warning.OriginalValues.Count);Assert.Equal(2,warning.SourceRowNumber);Assert.Single(p.Plan!.Warnings);Assert.Contains("NULL",JsonSerializer.Serialize(result));
 p.Fail=false;var clean=importer.Import(new(File("0"),"sheet",true,"json"));Assert.True(clean.Success);Assert.Empty(clean.Warnings);Assert.Empty(p.Plan!.Warnings);
 }
 [Theory][InlineData(false)][InlineData(true)]
 public void Student19_warning_survives_commit_failure_and_does_not_leak(bool fail) {
 var p=new P19{Fail=fail};var importer=MoePartTimeStudentAssistantAvgSalaryImporter.CreateDefault(p,new Resolver());
 string File(string raw)=>TestWorkbookFactory.CreateWorkbook("高教-zero-"+Guid.NewGuid()+".xlsx","sheet",[MoePartTimeStudentAssistantAvgSalaryHeaderMapBuilder.LegacyHeaders.ToArray(),["114","公立","一般大學","0001","校","10個月",raw,"1","2","3","4","5","6","7","8","9","10","11"]]);
 var result=importer.Import(new(File("NULL"),"sheet",true,"json"));Assert.Equal(!fail,result.Success);var warning=Assert.Single(result.Warnings);Assert.Equal("NULL",warning.RawValue);Assert.Equal(18,warning.Headers.Count);Assert.Equal(18,warning.OriginalValues.Count);Assert.Single(p.Plan!.Warnings);Assert.Contains("NULL",JsonSerializer.Serialize(p.Plan));
 p.Fail=false;var clean=importer.Import(new(File("0"),"sheet",true,"json"));Assert.True(clean.Success);Assert.Empty(clean.Warnings);Assert.Empty(p.Plan!.Warnings);
 }
}
