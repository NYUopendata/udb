using System.Security.Cryptography;
using System.Text;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class ConfigUpdateMigrationTests
{
    private static IsolatedSqlDatabase Database() => new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");

    [Theory]
    [InlineData("none")]
    [InlineData("add-column")]
    [InlineData("drop-constraint")]
    [InlineData("add-constraint")]
    public async Task V6_nonempty_upgrade_preserves_all_facts_and_versions_and_can_retry_after_each_ddl_fault(string fault)
    {
        var db = Database(); var migrator = new SchemaMigrator(db); await migrator.ApplyAsync();
        await using var c = await db.OpenAsync();
        var records = new List<(int Version, string Script, string Schema, DateTime Applied)>();
        using (var command = c.CreateCommand())
        {
            command.CommandText = "SELECT Version,ScriptHash,SchemaHash,AppliedAtUtc FROM verification.SchemaMigration WHERE Version<=6 ORDER BY Version";
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync()) records.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetDateTime(3)));
        }
        Assert.Equal(6, records.Count);
        await migrator.RevertEmptyAsync(); await Execute(c, "EXEC('CREATE SCHEMA verification')");
        string[] files = ["001-first-stage.sql", "002-period-and-config.sql", "003-config-creation-metadata.sql", "004-stage-creation-metadata.sql", "005-school-progress-evidence.sql", "006-period-school-roster.sql"];
        foreach (var record in records)
        {
            using var stream = typeof(SchemaMigrator).Assembly.GetManifestResourceStream("IP.Verification.Infrastructure.Migrations." + files[record.Version - 1])!;
            using var reader = new StreamReader(stream); var script = await reader.ReadToEndAsync();
            Assert.Equal(record.Script, Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(script)))); await Execute(c, script);
            using var insert = c.CreateCommand(); insert.CommandText = "INSERT verification.SchemaMigration(Version,ScriptHash,SchemaHash,AppliedAtUtc) VALUES(@v,@script,@schema,@at)";
            insert.Parameters.AddWithValue("@v", record.Version); insert.Parameters.AddWithValue("@script", record.Script); insert.Parameters.AddWithValue("@schema", record.Schema); insert.Parameters.AddWithValue("@at", record.Applied);
            await insert.ExecuteNonQueryAsync();
        }
        await Execute(c, Seed);
        var before = await Snapshot(c); var oldConstraint = await Constraint(c);
        try
        {
            if (fault != "none")
            {
                var reached = fault switch
                {
                    "add-column" => "EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('verification.ReportConfig') AND name='UpdatedAtUtc')",
                    "drop-constraint" => "NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID('verification.ReportConfig') AND name='CK_Config_CreationMetadata')",
                    _ => "EXISTS(SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID('verification.ReportConfig') AND name='CK_Config_CreationMetadata' AND definition NOT LIKE '%DisplayOrder%')"
                };
                // Check catalog state to distinguish each ALTER, even if EVENTDATA contains the entire batch.
                await Execute(c, $"""
                    CREATE TRIGGER verification_wi07_v7_fault ON DATABASE FOR ALTER_TABLE AS
                    BEGIN
                        IF EVENTDATA().value('(/EVENT_INSTANCE/SchemaName)[1]','nvarchar(128)')='verification'
                           AND EVENTDATA().value('(/EVENT_INSTANCE/ObjectName)[1]','nvarchar(128)')='ReportConfig'
                           AND {reached}
                            THROW 51027,'Synthetic v7 migration fault',1;
                    END
                    """);
                try
                {
                    Assert.Contains((await Assert.ThrowsAsync<SqlException>(() => migrator.ApplyAsync())).Errors.Cast<SqlError>(), x => x.Number == 51027);
                    Assert.Equal(before, await Snapshot(c)); Assert.Equal(oldConstraint, await Constraint(c));
                    Assert.Equal(6, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));
                    Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID('verification.ReportConfig') AND name='UpdatedAtUtc'"));
                }
                finally { await Execute(c, "DROP TRIGGER verification_wi07_v7_fault ON DATABASE"); }
            }
            await migrator.ApplyAsync();
            Assert.Equal(14, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));
            Assert.Equal(before, await Snapshot(c));
            Assert.Equal(4, await Scalar(c, "SELECT COUNT(*) FROM verification.ReportConfig WHERE UpdatedAtUtc IS NULL"));
            Assert.NotEqual(oldConstraint, await Constraint(c));
            Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM sys.default_constraints d JOIN sys.columns c ON c.object_id=d.parent_object_id AND c.column_id=d.parent_column_id WHERE d.parent_object_id=OBJECT_ID('verification.ReportConfig') AND c.name='UpdatedAtUtc'"));
            Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID('verification.ReportConfig') AND name='UpdatedAtUtc' AND TYPE_NAME(user_type_id)='datetime2' AND scale=7 AND is_nullable=1"));
            var version = await Json(c, "SELECT * FROM verification.SchemaMigration ORDER BY Version FOR JSON PATH");
            await migrator.ApplyAsync(); Assert.Equal(version, await Json(c, "SELECT * FROM verification.SchemaMigration ORDER BY Version FOR JSON PATH"));
            await Assert.ThrowsAsync<InvalidOperationException>(() => migrator.RevertEmptyAsync());
            Assert.Equal(before, await Snapshot(c)); Assert.Equal(version, await Json(c, "SELECT * FROM verification.SchemaMigration ORDER BY Version FOR JSON PATH"));
        }
        finally { await Execute(c, Cleanup); await migrator.ApplyAsync(); }
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(0)]
    [InlineData(int.MaxValue)]
    public async Task Unknown_creation_history_allows_explicit_order_without_fabricated_metadata(int order)
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        await Execute(c, Seed, t);
        var otherBefore = await Json(c, "SELECT * FROM verification.ReportConfig WHERE ConfigId<>'unknown' ORDER BY PeriodId,ConfigId FOR JSON PATH,INCLUDE_NULL_VALUES", t);
        var oldVersion = (byte[])(await Scalar(c, "SELECT Version FROM verification.ReportConfig WHERE ConfigId='unknown'", t))!;
        using (var update = c.CreateCommand())
        {
            update.Transaction = t; update.CommandText = "UPDATE verification.ReportConfig SET DisplayOrder=@order WHERE ConfigId='unknown'"; update.Parameters.AddWithValue("@order", order);
            Assert.Equal(1, await update.ExecuteNonQueryAsync());
        }
        Assert.Equal(order, await Scalar(c, "SELECT DisplayOrder FROM verification.ReportConfig WHERE ConfigId='unknown'", t));
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.ReportConfig WHERE ConfigId='unknown' AND CreatedAtUtc IS NULL AND CatalogRevision IS NULL AND UpdatedAtUtc IS NULL AND State='OPEN' AND ClosedAtUtc IS NULL", t));
        var newVersion = (byte[])(await Scalar(c, "SELECT Version FROM verification.ReportConfig WHERE ConfigId='unknown'", t))!;
        Assert.False(oldVersion.SequenceEqual(newVersion));
        Assert.Equal(otherBefore, await Json(c, "SELECT * FROM verification.ReportConfig WHERE ConfigId<>'unknown' ORDER BY PeriodId,ConfigId FOR JSON PATH,INCLUDE_NULL_VALUES", t));
        await t.RollbackAsync();
    }

    [Theory]
    [InlineData("missing-created")]
    [InlineData("missing-catalog")]
    [InlineData("empty-catalog")]
    [InlineData("blank-catalog")]
    public async Task Creation_metadata_pair_remains_required_even_when_display_order_is_independent(string fault)
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await Execute(c, Seed, t);
        var sql = fault switch
        {
            "missing-created" => "UPDATE verification.ReportConfig SET CreatedAtUtc=NULL WHERE ConfigId='known'",
            "missing-catalog" => "UPDATE verification.ReportConfig SET CatalogRevision=NULL WHERE ConfigId='known'",
            "empty-catalog" => "UPDATE verification.ReportConfig SET CatalogRevision=N'' WHERE ConfigId='known'",
            _ => "UPDATE verification.ReportConfig SET CatalogRevision=N' ' WHERE ConfigId='known'"
        };
        Assert.Equal(547, (await Assert.ThrowsAsync<SqlException>(() => Execute(c, sql, t))).Number); await t.RollbackAsync();
    }

    [Fact]
    public async Task Known_creation_history_does_not_require_order_and_update_time_preserves_utc_precision()
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await Execute(c, Seed, t);
        await Execute(c, "UPDATE verification.ReportConfig SET DisplayOrder=NULL WHERE ConfigId='known'", t);
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.ReportConfig WHERE ConfigId='known' AND DisplayOrder IS NULL AND CreatedAtUtc='2026-11-01' AND CatalogRevision=N'synthetic-v1'", t));
        await Execute(c, "UPDATE verification.ReportConfig SET UpdatedAtUtc=CONVERT(datetime2(7),'2026-11-18T05:00:00.1234567') WHERE ConfigId='known'", t);
        Assert.Equal("2026-11-18T05:00:00.1234567", await Scalar(c, "SELECT CONVERT(varchar(40),UpdatedAtUtc,126) FROM verification.ReportConfig WHERE ConfigId='known'", t));
        await t.RollbackAsync();
    }

    private static async Task<string> Snapshot(SqlConnection c)
    {
        var text = new StringBuilder();
        text.AppendLine(await Json(c, "SELECT PeriodId,ConfigId,ReportId,Stage,State,ClosedAtUtc,Version,DisplayOrder,CreatedAtUtc,CatalogRevision FROM verification.ReportConfig ORDER BY PeriodId,ConfigId FOR JSON PATH,INCLUDE_NULL_VALUES"));
        text.AppendLine(await Json(c, "SELECT * FROM verification.SchemaMigration WHERE Version<=6 ORDER BY Version FOR JSON PATH"));
        text.AppendLine(await Json(c, "SELECT PeriodId,SchoolId,RequirementRevision,Version,CurrentApplicabilityRevision,CurrentSignatureEvidenceId FROM verification.SchoolVerification ORDER BY PeriodId,SchoolId FOR JSON PATH,INCLUDE_NULL_VALUES"));
        // Fixed table names and stable primary-key order. Consume all FOR JSON chunks.
        string[] tables = ["VerificationStage", "ReportCheck", "CheckResponseHistory", "SchoolApplicabilityRevision", "SchoolApplicabilityMember", "SchoolSignatureEvidence", "PeriodSchoolRoster", "PeriodSchoolRosterRevision", "PeriodSchoolRosterMember"];
        foreach (var table in tables) text.AppendLine(await Json(c, $"SELECT * FROM verification.[{table}] ORDER BY 1,2 FOR JSON PATH,INCLUDE_NULL_VALUES"));
        foreach (var table in new[] { "AuditEvent", "IdempotencyRecord" }) text.AppendLine(await Json(c, $"SELECT * FROM verification.[{table}] ORDER BY 1 FOR JSON PATH,INCLUDE_NULL_VALUES"));
        return text.ToString();
    }
    private static Task<object?> Constraint(SqlConnection c) => Scalar(c, "SELECT definition FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID('verification.ReportConfig') AND name='CK_Config_CreationMetadata'");
    private static async Task<string> Json(SqlConnection c, string sql, SqlTransaction? t = null)
    {
        using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Transaction = t; await using var reader = await cmd.ExecuteReaderAsync(); var value = new StringBuilder();
        while (await reader.ReadAsync()) value.Append(reader.GetString(0)); return value.ToString();
    }
    private static async Task Execute(SqlConnection c, string sql, SqlTransaction? t = null) { using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Transaction = t; await cmd.ExecuteNonQueryAsync(); }
    private static async Task<object?> Scalar(SqlConnection c, string sql, SqlTransaction? t = null) { using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Transaction = t; return await cmd.ExecuteScalarAsync(); }
    private const string Seed = """
        INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES
        ('fixture-v7','first','2026-11-01','2026-12-01'),('fixture-v7','second','2026-11-01','2026-12-01'),('fixture-v7-other','first','2026-11-01','2026-12-01');
        INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES('fixture-v7','unknown','r1','first'),('fixture-v7-other','other','r1','first');
        INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage,State,ClosedAtUtc,DisplayOrder,CreatedAtUtc,CatalogRevision) VALUES
        ('fixture-v7','known','r2','first','CLOSED','2026-11-10',17,'2026-11-01',N'synthetic-v1'),('fixture-v7','second','r1','second','OPEN',NULL,-1,'2026-11-01',N'synthetic-v2');
        INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES('fixture-v7','s01');
        INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES('fixture-v7','s01','c1','r1',N'd1');
        INSERT verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,DataRevision,Comment,ActorIssuer,ActorSubject,LegacyUserKey)
        VALUES('fixture-v7','s01','c1',1,N'd1',N'保留歷史',N'fixture','11111111-1111-1111-1111-111111111111',N'fixture-user');
        UPDATE verification.ReportCheck SET ResponseRevision=1,CurrentResponseRevision=1,State='COMPLETED' WHERE PeriodId='fixture-v7';
        INSERT verification.SchoolApplicabilityRevision VALUES('fixture-v7','s01',1,1,'2026-11-18',N'v1');
        INSERT verification.SchoolApplicabilityMember VALUES('fixture-v7','s01',1,'c1');
        INSERT verification.SchoolSignatureEvidence VALUES('fixture-v7','s01','11111111-1111-1111-1111-111111111111',1,1,N'synthetic-file','2026-11-18',N'checked-v1');
        UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=1,CurrentSignatureEvidenceId='11111111-1111-1111-1111-111111111111' WHERE PeriodId='fixture-v7';
        """;
    private const string Cleanup = """
        UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL,CurrentSignatureEvidenceId=NULL WHERE PeriodId='fixture-v7';
        DELETE verification.SchoolApplicabilityMember WHERE PeriodId='fixture-v7'; DELETE verification.SchoolApplicabilityRevision WHERE PeriodId='fixture-v7'; DELETE verification.SchoolSignatureEvidence WHERE PeriodId='fixture-v7';
        UPDATE verification.ReportCheck SET CurrentResponseRevision=NULL,State='PENDING' WHERE PeriodId='fixture-v7';
        DELETE verification.CheckResponseHistory WHERE PeriodId='fixture-v7'; DELETE verification.ReportCheck WHERE PeriodId='fixture-v7'; DELETE verification.SchoolVerification WHERE PeriodId='fixture-v7';
        DELETE verification.ReportConfig WHERE PeriodId IN ('fixture-v7','fixture-v7-other'); DELETE verification.VerificationStage WHERE PeriodId IN ('fixture-v7','fixture-v7-other');
        """;
}
