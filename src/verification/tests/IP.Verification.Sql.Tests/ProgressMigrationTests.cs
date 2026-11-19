using System.Security.Cryptography;
using System.Text;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class ProgressMigrationTests
{
    private static IsolatedSqlDatabase Database() => new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
    private static async Task Ready(SqlConnection c) => Assert.Equal(17, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));

    [Theory]
    [InlineData("none")]
    [InlineData("table")]
    [InlineData("pointer")]
    public async Task V4_upgrade_preserves_existing_facts_and_unknowns_and_failure_rolls_back(string fault)
    {
        var db = Database(); var migrator = new SchemaMigrator(db); await migrator.ApplyAsync();
        await using var c = await db.OpenAsync(); await Ready(c); await migrator.RevertEmptyAsync();
        await Execute(c, "EXEC('CREATE SCHEMA verification')");
        string[] files = ["001-first-stage.sql", "002-period-and-config.sql", "003-config-creation-metadata.sql", "004-stage-creation-metadata.sql"];
        string[] scripts = ["D013912274C60970074C3422B9075F165892E958AE9D203B78E0184A3830E88F", "5DE25B23934E9D3068005C9352738C0E3836927C865ED2B2F428E665B928D4E1", "BBB46AE6161CAD78C221B71EBA9375D7FB459586278398D4EEF6B4B4F50E25AE", "E990D28C8912E4BEE78A5887F9D1F12AA0654BD5CD2631CFE4203C785A01BC78"];
        string[] schemas = ["B06A2331225DEDC13F1A9184A75D138FC9052F3D62C69B6FD24E3BC6F6E6F42B", "BCEBFC46D79FABCB494C6EF1D3439EC83D1E01FFD523C6AC445AB624646AAF88", "1CB199D5738183C9594141047BF0817AE48DF0F59F734D8CE375A245B19CC7A5", "6970271B75F53FB4B1904251961DF3BAF7E3B36004AF40828189DFE5BCF54658"];
        for (var i = 0; i < files.Length; i++)
        {
            using var stream = typeof(SchemaMigrator).Assembly.GetManifestResourceStream("IP.Verification.Infrastructure.Migrations." + files[i])!;
            using var reader = new StreamReader(stream); var sql = await reader.ReadToEndAsync(); Assert.Equal(scripts[i], Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sql))));
            await Execute(c, sql);
            using var insert = c.CreateCommand(); insert.CommandText = "INSERT verification.SchemaMigration(Version,ScriptHash,SchemaHash) VALUES(@v,@script,@schema)";
            insert.Parameters.AddWithValue("@v", i + 1); insert.Parameters.AddWithValue("@script", scripts[i]); insert.Parameters.AddWithValue("@schema", schemas[i]); await insert.ExecuteNonQueryAsync();
        }
        await Execute(c, Seed);
        async Task<string> Snapshot() => string.Join("\n", await Scalar(c, "SELECT PeriodId,SchoolId,RequirementRevision,Version FROM verification.SchoolVerification ORDER BY SchoolId FOR JSON PATH"),
            await Scalar(c, "SELECT * FROM verification.ReportCheck ORDER BY CheckId FOR JSON PATH,INCLUDE_NULL_VALUES"),
            await Scalar(c, "SELECT * FROM verification.CheckResponseHistory FOR JSON PATH,INCLUDE_NULL_VALUES"),
            await Scalar(c, "SELECT * FROM verification.SchemaMigration WHERE Version<=4 ORDER BY Version FOR JSON PATH"));
        var before = await Snapshot();
        try
        {
            if (fault != "none")
            {
                var ddl = fault == "table" ? "CREATE_TABLE" : "ALTER_TABLE"; var table = fault == "table" ? "SchoolSignatureEvidence" : "SchoolVerification";
                // Test-only constants select the DDL event; no user input is interpolated.
                await Execute(c, $"""
                    CREATE TRIGGER verification_wi07_v5_fault ON DATABASE FOR {ddl} AS
                    BEGIN
                        IF EVENTDATA().value('(/EVENT_INSTANCE/SchemaName)[1]','nvarchar(128)')='verification'
                           AND EVENTDATA().value('(/EVENT_INSTANCE/ObjectName)[1]','nvarchar(128)')='{table}'
                            THROW 51025,'Synthetic v5 migration fault',1;
                    END
                    """);
                try
                {
                    Assert.Contains((await Assert.ThrowsAsync<SqlException>(() => migrator.ApplyAsync())).Errors.Cast<SqlError>(), x => x.Number == 51025);
                    Assert.Equal(before, await Snapshot()); Assert.Equal(4, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));
                    Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID('verification') AND name IN ('SchoolApplicabilityRevision','SchoolApplicabilityMember','SchoolSignatureEvidence')"));
                    Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID('verification.SchoolVerification') AND name='CurrentApplicabilityRevision'"));
                }
                finally { await Execute(c, "DROP TRIGGER verification_wi07_v5_fault ON DATABASE"); }
            }
            await migrator.ApplyAsync(); await Ready(c); Assert.Equal(before, await Snapshot());
            Assert.Equal(2, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolVerification WHERE CurrentApplicabilityRevision IS NULL AND CurrentSignatureEvidenceId IS NULL"));
            Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolApplicabilityRevision")); Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolSignatureEvidence"));
            var record = await Scalar(c, "SELECT * FROM verification.SchemaMigration WHERE Version=5 FOR JSON PATH");
            await migrator.ApplyAsync(); Assert.Equal(record, await Scalar(c, "SELECT * FROM verification.SchemaMigration WHERE Version=5 FOR JSON PATH")); Assert.Equal(before, await Snapshot());
        }
        finally { await Execute(c, Cleanup); await migrator.ApplyAsync(); }
    }

    [Fact]
    public async Task New_applicability_revision_changes_current_set_without_deleting_old_members_or_responses()
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync(); await Ready(c);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await Execute(c, Seed, t);
        await Execute(c, """
            INSERT verification.SchoolApplicabilityRevision(PeriodId,SchoolId,ApplicabilityRevision,ExpectedReportCount,EstablishedAtUtc,SourceRevision) VALUES
            ('fixture-v5','s01',1,2,'2026-11-18',N'assignment-v1'),('fixture-v5','s01',2,1,'2026-11-19',N'assignment-v2'),('fixture-v5','s01',3,0,'2026-11-20',N'assignment-v3');
            INSERT verification.SchoolApplicabilityMember(PeriodId,SchoolId,ApplicabilityRevision,CheckId) VALUES
            ('fixture-v5','s01',1,'c1'),('fixture-v5','s01',1,'c2'),('fixture-v5','s01',2,'c1');
            UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=2 WHERE PeriodId='fixture-v5' AND SchoolId='s01';
            """, t);
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolApplicabilityMember m JOIN verification.SchoolVerification s ON s.PeriodId=m.PeriodId AND s.SchoolId=m.SchoolId AND s.CurrentApplicabilityRevision=m.ApplicabilityRevision WHERE s.PeriodId='fixture-v5' AND s.SchoolId='s01'", t));
        Assert.Equal(2, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolApplicabilityMember WHERE PeriodId='fixture-v5' AND ApplicabilityRevision=1", t));
        Assert.Equal(2, await Scalar(c, "SELECT COUNT(*) FROM verification.ReportCheck WHERE PeriodId='fixture-v5'", t)); Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.CheckResponseHistory WHERE PeriodId='fixture-v5'", t));
        await Execute(c, "UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=3 WHERE PeriodId='fixture-v5' AND SchoolId='s01'", t);
        Assert.Equal(0, await Scalar(c, "SELECT ExpectedReportCount FROM verification.SchoolApplicabilityRevision WHERE PeriodId='fixture-v5' AND SchoolId='s01' AND ApplicabilityRevision=3", t));
        Assert.Equal(3, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolApplicabilityMember WHERE PeriodId='fixture-v5'", t)); await t.RollbackAsync();
    }

    [Fact]
    public async Task Signature_unknown_no_submission_and_observed_submission_are_distinct_and_keep_old_evidence()
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync(); await Ready(c);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await Execute(c, Seed, t);
        Assert.Equal(2, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolVerification WHERE PeriodId='fixture-v5' AND CurrentSignatureEvidenceId IS NULL", t));
        await Execute(c, """
            INSERT verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId,ObservedRequirementRevision,SubmittedRequirementRevision,SubmissionReference,VerifiedAtUtc,SourceRevision) VALUES
            ('fixture-v5','s01','11111111-1111-1111-1111-111111111111',11,NULL,NULL,'2026-11-18',N'checked-none-v1'),
            ('fixture-v5','s01','22222222-2222-2222-2222-222222222222',11,11,N'fixture-submission','2026-11-18',N'checked-file-v2'),
            ('fixture-v5','s01','33333333-3333-3333-3333-333333333333',12,11,N'fixture-submission','2026-11-19',N'checked-old-file-v3');
            UPDATE verification.SchoolVerification SET CurrentSignatureEvidenceId='11111111-1111-1111-1111-111111111111' WHERE PeriodId='fixture-v5' AND SchoolId='s01';
            """, t);
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolSignatureEvidence e JOIN verification.SchoolVerification s ON s.PeriodId=e.PeriodId AND s.SchoolId=e.SchoolId AND s.CurrentSignatureEvidenceId=e.EvidenceId WHERE e.SubmittedRequirementRevision IS NULL", t));
        await Execute(c, "UPDATE verification.SchoolVerification SET CurrentSignatureEvidenceId='22222222-2222-2222-2222-222222222222' WHERE PeriodId='fixture-v5' AND SchoolId='s01'", t);
        Assert.Equal(3, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolSignatureEvidence", t));
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolSignatureEvidence WHERE ObservedRequirementRevision>SubmittedRequirementRevision", t));
        await t.RollbackAsync();
    }

    [Theory]
    [InlineData("negative-count", 547)]
    [InlineData("zero-revision", 547)]
    [InlineData("blank-source", 547)]
    [InlineData("member-missing-revision", 547)]
    [InlineData("member-wrong-school", 547)]
    [InlineData("duplicate-member", 2627)]
    [InlineData("pointer-missing-revision", 547)]
    [InlineData("pointer-wrong-school-evidence", 547)]
    [InlineData("delete-current-manifest", 547)]
    [InlineData("delete-member-check", 547)]
    [InlineData("delete-current-evidence", 547)]
    [InlineData("future-submission-revision", 547)]
    [InlineData("zero-observed-revision", 547)]
    [InlineData("empty-evidence-id", 547)]
    [InlineData("missing-submission-reference", 547)]
    [InlineData("reference-without-submission", 547)]
    [InlineData("blank-submission-reference", 547)]
    public async Task Constraints_prevent_cross_school_dangling_and_malformed_evidence(string scenario, int expected)
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync(); await Ready(c);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await Execute(c, Seed, t); await Execute(c, EvidenceSeed, t);
        var sql = scenario switch
        {
            "negative-count" => "UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=-1",
            "zero-revision" => "INSERT verification.SchoolApplicabilityRevision VALUES('fixture-v5','s01',0,0,'2026-11-18',N'v1')",
            "blank-source" => "UPDATE verification.SchoolApplicabilityRevision SET SourceRevision=N' '",
            "member-missing-revision" => "INSERT verification.SchoolApplicabilityMember VALUES('fixture-v5','s01',2,'c2')",
            "member-wrong-school" => "INSERT verification.SchoolApplicabilityMember VALUES('fixture-v5','s02',1,'c1')",
            "duplicate-member" => "INSERT verification.SchoolApplicabilityMember VALUES('fixture-v5','s01',1,'c1')",
            "pointer-missing-revision" => "UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=2 WHERE PeriodId='fixture-v5' AND SchoolId='s01'",
            "pointer-wrong-school-evidence" => "UPDATE verification.SchoolVerification SET CurrentSignatureEvidenceId='11111111-1111-1111-1111-111111111111' WHERE PeriodId='fixture-v5' AND SchoolId='s02'",
            "delete-current-manifest" => "DELETE verification.SchoolApplicabilityMember; DELETE verification.SchoolApplicabilityRevision WHERE SchoolId='s01'",
            "delete-member-check" => "DELETE verification.ReportCheck WHERE CheckId='c2'", // c2 is only referenced by applicability, not response history.
            "delete-current-evidence" => "DELETE verification.SchoolSignatureEvidence",
            "future-submission-revision" => "UPDATE verification.SchoolSignatureEvidence SET SubmittedRequirementRevision=12,SubmissionReference=N'x'",
            "zero-observed-revision" => "UPDATE verification.SchoolSignatureEvidence SET ObservedRequirementRevision=0",
            "empty-evidence-id" => "INSERT verification.SchoolSignatureEvidence VALUES('fixture-v5','s01','00000000-0000-0000-0000-000000000000',11,NULL,NULL,'2026-11-18',N'v1')",
            "missing-submission-reference" => "UPDATE verification.SchoolSignatureEvidence SET SubmittedRequirementRevision=11",
            "reference-without-submission" => "UPDATE verification.SchoolSignatureEvidence SET SubmissionReference=N'x'",
            _ => "UPDATE verification.SchoolSignatureEvidence SET SubmittedRequirementRevision=11,SubmissionReference=N' '"
        };
        Assert.Equal(expected, (await Assert.ThrowsAsync<SqlException>(() => Execute(c, sql, t))).Number); await t.RollbackAsync();
    }

    [Fact]
    public async Task Retained_evidence_blocks_empty_rollback_and_is_not_deleted()
    {
        var db = Database(); var migrator = new SchemaMigrator(db); await migrator.ApplyAsync(); await using var c = await db.OpenAsync(); await Ready(c);
        await Execute(c, Seed); await Execute(c, EvidenceSeed);
        try { await Assert.ThrowsAsync<InvalidOperationException>(() => migrator.RevertEmptyAsync()); Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolSignatureEvidence")); Assert.Equal(2, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolApplicabilityMember")); }
        finally { await Execute(c, EvidenceCleanup); await Execute(c, Cleanup); }
        await migrator.RevertEmptyAsync(); await migrator.ApplyAsync(); await Ready(c);
    }

    private const string Seed = """
        INSERT verification.SchoolVerification(PeriodId,SchoolId,RequirementRevision) VALUES('fixture-v5','s01',11),('fixture-v5','s02',1);
        INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES('fixture-v5','s01','c1','r1',N'd1'),('fixture-v5','s01','c2','r2',N'd1');
        INSERT verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,DataRevision,Comment,ActorIssuer,ActorSubject,LegacyUserKey)
        VALUES('fixture-v5','s01','c1',1,N'd1',N'歷史保留',N'fixture','11111111-1111-1111-1111-111111111111',N'fixture-user');
        UPDATE verification.ReportCheck SET ResponseRevision=1,CurrentResponseRevision=1,State='COMPLETED' WHERE PeriodId='fixture-v5' AND CheckId='c1';
        """;
    private const string EvidenceSeed = """
        INSERT verification.SchoolApplicabilityRevision VALUES('fixture-v5','s01',1,2,'2026-11-18',N'v1'),('fixture-v5','s02',1,0,'2026-11-18',N'v1');
        INSERT verification.SchoolApplicabilityMember VALUES('fixture-v5','s01',1,'c1'),('fixture-v5','s01',1,'c2');
        INSERT verification.SchoolSignatureEvidence VALUES('fixture-v5','s01','11111111-1111-1111-1111-111111111111',11,NULL,NULL,'2026-11-18',N'checked-v1');
        UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=1,CurrentSignatureEvidenceId='11111111-1111-1111-1111-111111111111' WHERE PeriodId='fixture-v5' AND SchoolId='s01';
        """;
    private const string EvidenceCleanup = """
        UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL,CurrentSignatureEvidenceId=NULL WHERE PeriodId='fixture-v5';
        DELETE verification.SchoolApplicabilityMember WHERE PeriodId='fixture-v5'; DELETE verification.SchoolApplicabilityRevision WHERE PeriodId='fixture-v5'; DELETE verification.SchoolSignatureEvidence WHERE PeriodId='fixture-v5';
        """;
    private const string Cleanup = """
        UPDATE verification.ReportCheck SET CurrentResponseRevision=NULL,State='PENDING' WHERE PeriodId='fixture-v5';
        DELETE verification.CheckResponseHistory WHERE PeriodId='fixture-v5'; DELETE verification.ReportCheck WHERE PeriodId='fixture-v5'; DELETE verification.SchoolVerification WHERE PeriodId='fixture-v5';
        """;
    private static async Task Execute(SqlConnection c, string sql, SqlTransaction? t = null) { using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Transaction = t; await cmd.ExecuteNonQueryAsync(); }
    private static async Task<object?> Scalar(SqlConnection c, string sql, SqlTransaction? t = null) { using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Transaction = t; return await cmd.ExecuteScalarAsync(); }
}
