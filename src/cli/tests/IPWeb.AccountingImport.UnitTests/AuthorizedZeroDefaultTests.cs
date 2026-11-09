using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.ReportImport.Cli.Teacher;
using IPWeb.ReportImport.Cli.Research;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.AccountingImport.Contracts.Research;
using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.UnitTests;
public class AuthorizedZeroDefaultTests
{
 sealed class Resolver:IUniversityKeyResolver { public string Mode=>"test"; public string Resolve(string code,int row)=>"U0001"; }
 [Theory][InlineData("")][InlineData("NULL")][InlineData("abc")][InlineData("2147483648")]
 public void Student17_failed_count_becomes_zero(string raw) {
 var s=new MoePartTimeStudentAssistantSourceWorkbook("/高教/input.xlsx","sheet",["學年度","學校代碼","獎助生人數","勞僱型學生兼任助理人數"],[new(2,["114","0001",raw,"7"])],"flat");
 var r=new MoePartTimeStudentAssistantApplyBusinessRulesStage(new Resolver()).Execute(new MoePartTimeStudentAssistantValidateStage().Execute(s));Assert.Equal(0,Assert.Single(r.Rows).AwardCount);Assert.Equal(7,r.Rows[0].LaborCount); }
 [Theory][InlineData("")][InlineData("NULL")][InlineData("abc")][InlineData("2147483648")]
 public void Student19_failed_count_becomes_zero(string raw) {
 var cells=new[]{"114","公立","一般大學","0001","校","10個月",raw,"1","2","3","4","5","6","7","8","9","10","11"};
 var s=new MoePartTimeStudentAssistantAvgSalarySourceWorkbook("/高教/input.xlsx","sheet",MoePartTimeStudentAssistantAvgSalaryHeaderMapBuilder.LegacyHeaders,[new(2,cells)],"flat");
 var r=new MoePartTimeStudentAssistantAvgSalaryApplyBusinessRulesStage(new Resolver()).Execute(new MoePartTimeStudentAssistantAvgSalaryValidateStage().Execute(s));Assert.Equal(0,Assert.Single(r.Rows).Counts[MoePartTimeStudentAssistantAvgSalaryField.AwardBelow3000Count]); }
 [Theory][InlineData("")][InlineData("NULL")][InlineData("abc")][InlineData("2147483648")]
 public void Teacher8_failed_count_becomes_zero(string raw) {
 var r=new TeacherEmploymentCounselorContractBoundary().ProcessRows([new(2,"HEDB","114","1","0001","校","Full","Y",raw,"7")],true);
 Assert.Equal("ready",Assert.Single(r).Status);Assert.Equal(0,r[0].Target!.Counselor);Assert.Equal(7,r[0].Target!.EmploymentCounselor);Assert.Contains("0",r[0].錯誤原因); }
 [Theory][InlineData("")][InlineData("NULL")][InlineData("abc")][InlineData("999999999999999999999999999999999999")]
 public void Research6_failed_money_becomes_zero(string raw) {
 var h=new[]{"年度","學校代碼","學校名稱","衍生企業數","衍生企業資本額組成之學校資源投入總金額","衍生企業回饋學校之總金額","專任教師兼職","專任教師借調","在學學生","畢業學生"};
 var s=new SpinOutSource("/高教/input.xlsx",[..h],[new(2,["114","0001","校","1",raw,"7","0","0","0","0"])],[new("0001","U0001","校","一般大學","公立",false,"CURRENT")],false);
 var c=new AccountingSeedPipelineContext(new ImportRequest("input.xlsx",null,true,"json",null));var v=new SpinOutValidateStage(c).Execute(s);Assert.False(v.IsError);var r=new SpinOutApplyBusinessRulesStage(c,new()).Execute(v.Value);Assert.False(r.IsError);Assert.Equal(0,r.Value.Companies[0].Investment);Assert.Single(r.Value.Warnings); }
 [Fact] public void Negative_counts_remain_errors_and_other_sources_do_not_gain_defaults() {
 foreach(var (path,value) in new[]{("/高教/a.xlsx","-1"),("/技專/a.xlsx","NULL")}) {
 var source=new MoePartTimeStudentAssistantSourceWorkbook(path,"sheet",["學年度","學校代碼","獎助生人數","勞僱型學生兼任助理人數"],[new(2,["114","0001",value,"7"])],"flat");
 Assert.Throws<MoePartTimeStudentAssistantImportException>(()=>new MoePartTimeStudentAssistantApplyBusinessRulesStage(new Resolver()).Execute(new MoePartTimeStudentAssistantValidateStage().Execute(source))); }
 var boundary=new TeacherEmploymentCounselorContractBoundary();
 Assert.Equal("rejected",Assert.Single(boundary.ProcessRows([new(2,"HEDB","114","1","0001","校","Full","Y","-1","7")],true)).Status);
 Assert.Equal("rejected",Assert.Single(boundary.ProcessRows([new(2,"TVEDB","114","1","0001","校","專任","是","NULL","7")],true)).Status);
 }
 [Theory][InlineData(false)][InlineData(true)]
 public void Research6_current_school_uses_unique_non_old_key(bool ambiguous) {
 var h=new[]{"年度","學校代碼","學校名稱","衍生企業數","衍生企業資本額組成之學校資源投入總金額","衍生企業回饋學校之總金額","專任教師兼職","專任教師借調","在學學生","畢業學生"};
 var schools=new List<SpinOutUniversity>{new("0007","0000000A4983","陽明交通","一般大學","公立",true,"CURRENT"),new("0007","00001820B2E6","陽明交通","一般大學","公立",false,"CURRENT")};
 if(ambiguous)schools.Add(new("0007","00001820B2E7","陽明交通","一般大學","公立",false,"CURRENT"));
 var source=new SpinOutSource("/高教/input.xlsx",[..h],[new(2,["114","0007","陽明交通","1","0","0","0","0","0","0"])],[..schools],false);
 var context=new AccountingSeedPipelineContext(new ImportRequest("input.xlsx",null,true,"json",null));
 var result=new SpinOutApplyBusinessRulesStage(context,new()).Execute(new(source));
 if(ambiguous){Assert.True(result.IsError);Assert.Contains(result.Errors,x=>x.Code=="UniversityLookupNotUnique");}
 else {Assert.False(result.IsError);Assert.Equal("00001820B2E6",Assert.Single(result.Value.Companies).UniversityKey);}
 }
 [Fact] public void Rejected_teacher_row_retains_prior_zero_warning() {
 var row=Assert.Single(new TeacherEmploymentCounselorContractBoundary().ProcessRows([new(2,"HEDB","114","1","0001","校","invalid","Y","NULL","7")],true));
 Assert.Equal("rejected",row.Status);Assert.Contains("NULL",row.錯誤原因);Assert.Contains("補0",row.錯誤原因);Assert.Contains("專兼任",row.錯誤原因);
 }
 [Theory][InlineData(true)][InlineData(false)] public void Research6_without_current_key_rejects_only_current_profile(bool current) {
 var h=new[]{"年度","學校代碼","學校名稱","衍生企業數","衍生企業資本額組成之學校資源投入總金額","衍生企業回饋學校之總金額","專任教師兼職","專任教師借調","在學學生","畢業學生"};
 var source=new SpinOutSource("/高教/input.xlsx",[..h],[new(2,["114","0007","校","1","0","0","0","0","0","0"])],[new("0007","old-key","校","一般大學","公立",true,"CURRENT")],!current);
 var context=new AccountingSeedPipelineContext(new ImportRequest("input.xlsx",null,true,"json",null));var result=new SpinOutApplyBusinessRulesStage(context,new()).Execute(new(source));
 Assert.Equal(current,result.IsError);if(current)Assert.Contains(result.Errors,x=>x.Code=="UniversityNotFound");else Assert.Equal("old-key",result.Value.Companies[0].UniversityKey);
 }
}
