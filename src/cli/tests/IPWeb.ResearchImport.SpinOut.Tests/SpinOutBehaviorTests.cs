using System.Collections.Immutable;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Research;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.ResearchImport.SpinOut.Tests;
public sealed class SpinOutBehaviorTests
{
 [Fact]
 public void Current_source_does_not_invent_missing_school_or_legacy_year()
 {var s=Source() with {SupplementMissingUniversities=false,Universities=[School(),School("0002",key:"U0002")]};var company=Assert.Single(Rules(s).Companies);Assert.Equal(111,company.Year);Assert.False(company.IsZeroFill);}
 internal static readonly string[] Headers=["年度","學校代碼","學校名稱","衍生企業數","衍生企業資本額組成之學校資源投入總金額","衍生企業回饋學校之總金額","專任教師兼職","專任教師借調","在學學生","畢業學生"];
 internal static AccountingSeedPipelineContext Context()=>new(new ImportRequest("fixture.xlsx",null,true,"json",null));
 internal static SpinOutUniversity School(string id="0001",string? system="一般大學",bool old=false,string? state="CURRENT",string key="U0001")=>new(id,key,"測試大學",system,"公立",old,state);
 internal static SpinOutSource Source()=>new("/fixtures/高教/研6.學校衍生企業.xlsx",[..Headers],[new(2,["111","0001","測試大學","2","123.45","6.70","0","1","2","3"])],[School()]);
 internal static T Success<T>(ErrorCollection<T> r){Assert.False(r.IsError,string.Join(';',r.Errors.Select(e=>e.Code+":"+e.Description)));return r.Value;}
 internal static SpinOutRuled Rules(SpinOutSource s)=>Success(new SpinOutApplyBusinessRulesStage(Context(),new()).Execute(new(s)));
 internal static SpinOutSource Cell(int index,string value){var s=Source();return s with {Rows=[s.Rows[0] with {Cells=s.Rows[0].Cells.SetItem(index,value)}]};}
 [Fact,Trait("BDD","G01")]
 public void Source_company_produces_one_parent_four_ordered_children_with_exact_money()
 {
  var s=Success(new SpinOutShapeTargetStage(Context()).Execute(Rules(Source())));var m=Assert.Single(s.Main);
  Assert.Equal("111-MOE-r6-0001-1",m.Id);Assert.Equal(2,m.Count);Assert.Equal(123.45m,m.Investment);Assert.Equal(6.70m,m.FeedbackFund);
  Assert.Equal(new[]{"part-time","secondment","undergraduate","graduate"},s.Employees.Select(e=>e.Employees));Assert.Equal(new[]{0,1,2,3},s.Employees.Select(e=>e.Count));Assert.All(s.Employees,e=>Assert.Equal(m.Id,e.InfoId));
 }
 [Fact,Trait("BDD","G02")]
 public void Missing_school_is_zero_filled_fixed113_while_existing111_is_not_duplicated()
 {
  var s=Source();s=s with {Universities=[School(),School("0002",key:"U0002")]};var r=Rules(s);
  Assert.Equal(2,r.Companies.Length);Assert.Equal(111,r.Companies[0].Year);var z=r.Companies[1];Assert.Equal(113,z.Year);Assert.True(z.IsZeroFill);Assert.Equal(0,z.Count);Assert.Equal(0,z.Investment);Assert.Equal(0,z.FeedbackFund);Assert.All(z.EmployeeCounts,c=>Assert.Equal(0,c));
 }
 [Theory,Trait("BDD","G03")]
 [InlineData("高教","一般大學",true)][InlineData("高教","技專校院",false)][InlineData("高教",null,true)]
 [InlineData("技專","技專校院",true)][InlineData("技專","一般大學",false)][InlineData("教育部","技專校院",true)]
 public void Only_matching_education_system_missing_cohort_is_filled(string token,string? system,bool expected)
 {var s=Source();s=s with {OriginalPath=$"/{token}/研6.學校衍生企業.xlsx",Universities=[School(),School("0002",system,key:"U0002")]};Assert.Equal(expected,Rules(s).Companies.Any(c=>c.UniversityId=="0002"));}
 [Theory,Trait("BDD","G03")]
 [InlineData("教育部","MOE")][InlineData("高教","HEDB")][InlineData("技專","TVEDB")][InlineData("統計處","STAT")][InlineData("會計處","ACCOUNTING")][InlineData("none","MOE")][InlineData("高教/技專/統計處/會計處","ACCOUNTING")][InlineData("校庫/第一次/研6.教育部學校衍生企業","MOE")]
 public void Data_source_is_last_matching_original_path_token(string path,string expected)=>Assert.Equal(expected,Rules(Source() with {OriginalPath=path}).DataSource);
 [Fact,Trait("BDD","G04")]
 public void Old_noncurrent_first_snapshot_school_is_used_without_new_filters()
 {var s=Source() with {Universities=[School(old:true,state:"CLOSED",key:"OLD"),School(key:"NEW")]};Assert.Equal("OLD",Assert.Single(Rules(s).Companies).UniversityKey);}
 [Fact,Trait("BDD","G05")]
 public void Duplicate_snapshot_is_filled_once_but_duplicate_source_rows_are_preserved()
 {var s=Source();s=s with {Rows=s.Rows.Add(s.Rows[0] with {RowNumber=3}),Universities=[School(),School("0002"),School("0002")]};var r=Rules(s);Assert.Equal(3,r.Companies.Length);Assert.Equal(1,r.Companies.Count(c=>c.IsZeroFill));}
 [Fact,Trait("BDD","G06")]
 public void Unknown_school_fails_with_domain_error()
 {var r=new SpinOutApplyBusinessRulesStage(Context(),new()).Execute(new(Source() with {Universities=[]}));Assert.True(r.IsError);Assert.Contains(r.Errors,e=>e.Code=="UniversityNotFound");}
 [Theory,Trait("BDD","G07")]
 [InlineData("")][InlineData("bad")][InlineData("1.5")][InlineData("2147483648")][InlineData("1,000")]
 public void Invalid_count_preserves_legacy_zero_and_emits_located_warning(string raw)
 {var r=Rules(Cell(3,raw));Assert.Equal(0,r.Companies[0].Count);var w=Assert.Single(r.Warnings);Assert.Equal("InvalidCountZeroed",w.Code);Assert.Equal(2,w.SourceRow);Assert.Equal("衍生企業數",w.Field);Assert.Equal(raw,w.RawValue);}
 [Theory,Trait("BDD","G07")]
 [InlineData(3,"NegativeCount")][InlineData(4,"NegativeMoney")][InlineData(5,"NegativeMoney")][InlineData(6,"NegativeCount")]
 public void Negative_value_is_retained_and_warned_per_cell(int index,string code)
 {var r=Rules(Cell(index,"-2"));Assert.Equal(code,Assert.Single(r.Warnings).Code);var p=r.Companies[0];Assert.Equal(-2m,index==3?p.Count:index==4?p.Investment:index==5?p.FeedbackFund:p.EmployeeCounts[0]);}
 [Theory,Trait("BDD","G08")]
 [InlineData("9999999999999.99")][InlineData("-9999999999999.99")][InlineData("0.0100")]
 public void Representable_decimal_is_preserved(string raw)
 {var ruled=Rules(Cell(4,raw));var shaped=Success(new SpinOutShapeTargetStage(Context()).Execute(ruled));var p=Success(new SpinOutPrepareWriteStage(Context(),()=>new(2026,10,5,1,2,3)).Execute(shaped));Assert.Equal(decimal.Parse(raw,System.Globalization.CultureInfo.InvariantCulture),p.Main[0].investment);}
 [Theory,Trait("BDD","G08")]
 [InlineData("10000000000000")][InlineData("0.001")][InlineData("-0.001")]
 public void Decimal_overflow_or_nonzero_third_place_is_rejected_before_persistence(string raw)
 {var r=new SpinOutApplyBusinessRulesStage(Context(),new()).Execute(new(Cell(4,raw)));if(r.IsError){Assert.Contains(r.Errors,e=>e.Code=="MoneyPrecisionExceeded");return;}var s=Success(new SpinOutShapeTargetStage(Context()).Execute(r.Value));var p=new SpinOutPrepareWriteStage(Context(),()=>DateTime.Now).Execute(s);Assert.True(p.IsError);Assert.Contains(p.Errors,e=>e.Code=="MoneyPrecisionExceeded");}
 [Fact,Trait("BDD","G09")]
 public void Blank_investment_cannot_silently_become_research7()
 {var r=new SpinOutValidateStage(Context()).Execute(Cell(4,""));Assert.True(r.IsError);Assert.Contains(r.Errors,e=>e.Code=="UnsupportedCategory");}
 [Theory,Trait("BDD","G14")]
 [InlineData(true)][InlineData(false)]
 public void Duplicate_or_missing_header_is_rejected(bool duplicate)
 {var s=Source();s=s with {Headers=duplicate?s.Headers.SetItem(1,s.Headers[0]):s.Headers.RemoveAt(1)};Assert.True(new SpinOutValidateStage(Context()).Execute(s).IsError);}
 [Fact,Trait("BDD","G01")]
 public void Reordered_headers_bind_by_name()
 {var s=Source();s=s with {Headers=s.Headers.Reverse().ToImmutableArray(),Rows=[s.Rows[0] with {Cells=s.Rows[0].Cells.Reverse().ToImmutableArray()}]};Assert.Equal(123.45m,Rules(Success(new SpinOutValidateStage(Context()).Execute(s)).Source).Companies[0].Investment);}
 [Fact]
 public void Prepared_main_and_employee_audit_share_clock_and_exact_erd_column_names()
 {var s=Success(new SpinOutShapeTargetStage(Context()).Execute(Rules(Source())));var p=Success(new SpinOutPrepareWriteStage(Context(),()=>new(2026,10,5,1,2,3)).Execute(s));Assert.Equal("2026/10/05 01:02:03",p.Main[0].trx_date);Assert.Equal("Robot",p.Main[0].trx_user);Assert.Equal(1,p.Main[0].category);Assert.All(p.Employees,e=>Assert.Equal(p.Main[0].trx_date,e.trx_date));using var a=SpinOutDataTable.CreateMain(p.Main);using var b=SpinOutDataTable.CreateEmployees(p.Employees);Assert.Equal(14,a.Columns.Count);Assert.Equal(9,b.Columns.Count);Assert.Equal(typeof(decimal),a.Columns["investment"]!.DataType);Assert.Equal(20,a.Columns["id"]!.MaxLength);Assert.Equal(25,b.Columns["info_id"]!.MaxLength);Assert.All(a.Columns.Cast<System.Data.DataColumn>(),c=>Assert.False(c.AllowDBNull));Assert.All(b.Columns.Cast<System.Data.DataColumn>(),c=>Assert.False(c.AllowDBNull));}
 [Fact,Trait("BDD","G14")]
 public void Wrong_row_width_is_rejected_before_business_rules()
 {var s=Source();s=s with {Rows=[s.Rows[0] with {Cells=s.Rows[0].Cells.RemoveAt(9)}]};var r=new SpinOutValidateStage(Context()).Execute(s);Assert.True(r.IsError);Assert.Contains(r.Errors,e=>e.Code=="InvalidRowWidth");}
 [Fact]
 public void Seven_stage_contract_uses_seed_stage_interfaces()
 {Assert.Contains(typeof(SpinOutShapeTargetStage).GetInterfaces(),i=>i.Name.StartsWith("IShapeTargetStage"));}
}
