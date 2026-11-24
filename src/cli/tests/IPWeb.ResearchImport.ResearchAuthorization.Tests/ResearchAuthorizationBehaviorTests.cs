using System.Collections.Immutable;
using System.Globalization;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Research;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.ResearchImport.ResearchAuthorization.Tests;
public sealed class ResearchAuthorizationBehaviorTests
{
 internal static readonly string[] Headers=["年度","學校代碼","學校名稱","代表單位","中華民國有實體審查專利公告數","中華民國有實體審查新品種數","美國專利公告數","其他國家有實體審查專利公告數","其他國家有實體審查新品種數","已授權專利公告數","已授權新品種數"];
 internal static AccountingSeedPipelineContext Context()=>new(new ImportRequest("fixture.xlsx",null,true,"json",null));
 internal static ResearchAuthorizationUniversity School(string id="0001",string key="U0001")=>new(id,key,"測試大學");
 internal static ResearchAuthorizationSource Source()=>new("/fixtures/高教/11410/第三次/研3.xlsx",[..Headers],[new(2,[..new[]{"113","0001","測試大學","代表單位甲","1","2","3","4","5","6","7"}.Select(x=>new ResearchAuthorizationCell(x))])],[School()]);
 internal static ResearchAuthorizationSource Cell(int index,string value,bool numeric=false){var s=Source();return s with {Rows=[s.Rows[0] with {Cells=s.Rows[0].Cells.SetItem(index,new(value,numeric))}]};}
 internal static T Success<T>(ErrorCollection<T> r){Assert.False(r.IsError,string.Join(';',r.Errors.Select(e=>e.Code+":"+e.Description)));return r.Value;}
 internal static ResearchAuthorizationRuled Rules(ResearchAuthorizationSource s)=>Success(new ResearchAuthorizationApplyBusinessRulesStage(Context(),new()).Execute(new(s)));
 [Fact,Trait("BDD","B01")]
 public void One_source_row_expands_seven_ordered_facts()
 {var r=Success(new ResearchAuthorizationShapeTargetStage(Context()).Execute(Rules(Source())));Assert.Equal(new[]{"ROC/PATENT","ROC/NEW_ITEM","US/PATENT","OTHER/PATENT","OTHER/NEW_ITEM","AUTHORISED/PATENT","AUTHORISED/NEW_ITEM"},r.Rows.Select(x=>x.Investigate+"/"+x.Type));Assert.Equal(Enumerable.Range(1,7),r.Rows.Select(x=>x.Count));Assert.All(r.Rows,x=>{Assert.Equal(113,x.Year);Assert.Equal("代表單位甲",x.RepresentativeUnit);});}
 [Theory,Trait("BDD","B08")]
 [InlineData("-2147483648",false,int.MinValue)][InlineData("2147483647",false,int.MaxValue)][InlineData("-1",false,-1)][InlineData("0",false,0)]
 [InlineData("1.0",true,1)][InlineData("1e2",true,100)][InlineData("-2147483648.0",true,int.MinValue)][InlineData("2147483647.0",true,int.MaxValue)][InlineData("-1e0",true,-1)]
 public void Legal_signed_count_is_exactly_retained(string raw,bool numeric,int expected)=>Assert.Equal(expected,Rules(Cell(4,raw,numeric)).Rows[0].Counts[0]);
 [Theory,Trait("BDD","B09")]
 [InlineData("",false)][InlineData(" ",false)][InlineData(" 1.0 ",false)][InlineData("1e2",false)][InlineData("bad",false)][InlineData("2147483648",false)][InlineData("-2147483649",false)][InlineData("1,000",false)]
 [InlineData("1.0000000000000001",true)][InlineData("-1.0000000000000001",true)][InlineData("2147483647.0000001",true)][InlineData("-2147483648.0000001",true)][InlineData("0.00000000000000000000000000001",true)][InlineData("2147483648",true)][InlineData("-2147483649",true)][InlineData("1e99",true)][InlineData("1e-99",true)]
 public void Invalid_count_rejects_batch_with_structured_original_cell(string raw,bool numeric)
 {var d=new ResearchAuthorizationDiagnosticState();var s=Cell(4,raw,numeric);var r=new ResearchAuthorizationApplyBusinessRulesStage(Context(),d).Execute(new(s));Assert.True(r.IsError);Assert.Contains(r.Errors,e=>e.Code=="InvalidCount");var e=Assert.Single(d.Issues);Assert.Equal(s.OriginalPath,e.SourceFile);Assert.Equal(2,e.SourceRow);Assert.Equal(5,e.SourceColumn);Assert.Equal(Headers[4],e.Field);Assert.Equal(raw,e.RawValue);}
 [Fact,Trait("BDD","B02")]
 public void All_zero_counts_still_expand_all_seven_facts()
 {var s=Source();s=s with {Rows=[s.Rows[0] with {Cells=[..s.Rows[0].Cells.Take(4),..Enumerable.Repeat(new ResearchAuthorizationCell("0"),7)]}]};var r=Success(new ResearchAuthorizationShapeTargetStage(Context()).Execute(Rules(s)));Assert.Equal(7,r.Rows.Length);Assert.All(r.Rows,x=>Assert.Equal(0,x.Count));}
 [Theory,Trait("BDD","B03")]
 [InlineData("unit")][InlineData("year")][InlineData("duplicate")]
 public void Source_rows_are_never_grouped_or_deduplicated(string variation)
 {var s=Source();var cells=s.Rows[0].Cells;if(variation=="unit")cells=cells.SetItem(3,new("單位乙"));if(variation=="year")cells=cells.SetItem(0,new("112"));s=s with {Rows=s.Rows.Add(new(3,cells))};var r=Success(new ResearchAuthorizationShapeTargetStage(Context()).Execute(Rules(s)));Assert.Equal(14,r.Rows.Length);Assert.Equal(variation=="unit"?"單位乙":"代表單位甲",r.Rows[7].RepresentativeUnit);Assert.Equal(variation=="year"?112:113,r.Rows[7].Year);}
 [Theory,Trait("BDD","B07")]
 [InlineData("高教","HEDB")][InlineData("技專","TVEDB")][InlineData("統計處","STAT")][InlineData("高教/技專/統計處","STAT")][InlineData("none","")]
 public void Source_token_is_last_matching_original_path(string path,string expected)
 {
  // 2026-11-24 契約 shared.data_source_resolution：判斷不出來源時拒絕，不回傳空字串。
  if(expected==""){var r=new ResearchAuthorizationApplyBusinessRulesStage(Context(),new()).Execute(new(Source() with {OriginalPath=path}));Assert.True(r.IsError);Assert.Contains(r.Errors,e=>(e.Code+" "+e.Description).Contains("DataSourceUnresolved",StringComparison.Ordinal)||e.Description.Contains("無法判斷資料來源",StringComparison.Ordinal));return;}
  Assert.Equal(expected,Rules(Source() with {OriginalPath=path}).DataSource);
 }
 [Fact,Trait("BDD","B12")]
 public void Missing_school_persists_dash_without_skipping()=>Assert.Equal("-",Assert.Single(Rules(Source() with {Universities=[]}).Rows).UniversityKey);
 [Theory,Trait("BDD","B14")]
 [InlineData("0001","0001","KEY")][InlineData("1","0001","-")][InlineData("1r02","1R02","KEY")][InlineData(" 0001 ","0001","KEY")]
 public void School_id_is_not_numeric_padded_and_matches_legacy_case_insensitive_snapshot(string sourceId,string snapshotId,string expected)
 {var s=Cell(1,sourceId) with {Universities=[School(snapshotId,"KEY")]};Assert.Equal(expected,Rules(s).Rows[0].UniversityKey);}
 [Fact,Trait("BDD","B15")]
 public void Duplicate_school_ids_take_first_snapshot_key()=>Assert.Equal("FIRST",Rules(Source() with {Universities=[School(key:"FIRST"),School(key:"SECOND")]}).Rows[0].UniversityKey);
 [Fact,Trait("BDD","B16")]
 public void Reordered_headers_bind_by_name()
 {var s=Source();s=s with {Headers=s.Headers.Reverse().ToImmutableArray(),Rows=[s.Rows[0] with {Cells=s.Rows[0].Cells.Reverse().ToImmutableArray()}]};var v=Success(new ResearchAuthorizationValidateStage(Context()).Execute(s));Assert.Equal(Enumerable.Range(1,7),Rules(v.Source).Rows[0].Counts);}
 [Theory,Trait("BDD","B18")]
 [InlineData("missing")][InlineData("duplicate")][InlineData("unknown")][InlineData("width")][InlineData("empty")]
 public void Malformed_profile_is_rejected_before_rules(string defect)
 {var s=Source();s=defect switch{"missing"=>s with{Headers=s.Headers.RemoveAt(3)},"duplicate"=>s with{Headers=s.Headers.SetItem(3,s.Headers[0])},"unknown"=>s with{Headers=s.Headers.Add("unknown")},"width"=>s with{Rows=[s.Rows[0] with{Cells=s.Rows[0].Cells.Add(new("extra"))}]},_=>s with{Rows=[]}};Assert.True(new ResearchAuthorizationValidateStage(Context()).Execute(s).IsError);}
 [Theory,Trait("BDD","B19")]
 [InlineData("bad")][InlineData("2147483648")][InlineData("1.0")]
 public void Invalid_year_rejects_before_write(string raw)=>Assert.True(new ResearchAuthorizationApplyBusinessRulesStage(Context(),new()).Execute(new(Cell(0,raw))).IsError);
 [Fact]
 public void Snapshot_sql_has_exact_legacy_projection_without_filters()
 {Assert.Equal("SELECT UNIVERSITY_ID AS UniversityId, UNIVERSITY_KEY AS UniversityKey, UNIVERSITY_NAME AS UniversityName FROM SYS_B_UNIVERSITY",DapperResearchAuthorizationUniversityQueryService.SnapshotSql.Trim());}
 [Fact]
 public void Exact_data_model_datatable_nullable_unit_and_batch_clock_are_preserved()
 {var clockCalls=0;var s=Success(new ResearchAuthorizationShapeTargetStage(Context()).Execute(Rules(Source())));var p=Success(new ResearchAuthorizationPrepareWriteStage(Context(),()=>new DateTime(2026,10,5,1,2,3).AddSeconds(clockCalls++)).Execute(s));Assert.Equal(1,clockCalls);Assert.All(p.Rows,r=>{Assert.Equal("2026/10/05 01:02:03",r.TRX_DATE);Assert.Equal("000000000000",r.RESEARCH_AUTH_KEY);Assert.Equal(0,r.RPT_SEQ);Assert.Equal("Y",r.HAVE_DATA);Assert.Equal("N",r.ACTIVE);Assert.Equal("Robot",r.TRX_USER_KEY);});using var t=ResearchAuthorizationDataTable.Create(p.Rows);Assert.Equal(15,t.Columns.Count);Assert.Equal(typeof(int),t.Columns["COUNT"]!.DataType);Assert.True(t.Columns["REPRESENTATIVE_UNIT"]!.AllowDBNull);Assert.Equal(100,t.Columns["REPRESENTATIVE_UNIT"]!.MaxLength);Assert.Equal(new[]{"RPT_SEQ","RESEARCH_AUTH_KEY","RESEARCH_AUTH_SERIAL_KEY","DATA_SOURCE","YEAR","UNIVERSITY_KEY","INVESTIGATE","TYPE","COUNT","HAVE_DATA","ACTIVE","TRX_DATE","TRX_USER_KEY","TRX_USER_SERIAL_KEY","REPRESENTATIVE_UNIT"},t.Columns.Cast<System.Data.DataColumn>().Select(x=>x.ColumnName));}
 [Theory]
 [InlineData("oversize","TextCapacityExceeded")][InlineData("unicode","UnrepresentableText")]
 public void Unrepresentable_unit_fails_before_commit(string kind,string error)
 {var source=Cell(3,kind=="oversize"?new string('中',51):"😀");var s=Success(new ResearchAuthorizationShapeTargetStage(Context()).Execute(Rules(source)));var r=new ResearchAuthorizationPrepareWriteStage(Context(),()=>DateTime.Now).Execute(s);Assert.True(r.IsError);Assert.Contains(r.Errors,x=>x.Code==error);}
 [Fact]
 public void Seven_stage_definition_uses_seed_interfaces()=>Assert.Contains(typeof(ResearchAuthorizationShapeTargetStage).GetInterfaces(),i=>i.Name.StartsWith("IShapeTargetStage"));
}
