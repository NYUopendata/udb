using System.Data;
using System.Globalization;
using System.Reflection;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class StatForeignStudentStatisticsRoleTests
{
    [Fact]
    public void Business_parser_and_source_header_utility_do_not_expose_public_detours()
    {
        var assembly=typeof(StatForeignStudentStatisticsImporter).Assembly;
        Assert.Null(assembly.GetType("IPWeb.AccountingImport.Cli.Student.StatForeignStudentStatisticsValueParser"));
        Assert.False(assembly.GetType("IPWeb.AccountingImport.Cli.Student.StatForeignStudentStatisticsHeaderMapBuilder")!.IsVisible);
    }
    [Fact]
    public void Business_common_model_has_no_target_DataType_discriminator()
        =>Assert.DoesNotContain(typeof(ForeignStudentCommonValues).GetProperties(),p=>p.Name=="DataType");
    [Theory]
    [InlineData(0,"Year")][InlineData(1,"UniversityId")][InlineData(2,"DepartmentId")][InlineData(3,"DepartmentName")][InlineData(4,"Dns")][InlineData(5,"Level")]
    public void Common_required_cell_positions_are_structural(int width,string field)
    {
        var source=Source();source=source with {Rows=[source.Rows[0] with {Cells=source.Rows[0].Cells.Take(width).ToArray()}]};
        var issue=Assert.Single(Assert.Throws<StatForeignStudentStatisticsImportException>(()=>new StatForeignStudentStatisticsValidateStage().Execute([source])).Issues);
        Assert.Equal(("MissingRequiredHeader",17,field),(issue.Code,issue.SourceRowNumber,issue.Field));
    }
    [Theory]
    [InlineData("1.235","1.24")][InlineData("-1.235","-1.24")][InlineData("7.0000000000000007E-2","0.07")]
    public void Rules_keep_source_decimal_and_Shape_owns_target_rounding(string raw,string target)
    {
        StatForeignStudentStatisticsBusinessRulesResult? ruled=null;
        Assert.Null(Record.Exception(()=>ruled=Rules(Change(Source(),"境外學生比例",raw))));
        Assert.Equal(decimal.Parse(raw,NumberStyles.Float,CultureInfo.InvariantCulture),ruled!.Rows[0].Common.ForeignPercent);
        Assert.All(new StatForeignStudentStatisticsShapeTargetStage().Execute(ruled).Rows,r=>Assert.Equal(decimal.Parse(target,CultureInfo.InvariantCulture),r.ForeignPercent));
    }
    [Fact]
    public void Graduate_source_grade_is_unmapped_until_Shape()
    {
        var ruled=Rules(Graduate());Assert.Equal("-",ruled.Rows[0].Common.Grade);
        Assert.All(new StatForeignStudentStatisticsShapeTargetStage().Execute(ruled).Rows,r=>{Assert.Equal("G",r.Grade);Assert.Equal("NATION",r.DataType);});
    }
    [Fact]
    public void Prepare_preserves_already_typed_target_percent()
    {
        var batch=new StatForeignStudentStatisticsShapeTargetStage().Execute(Rules(Source()));
        batch=batch with {Rows=[batch.Rows[0] with {ForeignPercent=1.2345m}]};
        Assert.Equal(1.2345m,new StatForeignStudentStatisticsPrepareWriteStage().Execute(new(batch,true)).Rows[0].ForeignPercent);
    }
    [Theory]
    [InlineData("100000000")][InlineData("-100000000")][InlineData("99999999.995")][InlineData("-99999999.995")][InlineData("79228162514264337593543950335")][InlineData("-79228162514264337593543950335")]
    public void Rounded_percent_capacity_failure_is_structured_in_Shape(string raw)
    {
        StatForeignStudentStatisticsBusinessRulesResult? ruled=null;Assert.Null(Record.Exception(()=>ruled=Rules(Change(Source(),"境外學生比例",raw))));
        var issue=Assert.Single(Assert.Throws<StatForeignStudentStatisticsImportException>(()=>new StatForeignStudentStatisticsShapeTargetStage().Execute(ruled!)).Issues);
        Assert.Equal(("InvalidPercent",17,"ForeignPercent"),(issue.Code,issue.SourceRowNumber,issue.Field));
    }
    [Theory]
    [InlineData("99999999.994","99999999.99")][InlineData("-99999999.994","-99999999.99")][InlineData("120.235","120.24")]
    public void Signed_and_over_100_percent_within_capacity_remains_legal(string raw,string expected)
    {
        StatForeignStudentStatisticsBatch? batch=null;Assert.Null(Record.Exception(()=>batch=new StatForeignStudentStatisticsShapeTargetStage().Execute(Rules(Change(Source(),"境外學生比例",raw)))));
        Assert.All(batch!.Rows,r=>Assert.Equal(decimal.Parse(expected,CultureInfo.InvariantCulture),r.ForeignPercent));
    }
    [Theory]
    [InlineData("2147483647",2147483647)][InlineData("-2147483648",int.MinValue)][InlineData("-3",-3)][InlineData("2147483647.0",int.MaxValue)][InlineData("-2147483648.0",int.MinValue)]
    public void Legacy_signed_Int32_counts_remain_legal(string raw,int expected)
    {
        StatForeignStudentStatisticsBusinessRulesResult? ruled=null;Assert.Null(Record.Exception(()=>ruled=Rules(Change(Source(),"在學總學生",raw))));
        Assert.Equal(expected,ruled!.Rows[0].NormalTotal);Assert.Equal(expected,Assert.Single(new StatForeignStudentStatisticsShapeTargetStage().Execute(ruled).Rows, r=>r.IdentityStatus=="NormalTotal").Count);
    }
    [Theory]
    [InlineData("2147483648")][InlineData("-2147483649")][InlineData("79228162514264337593543950335")][InlineData("1e3")][InlineData("2.5")]
    public void Invalid_count_is_structured_with_original_row_and_field(string raw)
    {
        var issue=Assert.Single(Assert.Throws<StatForeignStudentStatisticsImportException>(()=>Rules(Change(Source(),"在學總學生",raw))).Issues);
        Assert.Equal(("InvalidCount",17,"NormalTotal"),(issue.Code,issue.SourceRowNumber,issue.Field));
    }
    [Fact]
    public void Total_mismatch_uses_mathematical_sum_without_wraparound()
    {
        var source=Change(Change(Source(),"男","2147483647"),"女","1");
        var issue=Assert.Single(Assert.Throws<StatForeignStudentStatisticsImportException>(()=>Rules(source)).Issues);
        Assert.Equal("TotalMismatch",issue.Code);Assert.Contains("2147483648",issue.Message);Assert.DoesNotContain("-2147483648",issue.Message);
    }
    [Fact]
    public void Negative_total_mismatch_uses_mathematical_sum_without_wraparound()
    {
        var source=Change(Change(Change(Source(),"計","0"),"男","-2147483648"),"女","-1");
        var issue=Assert.Single(Assert.Throws<StatForeignStudentStatisticsImportException>(()=>Rules(source)).Issues);
        Assert.Equal("TotalMismatch",issue.Code);Assert.Contains("-2147483649",issue.Message);
    }
    [Fact]
    public void Signed_gender_counts_with_matching_negative_total_are_preserved()
    {
        var source=Change(Change(Change(Source(),"計","-3"),"男","-1"),"女","-2");
        StatForeignStudentStatisticsBusinessRulesResult? ruled=null;Assert.Null(Record.Exception(()=>ruled=Rules(source)));
        var total=new StatForeignStudentStatisticsShapeTargetStage().Execute(ruled!).Rows.Where(r=>r.IdentityStatus=="ForeignTotal");
        Assert.Equal([-1,-2],total.Select(r=>r.Count));
    }
    [Theory]
    [InlineData("0","0")][InlineData("-1","-1")][InlineData("114學年度","114")]
    public void Original_year_parser_does_not_invent_a_positive_year_policy(string raw,string expected)
        =>Assert.Equal(expected,Rules(Change(Source(),"學年度",raw)).Rows[0].Common.Year);
    [Theory]
    [InlineData(true,"ReportMasterKey")][InlineData(false,"UniversityKey")]
    public void Resolved_key_capacity_is_checked_in_Shape(bool master,string field)
    {
        var ruled=new StatForeignStudentStatisticsApplyBusinessRulesStage(new University(master?null:new string('X',13)),new Master(master?new string('X',13):null)).Execute(new StatForeignStudentStatisticsValidateStage().Execute([Source()]));
        var issue=Assert.Single(Assert.Throws<StatForeignStudentStatisticsImportException>(()=>new StatForeignStudentStatisticsShapeTargetStage().Execute(ruled)).Issues);
        Assert.Equal(("FieldTooLong",17,field),(issue.Code,issue.SourceRowNumber,issue.Field));
    }
    [Fact]
    public void Missing_total_does_not_invent_a_sum_capacity_limit()
    {
        var source=Change(Change(Change(Source(),"計",""),"男","2147483647"),"女","2147483647");
        Assert.Null(Record.Exception(()=>Rules(source)));
    }
    [Theory]
    [InlineData("科系代碼",12,"DepartmentId")][InlineData("科系名稱",100,"DepartmentName")][InlineData("日夜別",12,"Dns")][InlineData("等級別",12,"Level")][InlineData("國別代碼",12,"Nation")][InlineData("國別名稱",50,"AreaName")][InlineData("就學辦法",12,"Admission")][InlineData("班次",100,"Class")]
    public void Target_text_capacity_belongs_to_Shape(string header,int limit,string field)
    {
        StatForeignStudentStatisticsBusinessRulesResult? ruled=null;
        Assert.Null(Record.Exception(()=>ruled=Rules(Change(Source(),header,new string('X',limit+1)))));
        var issue=Assert.Single(Assert.Throws<StatForeignStudentStatisticsImportException>(()=>new StatForeignStudentStatisticsShapeTargetStage().Execute(ruled!)).Issues);
        Assert.Equal(("FieldTooLong",17,field),(issue.Code,issue.SourceRowNumber,issue.Field));
    }
    [Theory]
    [InlineData("班次",21)][InlineData("班次",100)][InlineData("國別名稱",50)][InlineData("科系代碼",12)]
    public void Legal_target_text_including_Class_above_old_20_is_preserved(string header,int length)
    {
        var text=new string('X',length);StatForeignStudentStatisticsBatch? target=null;
        Assert.Null(Record.Exception(()=>target=new StatForeignStudentStatisticsShapeTargetStage().Execute(Rules(Change(Source(),header,text)))));
        Assert.All(target!.Rows,row=>Assert.Equal(text,header switch {"班次"=>row.Class,"國別名稱"=>row.AreaName,_=>row.DepartmentId}));
    }
    [Theory]
    [InlineData("191",false)][InlineData("1234",true)]
    public void By_grade_target_length_is_checked_after_source_parsing(string grade,bool tooLong)
    {
        StatForeignStudentStatisticsBusinessRulesResult? ruled=null;Assert.Null(Record.Exception(()=>ruled=Rules(Change(Graduate(),"年級",grade))));
        if(tooLong){var issue=Assert.Single(Assert.Throws<StatForeignStudentStatisticsImportException>(()=>new StatForeignStudentStatisticsShapeTargetStage().Execute(ruled!)).Issues);Assert.Equal(("FieldTooLong","Grade"),(issue.Code,issue.Field));}
        else Assert.All(new StatForeignStudentStatisticsShapeTargetStage().Execute(ruled!).Rows,r=>Assert.Equal(grade,r.Grade));
    }
    [Theory]
    [InlineData(0L)][InlineData(2147483649L)][InlineData(4294967295L)]
    public void Invalid_allocated_key_stops_before_Bulk(long key)
    {
        var context=new Context();Action commit=()=>new SqlStatForeignStudentStatisticsPersistence(new Factory(context),new Sequence(key)).Commit(Plan(),Request());
        if(key==0)Assert.Throws<InvalidOperationException>(commit);else Assert.Throws<OverflowException>(commit);Assert.Empty(context.Tables);Assert.False(context.Committed);
    }
    [Theory]
    [InlineData(1L,0)][InlineData(101L,100)][InlineData(2147483648L,int.MaxValue)]
    public void Valid_global_allocated_key_minus_one_remains(long key,int seq)
    {
        var context=new Context();new SqlStatForeignStudentStatisticsPersistence(new Factory(context),new Sequence(key)).Commit(Plan(),Request());
        Assert.Equal(seq,Assert.Single(context.Tables).Rows[0]["RPT_SEQ"]);Assert.True(context.Committed);
    }
    [Fact]
    public void Late_sequence_overflow_materializes_before_first_Bulk()
    {
        var context=new Context();var p=Plan();p=p with {Rows=[p.Rows[0],p.Rows[0] with {RptSeq=1}]};
        Assert.Throws<OverflowException>(()=>new SqlStatForeignStudentStatisticsPersistence(new Factory(context),new Sequence(2147483648L)).Commit(p,Request()));Assert.Empty(context.Tables);Assert.False(context.Committed);
    }
    [Fact]
    public void Late_DataTable_length_failure_materializes_before_first_Bulk()
    {
        var context=new Context();var p=Plan();p=p with {Rows=[p.Rows[0],p.Rows[0] with {RptSeq=1,DepartmentId=new string('X',13)}]};
        Assert.Throws<ArgumentException>(()=>new SqlStatForeignStudentStatisticsPersistence(new Factory(context),new Sequence(1)).Commit(p,Request()));Assert.Empty(context.Tables);Assert.False(context.Committed);
    }
    private static StatForeignStudentStatisticsBusinessRulesResult Rules(StatForeignStudentStatisticsSourceWorkbook source)
        =>new StatForeignStudentStatisticsApplyBusinessRulesStage(new University(),new Master()).Execute(new StatForeignStudentStatisticsValidateStage().Execute([source]));
    private static StatForeignStudentStatisticsSourceWorkbook Source()
        =>new("in.xlsx","學3-1~4",["學年度","學校代碼","科系代碼","科系名稱","日夜別","等級別","男","女","計","境外學生比例","在學總學生"],[new(17,["114","0001","DEPT","名稱","D","B","1","2","3","1.235","100"])],"flat");
    private static StatForeignStudentStatisticsSourceWorkbook Graduate()
        =>new("in.xlsx","學3-5",["學年度","學校代碼","科系代碼","科系名稱","日夜別","等級別","國別代碼","畢業外國學生男","畢業外國學生女"],[new(17,["114","0001","DEPT","名稱","D","B","072","1","2"])],"flat");
    private static StatForeignStudentStatisticsSourceWorkbook Change(StatForeignStudentStatisticsSourceWorkbook source,string header,string value)
    {
        var headers=source.Headers.ToList();var cells=source.Rows[0].Cells.ToList();var index=headers.IndexOf(header);
        if(index<0){headers.Add(header);cells.Add(value);}else cells[index]=value;
        return source with {Headers=headers,Rows=[source.Rows[0] with {Cells=cells}]};
    }
    private static StatForeignStudentStatisticsWritePlan Plan()
        =>new("STAT_FOREIGN_STUDENT_STATISTICS",false,"Test",[new(0,"FS0000000001",1,"M","STAT","UNI-0001","DEPT","Name","B","D","-","-","Foreign","-",null,0m,"-","Male",1,"Y","N","Robot",1,"PERCENTAGE")]);
    private static StatForeignStudentStatisticsImportRequest Request()=>new("in.xlsx",null,false,"json",StatForeignStudentStatisticsPersistenceTarget.Mssql);
    private sealed class University(string? key=null):IUniversityKeyResolver {public string Mode=>"Test";public string Resolve(string id,int row)=>key??"UNI-"+id;}
    private sealed class Master(string? key=null):IStatForeignStudentStatisticsRptMstKeyResolver {public string Resolve(string year,string semester,int row)=>key??"M";}
    private sealed class Sequence(long start):ISysSequenceService {public string[] GetsysKey(IAccountingDbContext c,string id,int count)=>Enumerable.Range(0,count).Select(i=>(start+i).ToString("X12")).ToArray();}
    private sealed class Factory(Context context):IAccountingDbContextFactory {public IAccountingDbContext Create()=>context;}
    private sealed class Context:IAccountingDbContext {public IDbConnection Connection=>throw new NotSupportedException();public IDbTransaction Transaction=>throw new NotSupportedException();public List<DataTable> Tables{get;}=[];public bool Committed{get;private set;}public void BulkInsert(DataTable t)=>Tables.Add(t);public void Commit()=>Committed=true;public void Dispose(){}}
}
