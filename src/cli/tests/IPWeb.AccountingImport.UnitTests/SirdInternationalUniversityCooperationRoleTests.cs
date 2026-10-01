using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class SirdInternationalUniversityCooperationRoleTests {
    [Fact] public void Rules_preserve_source_grain()=>Assert.Single(Rules(Source()).Rows);
    [Fact] public void Report_only_parser_has_no_extra_public_entry()=>Assert.Null(typeof(SirdInternationalUniversityCooperationImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.SirdInternationalUniversityCooperationValueParser"));
    [Fact] public void Shape_has_original_target_grain()=>Assert.Equal(4,new SirdInternationalUniversityCooperationShapeTargetStage().Execute(Rules(Source())).Rows.Count);
    [Fact] public void Unsupported_source_precedes_row_failure() {var s=Source() with {FilePath="/tmp/unknown/input.xlsx",Rows=[new(9,[])]};Assert.Equal("UnsupportedDataSource",Assert.Single(Assert.Throws<SirdInternationalUniversityCooperationImportException>(()=>Rules(s)).Issues).Code);}
    [Fact] public void School_lookup_precedes_bad_numeric() {var s=Source();var c=s.Rows[0].Cells.ToArray();c[^1]="invalid";s=s with {Rows=[new(9,c)]};var issue=Assert.Single(Assert.Throws<SirdInternationalUniversityCooperationImportException>(()=>new SirdInternationalUniversityCooperationApplyBusinessRulesStage(new University(false)).Execute(new SirdInternationalUniversityCooperationValidateStage().Execute(s))).Issues);Assert.Equal("UniversityLookupNotFound",issue.Code);Assert.Equal(9,issue.SourceRowNumber);}
    [Fact] public void Ruled_data_has_no_target_discriminator() { var t=Rules(Source()).Rows[0].GetType(); foreach(var n in new[] { "Item", "ItemType", "Area", "Articles", "Count" }) Assert.Null(t.GetProperty(n)); }
    [Theory] [InlineData("高教","HEDB")] [InlineData("技專","TVEDB")]
    public void Shape_keeps_source_major_order_and_all_values(string path,string mode) {
        var s=Source();var c=s.Rows[0].Cells.ToArray();c[1]="0002";
        s=s with { FilePath=$"/tmp/{path}/input.xlsx", Rows=[s.Rows[0],new(10,c)] };
        var b=Rules(s);Assert.Equal(2,b.Rows.Count);var shaped=new SirdInternationalUniversityCooperationShapeTargetStage().Execute(b);
        Assert.Equal(8,shaped.Rows.Count);Assert.All(shaped.Rows.Take(4),r=>Assert.Equal("UNI-0001",r.UniversityKey));Assert.All(shaped.Rows.Skip(4),r=>Assert.Equal("UNI-0002",r.UniversityKey));Assert.All(shaped.Rows,r=>Assert.Equal(mode,r.DataSource));
    }
    [Theory] [InlineData("2147483648")] [InlineData("2147483648.1")]
    public void Above_Int32_after_truncation_is_structured_at_source_field(string raw) {
        var s=Source();var c=s.Rows[0].Cells.ToArray();c[6]=raw;s=s with { Rows=[s.Rows[0],new(10,c)] };
        var issue=Assert.Single(Assert.Throws<SirdInternationalUniversityCooperationImportException>(()=>Rules(s)).Issues);
        Assert.Equal("InvalidCount",issue.Code);Assert.Equal(10,issue.SourceRowNumber);Assert.Equal("ExchangeProgrammeAmount",issue.Field);
    }
    [Theory] [InlineData("2147483647.999",2147483647)] [InlineData("42.9",42)] [InlineData("0",0)]
    public void Original_decimal_truncation_and_valid_upper_boundary_remain(string raw,int value) {
        var s=Source();var c=s.Rows[0].Cells.ToArray();c[6]=raw;s=s with {Rows=[new(9,c)]};
        Assert.Equal(value,new SirdInternationalUniversityCooperationShapeTargetStage().Execute(Rules(s)).Rows[3].Count);
    }

    [Fact] public void Late_RPT_SEQ_overflow_stops_before_any_Bulk_or_Commit() {
        var context=new RecordingDbContext {NextRptSeq=int.MaxValue};
        var p=new SqlSirdInternationalUniversityCooperationPersistence(new RecordingDbContextFactory(context), new StubSysSequenceService());
        var plan=new SirdInternationalUniversityCooperationPrepareWriteStage().Execute(new SirdInternationalUniversityCooperationPrepareWriteInput(new SirdInternationalUniversityCooperationShapeTargetStage().Execute(Rules(Source())),false));
        plan=plan with {Rows=[plan.Rows[0] with {RptSeq=0},plan.Rows[0] with {RptSeq=1}]};
        Assert.Throws<OverflowException>(()=>p.Commit(plan,new("input.xlsx",null,false,"json",SirdInternationalUniversityCooperationPersistenceTarget.Mssql)));
        Assert.Empty(context.BulkTables);Assert.False(context.Committed);
    }
    [Fact] public void Legal_last_Int32_RPT_SEQ_still_writes() {
        var context=new RecordingDbContext {NextRptSeq=int.MaxValue};
        var p=new SqlSirdInternationalUniversityCooperationPersistence(new RecordingDbContextFactory(context), new StubSysSequenceService());
        var plan=new SirdInternationalUniversityCooperationPrepareWriteStage().Execute(new SirdInternationalUniversityCooperationPrepareWriteInput(new SirdInternationalUniversityCooperationShapeTargetStage().Execute(Rules(Source())),false));
        plan=plan with {Rows=[plan.Rows[0] with {RptSeq=0}]};
        p.Commit(plan,new("input.xlsx",null,false,"json",SirdInternationalUniversityCooperationPersistenceTarget.Mssql));
        Assert.Equal(int.MaxValue,Assert.Single(context.BulkTables).Rows[0]["RPT_SEQ"]);Assert.True(context.Committed);
    }
    private static SirdInternationalUniversityCooperationBusinessRulesResult Rules(SirdInternationalUniversityCooperationSourceWorkbook s)=>new SirdInternationalUniversityCooperationApplyBusinessRulesStage(new University()).Execute(new SirdInternationalUniversityCooperationValidateStage().Execute(s));
    private static SirdInternationalUniversityCooperationSourceWorkbook Source()=>new("/tmp/高教/input.xlsx","Sheet1",["學年度","學校代碼","國別代碼","姊妹校數","雙聯學制學校數","交流計畫件數","交流計畫金額"],[new(9,["113","0001","009","0","17","42","99.9"])],"importexcel_flat_headers");
    private sealed class University(bool found=true) : IUniversityKeyResolver {public string Mode=>"Legacy";public string Resolve(string id,int row)=>found?$"UNI-{id}":string.Empty;}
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
