using System.Data;
using System.Text.Json.Nodes;
using Dapper;
using Microsoft.Data.SqlClient;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class FinancialSituationMixedSqlTests
{
    private const string Main = "ACCOUNTING_FINANCIAL_SITUATION";
    private const string Date = "2026/01/02 12:34:56";
    private static LocalSqlDatabase CreateDatabase(bool logIdentity)
    {
        var database = new LocalSqlDatabase();
        try
        {
            database.CreateSequence(0);
            database.CreateFinancialTables(logIdentity);
            database.Execute($"""
                INSERT dbo.{Main} VALUES
                ('OLD000000001',1,114,'ACCOUNTING','OLD','112','IMPROVE',NULL,2,'old1',NULL,'Y','N','2025/01/02 03:04:05','Robot',1),
                ('OLD000000002',1,114,'ACCOUNTING','OLD','111','TRACE','factor',0,'old2','old comment','Y','N','2025/02/03 04:05:06','Robot',1);
                """);
            return database;
        }
        catch { database.Dispose(); throw; }
    }
    private static (string Main,string Log,int Seq) Snapshot(string cs)
    {
        using var c = new SqlConnection(cs);
        return (Read(c,null,Main).ToJsonString(),Read(c,null,Main+"_LOG").ToJsonString(),c.ExecuteScalar<int>("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
    }
    private static JsonArray Read(IDbConnection c,IDbTransaction? t,string table)
        => JsonNode.Parse(c.ExecuteScalar<string>($"SELECT COALESCE((SELECT * FROM dbo.{table} ORDER BY FINANCIAL_SITUATION_KEY,FINANCIAL_SITUATION_SERIAL_KEY FOR JSON PATH, INCLUDE_NULL_VALUES),N'[]') AS Json",transaction:t)!)!.AsArray();

    [LocalSqlTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Mixed_insert_and_two_updates_preserve_full_snapshots(bool logIdentity)
    {
        using var database = CreateDatabase(logIdentity);
        var cs=database.ConnectionString;
        var factory=new Factory(cs,false,logIdentity);
        var result=Run(factory);
        Assert.Equal(1,result.InsertedRowCount); Assert.Equal(2,result.UpdatedRowCount);
        Assert.True(factory.Context!.CommitObserved);
        Assert.Equal(2,factory.Context.Bulks);
        // New connection after the real commit verifies every main/LOG column and sequence.
        Assert.Equal(factory.Context.ExpectedState!.Value,Snapshot(cs));
    }

    [LocalSqlTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Second_update_failure_rolls_back_insert_log_first_update_and_sequence(bool logIdentity)
    {
        using var database = CreateDatabase(logIdentity);
        var cs=database.ConnectionString; var before=Snapshot(cs);
        var factory=new Factory(cs,true,logIdentity);
        var error=Assert.Throws<SqlException>(()=>Run(factory));
        Assert.Equal(51001,error.Number);
        Assert.Contains("Second update",error.Message);
        Assert.Equal(2,factory.Context!.Bulks);
        Assert.False(factory.Context.CommitObserved);
        Assert.Equal(before,Snapshot(cs));
        using var c=new SqlConnection(cs);
        Assert.Equal(0,c.ExecuteScalar<int>("SELECT COUNT(*) FROM sys.triggers WHERE name='RejectSecondUpdate'"));
        // Failed bulk/update consumed identity values, but the business sequence rolled back.
        var nextMain=c.ExecuteScalar<int>("SELECT CONVERT(int,IDENT_CURRENT('dbo.ACCOUNTING_FINANCIAL_SITUATION')+IDENT_INCR('dbo.ACCOUNTING_FINANCIAL_SITUATION'))");
        var nextLog=logIdentity ? c.ExecuteScalar<int>("SELECT CONVERT(int,IDENT_CURRENT('dbo.ACCOUNTING_FINANCIAL_SITUATION_LOG')+IDENT_INCR('dbo.ACCOUNTING_FINANCIAL_SITUATION_LOG'))") : 0;
        Assert.True(nextMain>107);
        if(logIdentity) Assert.True(nextLog>1008);
        // Capture the next expected identities BEFORE retry, never from committed target rows.
        var retry = new Factory(cs,false,logIdentity,nextMain,nextLog);
        Run(retry);
        Assert.True(retry.Context!.CommitObserved);
        Assert.Equal(retry.Context.ExpectedState!.Value,Snapshot(cs));
    }

    private static FinancialSituationPersistenceResult Run(Factory factory)
    {
        FinancialSituationWritePlanRow Row(string school,string result) => new(7,"temp",1,114,"ACCOUNTING",school,"113","NONE",null,3,result,"comment","Y","N","Robot",1);
        var plan=new FinancialSituationWritePlan(Main,false,"Legacy",[Row("NEW","insert"),Row("OLD","first"),Row("OLD","ignored")]);
        return new SqlFinancialSituationPersistence(factory,new DapperSysSequenceService(database: null),new SqlFinancialSituationQueryService(),()=>new DateTime(2026,1,2,12,34,56))
            .Commit(plan,new("input.xlsx","sheet",false,"json",null,ReportPersistenceTarget.Mssql));
    }
    private sealed class Factory(string cs,bool fail,bool logIdentity,int mainFirst=107,int logFirst=1001) : IAccountingDbContextFactory
    {
        public TestContext? Context {get;private set;}
        public IAccountingDbContext Create() => Context=new TestContext(cs,fail,logIdentity,mainFirst,logFirst);
    }
    private sealed class TestContext : IAccountingDbContext
    {
        private readonly SqlAccountingDbContext inner;
        private readonly JsonArray oldMain,oldLog;
        private readonly int oldSeq;
        private readonly bool logIdentity;
        private readonly int mainFirst, logFirst;
        public bool CommitObserved {get;private set;}
        public (string Main,string Log,int Seq)? ExpectedState {get;private set;}
        public int Bulks {get;private set;}
        public IDbConnection Connection=>inner.Connection;
        public IDbTransaction Transaction=>inner.Transaction;
        public TestContext(string cs,bool fail,bool logIdentity,int mainFirst,int logFirst)
        {
            inner=new(cs);
            this.logIdentity=logIdentity;this.mainFirst=mainFirst;this.logFirst=logFirst;
            try
            {
                oldMain=Read(Connection,Transaction,Main); oldLog=Read(Connection,Transaction,Main+"_LOG");
                oldSeq=Connection.ExecuteScalar<int>("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'",transaction:Transaction);
                if(fail) Connection.Execute($"""
                    CREATE TRIGGER dbo.RejectSecondUpdate ON dbo.{Main} AFTER UPDATE AS
                    BEGIN
                      IF (SELECT COUNT(*) FROM dbo.{Main} WHERE YEAR=114 AND UNIVERSITY_KEY='OLD' AND FINANCIAL_SITUATION_SERIAL_KEY=2)=2
                        THROW 51001, 'Second update after first succeeded', 1;
                    END
                    """,transaction:Transaction);
            }
            catch { inner.Dispose(); throw; }
        }
        public void BulkInsert(DataTable table) {inner.BulkInsert(table);Bulks++;}
        public void Commit()
        {
            var expectedMain=(JsonArray)oldMain.DeepClone(); var expectedLog=(JsonArray)oldLog.DeepClone();
            foreach(var row in expectedMain.Where(r=>r!["YEAR"]!.GetValue<int>()==114))
            {
                var log=row!.DeepClone(); log["LOG_DATE"]=Date; expectedLog.Add(log);
                row["FINANCIAL_SITUATION_SERIAL_KEY"]=2;row["RESULT"]="first";row["COMMENT"]="comment";row["TRX_DATE"]=Date;
            }
            expectedMain.Add(new JsonObject { ["RPT_SEQ"]=mainFirst,["FINANCIAL_SITUATION_KEY"]=(oldSeq+1).ToString("X12"),["FINANCIAL_SITUATION_SERIAL_KEY"]=1,["YEAR"]=114,["DATA_SOURCE"]="ACCOUNTING",["UNIVERSITY_KEY"]="NEW",["AUDIT_RANGE"]="113",["SITUATION"]="NONE",["FACTOR"]=null,["COUNT"]=3,["RESULT"]="insert",["COMMENT"]="comment",["HAVE_DATA"]="Y",["ACTIVE"]="N",["TRX_DATE"]=Date,["TRX_USER_KEY"]="Robot",["TRX_USER_SERIAL_KEY"]=1 });
            JsonArray Ordered(JsonArray a)=>new(a.OrderBy(r=>r!["FINANCIAL_SITUATION_KEY"]!.GetValue<string>(),StringComparer.Ordinal).ThenBy(r=>r!["FINANCIAL_SITUATION_SERIAL_KEY"]!.GetValue<int>()).Select(r=>r!.DeepClone()).ToArray());
            Assert.Equal(Ordered(expectedMain).ToJsonString(),Read(Connection,Transaction,Main).ToJsonString());
            var actualLog=Read(Connection,Transaction,Main+"_LOG");
            if(logIdentity)
            {
                Assert.Equal(new[] {logFirst,logFirst+7},actualLog.Select(r=>r!["RPT_SEQ"]!.GetValue<int>()).OrderBy(v=>v));
                var comparable=(JsonArray)actualLog.DeepClone();
                foreach(var row in comparable)
                    row!["RPT_SEQ"]=expectedLog.Single(e=>e!["FINANCIAL_SITUATION_KEY"]!.GetValue<string>()==row!["FINANCIAL_SITUATION_KEY"]!.GetValue<string>())!["RPT_SEQ"]!.DeepClone();
                Assert.True(JsonNode.DeepEquals(Ordered(expectedLog),Ordered(comparable)));
            }
            else Assert.True(JsonNode.DeepEquals(Ordered(expectedLog),actualLog));
            Assert.Equal(oldSeq+1,Connection.ExecuteScalar<int>("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'",transaction:Transaction));
            ExpectedState=(Ordered(expectedMain).ToJsonString(),actualLog.ToJsonString(),oldSeq+1);
            inner.Commit();
            CommitObserved=true;
        }
        public void Dispose()=>inner.Dispose();
    }
}
