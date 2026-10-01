using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoRoleTests {
    [Fact] public void Rules_preserve_source_grain()=>Assert.Single(Rules(Source()).Rows);
    [Fact] public void Report_only_parser_has_no_extra_public_entry()=>Assert.Null(typeof(SirdCollegeGrandPeopleStatisticsAndDegreeInfoImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser"));
    [Fact] public void Shape_has_original_target_grain()=>Assert.Single(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoShapeTargetStage().Execute(Rules(Source())).Rows);
    [Fact] public void Unsupported_source_precedes_row_failure() {var s=Source() with {FilePath="/tmp/unknown/input.xlsx",Rows=[new(9,[])]};Assert.Equal("UnsupportedDataSource",Assert.Single(Assert.Throws<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException>(()=>Rules(s)).Issues).Code);}
    [Fact] public void School_lookup_precedes_bad_numeric() {var s=Source();var c=s.Rows[0].Cells.ToArray();c[10]="invalid";s=s with {Rows=[new(9,c)]};var issue=Assert.Single(Assert.Throws<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException>(()=>new SirdCollegeGrandPeopleStatisticsAndDegreeInfoApplyBusinessRulesStage(new University(false), new Edu()).Execute(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidateStage().Execute(s))).Issues);Assert.Equal("UniversityLookupNotFound",issue.Code);Assert.Equal(9,issue.SourceRowNumber);}
    [Theory] [InlineData("高教","HEDB")] [InlineData("技專","TVEDB")]
    public void Shape_keeps_source_major_order_and_all_values(string path,string mode) {
        var s=Source();var c=s.Rows[0].Cells.ToArray();c[1]="0002";
        s=s with { FilePath=$"/tmp/{path}/input.xlsx", Rows=[s.Rows[0],new(10,c)] };
        var b=Rules(s);Assert.Equal(2,b.Rows.Count);var shaped=new SirdCollegeGrandPeopleStatisticsAndDegreeInfoShapeTargetStage().Execute(b);
        Assert.Equal(2,shaped.Rows.Count);Assert.All(shaped.Rows.Take(1),r=>Assert.Equal("UNI-0001",r.UniversityKey));Assert.All(shaped.Rows.Skip(1),r=>Assert.Equal("UNI-0002",r.UniversityKey));Assert.All(shaped.Rows,r=>Assert.Equal(mode,r.DataSource));
    }
    [Theory] [InlineData("DEGREE_CHINESE_NAME")] [InlineData("DEGREE_ENGLISH_NAME")]
    public void Nullable_degree_model_matches_DDL(string field) => Assert.Equal(NullabilityState.Nullable,new NullabilityInfoContext().Create(typeof(SirdCollegeGrandPeopleStatisticsAndDegreeInfoDataModel).GetProperty(field)!).ReadState);
    [Fact] public void Identity_shape_preserves_both_sexes_and_short_name_in_one_row() {
        var b=new SirdCollegeGrandPeopleStatisticsAndDegreeInfoShapeTargetStage().Execute(Rules(Source()));var r=Assert.Single(b.Rows);Assert.Equal((0,17,"Ph.D."),(r.MaleCount,r.FemaleCount,r.DegreeEnglishShortName));
    }

    [Theory] [InlineData(4,"統計與數據","統計與數據","DepartmentName")] [InlineData(6,"管理學學士","管理學學士","DegreeChineseName")] [InlineData(7,"Bachelor\u00a0of\u00a0Science","Bachelor of Science","DegreeEnglishName")]
    public void Observed_VARCHAR_text_loss_is_prevented_in_exact_three_names(int index,string raw,string expected,string property) {
        var s=Source();var c=s.Rows[0].Cells.ToArray();c[index]=raw;s=s with {Rows=[new(9,c)]};var row=Assert.Single(Rules(s).Rows);Assert.Equal(expected,row.GetType().GetProperty(property)!.GetValue(row));
    }
    [Fact] public void Other_fields_identifiers_and_short_name_remain_literal() {
        var s=Source();var c=s.Rows[0].Cells.ToArray();c[2]="理學院";c[3]="１２３";c[8]="Ｐｈ.Ｄ.";s=s with {Rows=[new(9,c)]};var r=Assert.Single(Rules(s).Rows);
        Assert.Equal(("理學院","１２３","Ｐｈ.Ｄ."),(r.CollegeName,r.DepartmentId,r.DegreeEnglishShortName));Assert.Equal(("系所","學位","degree"),(r.DepartmentName,r.DegreeChineseName,r.DegreeEnglishName));
    }
    [Fact] public void Original_blank_dash_fallback_remains_after_normalization() {
        var s=Source();var c=s.Rows[0].Cells.ToArray();c[6]="\u00a0";c[7]="\u00a0";s=s with {Rows=[new(9,c)]};var r=Assert.Single(Rules(s).Rows);Assert.Equal(("-","-"),(r.DegreeChineseName,r.DegreeEnglishName));
    }
    [Fact] public void Late_RPT_SEQ_overflow_stops_before_any_Bulk_or_Commit() {
        var context=new RecordingDbContext {NextRptSeq=int.MaxValue};
        var p=new SqlSirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence(new RecordingDbContextFactory(context));
        var plan=new SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteStage().Execute(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteInput(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoShapeTargetStage().Execute(Rules(Source())),false));
        plan=plan with {Rows=[plan.Rows[0] with {RptSeq=0},plan.Rows[0] with {RptSeq=1}]};
        Assert.Throws<OverflowException>(()=>p.Commit(plan,new("input.xlsx",null,false,"json",SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Mssql)));
        Assert.Empty(context.BulkTables);Assert.False(context.Committed);
    }
    [Fact] public void Legal_last_Int32_RPT_SEQ_still_writes() {
        var context=new RecordingDbContext {NextRptSeq=int.MaxValue};
        var p=new SqlSirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence(new RecordingDbContextFactory(context));
        var plan=new SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteStage().Execute(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteInput(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoShapeTargetStage().Execute(Rules(Source())),false));
        plan=plan with {Rows=[plan.Rows[0] with {RptSeq=0}]};
        p.Commit(plan,new("input.xlsx",null,false,"json",SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Mssql));
        Assert.Equal(int.MaxValue,Assert.Single(context.BulkTables).Rows[0]["RPT_SEQ"]);Assert.True(context.Committed);
    }
    [Theory] [InlineData("DapperSirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver","ISirdCollegeGrandPeopleStatisticsAndDegreeInfoReferenceQueryService")]
    public void Resolver_uses_readonly_query_port_instead_of_owning_SQL(string name,string port) {
        var t=typeof(SirdCollegeGrandPeopleStatisticsAndDegreeInfoImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student."+name)!;
        Assert.Contains(t.GetConstructors().SelectMany(c=>c.GetParameters()),p=>p.ParameterType.Name==port);
    }
    [Fact] public void Nullable_degree_names_are_materialized_as_DBNull() {
        var t=SirdCollegeGrandPeopleStatisticsAndDegreeInfoDataTable.Create([new(0,113,"U","C","ISCED","D","S","-",null,null,"-",0,0,"Y","N","2026/10/01 00:00:00","Robot",1,"HEDB")]);
        Assert.Equal(DBNull.Value,t.Rows[0]["DEGREE_CHINESE_NAME"]);Assert.Equal(DBNull.Value,t.Rows[0]["DEGREE_ENGLISH_NAME"]);
    }
    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult Rules(SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook s)=>new SirdCollegeGrandPeopleStatisticsAndDegreeInfoApplyBusinessRulesStage(new University(), new Edu()).Execute(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidateStage().Execute(s));
    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook Source()=>new("/tmp/高教/input.xlsx","Sheet1",["學年度","學校代碼","學院","單位代碼","單位名稱","學制名稱","畢業授予學位中文名稱","畢業授予學位英文名稱全稱","畢業授予學位英文名稱簡稱","畢業總人數男","畢業總人數女","學籍分組"],[new(9,["113","0001","學院","ISCED","系所","博士班","學位","degree","P h.\tD.","0","17",""])],"importexcel_flat_headers");
    private sealed class University(bool found=true) : IUniversityKeyResolver {public string Mode=>"Legacy";public string Resolve(string id,int row)=>found?$"UNI-{id}":string.Empty;}
    private sealed class Edu : ISirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver { public string Mode=>"Dapper";public ResolvedEduSystem Resolve(string? code,string value,int row)=>new("SYSDET-RD1","RD1","博士班"); }
    private sealed class StubSysSequenceService : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
            => Enumerable.Range(1, count).Select(LegacySysSequenceKey.Format).ToArray();
    }

    private sealed class RecordingDbContextFactory(RecordingDbContext context) : IAccountingDbContextFactory
    {
        public IAccountingDbContext Create() => context;
    }

    private sealed class RecordingDbContext : IAccountingDbContext
    {
        private readonly RecordingDbConnection _connection;

        public RecordingDbContext()
        {
            _connection = new RecordingDbConnection(this);
        }

        public int NextRptSeq { get; set; }

        public IDbConnection Connection => _connection;

        public IDbTransaction? Transaction => null;

        public List<DataTable> BulkTables { get; } = [];

        public bool Committed { get; private set; }

        public void BulkInsert(DataTable table) => BulkTables.Add(table);

        public void Commit() => Committed = true;

        public void Dispose()
        {
        }
    }

    private sealed class RecordingDbConnection(RecordingDbContext context) : IDbConnection
    {
        [AllowNull] public string ConnectionString { get; set; } = string.Empty;

        public int ConnectionTimeout => 0;

        public string Database => "test";

        public ConnectionState State => ConnectionState.Open;

        public IDbTransaction BeginTransaction() => throw new NotSupportedException();

        public IDbTransaction BeginTransaction(IsolationLevel il) => throw new NotSupportedException();

        public void ChangeDatabase(string databaseName) => throw new NotSupportedException();

        public void Close()
        {
        }

        public IDbCommand CreateCommand() => new RecordingDbCommand(context);

        public void Open()
        {
        }

        public void Dispose()
        {
        }
    }

    private sealed class RecordingDbCommand(RecordingDbContext context) : IDbCommand
    {
        [AllowNull] public string CommandText { get; set; } = string.Empty;

        public int CommandTimeout { get; set; }

        public CommandType CommandType { get; set; } = CommandType.Text;

        public IDbConnection? Connection { get; set; }

        public IDataParameterCollection Parameters { get; } = new FakeParameterCollection();

        public IDbTransaction? Transaction { get; set; }

        public UpdateRowSource UpdatedRowSource { get; set; }

        public void Cancel()
        {
        }

        public IDbDataParameter CreateParameter() => throw new NotSupportedException();

        public void Dispose()
        {
        }

        public int ExecuteNonQuery() => throw new NotSupportedException();

        public IDataReader ExecuteReader() => throw new NotSupportedException();

        public IDataReader ExecuteReader(CommandBehavior behavior) => throw new NotSupportedException();

        public object ExecuteScalar() => context.NextRptSeq;

        public void Prepare()
        {
        }
    }

    private sealed class FakeParameterCollection : List<object>, IDataParameterCollection
    {
        public bool Contains(string parameterName) => false;

        public int IndexOf(string parameterName) => -1;

        public void RemoveAt(string parameterName)
        {
        }

        object IDataParameterCollection.this[string parameterName]
        {
            get => null!;
            set { }
        }
    }
}
