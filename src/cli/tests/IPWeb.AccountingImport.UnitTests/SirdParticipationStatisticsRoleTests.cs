using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class SirdParticipationStatisticsRoleTests {
    [Fact] public void Rules_preserve_source_grain()=>Assert.Single(Rules(Source()).Rows);
    [Fact] public void Report_only_parser_has_no_extra_public_entry()=>Assert.Null(typeof(SirdParticipationStatisticsImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.SirdParticipationStatisticsValueParser"));
    [Fact] public void Shape_has_original_target_grain()=>Assert.Equal(4,new SirdParticipationStatisticsShapeTargetStage().Execute(Rules(Source())).Rows.Count);
    [Fact] public void Unsupported_source_precedes_row_failure() {var s=Source() with {FilePath="/tmp/unknown/input.xlsx",Rows=[new(9,[])]};Assert.Equal("UnsupportedDataSource",Assert.Single(Assert.Throws<SirdParticipationStatisticsImportException>(()=>Rules(s)).Issues).Code);}
    [Fact] public void School_lookup_precedes_bad_numeric() {var s=Source();var c=s.Rows[0].Cells.ToArray();c[^1]="invalid";s=s with {Rows=[new(9,c)]};var issue=Assert.Single(Assert.Throws<SirdParticipationStatisticsImportException>(()=>new SirdParticipationStatisticsApplyBusinessRulesStage(new University(false), new Edu(), new Master()).Execute(new SirdParticipationStatisticsValidateStage().Execute(s))).Issues);Assert.Equal("UniversityLookupNotFound",issue.Code);Assert.Equal(9,issue.SourceRowNumber);}
    [Fact] public void Ruled_data_has_no_target_discriminator() { var t=Rules(Source()).Rows[0].GetType(); foreach(var n in new[] { "Item", "ItemType", "Area", "Articles", "Count" }) Assert.Null(t.GetProperty(n)); }
    [Theory] [InlineData("高教","HEDB")] [InlineData("技專","TVEDB")] [InlineData("統計處","STAT")]
    public void Shape_keeps_source_major_order_and_all_values(string path,string mode) {
        var s=Source();var c=s.Rows[0].Cells.ToArray();c[1]="0002";
        s=s with { FilePath=$"/tmp/{path}/input.xlsx", Rows=[s.Rows[0],new(10,c)] };
        var b=Rules(s);Assert.Equal(2,b.Rows.Count);var shaped=new SirdParticipationStatisticsShapeTargetStage().Execute(b);
        Assert.Equal(8,shaped.Rows.Count);Assert.All(shaped.Rows.Take(4),r=>Assert.Equal("UNI-0001",r.UniversityKey));Assert.All(shaped.Rows.Skip(4),r=>Assert.Equal("UNI-0002",r.UniversityKey));Assert.All(shaped.Rows,r=>Assert.Equal(mode,r.DataSource));
    }
    [Fact] public void Nullable_ISCED_model_matches_DDL() => Assert.Equal(NullabilityState.Nullable,new NullabilityInfoContext().Create(typeof(SirdParticipationStatisticsDataModel).GetProperty("ISCED_ID")!).ReadState);

    [Fact] public void Late_RPT_SEQ_overflow_stops_before_any_Bulk_or_Commit() {
        var context=new RecordingDbContext {NextRptSeq=int.MaxValue};
        var p=new SqlSirdParticipationStatisticsPersistence(new RecordingDbContextFactory(context), new StubSysSequenceService());
        var plan=new SirdParticipationStatisticsPrepareWriteStage().Execute(new SirdParticipationStatisticsPrepareWriteInput(new SirdParticipationStatisticsShapeTargetStage().Execute(Rules(Source())),false));
        plan=plan with {Rows=[plan.Rows[0] with {RptSeq=0},plan.Rows[0] with {RptSeq=1}]};
        Assert.Throws<OverflowException>(()=>p.Commit(plan,new("input.xlsx",null,false,"json",SirdParticipationStatisticsPersistenceTarget.Mssql)));
        Assert.Empty(context.BulkTables);Assert.False(context.Committed);
    }
    [Fact] public void Legal_last_Int32_RPT_SEQ_still_writes() {
        var context=new RecordingDbContext {NextRptSeq=int.MaxValue};
        var p=new SqlSirdParticipationStatisticsPersistence(new RecordingDbContextFactory(context), new StubSysSequenceService());
        var plan=new SirdParticipationStatisticsPrepareWriteStage().Execute(new SirdParticipationStatisticsPrepareWriteInput(new SirdParticipationStatisticsShapeTargetStage().Execute(Rules(Source())),false));
        plan=plan with {Rows=[plan.Rows[0] with {RptSeq=0}]};
        p.Commit(plan,new("input.xlsx",null,false,"json",SirdParticipationStatisticsPersistenceTarget.Mssql));
        Assert.Equal(int.MaxValue,Assert.Single(context.BulkTables).Rows[0]["RPT_SEQ"]);Assert.True(context.Committed);
    }
    [Theory] [InlineData("DapperSirdParticipationEduSystemResolver","ISirdParticipationReferenceQueryService")][InlineData("DapperSirdParticipationRptMstKeyResolver","ISirdParticipationReferenceQueryService")]
    public void Resolver_uses_readonly_query_port_instead_of_owning_SQL(string name,string port) {
        var t=typeof(SirdParticipationStatisticsImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student."+name)!;
        Assert.Contains(t.GetConstructors().SelectMany(c=>c.GetParameters()),p=>p.ParameterType.Name==port);
    }
    [Fact] public void Nullable_ISCED_is_materialized_as_DBNull() {
        var t=SirdParticipationStatisticsDataTable.Create([new(0,"KEY",1,"MASTER","HEDB","U",null,"D","S","INSTUDY","Competition","-","-",0,"Y","N","2026/10/01 00:00:00","Robot",1)]);
        Assert.Equal(DBNull.Value,t.Rows[0]["ISCED_ID"]);
    }
    private static SirdParticipationStatisticsBusinessRulesResult Rules(SirdParticipationStatisticsSourceWorkbook s)=>new SirdParticipationStatisticsApplyBusinessRulesStage(new University(), new Edu(), new Master()).Execute(new SirdParticipationStatisticsValidateStage().Execute(s));
    private static SirdParticipationStatisticsSourceWorkbook Source()=>new("/tmp/高教/input.xlsx","Sheet1",["學年度","學校代碼","學制名稱","學生在學情況","參與競賽獲獎人次","學生論文出版及展演活動-篇數(場數)","學生論文出版及展演活動-人次","在學學生出席國際會議人次"],[new(9,["113","0001","博士班","在學學生","0","17","42","99"])],"importexcel_flat_headers");
    private sealed class University(bool found=true) : IUniversityKeyResolver {public string Mode=>"Legacy";public string Resolve(string id,int row)=>found?$"UNI-{id}":string.Empty;}
    private sealed class Edu : ISirdParticipationEduSystemResolver { public string Mode=>"Dapper";public ResolvedEduSystem Resolve(string? code,string value,int row)=>new("SYSDET-RD1","RD1","博士班"); }
    private sealed class Master : ISirdParticipationRptMstKeyResolver { public string Mode=>"Dapper";public string Resolve(int y,int s,int row) { Assert.Equal(2,s);return "RPTMST1132"; } }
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
