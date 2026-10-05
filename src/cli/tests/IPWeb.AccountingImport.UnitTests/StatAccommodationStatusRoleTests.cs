using System.Data;
using System.Globalization;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class StatAccommodationStatusRoleTests
{
    [Theory]
    [InlineData("0")][InlineData("-1")][InlineData("bad")]
    public void Year_business_validation_belongs_to_Rules_before_queries(string year)
    {
        IReadOnlyList<StatAccommodationStatusValidatedSource>? input=null;
        Assert.Null(Record.Exception(()=>input=new StatAccommodationStatusValidateStage().Execute([Source(year:year)])));
        var query=new References();var uni=new University();
        var issue=Assert.Single(Assert.Throws<AccountingImportException>(()=>new StatAccommodationStatusApplyBusinessRulesStage(uni,query).Execute(input!)).Issues);
        Assert.Equal(("InvalidYear",17,"Year"),(issue.Code,issue.SourceRowNumber,issue.Field));Assert.Equal(0,query.Calls);Assert.Equal(0,uni.Calls);
    }
    [Theory]
    [InlineData("113","1")][InlineData("114","2")][InlineData("0114","1")]
    public void Cross_profile_period_prescan_has_original_exact_year_policy(string year,string semester)
    {
        IReadOnlyList<StatAccommodationStatusValidatedSource>? input=null;
        Assert.Null(Record.Exception(()=>input=new StatAccommodationStatusValidateStage().Execute([Source(),Source(year:year,semester:semester,grade:"1")])));
        var query=new References();var uni=new University();
        var ex=Assert.Throws<AccountingImportException>(()=>new StatAccommodationStatusApplyBusinessRulesStage(uni,query).Execute(input!));
        Assert.Contains(ex.Issues,i=>i.Code=="MixedPeriod"&&i.SourceRowNumber==17&&i.Field=="Year");Assert.Equal(0,query.Calls);Assert.Equal(0,uni.Calls);
    }
    [Theory]
    [InlineData("2","1","InvalidGrade")][InlineData("N","3","InvalidSemester")]
    public void Profile_metadata_format_failure_has_priority_over_year_business_error(string grade,string semester,string code)
    {
        var issue=Assert.Single(Assert.Throws<AccountingImportException>(()=>new StatAccommodationStatusValidateStage().Execute([Source(year:"0",grade:grade,semester:semester)])).Issues);
        Assert.Equal(code,issue.Code);
    }
    [Fact]
    public void Missing_cell_stops_structural_stage_without_combining_period_errors()
    {
        var missing=Source() with {Source=Source().Source with {Rows=[Source().Source.Rows[0] with {RowNumber=18,Cells=Source().Source.Rows[0].Cells.Take(10).ToArray()}]}};
        var issue=Assert.Single(Assert.Throws<AccountingImportException>(()=>new StatAccommodationStatusValidateStage().Execute([Source(year:"0"),missing])).Issues);
        Assert.Equal(("MissingCell",18),(issue.Code,issue.SourceRowNumber));
    }
    [Fact]
    public void Complete_period_issue_aggregation_precedes_all_lookups()
    {
        IReadOnlyList<StatAccommodationStatusValidatedSource>? input=null;
        Assert.Null(Record.Exception(()=>input=new StatAccommodationStatusValidateStage().Execute([Source(year:"0"),Source(year:"bad")])));
        var query=new References();var uni=new University();
        var ex=Assert.Throws<AccountingImportException>(()=>new StatAccommodationStatusApplyBusinessRulesStage(uni,query).Execute(input!));
        Assert.Equal(["InvalidYear","InvalidYear","MixedPeriod"],ex.Issues.Select(i=>i.Code));Assert.Equal(0,query.Calls);Assert.Equal(0,uni.Calls);
    }
    [Theory]
    [InlineData("1.23445","1.2345")][InlineData("-1.23445","-1.2345")]
    public void Rules_keep_source_percent_while_Shape_owns_target_quantization(string raw,string rounded)
    {
        using var culture=new CultureScope("en-US");var ruled=Rules(percent:raw);
        Assert.Equal(decimal.Parse(raw,CultureInfo.InvariantCulture),ruled[0].Values.ResidencePercent);
        Assert.Equal(decimal.Parse(rounded,CultureInfo.InvariantCulture),new StatAccommodationStatusShapeTargetStage().Execute(ruled)[0].ResidencePercent);
    }
    [Fact]
    public void Prepare_only_projects_already_typed_target_percent()
    {
        var row=new StatAccommodationStatusShapeTargetStage().Execute(Rules())[0] with {ResidencePercent=83.333333m};
        var plan=new StatAccommodationStatusPrepareWriteStage().Execute([row]);
        Assert.Equal(83.333333m,plan.Rows[0].ResidencePercent);Assert.Equal(0,plan.Rows[0].RptSeq);
    }
    [Theory]
    [InlineData("1000000")][InlineData("-1000000")][InlineData("999999.99995")][InlineData("-999999.99995")][InlineData("79228162514264337593543950335")]
    public void Valid_decimal_parse_outside_rounded_target_capacity_is_structured_in_Shape(string raw)
    {
        using var culture=new CultureScope("en-US");var ruled=Rules(percent:raw);
        var issue=Assert.Single(Assert.Throws<AccountingImportException>(()=>new StatAccommodationStatusShapeTargetStage().Execute(ruled)).Issues);
        Assert.Equal(("InvalidPercent",17,"ResidencePercent"),(issue.Code,issue.SourceRowNumber,issue.Field));
    }
    [Theory]
    [InlineData("999999.99994","999999.9999")][InlineData("-999999.99994","-999999.9999")][InlineData("120.12345","120.1235")]
    public void Legal_signed_and_over_100_percent_keeps_original_scale(string raw,string expected)
    {
        using var culture=new CultureScope("en-US");Assert.Equal(decimal.Parse(expected,CultureInfo.InvariantCulture),new StatAccommodationStatusShapeTargetStage().Execute(Rules(percent:raw))[0].ResidencePercent);
    }
    [Theory]
    [InlineData("en-US","1.23445")][InlineData("fr-FR","1,23445")]
    public void Original_CurrentCulture_parse_remains(string culture,string raw)
    {
        using var scope=new CultureScope(culture);var ruled=Rules(percent:raw);
        Assert.Equal(1.23445m,ruled[0].Values.ResidencePercent);Assert.Equal(1.2345m,new StatAccommodationStatusShapeTargetStage().Execute(ruled)[0].ResidencePercent);
    }
    [Theory]
    [InlineData("1e3")][InlineData("66.7%")][InlineData("invalid")][InlineData("79228162514264337593543950336")]
    public void Original_invalid_decimal_input_falls_back_to_zero_before_Shape(string raw)
    {
        using var scope=new CultureScope("en-US");var ruled=Rules(percent:raw);Assert.Equal(0m,ruled[0].Values.ResidencePercent);Assert.Equal(0m,new StatAccommodationStatusShapeTargetStage().Execute(ruled)[0].ResidencePercent);
    }
    [Fact]
    public void Same_campus_profiles_keep_order_and_unknown_county_empty()
    {
        var input=new StatAccommodationStatusValidateStage().Execute([Source(),Source(grade:"1")]);var ruled=new StatAccommodationStatusApplyBusinessRulesStage(new University(),new References()).Execute(input);
        var target=new StatAccommodationStatusShapeTargetStage().Execute(ruled);Assert.Equal(["N","1"],target.Select(r=>r.Grade));Assert.All(target,r=>Assert.Equal("",r.CountyId));Assert.All(target,r=>Assert.Equal(-3,r.NumberOfApplicants));
    }
    [Theory]
    [InlineData(0L)][InlineData(2147483649L)][InlineData(4294967295L)]
    public void Invalid_allocated_key_stops_before_Bulk(long key)
    {
        var context=new Context();Action commit=()=>new SqlStatAccommodationStatusPersistence(new Factory(context),new Sequence(key)).Commit(Plan(),new([],ReportPersistenceTarget.Mssql));
        if(key==0)Assert.Throws<InvalidOperationException>(commit);else Assert.Throws<OverflowException>(commit);Assert.Empty(context.Tables);Assert.False(context.Committed);
    }
    [Theory]
    [InlineData(1L,0)][InlineData(101L,100)][InlineData(2147483648L,int.MaxValue)]
    public void Valid_allocated_global_key_minus_one_remains(long key,int sequence)
    {
        var context=new Context();new SqlStatAccommodationStatusPersistence(new Factory(context),new Sequence(key)).Commit(Plan(),new([],ReportPersistenceTarget.Mssql));
        Assert.Equal(sequence,Assert.Single(context.Tables).Rows[0]["RPT_SEQ"]);Assert.Equal(key.ToString("X12"),context.Tables[0].Rows[0]["ACCOMMODATION_KEY"]);Assert.True(context.Committed);
    }
    [Fact]
    public void Late_sequence_overflow_materializes_before_first_Bulk()
    {
        var context=new Context();var plan=Plan();plan=plan with {Rows=[plan.Rows[0],plan.Rows[0] with {RptSeq=1}]};
        Assert.Throws<OverflowException>(()=>new SqlStatAccommodationStatusPersistence(new Factory(context),new Sequence(2147483648L)).Commit(plan,new([],ReportPersistenceTarget.Mssql)));Assert.Empty(context.Tables);Assert.False(context.Committed);
    }
    [Fact]
    public void Late_DataTable_length_failure_materializes_before_first_Bulk()
    {
        var context=new Context();var plan=Plan();plan=plan with {Rows=[plan.Rows[0],plan.Rows[0] with {RptSeq=1,CountyId=new string('X',13)}]};
        Assert.Throws<ArgumentException>(()=>new SqlStatAccommodationStatusPersistence(new Factory(context),new Sequence(1)).Commit(plan,new([],ReportPersistenceTarget.Mssql)));Assert.Empty(context.Tables);Assert.False(context.Committed);
    }
    private static IReadOnlyList<StatAccommodationStatusRuledRow> Rules(string percent="66.7")
        =>new StatAccommodationStatusApplyBusinessRulesStage(new University(),new References()).Execute(new StatAccommodationStatusValidateStage().Execute([Source(percent:percent)]));
    private static StatAccommodationStatusSourceWorkbook Source(string year="114",string semester="1",string grade="N",string percent="66.7")
        =>new(new("in.xlsx","Sheet1",["學年度","學校代碼","縣市名稱","申請學校宿舍人數","自有宿舍住宿人數男","自有宿舍住宿人數女","學校租賃宿舍住宿人數男","學校租賃宿舍住宿人數女","學生校外租屋人數男","學生校外租屋人數女","學校提供住宿之比例"],[new(17,[year,"0001","未知縣市","-3","4","5","6","7","8","9",percent])],null),grade,semester);
    private static StatAccommodationStatusWritePlan Plan()
        =>new("STAT_ACCOMMODATION_STATUS",false,[new(0,"AC0000000001",1,"RPTMST1141","STAT","UNI-0001","","N",1,2,3,4,5,6,7,8m,"Y","N","Robot",1)]);
    private sealed class References:IStatAccommodationStatusReferenceQueryService
    {public int Calls{get;private set;}public StatAccommodationStatusReportMasterKeyDto? GetReportMasterKey(string y,string s){Calls++;return new("RPTMST"+y+s);}public StatAccommodationStatusCountyIdDto? GetCountyId(string name){Calls++;return null;}}
    private sealed class University:IUniversityKeyResolver
    {public string Mode=>"Legacy";public int Calls{get;private set;}public string Resolve(string id,int row){Calls++;return "UNI-"+id;}}
    private sealed class CultureScope:IDisposable
    {private readonly CultureInfo before=CultureInfo.CurrentCulture;public CultureScope(string name)=>CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo(name);public void Dispose()=>CultureInfo.CurrentCulture=before;}
    private sealed class Sequence(long start):ISysSequenceService
    {public string[] GetsysKey(IAccountingDbContext context,string id,int count)=>Enumerable.Range(0,count).Select(i=>(start+i).ToString("X12")).ToArray();}
    private sealed class Factory(Context context):IAccountingDbContextFactory
    {public IAccountingDbContext Create()=>context;}
    private sealed class Context:IAccountingDbContext
    {private readonly StatAccommodationStatusSchemaGuardTests.Fixture schema=new();public IDbConnection Connection=>schema.Context.Connection;public IDbTransaction Transaction=>schema.Context.Transaction;public List<DataTable> Tables{get;}=[];public bool Committed{get;private set;}public void BulkInsert(DataTable table)=>Tables.Add(table);public void Commit()=>Committed=true;public void Dispose(){}}
}
