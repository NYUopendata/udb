using System.Security.Cryptography;
using System.Text;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class BatchJournalMigrationTests
{
    private static IsolatedSqlDatabase Database() => new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
    private static async Task Ready(SqlConnection c) => Assert.Equal(17, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));

    [Theory]
    [InlineData("none")] [InlineData("operation")] [InlineData("item")] [InlineData("request-index")] [InlineData("attempt-index")]
    public async Task V8_upgrade_preserves_old_data_and_ledger_and_rolls_back_each_new_ddl_boundary(string fault)
    {
        var db = Database(); var migrator = new SchemaMigrator(db); await migrator.ApplyAsync(); await using var c = await db.OpenAsync(); await Ready(c);
        var records = new List<(int V, string Script, string Schema, DateTime At)>();
        using (var cmd = c.CreateCommand())
        {
            cmd.CommandText = "SELECT Version,ScriptHash,SchemaHash,AppliedAtUtc FROM verification.SchemaMigration WHERE Version<=8 ORDER BY Version";
            await using var r = await cmd.ExecuteReaderAsync(); while (await r.ReadAsync()) records.Add((r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetDateTime(3)));
        }
        Assert.Equal(8, records.Count); await migrator.RevertEmptyAsync(); await Execute(c, "EXEC('CREATE SCHEMA verification')");
        var files = typeof(SchemaMigrator).Assembly.GetManifestResourceNames().Where(x => x.Contains(".Migrations.")).Order(StringComparer.Ordinal).Take(8).ToArray();
        foreach (var record in records)
        {
            using var stream = typeof(SchemaMigrator).Assembly.GetManifestResourceStream(files[record.V - 1])!;
            using var reader = new StreamReader(stream); var script = await reader.ReadToEndAsync();
            Assert.Equal(record.Script, Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(script)))); await Execute(c, script);
            using var insert = c.CreateCommand(); insert.CommandText = "INSERT verification.SchemaMigration(Version,ScriptHash,SchemaHash,AppliedAtUtc) VALUES(@v,@script,@schema,@at)";
            insert.Parameters.AddWithValue("@v", record.V); insert.Parameters.AddWithValue("@script", record.Script); insert.Parameters.AddWithValue("@schema", record.Schema); insert.Parameters.AddWithValue("@at", record.At); await insert.ExecuteNonQueryAsync();
        }
        await Execute(c, OldSeed); var before = await OldSnapshot(c);
        try
        {
            if (fault != "none")
            {
                var reached = fault switch
                {
                    "operation" => "OBJECT_ID('verification.BatchRespondOperation') IS NOT NULL",
                    "item" => "OBJECT_ID('verification.BatchRespondItem') IS NOT NULL",
                    "request-index" => "EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('verification.BatchRespondOperation') AND name='UX_BatchOperation_RequestKey')",
                    _ => "EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('verification.BatchRespondItem') AND name='UX_BatchItem_Attempt')"
                };
                await Execute(c, $"""
                    CREATE TRIGGER verification_wi09_v9_fault ON DATABASE FOR CREATE_TABLE,CREATE_INDEX AS
                    BEGIN
                        IF {reached} THROW 51039,'Synthetic v9 migration fault',1;
                    END
                    """);
                try
                {
                    Assert.Contains((await Assert.ThrowsAsync<SqlException>(() => migrator.ApplyAsync())).Errors.Cast<SqlError>(), x => x.Number == 51039);
                    Assert.Equal(8, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));
                    Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID('verification') AND name IN ('BatchRespondOperation','BatchRespondItem')"));
                    Assert.Equal(before, await OldSnapshot(c));
                }
                finally { await Execute(c, "DROP TRIGGER verification_wi09_v9_fault ON DATABASE"); }
            }
            await migrator.ApplyAsync(); await Ready(c); Assert.Equal(before, await OldSnapshot(c));
            Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM verification.BatchRespondOperation")); Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM verification.BatchRespondItem"));
            var migrations = await Json(c, "SELECT * FROM verification.SchemaMigration ORDER BY Version FOR JSON PATH");
            await migrator.ApplyAsync(); Assert.Equal(migrations, await Json(c, "SELECT * FROM verification.SchemaMigration ORDER BY Version FOR JSON PATH"));
            await Assert.ThrowsAsync<InvalidOperationException>(() => migrator.RevertEmptyAsync()); Assert.Equal(before, await OldSnapshot(c));
        }
        finally { await Execute(c, OldCleanup); await migrator.ApplyAsync(); }
    }

    [Fact]
    public async Task Unstarted_and_terminal_items_preserve_original_payload_index_and_missing_target_without_creating_checks()
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync(); await Ready(c);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await Execute(c, Seed, t);
        var payload = "{\"comment\":\"" + new string('學', 6000) + "\",\"etag\":\"invalid-item-value\"}";
        using (var save = new SqlCommand("UPDATE verification.BatchRespondOperation SET RequestJson=@payload WHERE OperationId='op1'", c, t))
        { save.Parameters.AddWithValue("@payload", payload); await save.ExecuteNonQueryAsync(); }
        Assert.Equal(payload, await Scalar(c, "SELECT RequestJson FROM verification.BatchRespondOperation WHERE OperationId='op1'", t));
        await Execute(c, """
            UPDATE verification.BatchRespondItem SET State='RUNNING',AttemptId='11111111-1111-4111-8111-111111111111' WHERE ItemIndex=0;
            UPDATE verification.BatchRespondItem SET State='SUCCEEDED',AttemptId=NULL,SuccessJson=N'{"fixture":"historical-receipt"}',CompletedAtUtc='2026-11-18T10:01:00' WHERE ItemIndex=0;
            UPDATE verification.BatchRespondItem SET State='FAILED',FailureCode='NOT_FOUND',CompletedAtUtc='2026-11-18T10:01:00' WHERE ItemIndex=1;
            UPDATE verification.BatchRespondOperation SET State='COMPLETED',Revision=2,CompletedAtUtc='2026-11-18T10:01:00' WHERE OperationId='op1';
            """, t);
        Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM verification.ReportCheck WHERE PeriodId='fixture-v9'", t));
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.BatchRespondItem WHERE ItemIndex=0 AND State='SUCCEEDED' AND FailureCode IS NULL", t));
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.BatchRespondItem WHERE ItemIndex=1 AND CheckId='missing' AND FailureCode='NOT_FOUND'", t));
        Assert.Equal(2L, await Scalar(c, "SELECT Revision FROM verification.BatchRespondOperation", t));
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.BatchRespondOperation WHERE RetainUntilUtc IS NULL AND RequestId IS NULL", t));
        await t.RollbackAsync();
    }

    [Fact]
    public async Task Request_id_guarantee_and_result_retention_are_explicit_and_not_tied_to_temporary_single_receipts()
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync(); await Ready(c);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await Execute(c, Seed, t); await Execute(c, Idempotency, t);
        await Execute(c, """
            UPDATE verification.BatchRespondOperation SET State='FAILED',ErrorJson=N'{"code":14,"message":"Fixture processor stopped"}',CompletedAtUtc='2026-11-18T10:02:00',RetainUntilUtc='2026-11-20' WHERE OperationId='op1';
            DELETE verification.IdempotencyRecord WHERE ResourceName LIKE 'verificationPeriods/fixture-v9/%';
            """, t);
        Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.BatchRespondOperation WHERE State='FAILED' AND RequestIdExpiresAtUtc='2026-11-19' AND RetainUntilUtc='2026-11-20'", t));
        Assert.Equal(2, await Scalar(c, "SELECT COUNT(*) FROM verification.BatchRespondItem WHERE State='PENDING'", t));
        Assert.Equal(0, await Scalar(c, "SELECT COUNT(*) FROM sys.foreign_keys WHERE parent_object_id IN (OBJECT_ID('verification.BatchRespondOperation'),OBJECT_ID('verification.BatchRespondItem')) AND referenced_object_id=OBJECT_ID('verification.IdempotencyRecord')", t));
        // Multiple requests without requestId are valid; NULL filtered keys are not a global singleton.
        await Execute(c, """
            INSERT verification.BatchRespondOperation(PeriodId,SchoolId,OperationId,ActorIssuer,ActorSubject,LegacyUserKey,PayloadHash,RequestJson,TotalCount,CreatedAtUtc)
            VALUES('fixture-v9','s1','op2',N'issuer','11111111-1111-4111-8111-111111111111',N'user',0x02,N'{}',1,'2026-11-18T10:00:00'),
                  ('fixture-v9','s1','op3',N'issuer','11111111-1111-4111-8111-111111111111',N'user',0x03,N'{}',1,'2026-11-18T10:00:00');
            """, t);
        Assert.Equal(3, await Scalar(c, "SELECT COUNT(*) FROM verification.BatchRespondOperation", t)); await t.RollbackAsync();
    }

    [Theory]
    [InlineData("op-id",547)] [InlineData("op-space",547)] [InlineData("school",547)] [InlineData("format",547)]
    [InlineData("revision",547)] [InlineData("count",547)] [InlineData("issuer",547)] [InlineData("subject",547)] [InlineData("user",547)]
    [InlineData("json",547)] [InlineData("array",547)] [InlineData("request-key-only",547)] [InlineData("request-id-only",547)]
    [InlineData("request-version",547)] [InlineData("expiry",547)] [InlineData("op-state",547)] [InlineData("complete-no-time",547)]
    [InlineData("complete-error",547)] [InlineData("failed-no-error",547)] [InlineData("failed-array-error",547)]
    [InlineData("early-retain",547)] [InlineData("short-retain",547)] [InlineData("retain-running",547)]
    [InlineData("negative-index",547)] [InlineData("duplicate-index",2627)] [InlineData("duplicate-check",2627)]
    [InlineData("check-id",547)] [InlineData("check-space",547)] [InlineData("missing-operation",547)]
    [InlineData("running-no-attempt",547)] [InlineData("empty-attempt",547)] [InlineData("pending-success",547)]
    [InlineData("success-no-receipt",547)] [InlineData("success-array",547)] [InlineData("failed-no-code",547)]
    [InlineData("failed-unknown-code",547)] [InlineData("failed-with-success",547)] [InlineData("terminal-attempt",547)]
    [InlineData("pending-time",547)] [InlineData("success-no-time",547)] [InlineData("duplicate-attempt",2601)]
    [InlineData("duplicate-request-key",2601)] [InlineData("delete-operation",547)] [InlineData("delete-school",547)]
    public async Task Constraints_reject_malformed_states_duplicate_identity_and_dangling_journal(string fault, int expected)
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync(); await using var c = await db.OpenAsync(); await Ready(c);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await Execute(c, Seed, t);
        var sql = fault switch
        {
            "op-id" => "UPDATE verification.BatchRespondOperation SET OperationId='Bad/id'",
            "op-space" => "UPDATE verification.BatchRespondOperation SET OperationId='op1 '",
            "school" => "UPDATE verification.BatchRespondOperation SET SchoolId='absent'",
            "format" => "UPDATE verification.BatchRespondOperation SET FormatVersion=2",
            "revision" => "UPDATE verification.BatchRespondOperation SET Revision=0",
            "count" => "UPDATE verification.BatchRespondOperation SET TotalCount=0",
            "issuer" => "UPDATE verification.BatchRespondOperation SET ActorIssuer=N' '",
            "subject" => "UPDATE verification.BatchRespondOperation SET ActorSubject='00000000-0000-0000-0000-000000000000'",
            "user" => "UPDATE verification.BatchRespondOperation SET LegacyUserKey=N' '",
            "json" => "UPDATE verification.BatchRespondOperation SET RequestJson=N'not-json'",
            "array" => "UPDATE verification.BatchRespondOperation SET RequestJson=N'[]'",
            "request-key-only" => "UPDATE verification.BatchRespondOperation SET RequestKeyHash=0x01",
            "request-id-only" => "UPDATE verification.BatchRespondOperation SET RequestId=NEWID()",
            "request-version" => Idempotency + "UPDATE verification.BatchRespondOperation SET RequestId='11111111-1111-1111-8111-111111111111'",
            "expiry" => Idempotency + "UPDATE verification.BatchRespondOperation SET RequestIdExpiresAtUtc=CreatedAtUtc",
            "op-state" => "UPDATE verification.BatchRespondOperation SET State='UNKNOWN'",
            "complete-no-time" => "UPDATE verification.BatchRespondOperation SET State='COMPLETED'",
            "complete-error" => "UPDATE verification.BatchRespondOperation SET State='COMPLETED',CompletedAtUtc='2026-11-18T10:01:00',ErrorJson=N'{}'",
            "failed-no-error" => "UPDATE verification.BatchRespondOperation SET State='FAILED',CompletedAtUtc='2026-11-18T10:01:00'",
            "failed-array-error" => "UPDATE verification.BatchRespondOperation SET State='FAILED',CompletedAtUtc='2026-11-18T10:01:00',ErrorJson=N'[]'",
            "early-retain" => "UPDATE verification.BatchRespondOperation SET State='COMPLETED',CompletedAtUtc='2026-11-18T10:01:00',RetainUntilUtc=CreatedAtUtc",
            "short-retain" => Idempotency + "UPDATE verification.BatchRespondOperation SET State='COMPLETED',CompletedAtUtc='2026-11-18T10:01:00',RetainUntilUtc='2026-11-18T11:00:00'",
            "retain-running" => "UPDATE verification.BatchRespondOperation SET RetainUntilUtc='2026-11-20'",
            "negative-index" => "UPDATE verification.BatchRespondItem SET ItemIndex=-1 WHERE ItemIndex=0",
            "duplicate-index" => "INSERT verification.BatchRespondItem(PeriodId,SchoolId,OperationId,ItemIndex,CheckId) VALUES('fixture-v9','s1','op1',0,'other')",
            "duplicate-check" => "UPDATE verification.BatchRespondItem SET CheckId='c0' WHERE ItemIndex=1",
            "check-id" => "UPDATE verification.BatchRespondItem SET CheckId='Bad/id' WHERE ItemIndex=0",
            "check-space" => "UPDATE verification.BatchRespondItem SET CheckId='c0 ' WHERE ItemIndex=0",
            "missing-operation" => "UPDATE verification.BatchRespondItem SET OperationId='missing' WHERE ItemIndex=0",
            "running-no-attempt" => "UPDATE verification.BatchRespondItem SET State='RUNNING' WHERE ItemIndex=0",
            "empty-attempt" => "UPDATE verification.BatchRespondItem SET State='RUNNING',AttemptId='00000000-0000-0000-0000-000000000000' WHERE ItemIndex=0",
            "pending-success" => "UPDATE verification.BatchRespondItem SET SuccessJson=N'{}' WHERE ItemIndex=0",
            "success-no-receipt" => "UPDATE verification.BatchRespondItem SET State='SUCCEEDED',CompletedAtUtc='2026-11-18T10:01:00' WHERE ItemIndex=0",
            "success-array" => "UPDATE verification.BatchRespondItem SET State='SUCCEEDED',SuccessJson=N'[]',CompletedAtUtc='2026-11-18T10:01:00' WHERE ItemIndex=0",
            "failed-no-code" => "UPDATE verification.BatchRespondItem SET State='FAILED',CompletedAtUtc='2026-11-18T10:01:00' WHERE ItemIndex=0",
            "failed-unknown-code" => "UPDATE verification.BatchRespondItem SET State='FAILED',FailureCode='SQL_STACKTRACE',CompletedAtUtc='2026-11-18T10:01:00' WHERE ItemIndex=0",
            "failed-with-success" => "UPDATE verification.BatchRespondItem SET State='FAILED',FailureCode='DENIED',SuccessJson=N'{}',CompletedAtUtc='2026-11-18T10:01:00' WHERE ItemIndex=0",
            "terminal-attempt" => "UPDATE verification.BatchRespondItem SET State='FAILED',FailureCode='DENIED',AttemptId=NEWID(),CompletedAtUtc='2026-11-18T10:01:00' WHERE ItemIndex=0",
            "pending-time" => "UPDATE verification.BatchRespondItem SET CompletedAtUtc='2026-11-18T10:01:00' WHERE ItemIndex=0",
            "success-no-time" => "UPDATE verification.BatchRespondItem SET State='SUCCEEDED',SuccessJson=N'{}' WHERE ItemIndex=0",
            "duplicate-attempt" => "UPDATE verification.BatchRespondItem SET State='RUNNING',AttemptId='11111111-1111-4111-8111-111111111111'",
            "duplicate-request-key" => Idempotency + "INSERT verification.BatchRespondOperation(PeriodId,SchoolId,OperationId,ActorIssuer,ActorSubject,LegacyUserKey,PayloadHash,RequestJson,TotalCount,CreatedAtUtc,RequestId,RequestKeyHash,RequestIdExpiresAtUtc) VALUES('fixture-v9','s1','op2',N'issuer',NEWID(),N'user',0x02,N'{}',1,'2026-11-18T10:00:00',NEWID(),0x01,'2026-11-19')",
            "delete-operation" => "DELETE verification.BatchRespondOperation",
            "delete-school" => "DELETE verification.SchoolVerification WHERE PeriodId='fixture-v9'",
            _ => throw new ArgumentException(fault)
        };
        Assert.Equal(expected, (await Assert.ThrowsAsync<SqlException>(() => Execute(c, sql, t))).Number); await t.RollbackAsync();
    }

    [Fact]
    public async Task Populated_journal_prevents_empty_rollback_and_empty_round_trip_recreates_all_constraints()
    {
        var db = Database(); var migrator = new SchemaMigrator(db); await migrator.ApplyAsync(); await using var c = await db.OpenAsync(); await Ready(c);
        await Execute(c, Seed); var before = await Json(c, "SELECT * FROM verification.BatchRespondItem ORDER BY ItemIndex FOR JSON PATH,INCLUDE_NULL_VALUES");
        try
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => migrator.RevertEmptyAsync());
            Assert.Equal(before, await Json(c, "SELECT * FROM verification.BatchRespondItem ORDER BY ItemIndex FOR JSON PATH,INCLUDE_NULL_VALUES"));
            Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.BatchRespondOperation"));
        }
        finally { await Execute(c, Cleanup); }
        await migrator.RevertEmptyAsync(); await migrator.ApplyAsync(); await Ready(c);
        Assert.Equal(24, await Scalar(c, "SELECT COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID('verification')"));
    }

    private static async Task<string> OldSnapshot(SqlConnection c)
    {
        var text = new StringBuilder();
        string[] tables = ["SchoolVerification","ReportCheck","CheckResponseHistory","AuditEvent","IdempotencyRecord","ReportConfig","VerificationStage","SchoolApplicabilityRevision","SchoolApplicabilityMember","SchoolSignatureEvidence","PeriodSchoolRoster","PeriodSchoolRosterRevision","PeriodSchoolRosterMember"];
        foreach (var table in tables) text.AppendLine(await Json(c, $"SELECT * FROM verification.[{table}] ORDER BY 1,2 FOR JSON PATH,INCLUDE_NULL_VALUES"));
        text.AppendLine(await Json(c, "SELECT * FROM verification.SchemaMigration WHERE Version<=8 ORDER BY Version FOR JSON PATH")); return text.ToString();
    }
    private static async Task<string> Json(SqlConnection c, string sql)
    { using var cmd = new SqlCommand(sql,c); await using var r = await cmd.ExecuteReaderAsync(); var b = new StringBuilder(); while(await r.ReadAsync())b.Append(r.GetString(0));return b.ToString(); }
    private static async Task Execute(SqlConnection c,string sql,SqlTransaction? t=null) {using var cmd=new SqlCommand(sql,c,t);await cmd.ExecuteNonQueryAsync();}
    private static async Task<object?> Scalar(SqlConnection c,string sql,SqlTransaction? t=null) {using var cmd=new SqlCommand(sql,c,t);return await cmd.ExecuteScalarAsync();}
    private const string Seed = """
        INSERT verification.SchoolVerification(PeriodId,SchoolId,HasSubmittedSignature) VALUES('fixture-v9','s1',0);
        INSERT verification.BatchRespondOperation(PeriodId,SchoolId,OperationId,ActorIssuer,ActorSubject,LegacyUserKey,PayloadHash,RequestJson,TotalCount,CreatedAtUtc)
        VALUES('fixture-v9','s1','op1',N'issuer','11111111-1111-4111-8111-111111111111',N'user',0x01,N'{"fixture":"accepted-request"}',2,'2026-11-18T10:00:00');
        INSERT verification.BatchRespondItem(PeriodId,SchoolId,OperationId,ItemIndex,CheckId) VALUES('fixture-v9','s1','op1',0,'c0'),('fixture-v9','s1','op1',1,'missing');
        """;
    private const string Idempotency = """
        UPDATE verification.BatchRespondOperation SET RequestId='11111111-1111-4111-8111-111111111111',RequestKeyHash=0x01,RequestIdExpiresAtUtc='2026-11-19' WHERE OperationId='op1';
        """;
    private const string Cleanup = "DELETE verification.BatchRespondItem WHERE PeriodId='fixture-v9'; DELETE verification.BatchRespondOperation WHERE PeriodId='fixture-v9'; DELETE verification.SchoolVerification WHERE PeriodId='fixture-v9';";
    private const string OldSeed = """
        INSERT verification.SchoolVerification(PeriodId,SchoolId,HasSubmittedSignature) VALUES('fixture-v9-old','s1',0),('fixture-v9-old','s2',1),('fixture-v9-old','s3',NULL);
        INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES('fixture-v9-old','s1','c1','r1',N'v1');
        INSERT verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,DataRevision,Comment,ActorIssuer,ActorSubject,LegacyUserKey)
        VALUES('fixture-v9-old','s1','c1',1,N'v1',REPLICATE(CAST(N'保留原始問題內容' AS nvarchar(max)),1000),N'issuer','11111111-1111-4111-8111-111111111111',N'user');
        UPDATE verification.ReportCheck SET State='COMPLETED',ResponseRevision=1,CurrentResponseRevision=1 WHERE PeriodId='fixture-v9-old';
        """;
    private const string OldCleanup = """
        UPDATE verification.ReportCheck SET CurrentResponseRevision=NULL,State='PENDING' WHERE PeriodId='fixture-v9-old';
        DELETE verification.CheckResponseHistory WHERE PeriodId='fixture-v9-old'; DELETE verification.ReportCheck WHERE PeriodId='fixture-v9-old'; DELETE verification.SchoolVerification WHERE PeriodId='fixture-v9-old';
        """;
}
