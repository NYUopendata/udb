using System.Security.Cryptography;
using System.Text;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class SchoolRosterMigrationTests
{
    private static IsolatedSqlDatabase Database() => new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
    private static async Task Ready(SqlConnection c) => Assert.Equal(18, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));

    [Theory]
    [InlineData("none")]
    [InlineData("table")]
    [InlineData("pointer")]
    public async Task V5_upgrade_keeps_existing_progress_and_does_not_infer_roster_and_faults_roll_back(string fault)
    {
        var db = Database(); var migrator = new SchemaMigrator(db); await migrator.ApplyAsync();
        await using var c = await db.OpenAsync(); await Ready(c); await migrator.RevertEmptyAsync();
        await Execute(c, "EXEC('CREATE SCHEMA verification')");
        string[] files = ["001-first-stage.sql", "002-period-and-config.sql", "003-config-creation-metadata.sql", "004-stage-creation-metadata.sql", "005-school-progress-evidence.sql"];
        string[] scripts = ["D013912274C60970074C3422B9075F165892E958AE9D203B78E0184A3830E88F", "5DE25B23934E9D3068005C9352738C0E3836927C865ED2B2F428E665B928D4E1", "BBB46AE6161CAD78C221B71EBA9375D7FB459586278398D4EEF6B4B4F50E25AE", "E990D28C8912E4BEE78A5887F9D1F12AA0654BD5CD2631CFE4203C785A01BC78", "361CE656A13E73A81AC851A1B6E87118405DF73F1B26C8FAF8D46FFBF713D801"];
        string[] schemas = ["B06A2331225DEDC13F1A9184A75D138FC9052F3D62C69B6FD24E3BC6F6E6F42B", "BCEBFC46D79FABCB494C6EF1D3439EC83D1E01FFD523C6AC445AB624646AAF88", "1CB199D5738183C9594141047BF0817AE48DF0F59F734D8CE375A245B19CC7A5", "6970271B75F53FB4B1904251961DF3BAF7E3B36004AF40828189DFE5BCF54658", "0CA70F705792261EB1E3CAE6A11C6088C999788BE066B07CBDEC8B1E6C9FDE01"];
        for (var i = 0; i < files.Length; i++)
        {
            using var stream = typeof(SchemaMigrator).Assembly.GetManifestResourceStream("IP.Verification.Infrastructure.Migrations." + files[i])!;
            using var reader = new StreamReader(stream); var sql = await reader.ReadToEndAsync(); Assert.Equal(scripts[i], Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sql))));
            await Execute(c, sql);
            using var insert = c.CreateCommand(); insert.CommandText = "INSERT verification.SchemaMigration(Version,ScriptHash,SchemaHash) VALUES(@v,@script,@schema)";
            insert.Parameters.AddWithValue("@v", i + 1); insert.Parameters.AddWithValue("@script", scripts[i]); insert.Parameters.AddWithValue("@schema", schemas[i]); await insert.ExecuteNonQueryAsync();
        }
        await Execute(c, ProgressSeed);
        async Task<string> Snapshot() => string.Join("\n",
            await Scalar(c, "SELECT PeriodId,SchoolId,RequirementRevision,Version,CurrentApplicabilityRevision,CurrentSignatureEvidenceId FROM verification.SchoolVerification ORDER BY PeriodId,SchoolId FOR JSON PATH,INCLUDE_NULL_VALUES"),
            await Scalar(c, "SELECT * FROM verification.ReportCheck FOR JSON PATH,INCLUDE_NULL_VALUES"),
            await Scalar(c, "SELECT * FROM verification.CheckResponseHistory FOR JSON PATH,INCLUDE_NULL_VALUES"),
            await Scalar(c, "SELECT * FROM verification.SchoolApplicabilityRevision FOR JSON PATH"),
            await Scalar(c, "SELECT * FROM verification.SchoolApplicabilityMember FOR JSON PATH"),
            await Scalar(c, "SELECT * FROM verification.SchoolSignatureEvidence FOR JSON PATH,INCLUDE_NULL_VALUES"),
            await Scalar(c, "SELECT * FROM verification.SchemaMigration WHERE Version<=5 ORDER BY Version FOR JSON PATH"));
        var before = await Snapshot();
        try
        {
            if (fault != "none")
            {
                var ddl = fault == "table" ? "CREATE_TABLE" : "ALTER_TABLE"; var table = fault == "table" ? "PeriodSchoolRosterMember" : "PeriodSchoolRoster";
                // Fixed test-only DDL targets, never derived from request input.
                await Execute(c, $"""
                    CREATE TRIGGER verification_wi07_v6_fault ON DATABASE FOR {ddl} AS
                    BEGIN
                        IF EVENTDATA().value('(/EVENT_INSTANCE/SchemaName)[1]','nvarchar(128)')='verification'
                           AND EVENTDATA().value('(/EVENT_INSTANCE/ObjectName)[1]','nvarchar(128)')='{table}'
                            THROW 51026,'Synthetic v6 migration fault',1;
                    END
                    """);
                try
                {
                    Assert.Contains((await Assert.ThrowsAsync<SqlException>(() => migrator.ApplyAsync())).Errors.Cast<SqlError>(), x => x.Number == 51026);
                    Assert.Equal(before, await Snapshot()); Assert.Equal(5, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));
                    Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID('verification') AND name LIKE 'PeriodSchoolRoster%'"));
                }
                finally { await Execute(c, "DROP TRIGGER verification_wi07_v6_fault ON DATABASE"); }
            }
            await migrator.ApplyAsync(); await Ready(c); Assert.Equal(before, await Snapshot());
            Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM verification.PeriodSchoolRoster"));
            Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM verification.PeriodSchoolRosterRevision"));
            Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM verification.PeriodSchoolRosterMember"));
            var record = await Scalar(c, "SELECT * FROM verification.SchemaMigration WHERE Version=6 FOR JSON PATH");
            await migrator.ApplyAsync(); Assert.Equal(record, await Scalar(c, "SELECT * FROM verification.SchemaMigration WHERE Version=6 FOR JSON PATH")); Assert.Equal(before, await Snapshot());
        }
        finally { await Execute(c, ProgressCleanup); await migrator.ApplyAsync(); }
    }

    [Fact]
    public async Task Missing_unknown_and_established_empty_rosters_are_distinct_without_fabricated_sources()
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync(); await Ready(c);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM verification.PeriodSchoolRoster WHERE PeriodId='fixture-v6'", t));
        await Execute(c, "INSERT verification.PeriodSchoolRoster(PeriodId) VALUES('fixture-v6')", t);
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.PeriodSchoolRoster WHERE PeriodId='fixture-v6' AND CurrentRosterRevision IS NULL", t));
        await Execute(c, "INSERT verification.PeriodSchoolRosterRevision VALUES('fixture-v6',1,0,'2026-11-18',N'explicit-empty-source'); UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=1 WHERE PeriodId='fixture-v6'", t);
        Assert.Equal(0, await Scalar(c, "SELECT r.ExpectedSchoolCount FROM verification.PeriodSchoolRoster s JOIN verification.PeriodSchoolRosterRevision r ON r.PeriodId=s.PeriodId AND r.RosterRevision=s.CurrentRosterRevision WHERE s.PeriodId='fixture-v6'", t));
        Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolVerification WHERE PeriodId='fixture-v6'", t));
        Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM sys.default_constraints WHERE parent_object_id=OBJECT_ID('verification.PeriodSchoolRosterRevision')", t));
        await t.RollbackAsync();
    }

    [Fact]
    public async Task Roster_includes_unstarted_and_zero_applicable_schools_and_preserves_codes_and_old_members()
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync(); await Ready(c);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await Execute(c, RosterSeed, t);
        // Both schools have no response history; s02 has an explicit empty applicable set.
        await Execute(c, "INSERT verification.SchoolApplicabilityRevision VALUES('fixture-v6','s02',1,0,'2026-11-18',N'explicit-no-reports'); UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=1 WHERE PeriodId='fixture-v6' AND SchoolId='s02'", t);
        Assert.Equal(2, await Scalar(c, "SELECT COUNT(*) FROM verification.PeriodSchoolRosterMember WHERE PeriodId='fixture-v6' AND RosterRevision=1", t));
        Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM verification.CheckResponseHistory WHERE PeriodId='fixture-v6'", t));
        Assert.Equal("0012", await Scalar(c, "SELECT StatisticalCode FROM verification.PeriodSchoolRosterMember WHERE PeriodId='fixture-v6' AND SchoolId='s01'", t));
        var oldVersion = (byte[])(await Scalar(c, "SELECT Version FROM verification.PeriodSchoolRoster WHERE PeriodId='fixture-v6'", t))!;
        await Execute(c, """
            INSERT verification.PeriodSchoolRosterRevision VALUES('fixture-v6',2,1,'2026-11-19',N'source-v2');
            INSERT verification.PeriodSchoolRosterMember VALUES('fixture-v6',2,'s01',N'0099');
            UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=2 WHERE PeriodId='fixture-v6';
            """, t);
        var newVersion = (byte[])(await Scalar(c, "SELECT Version FROM verification.PeriodSchoolRoster WHERE PeriodId='fixture-v6'", t))!;
        Assert.False(oldVersion.SequenceEqual(newVersion));
        Assert.Equal("0099", await Scalar(c, "SELECT m.StatisticalCode FROM verification.PeriodSchoolRoster s JOIN verification.PeriodSchoolRosterMember m ON m.PeriodId=s.PeriodId AND m.RosterRevision=s.CurrentRosterRevision WHERE s.PeriodId='fixture-v6'", t));
        Assert.Equal(2, await Scalar(c, "SELECT COUNT(*) FROM verification.PeriodSchoolRosterMember WHERE PeriodId='fixture-v6' AND RosterRevision=1", t));
        Assert.Equal(2, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolVerification WHERE PeriodId='fixture-v6'", t));
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolApplicabilityRevision WHERE PeriodId='fixture-v6'", t));
        await t.RollbackAsync();
    }

    [Theory]
    [InlineData("invalid-period", 547)]
    [InlineData("negative-count", 547)]
    [InlineData("zero-revision", 547)]
    [InlineData("blank-source", 547)]
    [InlineData("blank-code", 547)]
    [InlineData("duplicate-member", 2627)]
    [InlineData("duplicate-revision", 2627)]
    [InlineData("missing-root", 547)]
    [InlineData("missing-revision", 547)]
    [InlineData("missing-school", 547)]
    [InlineData("cross-period-school", 547)]
    [InlineData("cross-period-pointer", 547)]
    [InlineData("delete-current-revision", 547)]
    [InlineData("delete-member-school", 547)]
    [InlineData("delete-root", 547)]
    public async Task Constraints_reject_invalid_roster_identity_and_dangling_or_cross_period_members(string scenario, int expected)
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync(); await Ready(c);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await Execute(c, RosterSeed, t);
        var sql = scenario switch
        {
            "invalid-period" => "INSERT verification.PeriodSchoolRoster(PeriodId) VALUES('Not/Canonical')",
            "negative-count" => "UPDATE verification.PeriodSchoolRosterRevision SET ExpectedSchoolCount=-1 WHERE PeriodId='fixture-v6'",
            "zero-revision" => "INSERT verification.PeriodSchoolRosterRevision VALUES('fixture-v6',0,0,'2026-11-18',N'x')",
            "blank-source" => "UPDATE verification.PeriodSchoolRosterRevision SET SourceRevision=N' ' WHERE PeriodId='fixture-v6'",
            "blank-code" => "UPDATE verification.PeriodSchoolRosterMember SET StatisticalCode=N' ' WHERE PeriodId='fixture-v6'",
            "duplicate-member" => "INSERT verification.PeriodSchoolRosterMember VALUES('fixture-v6',1,'s01',N'0099')",
            "duplicate-revision" => "INSERT verification.PeriodSchoolRosterRevision VALUES('fixture-v6',1,0,'2026-11-18',N'x')",
            "missing-root" => "INSERT verification.PeriodSchoolRosterRevision VALUES('missing',1,0,'2026-11-18',N'x')",
            "missing-revision" => "INSERT verification.PeriodSchoolRosterMember VALUES('fixture-v6',2,'s01',N'0099')",
            "missing-school" => "INSERT verification.PeriodSchoolRosterMember VALUES('fixture-v6',1,'missing',N'0099')",
            "cross-period-school" => "INSERT verification.PeriodSchoolRosterMember VALUES('fixture-v6',1,'other',N'0099')",
            "cross-period-pointer" => "UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=2 WHERE PeriodId='fixture-v6'",
            "delete-current-revision" => "DELETE verification.PeriodSchoolRosterMember WHERE PeriodId='fixture-v6'; DELETE verification.PeriodSchoolRosterRevision WHERE PeriodId='fixture-v6'",
            "delete-member-school" => "DELETE verification.SchoolVerification WHERE PeriodId='fixture-v6' AND SchoolId='s01'",
            _ => "DELETE verification.PeriodSchoolRoster WHERE PeriodId='fixture-v6'"
        };
        Assert.Equal(expected, (await Assert.ThrowsAsync<SqlException>(() => Execute(c, sql, t))).Number); await t.RollbackAsync();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Roster_without_any_school_facts_still_prevents_empty_rollback(bool establishedEmpty)
    {
        var db = Database(); var migrator = new SchemaMigrator(db); await migrator.ApplyAsync(); await using var c = await db.OpenAsync(); await Ready(c);
        await Execute(c, "INSERT verification.PeriodSchoolRoster(PeriodId) VALUES('fixture-v6')");
        try
        {
            if (establishedEmpty) await Execute(c, "INSERT verification.PeriodSchoolRosterRevision VALUES('fixture-v6',1,0,'2026-11-18',N'explicit-zero'); UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=1 WHERE PeriodId='fixture-v6'");
            await Assert.ThrowsAsync<InvalidOperationException>(() => migrator.RevertEmptyAsync());
            Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.PeriodSchoolRoster WHERE PeriodId='fixture-v6'"));
            Assert.Equal(establishedEmpty ? 1 : 0, await Scalar(c, "SELECT COUNT(*) FROM verification.PeriodSchoolRosterRevision WHERE PeriodId='fixture-v6'"));
            Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM verification.SchoolVerification"));
        }
        finally { await Execute(c, RosterCleanup); }
        await migrator.RevertEmptyAsync(); await migrator.ApplyAsync(); await Ready(c);
    }

    private const string RosterSeed = """
        INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES('fixture-v6','s01'),('fixture-v6','s02'),('fixture-v6-other','other');
        INSERT verification.PeriodSchoolRoster(PeriodId) VALUES('fixture-v6'),('fixture-v6-other');
        INSERT verification.PeriodSchoolRosterRevision VALUES('fixture-v6',1,2,'2026-11-18',N'source-v1'),('fixture-v6-other',2,0,'2026-11-18',N'other-source');
        INSERT verification.PeriodSchoolRosterMember VALUES('fixture-v6',1,'s01',N'0012'),('fixture-v6',1,'s02',N'0012');
        UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=1 WHERE PeriodId='fixture-v6';
        """;
    private const string RosterCleanup = """
        UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=NULL WHERE PeriodId='fixture-v6';
        DELETE verification.PeriodSchoolRosterMember WHERE PeriodId='fixture-v6';
        DELETE verification.PeriodSchoolRosterRevision WHERE PeriodId='fixture-v6';
        DELETE verification.PeriodSchoolRoster WHERE PeriodId='fixture-v6';
        """;
    private const string ProgressSeed = """
        INSERT verification.SchoolVerification(PeriodId,SchoolId,RequirementRevision) VALUES('fixture-v6','s01',11),('fixture-v6','s02',1);
        INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES('fixture-v6','s01','c1','r1',N'd1');
        INSERT verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,DataRevision,Comment,ActorIssuer,ActorSubject,LegacyUserKey)
        VALUES('fixture-v6','s01','c1',1,N'd1',N'歷史保留',N'fixture','11111111-1111-1111-1111-111111111111',N'fixture-user');
        UPDATE verification.ReportCheck SET ResponseRevision=1,CurrentResponseRevision=1,State='COMPLETED' WHERE PeriodId='fixture-v6';
        INSERT verification.SchoolApplicabilityRevision VALUES('fixture-v6','s01',1,1,'2026-11-18',N'v1');
        INSERT verification.SchoolApplicabilityMember VALUES('fixture-v6','s01',1,'c1');
        INSERT verification.SchoolSignatureEvidence VALUES('fixture-v6','s01','11111111-1111-1111-1111-111111111111',11,11,N'synthetic-file','2026-11-18',N'checked-v1');
        UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=1,CurrentSignatureEvidenceId='11111111-1111-1111-1111-111111111111' WHERE PeriodId='fixture-v6' AND SchoolId='s01';
        """;
    private const string ProgressCleanup = """
        UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL,CurrentSignatureEvidenceId=NULL WHERE PeriodId='fixture-v6';
        DELETE verification.SchoolApplicabilityMember WHERE PeriodId='fixture-v6'; DELETE verification.SchoolApplicabilityRevision WHERE PeriodId='fixture-v6'; DELETE verification.SchoolSignatureEvidence WHERE PeriodId='fixture-v6';
        UPDATE verification.ReportCheck SET CurrentResponseRevision=NULL,State='PENDING' WHERE PeriodId='fixture-v6';
        DELETE verification.CheckResponseHistory WHERE PeriodId='fixture-v6'; DELETE verification.ReportCheck WHERE PeriodId='fixture-v6'; DELETE verification.SchoolVerification WHERE PeriodId='fixture-v6';
        """;
    private static async Task Execute(SqlConnection c, string sql, SqlTransaction? t = null) { using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Transaction = t; await cmd.ExecuteNonQueryAsync(); }
    private static async Task<object?> Scalar(SqlConnection c, string sql, SqlTransaction? t = null) { using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Transaction = t; return await cmd.ExecuteScalarAsync(); }
}
