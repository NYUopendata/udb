using System.Security.Cryptography;
using System.Text;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class SubmissionHistoryMigrationTests
{
    private static IsolatedSqlDatabase Database() => new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task V7_upgrade_preserves_every_existing_fact_and_unknown_history_and_retries_after_ddl_failure(bool fault)
    {
        var db = Database(); var migrator = new SchemaMigrator(db); await migrator.ApplyAsync(); await using var c = await db.OpenAsync();
        var records = new List<(int Version, string Script, string Schema, DateTime Applied)>();
        using (var cmd = c.CreateCommand())
        {
            cmd.CommandText = "SELECT Version,ScriptHash,SchemaHash,AppliedAtUtc FROM verification.SchemaMigration WHERE Version<=7 ORDER BY Version";
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync()) records.Add((r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetDateTime(3)));
        }
        Assert.Equal(7, records.Count); await migrator.RevertEmptyAsync(); await Execute(c, "EXEC('CREATE SCHEMA verification')");
        string[] scripts = ["001-first-stage.sql", "002-period-and-config.sql", "003-config-creation-metadata.sql", "004-stage-creation-metadata.sql", "005-school-progress-evidence.sql", "006-period-school-roster.sql", "007-config-update-metadata.sql"];
        foreach (var record in records)
        {
            using var stream = typeof(SchemaMigrator).Assembly.GetManifestResourceStream("IP.Verification.Infrastructure.Migrations." + scripts[record.Version - 1])!;
            using var reader = new StreamReader(stream); var sql = await reader.ReadToEndAsync();
            Assert.Equal(record.Script, Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sql)))); await Execute(c, sql);
            using var insert = c.CreateCommand(); insert.CommandText = "INSERT verification.SchemaMigration(Version,ScriptHash,SchemaHash,AppliedAtUtc) VALUES(@v,@script,@schema,@at)";
            insert.Parameters.AddWithValue("@v", record.Version); insert.Parameters.AddWithValue("@script", record.Script); insert.Parameters.AddWithValue("@schema", record.Schema); insert.Parameters.AddWithValue("@at", record.Applied);
            await insert.ExecuteNonQueryAsync();
        }
        await Execute(c, Seed); var before = await Snapshot(c);
        try
        {
            if (fault)
            {
                await Execute(c, """
                    CREATE TRIGGER verification_wi08_v8_fault ON DATABASE FOR ALTER_TABLE AS
                    BEGIN
                        IF EVENTDATA().value('(/EVENT_INSTANCE/SchemaName)[1]','nvarchar(128)')='verification'
                           AND EVENTDATA().value('(/EVENT_INSTANCE/ObjectName)[1]','nvarchar(128)')='SchoolVerification'
                           AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('verification.SchoolVerification') AND name='HasSubmittedSignature')
                            THROW 51028,'Synthetic v8 migration fault',1;
                    END
                    """);
                try
                {
                    Assert.Contains((await Assert.ThrowsAsync<SqlException>(() => migrator.ApplyAsync())).Errors.Cast<SqlError>(), x => x.Number == 51028);
                    Assert.Equal(before, await Snapshot(c)); Assert.Equal(7, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));
                    Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID('verification.SchoolVerification') AND name='HasSubmittedSignature'"));
                }
                finally { await Execute(c, "DROP TRIGGER verification_wi08_v8_fault ON DATABASE"); }
            }
            await migrator.ApplyAsync(); Assert.Equal(11, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));
            Assert.Equal(before, await Snapshot(c));
            // Both apparent submissions and no current evidence stay unknown: migration does not certify history.
            Assert.Equal(3, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolVerification WHERE HasSubmittedSignature IS NULL"));
            Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID('verification.SchoolVerification') AND name='HasSubmittedSignature' AND TYPE_NAME(user_type_id)='bit' AND is_nullable=1"));
            Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM sys.default_constraints d JOIN sys.columns c ON c.object_id=d.parent_object_id AND c.column_id=d.parent_column_id WHERE d.parent_object_id=OBJECT_ID('verification.SchoolVerification') AND c.name='HasSubmittedSignature'"));
            var migrations = await Json(c, "SELECT * FROM verification.SchemaMigration ORDER BY Version FOR JSON PATH");
            await migrator.ApplyAsync(); Assert.Equal(before, await Snapshot(c)); Assert.Equal(migrations, await Json(c, "SELECT * FROM verification.SchemaMigration ORDER BY Version FOR JSON PATH"));
            await Assert.ThrowsAsync<InvalidOperationException>(() => migrator.RevertEmptyAsync());
            Assert.Equal(before, await Snapshot(c)); Assert.Equal(migrations, await Json(c, "SELECT * FROM verification.SchemaMigration ORDER BY Version FOR JSON PATH"));
        }
        finally { await Execute(c, Cleanup); await migrator.ApplyAsync(); }
    }

    [Fact]
    public async Task Unknown_never_submitted_and_previously_submitted_are_distinct_and_evidence_changes_do_not_reset_fact()
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync();
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await Execute(c, Seed, t);
        await Execute(c, "UPDATE verification.SchoolVerification SET HasSubmittedSignature=0 WHERE SchoolId='s03'; UPDATE verification.SchoolVerification SET HasSubmittedSignature=1 WHERE SchoolId='s02';", t);
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolVerification WHERE HasSubmittedSignature IS NULL", t));
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolVerification WHERE HasSubmittedSignature=0", t));
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolVerification WHERE HasSubmittedSignature=1", t));
        var oldVersion = (byte[])(await Scalar(c, "SELECT Version FROM verification.SchoolVerification WHERE SchoolId='s02'", t))!;
        await Execute(c, "UPDATE verification.SchoolVerification SET CurrentSignatureEvidenceId=NULL,RequirementRevision=12 WHERE SchoolId='s02'", t);
        Assert.Equal(true, await Scalar(c, "SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE SchoolId='s02'", t));
        Assert.Equal(2, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolSignatureEvidence", t));
        var newVersion = (byte[])(await Scalar(c, "SELECT Version FROM verification.SchoolVerification WHERE SchoolId='s02'", t))!;
        Assert.False(oldVersion.SequenceEqual(newVersion));
        await t.RollbackAsync();
    }

    private static async Task<string> Snapshot(SqlConnection c)
    {
        var text = new StringBuilder();
        text.AppendLine(await Json(c, "SELECT PeriodId,SchoolId,RequirementRevision,Version,CurrentApplicabilityRevision,CurrentSignatureEvidenceId FROM verification.SchoolVerification ORDER BY PeriodId,SchoolId FOR JSON PATH,INCLUDE_NULL_VALUES"));
        text.AppendLine(await Json(c, "SELECT * FROM verification.SchemaMigration WHERE Version<=7 ORDER BY Version FOR JSON PATH"));
        string[] tables = ["VerificationStage", "ReportConfig", "ReportCheck", "CheckResponseHistory", "SchoolApplicabilityRevision", "SchoolApplicabilityMember", "SchoolSignatureEvidence", "PeriodSchoolRoster", "PeriodSchoolRosterRevision", "PeriodSchoolRosterMember", "AuditEvent", "IdempotencyRecord"];
        foreach (var table in tables) text.AppendLine(await Json(c, $"SELECT * FROM verification.[{table}] ORDER BY 1,2 FOR JSON PATH,INCLUDE_NULL_VALUES"));
        return text.ToString();
    }
    private static async Task<string> Json(SqlConnection c, string sql)
    {
        using var cmd = c.CreateCommand(); cmd.CommandText = sql; await using var r = await cmd.ExecuteReaderAsync(); var value = new StringBuilder();
        while (await r.ReadAsync()) value.Append(r.GetString(0)); return value.ToString();
    }
    private static async Task Execute(SqlConnection c, string sql, SqlTransaction? t = null) { using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Transaction = t; await cmd.ExecuteNonQueryAsync(); }
    private static async Task<object?> Scalar(SqlConnection c, string sql, SqlTransaction? t = null) { using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Transaction = t; return await cmd.ExecuteScalarAsync(); }
    private const string Seed = """
        INSERT verification.SchoolVerification(PeriodId,SchoolId,RequirementRevision) VALUES('fixture-v8','s01',11),('fixture-v8','s02',11),('fixture-v8','s03',1);
        INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES('fixture-v8','s01','c1','r1',N'd1');
        INSERT verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,DataRevision,Comment,ActorIssuer,ActorSubject,LegacyUserKey)
        VALUES('fixture-v8','s01','c1',1,N'd1',N'核章前後歷史不可改寫',N'fixture','11111111-1111-1111-1111-111111111111',N'fixture-user');
        UPDATE verification.ReportCheck SET ResponseRevision=1,CurrentResponseRevision=1,State='COMPLETED' WHERE PeriodId='fixture-v8';
        INSERT verification.SchoolApplicabilityRevision VALUES('fixture-v8','s01',1,1,'2026-11-18',N'v1');
        INSERT verification.SchoolApplicabilityMember VALUES('fixture-v8','s01',1,'c1');
        INSERT verification.SchoolSignatureEvidence VALUES
        ('fixture-v8','s01','11111111-1111-1111-1111-111111111111',11,11,N'current-file','2026-11-18',N'v1'),
        ('fixture-v8','s02','22222222-2222-2222-2222-222222222222',11,10,N'old-file','2026-11-18',N'v2');
        UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=1,CurrentSignatureEvidenceId='11111111-1111-1111-1111-111111111111' WHERE PeriodId='fixture-v8' AND SchoolId='s01';
        UPDATE verification.SchoolVerification SET CurrentSignatureEvidenceId='22222222-2222-2222-2222-222222222222' WHERE PeriodId='fixture-v8' AND SchoolId='s02';
        """;
    private const string Cleanup = """
        UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL,CurrentSignatureEvidenceId=NULL WHERE PeriodId='fixture-v8';
        DELETE verification.SchoolApplicabilityMember WHERE PeriodId='fixture-v8'; DELETE verification.SchoolApplicabilityRevision WHERE PeriodId='fixture-v8'; DELETE verification.SchoolSignatureEvidence WHERE PeriodId='fixture-v8';
        UPDATE verification.ReportCheck SET CurrentResponseRevision=NULL,State='PENDING' WHERE PeriodId='fixture-v8';
        DELETE verification.CheckResponseHistory WHERE PeriodId='fixture-v8'; DELETE verification.ReportCheck WHERE PeriodId='fixture-v8'; DELETE verification.SchoolVerification WHERE PeriodId='fixture-v8';
        """;
}
