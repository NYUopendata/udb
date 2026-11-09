using System.Collections.Immutable;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Research;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.ResearchImport.Cooperative.Tests;
public sealed class CooperativeBehaviorTests
{
 [Fact]
 public void Current_source_does_not_invent_missing_school_or_legacy_year()
 {var s=Source() with {SupplementMissingUniversities=false,Universities=[School(),School("0002",key:"U0002")]};var company=Assert.Single(Rules(s).Companies);Assert.Equal(111,company.Year);Assert.False(company.IsZeroFill);}
 internal static readonly string[] Headers=["年度","學校代碼","學校名稱","合作企業新事業部門總數","合作企業新事業部門回饋學校之總金額","專任教師兼職","專任教師借調","在學學生","畢業學生"];
 internal static AccountingSeedPipelineContext Context()=>new(new ImportRequest("fixture.xlsx",null,true,"json",null));
 internal static SpinOutUniversity School(string id="0001",string? system="一般大學",bool old=false,string? state="CURRENT",string key="U0001")=>new(id,key,"測試大學",system,"公立",old,state);
 internal static SpinOutSource Source()=>new("/fixtures/高教/研7.學校合作企業新事業部門.xlsx",[..Headers],[new(2,["111","0001","測試大學","2","6.70","0","1","2","3"])],[School()]);
 internal static T Success<T>(ErrorCollection<T> r){Assert.False(r.IsError,string.Join(';',r.Errors.Select(e=>e.Code+":"+e.Description)));return r.Value;}
 internal static CooperativeRuled Rules(SpinOutSource s)=>Success(new CooperativeApplyBusinessRulesStage(Context(),new()).Execute(new(s)));
 internal static SpinOutSource Cell(int index,string value){var s=Source();return s with {Rows=[s.Rows[0] with {Cells=s.Rows[0].Cells.SetItem(index,value)}]};}
 [Fact,Trait("BDD","G01")]
 public void Source_company_produces_one_parent_four_ordered_children_with_exact_money()
 {
  var s=Success(new CooperativeShapeTargetStage(Context()).Execute(Rules(Source())));var m=Assert.Single(s.Main);
  Assert.Equal("111-MOE-r6-0001-2",m.Id);Assert.Equal(2,m.Count);Assert.Equal(6.70m,m.FeedbackFund);
  Assert.Equal(new[]{"part-time","secondment","undergraduate","graduate"},s.Employees.Select(e=>e.Employees));Assert.Equal(new[]{0,1,2,3},s.Employees.Select(e=>e.Count));Assert.All(s.Employees,e=>Assert.Equal(m.Id,e.InfoId));
 }
 [Fact,Trait("BDD","G02")]
 public void Missing_school_is_zero_filled_fixed113_while_existing111_is_not_duplicated()
 {
  var s=Source();s=s with {Universities=[School(),School("0002",key:"U0002")]};var r=Rules(s);
  Assert.Equal(2,r.Companies.Length);Assert.Equal(111,r.Companies[0].Year);var z=r.Companies[1];Assert.Equal(113,z.Year);Assert.True(z.IsZeroFill);Assert.Equal(0,z.Count);Assert.Equal(0,z.FeedbackFund);Assert.All(z.EmployeeCounts,c=>Assert.Equal(0,c));
 }
 [Theory,Trait("BDD","G03")]
 [InlineData("高教","一般大學",true)][InlineData("高教","技專校院",false)][InlineData("高教",null,true)]
 [InlineData("技專","技專校院",true)][InlineData("技專","一般大學",false)][InlineData("教育部","技專校院",true)]
 public void Only_matching_education_system_missing_cohort_is_filled(string token,string? system,bool expected)
 {var s=Source();s=s with {OriginalPath=$"/{token}/研7.學校合作企業新事業部門.xlsx",Universities=[School(),School("0002",system,key:"U0002")]};Assert.Equal(expected,Rules(s).Companies.Any(c=>c.UniversityId=="0002"));}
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
 {var r=new CooperativeApplyBusinessRulesStage(Context(),new()).Execute(new(Source() with {Universities=[]}));Assert.True(r.IsError);Assert.Contains(r.Errors,e=>e.Code=="UniversityNotFound");}
 [Theory,Trait("BDD","G07")]
 [InlineData("")][InlineData("bad")][InlineData("1.5")][InlineData("2147483648")][InlineData("1,000")]
 public void Invalid_count_preserves_legacy_zero_and_emits_located_warning(string raw)
 {var r=Rules(Cell(3,raw));Assert.Equal(0,r.Companies[0].Count);var w=Assert.Single(r.Warnings);Assert.Equal("InvalidCountZeroed",w.Code);Assert.Equal(2,w.SourceRow);Assert.Equal("合作企業新事業部門總數",w.Field);Assert.Equal(raw,w.RawValue);}
 [Theory,Trait("BDD","G07")]
 [InlineData(3,"NegativeCount")][InlineData(4,"NegativeMoney")][InlineData(5,"NegativeCount")]
 public void Negative_value_is_retained_and_warned_per_cell(int index,string code)
 {var r=Rules(Cell(index,"-2"));Assert.Equal(code,Assert.Single(r.Warnings).Code);var p=r.Companies[0];Assert.Equal(-2m,index==3?p.Count:index==4?p.FeedbackFund:p.EmployeeCounts[0]);}
 [Theory,Trait("BDD","G08")]
 [InlineData("9999999999999.99")][InlineData("-9999999999999.99")][InlineData("0.0100")]
 public void Representable_decimal_is_preserved(string raw)
 {var ruled=Rules(Cell(4,raw));var shaped=Success(new CooperativeShapeTargetStage(Context()).Execute(ruled));var p=Success(new CooperativePrepareWriteStage(Context(),()=>new(2026,10,5,1,2,3)).Execute(shaped));Assert.Equal(decimal.Parse(raw,System.Globalization.CultureInfo.InvariantCulture),p.Main[0].feedback_fund);}
 [Theory,Trait("BDD","G08")]
 [InlineData("10000000000000")][InlineData("0.001")][InlineData("-0.001")]
 public void Decimal_overflow_or_nonzero_third_place_is_rejected_before_persistence(string raw)
 {var r=new CooperativeApplyBusinessRulesStage(Context(),new()).Execute(new(Cell(4,raw)));if(r.IsError){Assert.Contains(r.Errors,e=>e.Code=="MoneyPrecisionExceeded");return;}var s=Success(new CooperativeShapeTargetStage(Context()).Execute(r.Value));var p=new CooperativePrepareWriteStage(Context(),()=>DateTime.Now).Execute(s);Assert.True(p.IsError);Assert.Contains(p.Errors,e=>e.Code=="MoneyPrecisionExceeded");}
 [Fact]
 public void Research6_headers_are_rejected_and_research6_rejects_research7()
 {var s=Source();Assert.True(new SpinOutValidateStage(Context()).Execute(s).IsError);var extra=s with {Headers=s.Headers.Add("衍生企業資本額組成之學校資源投入總金額")};Assert.True(new CooperativeValidateStage(Context()).Execute(extra).IsError);}
 [Fact]
 public void Original_spinout_filename_is_rejected_to_keep_zero_fill_category_unambiguous()
 {var s=Source() with {OriginalPath="/高教/衍生企業.xlsx"};var r=new CooperativeValidateStage(Context()).Execute(s);Assert.True(r.IsError);Assert.Contains(r.Errors,e=>e.Code=="UnsupportedCategory");}
 [Theory,Trait("BDD","G14")]
 [InlineData(true)][InlineData(false)]
 public void Duplicate_or_missing_header_is_rejected(bool duplicate)
 {var s=Source();s=s with {Headers=duplicate?s.Headers.SetItem(1,s.Headers[0]):s.Headers.RemoveAt(1)};Assert.True(new CooperativeValidateStage(Context()).Execute(s).IsError);}
 [Fact,Trait("BDD","G01")]
 public void Reordered_headers_bind_by_name()
 {var s=Source();s=s with {Headers=s.Headers.Reverse().ToImmutableArray(),Rows=[s.Rows[0] with {Cells=s.Rows[0].Cells.Reverse().ToImmutableArray()}]};Assert.Equal(6.70m,Rules(Success(new CooperativeValidateStage(Context()).Execute(s)).Source).Companies[0].FeedbackFund);}
 [Fact]
 public void Prepared_main_and_employee_audit_share_clock_and_exact_erd_column_names()
 {var s=Success(new CooperativeShapeTargetStage(Context()).Execute(Rules(Source())));var p=Success(new CooperativePrepareWriteStage(Context(),()=>new(2026,10,5,1,2,3)).Execute(s));Assert.Equal("2026/10/05 01:02:03",p.Main[0].trx_date);Assert.Equal("Robot",p.Main[0].trx_user);Assert.Equal(2,p.Main[0].category);Assert.Equal(0,p.Main[0].investment);Assert.All(p.Employees,e=>Assert.Equal(p.Main[0].trx_date,e.trx_date));using var a=SpinOutDataTable.CreateMain(p.Main);using var b=SpinOutDataTable.CreateEmployees(p.Employees);Assert.Equal(14,a.Columns.Count);Assert.Equal(9,b.Columns.Count);Assert.Equal(typeof(decimal),a.Columns["investment"]!.DataType);Assert.Equal(20,a.Columns["id"]!.MaxLength);Assert.Equal(25,b.Columns["info_id"]!.MaxLength);Assert.All(a.Columns.Cast<System.Data.DataColumn>(),c=>Assert.False(c.AllowDBNull));Assert.All(b.Columns.Cast<System.Data.DataColumn>(),c=>Assert.False(c.AllowDBNull));}
 [Fact,Trait("BDD","G14")]
 public void Wrong_row_width_is_rejected_before_business_rules()
 {var s=Source();s=s with {Rows=[s.Rows[0] with {Cells=s.Rows[0].Cells.RemoveAt(8)}]};var r=new CooperativeValidateStage(Context()).Execute(s);Assert.True(r.IsError);Assert.Contains(r.Errors,e=>e.Code=="InvalidRowWidth");}
 [Fact]
 public void Seven_stage_contract_uses_seed_stage_interfaces()
 {Assert.Contains(typeof(CooperativeShapeTargetStage).GetInterfaces(),i=>i.Name.StartsWith("IShapeTargetStage"));}

