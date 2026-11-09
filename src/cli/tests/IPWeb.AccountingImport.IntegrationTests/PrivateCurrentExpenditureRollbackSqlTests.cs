using Dapper;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class PrivateCurrentExpenditureRollbackSqlTests
{
    /// <summary>完整 materialization 的後列失敗，真實配置的序號與所有資料均回滾。</summary>
    [LocalSqlFact]
    public void Late_materialization_rolls_back_real_sequence_and_all_rows()
    {
        using var database = new LocalSqlDatabase();
        AccountingRollbackSchema.Create(database, "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE");
        var connectionString = database.ConnectionString;
        var before = Snapshot(connectionString);
        var adapter = new SqlPrivateCurrentExpenditurePersistence(new SqlAccountingDbContextFactory(connectionString), new DapperSysSequenceService(database: null));
        Assert.Throws<ArgumentException>(() => adapter.Commit(Plan("KEY", new string('X', 13)), Request));
        Assert.Equal(before, Snapshot(connectionString));
    }

    /// <summary>測試替身僅注入衝突 key；真實 SQL 配號、bulk 及 transaction 必須回滾。</summary>
    [LocalSqlFact]
    public void Bulk_primary_key_collision_rolls_back_real_sequence_and_all_rows()
    {
        using var database = new LocalSqlDatabase();
        AccountingRollbackSchema.Create(database, "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE");
        var connectionString = database.ConnectionString;
        using var connection = new SqlConnection(connectionString);
        var existing = connection.ExecuteScalar<string>("SELECT MIN(CURRENT_EXPENDITURE_KEY) FROM dbo.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE");
        var before = Snapshot(connectionString);
        var adapter = new SqlPrivateCurrentExpenditurePersistence(new SqlAccountingDbContextFactory(connectionString), new CollisionKeys(existing!));
        var error = Assert.Throws<SqlException>(() => adapter.Commit(Plan("KEY", "KEY"), Request));
        Assert.Contains(error.Errors.Cast<SqlError>(), item => item.Number is 2627 or 2601);
        Assert.Contains("UX_TEST_BUSINESS_KEY", error.Message);
        Assert.Equal(before, Snapshot(connectionString));
    }

    /// <summary>兩輪匯入由 DB identity 配號，與真正 SYS_SEQ key 獨立，保留舊列。</summary>
    [LocalSqlFact]
    public void Repeated_import_uses_database_identity_independent_of_business_keys()
    {
        using var database = new LocalSqlDatabase();
        AccountingRollbackSchema.Create(database, "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE");
        using var connection = new SqlConnection(database.ConnectionString);
        var original = connection.ExecuteScalar<string>("SELECT * FROM dbo.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE WHERE CURRENT_EXPENDITURE_KEY='000000000001' FOR JSON PATH, INCLUDE_NULL_VALUES");
        var adapter = new SqlPrivateCurrentExpenditurePersistence(new SqlAccountingDbContextFactory(database.ConnectionString), new DapperSysSequenceService(database: null));
        adapter.Commit(Plan("KEY", "KEY"), Request);
        var firstRound = string.Concat(connection.Query<string>("SELECT * FROM dbo.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE ORDER BY RPT_SEQ FOR JSON PATH, INCLUDE_NULL_VALUES"));
        adapter.Commit(Plan("KEY", "KEY"), Request);
        var preserved = string.Concat(connection.Query<string>("SELECT * FROM dbo.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE WHERE RPT_SEQ <= 107 ORDER BY RPT_SEQ FOR JSON PATH, INCLUDE_NULL_VALUES"));
        Assert.Equal(firstRound, preserved);
        Assert.Equal(new[] {101,104,107,110,113}, connection.Query<int>("SELECT RPT_SEQ FROM dbo.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE ORDER BY RPT_SEQ").ToArray());
        Assert.Equal(Enumerable.Range(1,5).Select(i => i.ToString("X12")), connection.Query<string>("SELECT CURRENT_EXPENDITURE_KEY FROM dbo.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE ORDER BY CURRENT_EXPENDITURE_KEY"));
        Assert.Equal(5, connection.ExecuteScalar<int>("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(original, connection.ExecuteScalar<string>("SELECT * FROM dbo.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE WHERE CURRENT_EXPENDITURE_KEY='000000000001' FOR JSON PATH, INCLUDE_NULL_VALUES"));
    }

    private static (string Rows, int Sequence) Snapshot(string connectionString)
    {
        using var connection = new SqlConnection(connectionString);
        var rows = string.Concat(connection.Query<string>("SELECT * FROM dbo.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE ORDER BY RPT_SEQ FOR JSON PATH, INCLUDE_NULL_VALUES"));
        return (rows, connection.ExecuteScalar<int>("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
    }

    private static readonly ImportRequest Request = new("input.xlsx", "財2-7", false, "json", null, ReportPersistenceTarget.Mssql);
    private static PrivateCurrentExpenditureWritePlan Plan(params string[] keys) => new("ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE", false, "Legacy",
        keys.Select((key, i) => new PrivateCurrentExpenditureWritePlanRow(i, "temporary", 1, 113, "SY", "ACCOUNTING", key, "PERSONNEL", 1m, 2m, "Y", "N", "Robot", 1)).ToArray());

    private sealed class CollisionKeys(string occupiedKey) : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string id, int count)
        {
            var keys = new DapperSysSequenceService(database: null).GetsysKey(context, id, count);
            keys[^1] = occupiedKey;
            return keys;
        }
    }
}
