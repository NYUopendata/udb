using System.Data;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdAssistancesForStudentCorrectionTests
{
    static readonly string[] Headers = ["學年度","學期","學校代碼","助學措施類別","補助人數(次)男","補助人數(次)女","教育部補助經費(A)男","教育部補助經費(A)女","學校自籌經費(B)男","學校自籌經費(B)女"];
    static WorksheetRow Row(int n,string kind="B",string count="3",string money="100",string school="0001") => new(n,["113","1",school,kind,count,"4",money,"200","300","400"]);
    static IReadOnlyList<SirdAssistancesForStudentRuledRow> Rules(string profile,params WorksheetRow[] rows)
    { var req=new SirdAssistancesForStudentImportRequest("in.xlsx",null,profile.StartsWith("higher")?"HEDB":"TVEDB",SourceProfile:profile);var ctx=new SirdAssistancesForStudentSeedPipelineContext(req);return new SirdAssistancesForStudentApplyBusinessRulesStage(new University(),new Report(),ctx).Execute(new SirdAssistancesForStudentValidateStage().Execute(new("in.xlsx","工作表1",Headers,rows,null))); }
    [Theory][InlineData("higher-non-a")][InlineData("technical-non-a")]
    public void Detail_groups_sum_both_genders_and_money(string profile)
    {var v=Assert.Single(Rules(profile,Row(2),Row(3)));Assert.Equal((6,8,200m,400m,600m,800m),(v.Male.Count,v.Female.Count,(decimal)v.Male.MoeDollar,(decimal)v.Female.MoeDollar,(decimal)v.Male.SchoolDollar,(decimal)v.Female.SchoolDollar));}
    [Theory][InlineData("higher-non-a")][InlineData("technical-non-a")]
    public void Database_profiles_exclude_A_before_reference_lookup(string profile)
    {var rows=Rules(profile,Row(2,"A",school:"0001"),Row(3,"B"));Assert.Single(rows);Assert.Equal("B",rows[0].MeasuresKind);}
    [Theory][InlineData("higher-a")][InlineData("technical-a")]
    public void Official_profiles_reject_non_A(string profile)
    {var e=Record.Exception(()=>Rules(profile,Row(2,"B")));Assert.IsType<AccountingImportException>(e);Assert.Contains(((AccountingImportException)e!).Issues,i=>i.Code=="SourceKindMismatch");}
    [Fact]public void Accommodation_aliases_merge_into_D()
    {var rows=Rules("technical-non-a",Row(2,"校內住宿優惠"),Row(3,"住宿優惠"),Row(4,"D"));var v=Assert.Single(rows);Assert.Equal("D",v.MeasuresKind);Assert.Equal(9,v.Male.Count);}
    [Fact]public void Group_order_is_first_seen_and_gender_major()
    {var v=Rules("technical-non-a",Row(2,"E"),Row(3,"B"),Row(4,"E"));var rows=new SirdAssistancesForStudentShapeTargetStage().Execute(v);Assert.Equal(new[]{("E","Male"),("B","Male"),("E","Female"),("B","Female")},rows.Select(x=>(x.MeasuresKind,x.Gender)));}
    [Fact]public void Count_aggregate_overflow_is_rejected()
    {Assert.IsType<AccountingImportException>(Record.Exception(()=>Rules("technical-non-a",Row(2,count:"2147483647"),Row(3,count:"1"))));}
    [Fact]public void Money_aggregate_exceeds_Int32_without_overflow()
    {var v=Assert.Single(Rules("technical-non-a",Row(2,money:"2147483647"),Row(3,money:"2147483647")));Assert.Equal(4294967294m,(decimal)v.Male.MoeDollar);}
    [Fact]public void Invalid_cell_zero_then_negative_sum_preserved()
    {var v=Assert.Single(Rules("technical-non-a",Row(2,count:"bad",money:"2147483648"),Row(3,count:"-5",money:"-7")));Assert.Equal(-5,v.Male.Count);Assert.Equal(-7m,(decimal)v.Male.MoeDollar);}
    [Fact]public void All_A_database_is_empty_plan_without_reference_lookup()
    {Assert.Empty(Rules("technical-non-a",Row(2,"A",school:"0001")));}
    [Theory][InlineData("MOE",null,null,ReportPersistenceTarget.Json,"InvalidDataSource")][InlineData("TVEDB",null,null,ReportPersistenceTarget.Mssql,"SourceProfileRequired")][InlineData("TVEDB","higher-a",null,ReportPersistenceTarget.Json,"SourceProfileMismatch")][InlineData("TVEDB","technical-a",null,ReportPersistenceTarget.Json,"InvalidNormalizedInput")]
    public void Source_preflight_fails_before_file_open(string sector,string? profile,string? manifest,ReportPersistenceTarget target,string code)
    {var e=Record.Exception(()=>new SirdAssistancesForStudentReadSourceStage(new OpenXmlWorksheetReader()).Execute(new("/nonexistent.xlsx",null,sector,target,SourceProfile:profile,SourceManifestPath:manifest)));Assert.IsType<AccountingImportException>(e);Assert.Contains(((AccountingImportException)e!).Issues,i=>i.Code==code);}
    [Theory][InlineData("existing")][InlineData("source")][InlineData("manifest")][InlineData("symlink")][InlineData("mssql")]
    public void Json_protects_existing_artifacts_and_target(string kind)
    {var dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());Directory.CreateDirectory(dir);try{var src=Path.Combine(dir,"in.xlsx");var manifest=Path.Combine(dir,"manifest.json");File.WriteAllText(src,"original");File.WriteAllText(manifest,"{}");var output=Path.Combine(dir,"out.json");if(kind=="existing")File.WriteAllText(output,"keep");if(kind=="source")output=src;if(kind=="manifest")output=manifest;if(kind=="symlink")File.CreateSymbolicLink(output,src);var req=new SirdAssistancesForStudentImportRequest(src,null,"HEDB",kind=="mssql"?ReportPersistenceTarget.Mssql:ReportPersistenceTarget.Json,output,SourceManifestPath:manifest);var ex=Record.Exception(()=>new JsonSirdAssistancesForStudentPersistence().Commit(new("SIRD_ASSISTANCES_FOR_STUDENT",true,[]),req));Assert.NotNull(ex);Assert.Equal("original",File.ReadAllText(src));}finally{Directory.Delete(dir,true);}}
    sealed class University:IUniversityKeyResolver {public string Mode=>"Legacy";public string Resolve(string id,int n)=>id=="MISSING"?throw new InvalidOperationException("filtered row must not query"):"UNI-"+id;}
    sealed class Report:ISirdAssistancesForStudentReportMasterQueryService {public SirdAssistancesForStudentReportMasterKeyDto? GetKey(string y,string s)=>new("MASTER");}
}