 [Fact]
 public void Zero_fill_resolves_first_snapshot_id_even_if_later_duplicate_matches_cohort()
 {var s=Source() with {OriginalPath="/技專/研7.xlsx",Universities=[School(),School("0002",system:"一般大學",key:"FIRST"),School("0002",system:"技專校院",key:"SECOND")]};Assert.Equal("FIRST",Rules(s).Companies.Single(c=>c.IsZeroFill).UniversityKey);}
 [Theory]
 [InlineData("-1")][InlineData("bad")][InlineData("2147483648")][InlineData("1.0")]
 public void Invalid_year_is_rejected_before_write(string year)
 {var r=new CooperativeApplyBusinessRulesStage(Context(),new()).Execute(new(Cell(0,year)));Assert.True(r.IsError);Assert.Contains(r.Errors,e=>e.Code=="InvalidYear");}
 [Theory]
 [InlineData("bad")][InlineData("")][InlineData("1e2")]
 public void Invalid_money_is_rejected_before_write(string money)
 {var r=new CooperativeApplyBusinessRulesStage(Context(),new()).Execute(new(Cell(4,money)));Assert.True(r.IsError);Assert.Contains(r.Errors,e=>e.Code=="InvalidMoney");}
 [Fact]
 public void Warning_retains_every_cell_location_and_original_value()
 {var s=Source();s=s with {Rows=[s.Rows[0] with {Cells=["111","0001","測試大學","bad","-1","-2","bad","3","4"]}]};var r=Rules(s);Assert.Equal(4,r.Warnings.Length);Assert.All(r.Warnings,w=>{Assert.Equal(2,w.SourceRow);Assert.Equal(111,w.Year);Assert.Equal("0001",w.UniversityCode);});Assert.Equal(new[]{"合作企業新事業部門總數","合作企業新事業部門回饋學校之總金額","專任教師兼職","專任教師借調"},r.Warnings.Select(w=>w.Field));}
 [Theory]
 [InlineData("1234567890123","TextCapacityExceeded")][InlineData("😀","UnrepresentableText")]
 public void Target_key_capacity_is_checked_before_commit(string key,string code)
 {var s=Success(new CooperativeShapeTargetStage(Context()).Execute(Rules(Source() with {Universities=[School(key:key)]})));var r=new CooperativePrepareWriteStage(Context(),()=>DateTime.Now).Execute(s);Assert.True(r.IsError);Assert.Contains(r.Errors,e=>e.Code==code);}
 [Fact]
 public void One_clock_value_is_shared_by_every_parent_and_child()
 {var calls=0;var s=Source();s=s with {Rows=s.Rows.Add(s.Rows[0])};var shaped=Success(new CooperativeShapeTargetStage(Context()).Execute(Rules(s)));var plan=Success(new CooperativePrepareWriteStage(Context(),()=>new DateTime(2026,10,5).AddSeconds(++calls)).Execute(shaped));Assert.Equal(1,calls);Assert.All(plan.Main,x=>Assert.Equal(plan.Main[0].trx_date,x.trx_date));Assert.All(plan.Employees,x=>Assert.Equal(plan.Main[0].trx_date,x.trx_date));}
}
