using System.Security.Cryptography;
using System.Text;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class StageMigrationTests
{
    private static IsolatedSqlDatabase Database() => new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task V3_upgrade_preserves_stage_dates_versions_and_migration_history_with_failure_retry(bool injectFailure)
    {
        var db = Database(); var migrator = new SchemaMigrator(db); await migrator.ApplyAsync(); await migrator.RevertEmptyAsync();
        await using var c = await db.OpenAsync(); await Execute(c, "EXEC('CREATE SCHEMA verification')");
        var files = new[] { "001-first-stage.sql", "002-period-and-config.sql", "003-config-creation-metadata.sql" };
        var hashes = new[] { "D013912274C60970074C3422B9075F165892E958AE9D203B78E0184A3830E88F", "5DE25B23934E9D3068005C9352738C0E3836927C865ED2B2F428E665B928D4E1", "BBB46AE6161CAD78C221B71EBA9375D7FB459586278398D4EEF6B4B4F50E25AE" };
        for (var i = 0; i < files.Length; i++)
        {
            using var stream = typeof(SchemaMigrator).Assembly.GetManifestResourceStream("IP.Verification.Infrastructure.Migrations." + files[i])!;
            using var reader = new StreamReader(stream); var sql = await reader.ReadToEndAsync();
            Assert.Equal(hashes[i], Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sql)))); await Execute(c, sql);
        }
        await Execute(c, """
            INSERT verification.SchemaMigration(Version,ScriptHash,SchemaHash) VALUES
            (1,'D013912274C60970074C3422B9075F165892E958AE9D203B78E0184A3830E88F','B06A2331225DEDC13F1A9184A75D138FC9052F3D62C69B6FD24E3BC6F6E6F42B'),
            (2,'5DE25B23934E9D3068005C9352738C0E3836927C865ED2B2F428E665B928D4E1','BCEBFC46D79FABCB494C6EF1D3439EC83D1E01FFD523C6AC445AB624646AAF88'),
            (3,'BBB46AE6161CAD78C221B71EBA9375D7FB459586278398D4EEF6B4B4F50E25AE','1CB199D5738183C9594141047BF0817AE48DF0F59F734D8CE375A245B19CC7A5');
            INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES
            ('fixture-v3','first','2026-01-01','2026-02-01'),('fixture-v3','second','2026-02-02','2026-03-01');
            INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage,State,ClosedAtUtc,DisplayOrder,CreatedAtUtc,CatalogRevision)
            VALUES('fixture-v3','c1','r1','first','CLOSED','2026-01-02',5,'2025-12-31',N'known-v3');
            """);
        async Task<string> Snapshot()
        {
            var stages = await Scalar(c, "SELECT PeriodId,Stage,OpenTimeUtc,CloseTimeUtc,Version FROM verification.VerificationStage ORDER BY Stage FOR JSON PATH");
            var configs = await Scalar(c, "SELECT PeriodId,ConfigId,ReportId,Stage,State,ClosedAtUtc,Version,DisplayOrder,CreatedAtUtc,CatalogRevision FROM verification.ReportConfig FOR JSON PATH,INCLUDE_NULL_VALUES");
            var history = await Scalar(c, "SELECT * FROM verification.SchemaMigration WHERE Version<=3 ORDER BY Version FOR JSON PATH");
            return stages + "\n" + configs + "\n" + history;
        }
        var before = await Snapshot();
        try
        {
            if (injectFailure)
            {
                await Execute(c, """
                    CREATE TRIGGER verification_wi07_v4_fault ON DATABASE FOR ALTER_TABLE AS
                    BEGIN
                        IF EVENTDATA().value('(/EVENT_INSTANCE/SchemaName)[1]','nvarchar(128)')='verification'
                           AND EVENTDATA().value('(/EVENT_INSTANCE/ObjectName)[1]','nvarchar(128)')='VerificationStage'
                            THROW 51022,'Synthetic v4 migration fault',1;
                    END
                    """);
                try
                {
                    var error = await Assert.ThrowsAsync<SqlException>(() => migrator.ApplyAsync());
                    Assert.Contains(error.Errors.Cast<SqlError>(), e => e.Number == 51022);
                    Assert.Equal(before, await Snapshot());
                    Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID('verification.VerificationStage') AND name='CreatedAtUtc'"));
                    Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM verification.SchemaMigration WHERE Version=4"));
                }
                finally { await Execute(c, "DROP TRIGGER verification_wi07_v4_fault ON DATABASE"); }
            }
            await migrator.ApplyAsync(); Assert.Equal(before, await Snapshot());
            Assert.Equal(2, await Scalar(c, "SELECT COUNT(*) FROM verification.VerificationStage WHERE CreatedAtUtc IS NULL AND CatalogRevision IS NULL"));
            Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.SchemaMigration WHERE Version=4"));
            var v4 = await Scalar(c, "SELECT * FROM verification.SchemaMigration WHERE Version=4 FOR JSON PATH");
            await migrator.ApplyAsync(); Assert.Equal(v4, await Scalar(c, "SELECT * FROM verification.SchemaMigration WHERE Version=4 FOR JSON PATH"));
            var repo = new SqlStageRepository(db, TimeSpan.FromMinutes(5));
            Assert.Null((await repo.ReadAsync("verificationPeriods/fixture-v3/stages/first"))!.CreateTime);
            Assert.Equal(before, await Snapshot());
        }
        finally
        {
            await Execute(c, "DELETE verification.ReportConfig WHERE PeriodId='fixture-v3'; DELETE verification.VerificationStage WHERE PeriodId='fixture-v3';");
            await migrator.ApplyAsync();
        }
    }

    [Theory]
    [InlineData("missing-time")]
    [InlineData("missing-revision")]
    [InlineData("blank-revision")]
    public async Task Partial_or_blank_stage_creation_metadata_is_rejected(string variant)
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync();
        await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        using var cmd = c.CreateCommand(); cmd.Transaction = t;
        cmd.CommandText = "INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc,CreatedAtUtc,CatalogRevision) VALUES('fixture-v4-constraint','first','2026-01-01','2026-02-01',@time,@revision)";
        cmd.Parameters.Add("@time", System.Data.SqlDbType.DateTime2).Value = variant == "missing-time" ? DBNull.Value : DateTime.UtcNow;
        cmd.Parameters.Add("@revision", System.Data.SqlDbType.NVarChar, -1).Value = variant == "missing-revision" ? DBNull.Value : variant == "blank-revision" ? " " : "v1";
        Assert.Equal(547, (await Assert.ThrowsAsync<SqlException>(() => cmd.ExecuteNonQueryAsync())).Number); await t.RollbackAsync();
    }

    private static async Task Execute(SqlConnection c, string sql)
    { using var cmd = c.CreateCommand(); cmd.CommandText = sql; await cmd.ExecuteNonQueryAsync(); }
    private static async Task<object?> Scalar(SqlConnection c, string sql)
    { using var cmd = c.CreateCommand(); cmd.CommandText = sql; return await cmd.ExecuteScalarAsync(); }
}
