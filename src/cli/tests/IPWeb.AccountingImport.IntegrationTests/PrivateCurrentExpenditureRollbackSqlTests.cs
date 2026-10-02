using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class PrivateCurrentExpenditureRollbackSqlTests
{
    /// <summary>P13：完整 materialization 的後列失敗，真實配置的序號與所有資料均回滾。</summary>
    [PrivateCurrentExpenditureLocalSqlFact]
    public void Late_materialization_rolls_back_real_sequence_and_all_rows()
    {
        var connectionString = LocalConnection();
        var before = Snapshot(connectionString);
        var adapter = new SqlPrivateCurrentExpenditurePersistence(new SqlAccountingDbContextFactory(connectionString), new DapperSysSequenceService());
        Assert.Throws<ArgumentException>(() => adapter.Commit(Plan("KEY", new string('X', 13)), Request));
        Assert.Equal(before, Snapshot(connectionString));
    }

    /// <summary>P13：測試替身僅注入衝突 key；真實 SQL 配號、bulk 及 transaction 必須回滾。</summary>
    [PrivateCurrentExpenditureLocalSqlFact]
    public void Bulk_primary_key_collision_rolls_back_real_sequence_and_all_rows()
    {
        var connectionString = LocalConnection();
        using var connection = new SqlConnection(connectionString);
        Assert.True(connection.ExecuteScalar<int>("SELECT COUNT(*) FROM dbo.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE") > 0,
            "Run the isolated real-source replay before rollback acceptance.");
        var existing = connection.ExecuteScalar<int>("SELECT MIN(RPT_SEQ) FROM dbo.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE");
        var before = Snapshot(connectionString);
        var adapter = new SqlPrivateCurrentExpenditurePersistence(new SqlAccountingDbContextFactory(connectionString), new CollisionKeys(existing));
        var error = Assert.Throws<SqlException>(() => adapter.Commit(Plan("KEY", "KEY"), Request));
        Assert.Contains(error.Errors.Cast<SqlError>(), item => item.Number is 2627 or 2601);
        Assert.Equal(before, Snapshot(connectionString));
    }

    private static string LocalConnection()
    {
        var value = Environment.GetEnvironmentVariable("IPWEB_PRIVATE_CURRENT_EXPENDITURE_TEST_CONNECTION")!;
        var settings = new SqlConnectionStringBuilder(value);
        Assert.Equal("127.0.0.1,14339", settings.DataSource);
        Assert.Equal("IPWEB_ACCOUNTING_SH01_PRIVATE_CURRENT_EXPENDITURE", settings.InitialCatalog);
        return value;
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

    private sealed class CollisionKeys(int occupiedSequence) : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string id, int count)
        {
            var keys = new DapperSysSequenceService().GetsysKey(context, id, count);
            keys[^1] = ((long)occupiedSequence + 1).ToString("X12");
            return keys;
        }
    }
}

public sealed class PrivateCurrentExpenditureLocalSqlFactAttribute : FactAttribute
{
    public PrivateCurrentExpenditureLocalSqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("IPWEB_PRIVATE_CURRENT_EXPENDITURE_TEST_CONNECTION")))
            Skip = "Requires isolated accounting replay DB via IPWEB_PRIVATE_CURRENT_EXPENDITURE_TEST_CONNECTION.";
    }
}
