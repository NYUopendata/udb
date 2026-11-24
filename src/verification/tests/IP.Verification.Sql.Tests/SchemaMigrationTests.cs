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
    [InlineData("Server=127.0.0.1,14339;Database=VerificationMigrationEmpty2;User ID=verification_migration")]
    [InlineData("Server=127.0.0.1,14339;Database=verificationmigrationempty;User ID=verification_migration")]
    [InlineData("Server=127.0.0.1,14339;Database=VerificationMigrationEmpty;User ID=sa")]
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

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task V1_forward_upgrade_preserves_existing_rows_and_v1_record_even_after_v2_ddl_failure(bool injectFailure)
    {
        var db = Database(); var migrator = new SchemaMigrator(db);
        await migrator.ApplyAsync(); await migrator.RevertEmptyAsync();
        await using var c = await db.OpenAsync();
        using var stream = typeof(SchemaMigrator).Assembly.GetManifestResourceStream("IP.Verification.Infrastructure.Migrations.001-first-stage.sql")!;
        using var reader = new StreamReader(stream); var originalScript = await reader.ReadToEndAsync();
        var originalHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(originalScript)));
        Assert.Equal("D013912274C60970074C3422B9075F165892E958AE9D203B78E0184A3830E88F", originalHash);
        await Execute(c, "EXEC('CREATE SCHEMA verification')"); await Execute(c, originalScript);
        await Execute(c, """
            INSERT verification.SchemaMigration(Version,ScriptHash,SchemaHash)
                VALUES(1,'D013912274C60970074C3422B9075F165892E958AE9D203B78E0184A3830E88F','B06A2331225DEDC13F1A9184A75D138FC9052F3D62C69B6FD24E3BC6F6E6F42B');
            INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES('fixture-v1','s01');
            INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision)
                VALUES('fixture-v1','s01','r1','report1',N'existing-version');
            """);
        async Task<string> ReadPreserved()
        {
            using var command = c.CreateCommand();
            command.CommandText = "SELECT c.DataRevision,c.ResponseRevision,c.State,c.Version,s.RequirementRevision,s.Version AS SchoolVersion,m.ScriptHash,m.SchemaHash,m.AppliedAtUtc FROM verification.ReportCheck c JOIN verification.SchoolVerification s ON s.PeriodId=c.PeriodId AND s.SchoolId=c.SchoolId CROSS JOIN verification.SchemaMigration m WHERE c.PeriodId='fixture-v1' AND m.Version=1 FOR JSON PATH";
            return (string)(await command.ExecuteScalarAsync())!;
        }
        var before = await ReadPreserved();
        try
        {
            if (injectFailure)
            {
                await Execute(c, """
                    CREATE TRIGGER verification_wi07_ddl_fault ON DATABASE FOR CREATE_TABLE AS
                    BEGIN
                        IF EVENTDATA().value('(/EVENT_INSTANCE/SchemaName)[1]','nvarchar(128)')='verification'
                           AND EVENTDATA().value('(/EVENT_INSTANCE/ObjectName)[1]','nvarchar(128)')='ReportConfig'
                            THROW 51008,'Synthetic v2 migration fault',1;
                    END
                    """);
                try
                {
                    var error = await Assert.ThrowsAsync<SqlException>(() => migrator.ApplyAsync());
                    Assert.Contains(error.Errors.Cast<SqlError>(), e => e.Number == 51008);
                    Assert.Equal(6, await CountTables(c)); Assert.Equal(before, await ReadPreserved());
                }
                finally { await Execute(c, "DROP TRIGGER verification_wi07_ddl_fault ON DATABASE"); }
            }
            await migrator.ApplyAsync(); await AssertReady(db); Assert.Equal(before, await ReadPreserved());
            await migrator.ApplyAsync(); Assert.Equal(before, await ReadPreserved());
            using var count = c.CreateCommand(); count.CommandText = "SELECT COUNT(*) FROM verification.VerificationStage";
            Assert.Equal(0, (int)(await count.ExecuteScalarAsync())!);
            var repository = new SqlReportRepository(db, TimeSpan.FromMinutes(5));
            const string name = "verificationPeriods/fixture-v1/schoolVerifications/s01/reportChecks/r1";
            var check = await repository.ReadAsync(name); Assert.NotNull(check);
            var actor = new IP.Verification.Application.Authorization.VerificationActor("fixture-issuer", Guid.NewGuid(), "fixture-user");
            var result = await repository.PersistResponseAsync(actor, new(name, check.ETag, check.DataRevision, "", Guid.NewGuid()));
            Assert.Equal(IP.Verification.Application.Persistence.ResponseWriteStatus.ConfigurationMissing, result.Status);
            Assert.Equal(before, await ReadPreserved());
        }
        finally
        {
            await Execute(c, "DELETE verification.ReportCheck WHERE PeriodId='fixture-v1'; DELETE verification.SchoolVerification WHERE PeriodId='fixture-v1';");
            await migrator.ApplyAsync();
        }
    }

    [Theory]
    [InlineData("window")]
    [InlineData("stage")]
    [InlineData("duplicate")]
    [InlineData("closed")]
    public async Task V2_constraints_preserve_stage_identity_window_and_closed_state(string scenario)
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync();
        await using var c = await db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        await Execute(c, "INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES('fixture-constraint','first','2026-01-01','2026-02-01'); INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES('fixture-constraint','c1','r1','first');", t);
        var sql = scenario switch
        {
            "window" => "UPDATE verification.VerificationStage SET CloseTimeUtc=OpenTimeUtc WHERE PeriodId='fixture-constraint'",
            "stage" => "INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES('fixture-constraint','c2','r1','second')",
            "duplicate" => "INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES('fixture-constraint','c2','r1','first')",
            _ => "UPDATE verification.ReportConfig SET State='CLOSED' WHERE PeriodId='fixture-constraint'"
        };
        var error = await Assert.ThrowsAsync<SqlException>(() => Execute(c, sql, t));
        Assert.Equal(scenario == "duplicate" ? 2627 : 547, error.Number);
        await t.RollbackAsync();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task V2_upgrade_preserves_config_versions_and_unknown_history_even_after_ddl_failure(bool injectFailure)
    {
        var db = Database(); var migrator = new SchemaMigrator(db);
        await migrator.ApplyAsync(); await migrator.RevertEmptyAsync();
        await using var c = await db.OpenAsync();
        await Execute(c, "EXEC('CREATE SCHEMA verification')");
        foreach (var file in new[] { "001-first-stage.sql", "002-period-and-config.sql" })
        {
            using var stream = typeof(SchemaMigrator).Assembly.GetManifestResourceStream("IP.Verification.Infrastructure.Migrations." + file)!;
            using var reader = new StreamReader(stream); await Execute(c, await reader.ReadToEndAsync());
        }
        await Execute(c, """
            INSERT verification.SchemaMigration(Version,ScriptHash,SchemaHash) VALUES
            (1,'D013912274C60970074C3422B9075F165892E958AE9D203B78E0184A3830E88F','B06A2331225DEDC13F1A9184A75D138FC9052F3D62C69B6FD24E3BC6F6E6F42B'),
            (2,'5DE25B23934E9D3068005C9352738C0E3836927C865ED2B2F428E665B928D4E1','BCEBFC46D79FABCB494C6EF1D3439EC83D1E01FFD523C6AC445AB624646AAF88');
            INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES('fixture-v2','first','2026-01-01','2026-02-01');
            INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage,State,ClosedAtUtc) VALUES
            ('fixture-v2','c1','r1','first','OPEN',NULL),('fixture-v2','c2','r2','first','CLOSED','2026-01-02');
            """);
        async Task<string> Preserved()
        {
            using var command = c.CreateCommand(); command.CommandText = "SELECT PeriodId,ConfigId,ReportId,Stage,State,ClosedAtUtc,Version FROM verification.ReportConfig ORDER BY ConfigId FOR JSON PATH,INCLUDE_NULL_VALUES";
            return (string)(await command.ExecuteScalarAsync())!;
        }
        var before = await Preserved();
        try
        {
            if (injectFailure)
            {
                await Execute(c, """
                    CREATE TRIGGER verification_wi07_v3_fault ON DATABASE FOR ALTER_TABLE AS
                    BEGIN
                        IF EVENTDATA().value('(/EVENT_INSTANCE/SchemaName)[1]','nvarchar(128)')='verification'
                           AND EVENTDATA().value('(/EVENT_INSTANCE/ObjectName)[1]','nvarchar(128)')='ReportConfig'
                            THROW 51012,'Synthetic v3 migration fault',1;
                    END
                    """);
                try
                {
                    var error = await Assert.ThrowsAsync<SqlException>(() => migrator.ApplyAsync());
                    Assert.Contains(error.Errors.Cast<SqlError>(), x => x.Number == 51012);
                    Assert.Equal(before, await Preserved());
                    using var columns = c.CreateCommand(); columns.CommandText = "SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID('verification.ReportConfig') AND name='CreatedAtUtc'";
                    Assert.Equal(0, (int)(await columns.ExecuteScalarAsync())!);
                }
                finally { await Execute(c, "DROP TRIGGER verification_wi07_v3_fault ON DATABASE"); }
            }
            await migrator.ApplyAsync(); await AssertReady(db); Assert.Equal(before, await Preserved());
            using var metadata = c.CreateCommand(); metadata.CommandText = "SELECT COUNT(*) FROM verification.ReportConfig WHERE PeriodId='fixture-v2' AND DisplayOrder IS NULL AND CreatedAtUtc IS NULL AND CatalogRevision IS NULL";
            Assert.Equal(2, (int)(await metadata.ExecuteScalarAsync())!);
            var version = await MigrationRecord(db); await migrator.ApplyAsync(); Assert.Equal(version, await MigrationRecord(db));
        }
        finally
        {
            await Execute(c, "DELETE verification.ReportConfig WHERE PeriodId='fixture-v2'; DELETE verification.VerificationStage WHERE PeriodId='fixture-v2';");
            await migrator.ApplyAsync();
        }
    }

    private static async Task AssertReady(IsolatedSqlDatabase db)
    {
        await using var c = await db.OpenAsync(); Assert.Equal(25, await CountTables(c));
        using var command = c.CreateCommand(); command.CommandText = "SELECT COUNT(*) FROM verification.SchemaMigration WHERE Version=16";
        Assert.Equal(1, (int)(await command.ExecuteScalarAsync())!);
    }

    private static async Task<string> MigrationRecord(IsolatedSqlDatabase db)
    {
        await using var c = await db.OpenAsync(); using var command = c.CreateCommand();
        command.CommandText = "SELECT CONCAT(ScriptHash,':',SchemaHash,':',CONVERT(varchar(40),AppliedAtUtc,126)) FROM verification.SchemaMigration WHERE Version=16";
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
