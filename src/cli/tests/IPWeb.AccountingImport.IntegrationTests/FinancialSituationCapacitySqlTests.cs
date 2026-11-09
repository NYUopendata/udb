using System.Data;
using Dapper;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class FinancialSituationCapacitySqlTests
{
    [LocalSqlTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Serial_overflow_rejects_all_writes_and_rolls_back_allocated_sequence(bool logIdentity)
    {
        using var db = CreateDatabase(int.MaxValue, logIdentity);
        var before = Snapshot(db);
        var factory = new ObservedFactory(db.ConnectionString);
        Assert.Throws<OverflowException>(() => Run(factory));
        Assert.Equal(1,factory.Context!.AllocatedAtDispose);
        Assert.Equal(0,factory.Context.Bulks);
        Assert.False(factory.Context.Committed);
        Assert.Equal(before,Snapshot(db));
    }

    [LocalSqlTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Last_legal_serial_commits_mixed_insert_update_and_old_log_durably(bool logIdentity)
    {
        using var db = CreateDatabase(int.MaxValue-1, logIdentity);
        var old = db.Scalar<string>("SELECT * FROM dbo.ACCOUNTING_FINANCIAL_SITUATION FOR JSON PATH, INCLUDE_NULL_VALUES");
        var factory = new ObservedFactory(db.ConnectionString);
        var result = Run(factory);
        Assert.True(factory.Context!.Committed);
        Assert.Equal(2,factory.Context.Bulks);
        Assert.Equal(1,result.InsertedRowCount);
        Assert.Equal(1,result.UpdatedRowCount);
        Assert.Equal(1,db.Scalar<long>("SELECT NOW_VALUE FROM dbo.SYS_SEQ"));
        Assert.Equal(2,db.Scalar<int>("SELECT COUNT(*) FROM dbo.ACCOUNTING_FINANCIAL_SITUATION"));
        Assert.Equal(int.MaxValue,db.Scalar<int>("SELECT FINANCIAL_SITUATION_SERIAL_KEY FROM dbo.ACCOUNTING_FINANCIAL_SITUATION WHERE UNIVERSITY_KEY='OLD'"));
        Assert.Equal("replacement",db.Scalar<string>("SELECT RESULT FROM dbo.ACCOUNTING_FINANCIAL_SITUATION WHERE UNIVERSITY_KEY='OLD'"));
        Assert.Equal("000000000001",db.Scalar<string>("SELECT FINANCIAL_SITUATION_KEY FROM dbo.ACCOUNTING_FINANCIAL_SITUATION WHERE UNIVERSITY_KEY='NEW'"));
        var log = System.Text.Json.Nodes.JsonNode.Parse(db.Scalar<string>("SELECT * FROM dbo.ACCOUNTING_FINANCIAL_SITUATION_LOG FOR JSON PATH, INCLUDE_NULL_VALUES"))!.AsArray();
        Assert.Single(log);
        Assert.Equal("2026/01/02 03:04:05",log[0]!["LOG_DATE"]!.GetValue<string>());
        log[0]!.AsObject().Remove("LOG_DATE");
        Assert.Equal(logIdentity ? 1001 : 101, log[0]!["RPT_SEQ"]!.GetValue<int>());
        if (logIdentity) log[0]!["RPT_SEQ"] = 101;
        Assert.True(System.Text.Json.Nodes.JsonNode.DeepEquals(System.Text.Json.Nodes.JsonNode.Parse(old),log));
        var expected = System.Text.Json.Nodes.JsonNode.Parse(old)!.AsArray();
        expected[0]!["FINANCIAL_SITUATION_SERIAL_KEY"] = int.MaxValue;
        expected[0]!["RESULT"] = "replacement";
        expected[0]!["COMMENT"] = "comment";
        expected[0]!["TRX_DATE"] = "2026/01/02 03:04:05";
        expected.Insert(0,new System.Text.Json.Nodes.JsonObject
        {
            ["RPT_SEQ"]=104,["FINANCIAL_SITUATION_KEY"]="000000000001",
            ["FINANCIAL_SITUATION_SERIAL_KEY"]=1,["YEAR"]=114,["DATA_SOURCE"]="ACCOUNTING",
            ["UNIVERSITY_KEY"]="NEW",["AUDIT_RANGE"]="113",["SITUATION"]="NONE",["FACTOR"]=null,
            ["COUNT"]=3,["RESULT"]="replacement",["COMMENT"]="comment",["HAVE_DATA"]="Y",
            ["ACTIVE"]="N",["TRX_DATE"]="2026/01/02 03:04:05",["TRX_USER_KEY"]="Robot",["TRX_USER_SERIAL_KEY"]=1
        });
        Assert.True(System.Text.Json.Nodes.JsonNode.DeepEquals(expected,
            System.Text.Json.Nodes.JsonNode.Parse(Snapshot(db).Main)));
    }

    private static LocalSqlDatabase CreateDatabase(int serial, bool logIdentity)
    {
        var db = new LocalSqlDatabase();
        try
        {
            db.CreateSequence(0);
            db.CreateFinancialTables(logIdentity);
            db.Execute("""
                INSERT dbo.ACCOUNTING_FINANCIAL_SITUATION VALUES
                ('OLD000000001',@serial,114,'ACCOUNTING','OLD','113','NONE',NULL,3,'original',NULL,'Y','N','2025/01/02 03:04:05','Robot',1);
                """,new { serial });
            return db;
        }
        catch { db.Dispose(); throw; }
    }

    private static (string Main,string Log,long Sequence) Snapshot(LocalSqlDatabase db) => (
        db.Scalar<string>("SELECT * FROM dbo.ACCOUNTING_FINANCIAL_SITUATION ORDER BY FINANCIAL_SITUATION_KEY FOR JSON PATH, INCLUDE_NULL_VALUES"),
        db.Scalar<string>("SELECT * FROM dbo.ACCOUNTING_FINANCIAL_SITUATION_LOG ORDER BY FINANCIAL_SITUATION_KEY FOR JSON PATH, INCLUDE_NULL_VALUES"),
        db.Scalar<long>("SELECT NOW_VALUE FROM dbo.SYS_SEQ"));

    private static FinancialSituationPersistenceResult Run(ObservedFactory factory)
    {
        FinancialSituationWritePlanRow Row(string school) => new(7,"temp",1,114,"ACCOUNTING",school,"113","NONE",null,3,"replacement","comment","Y","N","Robot",1);
        var plan = new FinancialSituationWritePlan("ACCOUNTING_FINANCIAL_SITUATION",false,"Legacy",[Row("NEW"),Row("OLD")]);
        return new SqlFinancialSituationPersistence(factory,new DapperSysSequenceService(database: null),new SqlFinancialSituationQueryService(),()=>new DateTime(2026,1,2,3,4,5))
            .Commit(plan,new("input.xlsx","sheet",false,"json",null,ReportPersistenceTarget.Mssql));
    }

    private sealed class ObservedFactory(string cs) : IAccountingDbContextFactory
    {
        public ObservedContext? Context { get; private set; }
        public IAccountingDbContext Create() => Context = new ObservedContext(cs);
    }
    private sealed class ObservedContext(string cs) : IAccountingDbContext
    {
        private readonly SqlAccountingDbContext inner = new(cs);
        public IDbConnection Connection => inner.Connection;
        public IDbTransaction Transaction => inner.Transaction;
        public int Bulks { get; private set; }
        public bool Committed { get; private set; }
        public long AllocatedAtDispose { get; private set; }
        public void BulkInsert(DataTable table) { Bulks++; inner.BulkInsert(table); }
        public void Commit() { inner.Commit(); Committed = true; }
        public void Dispose()
        {
            try
            {
                if (!Committed) AllocatedAtDispose = Connection.ExecuteScalar<long>("SELECT NOW_VALUE FROM dbo.SYS_SEQ",transaction:Transaction);
            }
            finally { inner.Dispose(); }
        }
    }
}
