using Microsoft.Data.SqlClient;
using IP.Verification.Infrastructure;

[assembly: CollectionBehavior(DisableTestParallelization = true)]
namespace IP.Verification.Sql.Tests;

public sealed class SchemaMigrationTests
{
    private static IsolatedSqlDatabase Database() => new(
        Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "",
        Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");

    [Theory]
    [InlineData("Server=example.invalid;Database=VerificationMigration;User ID=verification_migration")]
    [InlineData("Server=127.0.0.1,14339;Database=VerificationLegacyReference;User ID=verification_migration")]
    [InlineData("Server=127.0.0.1,14339;Database=VerificationLegacyCatalog;User ID=verification_migration")]
    [InlineData("Server=127.0.0.1,14339;Database=master;User ID=verification_migration")]
    [InlineData("Server=127.0.0.1,14339;Database=VerificationMigration;User ID=sa")]
    [InlineData("Server=127.0.0.1,14339;Database=VerificationMigration;User ID=verification_migration;Failover Partner=example.invalid")]
    public void Invalid_target_is_rejected_without_connecting(string configuration)
    {
        var error = Assert.Throws<InvalidOperationException>(() => new IsolatedSqlDatabase(configuration + ";Password=secret-sentinel", "machine"));
        Assert.DoesNotContain("secret-sentinel", error.Message);
    }

    [Fact]
    public async Task Wrong_container_identity_refuses_open_before_migration()
    {
        var database = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", "wrong-machine");
        await Assert.ThrowsAsync<InvalidOperationException>(() => database.OpenAsync());
    }

    [Fact]
    public async Task Apply_is_repeatable_and_empty_schema_can_round_trip()
    {
        var db = Database(); var migrator = new SchemaMigrator(db);
        await migrator.ApplyAsync(); await AssertReady(db);
        var before = await MigrationRecord(db);
        await migrator.ApplyAsync(); Assert.Equal(before, await MigrationRecord(db));
        await migrator.RevertEmptyAsync();
        await using (var c = await db.OpenAsync()) Assert.Equal(0, await CountTables(c));
        await migrator.ApplyAsync(); await AssertReady(db);
    }

    [Fact]
    public async Task Concurrent_apply_has_one_migration_record()
    {
        var db = Database(); var migrator = new SchemaMigrator(db);
        await migrator.ApplyAsync(); await AssertReady(db); await migrator.RevertEmptyAsync();
        await Task.WhenAll(migrator.ApplyAsync(), new SchemaMigrator(db).ApplyAsync());
        await AssertReady(db);
    }

    [Fact]
    public async Task Ddl_failure_rolls_back_created_objects_and_can_retry()
    {
        var db = Database(); var migrator = new SchemaMigrator(db);
        await migrator.ApplyAsync(); await AssertReady(db); await migrator.RevertEmptyAsync();
        await using var c = await db.OpenAsync();
        // Local test-only fault. It targets exactly one table in this module and is removed in finally.
        await Execute(c, """
            CREATE TRIGGER verification_wi06_fault ON DATABASE FOR CREATE_TABLE AS
            BEGIN
                IF EVENTDATA().value('(/EVENT_INSTANCE/SchemaName)[1]','nvarchar(128)')='verification'
                   AND EVENTDATA().value('(/EVENT_INSTANCE/ObjectName)[1]','nvarchar(128)')='ReportCheck'
                    THROW 51000, 'Synthetic verification migration fault', 1;
            END
            """);
        try
        {
            var error = await Assert.ThrowsAsync<SqlException>(() => migrator.ApplyAsync());
            Assert.Contains(error.Errors.Cast<SqlError>(), item => item.Number == 51000);
            Assert.Equal(0, await CountTables(c));
            using var schema = c.CreateCommand(); schema.CommandText = "SELECT COUNT(*) FROM sys.schemas WHERE name='verification'";
            Assert.Equal(0, (int)(await schema.ExecuteScalarAsync())!);
        }
        finally { await Execute(c, "DROP TRIGGER verification_wi06_fault ON DATABASE"); }
        await migrator.ApplyAsync(); await AssertReady(db);
    }

    [Fact]
    public async Task Drift_is_rejected_and_restoration_is_verifiable()
    {
        var db = Database(); var migrator = new SchemaMigrator(db);
        await migrator.ApplyAsync(); await AssertReady(db);
        await using var c = await db.OpenAsync();
        await Execute(c, "ALTER TABLE verification.ReportCheck ADD __wi06_probe int NULL");
        try { await Assert.ThrowsAsync<InvalidOperationException>(() => migrator.ApplyAsync()); }
        finally { await Execute(c, "ALTER TABLE verification.ReportCheck DROP COLUMN __wi06_probe"); }
        await migrator.ApplyAsync(); await AssertReady(db);
    }

    [Fact]
    public async Task Nonempty_schema_is_not_removed_by_rollback()
    {
        var db = Database(); var migrator = new SchemaMigrator(db);
        await migrator.ApplyAsync(); await AssertReady(db);
        var id = "fixture-" + Guid.NewGuid().ToString("N");
        await using var c = await db.OpenAsync();
        using var insert = c.CreateCommand();
        insert.CommandText = "INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES(@period,'s01')";
        insert.Parameters.AddWithValue("@period", id); await insert.ExecuteNonQueryAsync();
        try
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => migrator.RevertEmptyAsync());
            using var count = c.CreateCommand(); count.CommandText = "SELECT COUNT(*) FROM verification.SchoolVerification WHERE PeriodId=@period";
            count.Parameters.AddWithValue("@period", id); Assert.Equal(1, (int)(await count.ExecuteScalarAsync())!);
        }
        finally
        {
            using var cleanup = c.CreateCommand(); cleanup.CommandText = "DELETE verification.SchoolVerification WHERE PeriodId=@period AND SchoolId='s01'";
            cleanup.Parameters.AddWithValue("@period", id); Assert.Equal(1, await cleanup.ExecuteNonQueryAsync());
        }
        await AssertReady(db);
    }

    [Theory]
    [InlineData("duplicate-report", 2627)]
    [InlineData("missing-school", 547)]
    [InlineData("missing-response", 547)]
    [InlineData("invalid-state", 547)]
    [InlineData("invalid-json", 547)]
    public async Task Database_constraints_reject_inconsistent_foundation_data(string scenario, int expectedNumber)
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await AssertReady(db);
        await using var c = await db.OpenAsync();
        await using var transaction = (SqlTransaction)await c.BeginTransactionAsync();
        await Execute(c, "INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES('fixturep','s01'); INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES('fixturep','s01','r1','report1',N'd1');", transaction);
        var sql = scenario switch
        {
            "duplicate-report" => "INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES('fixturep','s01','r2','report1',N'd1')",
            "missing-school" => "INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES('fixturep','missing','r1','report1',N'd1')",
            "missing-response" => "UPDATE verification.ReportCheck SET State='COMPLETED',ResponseRevision=1,CurrentResponseRevision=1 WHERE PeriodId='fixturep' AND SchoolId='s01' AND CheckId='r1'",
            "invalid-state" => "UPDATE verification.ReportCheck SET State='COMPLETED' WHERE PeriodId='fixturep' AND SchoolId='s01' AND CheckId='r1'",
            _ => "INSERT verification.IdempotencyRecord(KeyHash,ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,ExpiresAtUtc) VALUES(0x01,N'fixture',NEWID(),'Respond','fixture',NEWID(),0x02,N'not-json',DATEADD(day,1,SYSUTCDATETIME()))"
        };
        var error = await Assert.ThrowsAsync<SqlException>(() => Execute(c, sql, transaction));
        Assert.Equal(expectedNumber, error.Number);
        await transaction.RollbackAsync();
    }

    private static async Task AssertReady(IsolatedSqlDatabase db)
    {
        await using var c = await db.OpenAsync(); Assert.Equal(6, await CountTables(c));
        using var command = c.CreateCommand(); command.CommandText = "SELECT COUNT(*) FROM verification.SchemaMigration WHERE Version=1";
        Assert.Equal(1, (int)(await command.ExecuteScalarAsync())!);
    }

    private static async Task<string> MigrationRecord(IsolatedSqlDatabase db)
    {
        await using var c = await db.OpenAsync(); using var command = c.CreateCommand();
        command.CommandText = "SELECT CONCAT(ScriptHash,':',SchemaHash,':',CONVERT(varchar(40),AppliedAtUtc,126)) FROM verification.SchemaMigration WHERE Version=1";
        return (string)(await command.ExecuteScalarAsync())!;
    }

    private static async Task<int> CountTables(SqlConnection c)
    {
        using var command = c.CreateCommand(); command.CommandText = "SELECT COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID('verification')";
        return (int)(await command.ExecuteScalarAsync())!;
    }

    private static async Task Execute(SqlConnection connection, string sql, SqlTransaction? transaction = null)
    {
        using var command = connection.CreateCommand(); command.CommandText = sql; command.Transaction = transaction;
        await command.ExecuteNonQueryAsync();
    }
}
