using System.Data;
using System.Text.Json.Nodes;
using Dapper;
using Microsoft.Data.SqlClient;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class FinancialSituationMixedSqlTests
{
    private const string Main = "ACCOUNTING_FINANCIAL_SITUATION";
    private const string Date = "2026/10/02 12:34:56";
    private static string ConnectionString()
    {
        var value = Environment.GetEnvironmentVariable("IPWEB_FINANCIAL_DATE_TEST_CONNECTION")!;
        var s = new SqlConnectionStringBuilder(value);
        Assert.Equal("127.0.0.1,14341",s.DataSource);
        Assert.Equal("IPWEB_ACCOUNTING_SH01_FINANCIAL_SITUATION",s.InitialCatalog);
        return value;
    }
    private static (string Main,string Log,int Seq) Snapshot(string cs)
    {
        using var c = new SqlConnection(cs);
        return (Read(c,null,Main).ToJsonString(),Read(c,null,Main+"_LOG").ToJsonString(),c.ExecuteScalar<int>("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
    }
    private static JsonArray Read(IDbConnection c,IDbTransaction? t,string table)
        => JsonNode.Parse(string.Concat(c.Query<string>($"SELECT * FROM dbo.{table} ORDER BY FINANCIAL_SITUATION_KEY,FINANCIAL_SITUATION_SERIAL_KEY FOR JSON PATH, INCLUDE_NULL_VALUES",transaction:t)))!.AsArray();

    [FinancialSituationLocalSqlFact]
    public void Mixed_insert_and_two_updates_preserve_full_snapshots()
    {
        var cs=ConnectionString(); var before=Snapshot(cs);
        var factory=new Factory(cs,false);
        var result=Run(factory);
        Assert.Equal(1,result.InsertedRowCount); Assert.Equal(2,result.UpdatedRowCount);
        Assert.True(factory.Context!.CommitObserved);
        Assert.Equal(2,factory.Context.Bulks);
        // The test captures all rows at the real SQL transaction's commit boundary, then rolls back its fixture.
        Assert.Equal(before,Snapshot(cs));
    }

    [FinancialSituationLocalSqlFact]
    public void Second_update_failure_rolls_back_insert_log_first_update_and_sequence()
    {
        var cs=ConnectionString(); var before=Snapshot(cs);
        var factory=new Factory(cs,true);
        var error=Assert.Throws<SqlException>(()=>Run(factory));
        Assert.Equal(51001,error.Number);
        Assert.Contains("MT01 second update",error.Message);
        Assert.Equal(2,factory.Context!.Bulks);
        Assert.False(factory.Context.CommitObserved);
        Assert.Equal(before,Snapshot(cs));
        using var c=new SqlConnection(cs);
        Assert.Equal(0,c.ExecuteScalar<int>("SELECT COUNT(*) FROM sys.triggers WHERE name='MT01_Test_Second_Update'"));
    }

    private static FinancialSituationPersistenceResult Run(Factory factory)
    {
        FinancialSituationWritePlanRow Row(string school,string result) => new(7,"temp",1,9999,"ACCOUNTING",school,"113","NONE",null,3,result,"comment","Y","N","Robot",1);
        var plan=new FinancialSituationWritePlan(Main,false,"Legacy",[Row("MT01NEW","insert"),Row("MT01OLD","first"),Row("MT01OLD","ignored")]);
        return new SqlFinancialSituationPersistence(factory,new DapperSysSequenceService(),new SqlFinancialSituationQueryService(),()=>new DateTime(2026,10,2,12,34,56))
            .Commit(plan,new("input.xlsx","sheet",false,"json",null,ReportPersistenceTarget.Mssql));
    }
    private sealed class Factory(string cs,bool fail) : IAccountingDbContextFactory
    {
        public TestContext? Context {get;private set;}
        public IAccountingDbContext Create() => Context=new TestContext(cs,fail);
    }
    private sealed class TestContext : IAccountingDbContext
    {
        private readonly SqlAccountingDbContext inner;
        private readonly JsonArray oldMain,oldLog;
        private readonly int oldSeq;
        public bool CommitObserved {get;private set;}
        public int Bulks {get;private set;}
        public IDbConnection Connection=>inner.Connection;
        public IDbTransaction Transaction=>inner.Transaction;
        public TestContext(string cs,bool fail)
        {
            inner=new(cs);
            try
            {
                Assert.Equal(0,Connection.ExecuteScalar<int>($"SELECT COUNT(*) FROM dbo.{Main} WHERE YEAR=9999",transaction:Transaction));
                Connection.Execute($"""
                    INSERT dbo.{Main} VALUES
                    (91,'MT01OLD00001',1,9999,'ACCOUNTING','MT01OLD','112','IMPROVE',NULL,2,'old1',NULL,'Y','N','2025/01/02 03:04:05','Robot',1),
                    (92,'MT01OLD00002',1,9999,'ACCOUNTING','MT01OLD','111','TRACE','factor',0,'old2','old comment','Y','N','2025/02/03 04:05:06','Robot',1);
                    """,transaction:Transaction);
                oldMain=Read(Connection,Transaction,Main); oldLog=Read(Connection,Transaction,Main+"_LOG");
                oldSeq=Connection.ExecuteScalar<int>("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'",transaction:Transaction);
                if(fail) Connection.Execute($"""
                    CREATE TRIGGER dbo.MT01_Test_Second_Update ON dbo.{Main} AFTER UPDATE AS
                    BEGIN
                      IF (SELECT COUNT(*) FROM dbo.{Main} WHERE YEAR=9999 AND UNIVERSITY_KEY='MT01OLD' AND FINANCIAL_SITUATION_SERIAL_KEY=2)=2
                        THROW 51001, 'MT01 second update after first succeeded', 1;
                    END
                    """,transaction:Transaction);
            }
            catch { inner.Dispose(); throw; }
        }
        public void BulkInsert(DataTable table) {inner.BulkInsert(table);Bulks++;}
        public void Commit()
        {
            var expectedMain=(JsonArray)oldMain.DeepClone(); var expectedLog=(JsonArray)oldLog.DeepClone();
            foreach(var row in expectedMain.Where(r=>r!["YEAR"]!.GetValue<int>()==9999))
            {
                var log=row!.DeepClone(); log["LOG_DATE"]=Date; expectedLog.Add(log);
                row["FINANCIAL_SITUATION_SERIAL_KEY"]=2;row["RESULT"]="first";row["COMMENT"]="comment";row["TRX_DATE"]=Date;
            }
            expectedMain.Add(new JsonObject { ["RPT_SEQ"]=7,["FINANCIAL_SITUATION_KEY"]=(oldSeq+1).ToString("X12"),["FINANCIAL_SITUATION_SERIAL_KEY"]=1,["YEAR"]=9999,["DATA_SOURCE"]="ACCOUNTING",["UNIVERSITY_KEY"]="MT01NEW",["AUDIT_RANGE"]="113",["SITUATION"]="NONE",["FACTOR"]=null,["COUNT"]=3,["RESULT"]="insert",["COMMENT"]="comment",["HAVE_DATA"]="Y",["ACTIVE"]="N",["TRX_DATE"]=Date,["TRX_USER_KEY"]="Robot",["TRX_USER_SERIAL_KEY"]=1 });
            JsonArray Ordered(JsonArray a)=>new(a.OrderBy(r=>r!["FINANCIAL_SITUATION_KEY"]!.GetValue<string>(),StringComparer.Ordinal).ThenBy(r=>r!["FINANCIAL_SITUATION_SERIAL_KEY"]!.GetValue<int>()).Select(r=>r!.DeepClone()).ToArray());
            Assert.True(JsonNode.DeepEquals(Ordered(expectedMain),Read(Connection,Transaction,Main)));
            Assert.True(JsonNode.DeepEquals(Ordered(expectedLog),Read(Connection,Transaction,Main+"_LOG")));
            Assert.Equal(oldSeq+1,Connection.ExecuteScalar<int>("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'",transaction:Transaction));
            CommitObserved=true;
        }
        public void Dispose()=>inner.Dispose();
    }
}
