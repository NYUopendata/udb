using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class SignatureUploadJournalTests
{
    [Fact]
    public async Task Committed_manifest_survives_new_repository_and_binds_actual_files_without_completing_school()
    {
        await using var f = await Fixture.Create(); var before = await f.SchoolState();
        var result = await f.Journal.PrepareAsync(f.Actor, f.Plan, default);
        Assert.Equal(SignatureUploadPrepareStatus.Created, result.Status); Assert.NotNull(result.Attempt);
        var directory = Path.Combine(Path.GetTempPath(), "verification-journal-" + Guid.NewGuid().ToString("N"));
        try
        {
            var files = new LocalSignatureFileStore(directory);
            for (var i = 0; i < f.Bytes.Length; i++)
            {
                var reserved = result.Attempt.Files[i]; var saved = await files.SaveAsync(reserved.Id, f.Bytes[i], default);
                Assert.Equal(reserved.File.SizeBytes, saved.SizeBytes); Assert.Equal(reserved.File.Sha256, saved.Sha256);
            }
            var restored = await new SqlSignatureUploadJournal(f.Database).FindAsync(f.Actor, f.School, f.Plan.AttemptId, default);
            Assert.Equal(JsonSerializer.Serialize(result.Attempt), JsonSerializer.Serialize(restored));
            var reopened = new LocalSignatureFileStore(directory);
            for (var i = 0; i < f.Bytes.Length; i++)
            {
                var entry = restored!.Files[i];
                Assert.Equal(f.Bytes[i], await reopened.ReadAsync(new(entry.Id, entry.File.SizeBytes, entry.File.Sha256), default));
            }
            Assert.Equal(before, await f.SchoolState());
            Assert.Equal(0, await f.Scalar("SELECT COUNT(*) FROM verification.SchoolSignatureEvidence WHERE PeriodId=@period"));
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }

    [Fact]
    public async Task Concurrent_preparation_of_one_attempt_returns_the_same_reserved_file_identities()
    {
        await using var f = await Fixture.Create();
        var results = await Task.WhenAll(f.Journal.PrepareAsync(f.Actor, f.Plan, default),
            new SqlSignatureUploadJournal(f.Database).PrepareAsync(f.Actor, f.Plan, default));
        Assert.Single(results, x => x.Status == SignatureUploadPrepareStatus.Created);
        Assert.Single(results, x => x.Status == SignatureUploadPrepareStatus.Existing);
        Assert.Equal(JsonSerializer.Serialize(results[0].Attempt), JsonSerializer.Serialize(results[1].Attempt));
        Assert.Equal(1, await f.Count());
        Assert.Equal(2, results[0].Attempt!.Files.Select(x => x.Id).Distinct().Count());
    }

    [Fact]
    public async Task Same_attempt_with_changed_content_is_rejected_without_replacing_original_manifest()
    {
        await using var f = await Fixture.Create(); var first = await f.Journal.PrepareAsync(f.Actor, f.Plan, default);
        Assert.Equal(SignatureUploadPrepareStatus.Created, first.Status);
        var changed = f.Plan with { Files = [f.Plan.Files[0] with { Sha256 = new string('0', 64) }, f.Plan.Files[1]] };
        var conflict = await f.Journal.PrepareAsync(f.Actor, changed, default);
        Assert.Equal(SignatureUploadPrepareStatus.Conflict, conflict.Status); Assert.Null(conflict.Attempt);
        Assert.Equal(JsonSerializer.Serialize(first.Attempt), JsonSerializer.Serialize(await f.Journal.FindAsync(f.Actor, f.School, f.Plan.AttemptId, default)));
    }

    [Fact]
    public async Task Other_actor_or_school_cannot_read_or_rebind_an_existing_attempt()
    {
        await using var f = await Fixture.Create();
        Assert.Equal(SignatureUploadPrepareStatus.Created, (await f.Journal.PrepareAsync(f.Actor, f.Plan, default)).Status);
        var other = f.Actor with { Subject = Guid.NewGuid() };
        Assert.Null(await f.Journal.FindAsync(other, f.School, f.Plan.AttemptId, default));
        Assert.Null(await f.Journal.FindAsync(f.Actor, f.School.Replace("s1", "s2"), f.Plan.AttemptId, default));
        var rejected = await f.Journal.PrepareAsync(other, f.Plan, default);
        Assert.Equal(SignatureUploadPrepareStatus.Conflict, rejected.Status); Assert.Null(rejected.Attempt);
        Assert.Equal(1, await f.Count());
    }

    [Fact]
    public async Task Valid_json_with_altered_file_metadata_cannot_be_recovered_as_trusted_evidence()
    {
        await using var f = await Fixture.Create();
        Assert.Equal(SignatureUploadPrepareStatus.Created, (await f.Journal.PrepareAsync(f.Actor, f.Plan, default)).Status);
        await f.Execute("UPDATE verification.SignatureUploadAttempt SET ManifestJson=JSON_MODIFY(ManifestJson,'$.files[0].file.sizeBytes',4) WHERE PeriodId=@period");
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Journal.FindAsync(f.Actor, f.School, f.Plan.AttemptId, default));
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Journal.PrepareAsync(f.Actor, f.Plan, default));
    }

    [Fact]
    public async Task Insert_failure_rolls_back_reservation_and_retry_can_prepare_without_changing_school()
    {
        await using var f = await Fixture.Create(); var before = await f.SchoolState();
        await f.Execute("""
            CREATE TRIGGER verification.wi11_insert_fault ON verification.SignatureUploadAttempt AFTER INSERT AS
            THROW 51043,'Synthetic upload reservation fault',1;
            """);
        try
        {
            Assert.Contains((await Assert.ThrowsAsync<SqlException>(() => f.Journal.PrepareAsync(f.Actor, f.Plan, default))).Errors.Cast<SqlError>(), x => x.Number == 51043);
            Assert.Equal(0, await f.Count()); Assert.Equal(before, await f.SchoolState());
        }
        finally { await f.Execute("DROP TRIGGER verification.wi11_insert_fault"); }
        Assert.Equal(SignatureUploadPrepareStatus.Created, (await f.Journal.PrepareAsync(f.Actor, f.Plan, default)).Status);
        Assert.Equal(1, await f.Count());
    }

    [Fact]
    public async Task V9_upgrade_failure_is_atomic_and_retry_preserves_school_and_old_ledger()
    {
        await using var f = await Fixture.Create(); var before = await f.SchoolState();
        var ledger = (string)(await f.Scalar("SELECT * FROM verification.SchemaMigration WHERE Version<=9 ORDER BY Version FOR JSON PATH"))!;
        Exception? migrationFailure = null; object? versionAfterFailure = null; string? schoolAfterFailure = null;
        // Isolated later-version tables are empty. Reconstruct the recorded v9 baseline for forward-upgrade verification.
        try
        {
            await f.Execute("DROP TABLE verification.SchoolApplicabilityChange; DROP TABLE verification.ReminderAttempt; DROP TABLE verification.ReminderRequest; DROP TABLE verification.SourceChangePair; DROP TABLE verification.SourceChangeReceipt; DROP TABLE verification.UnlockGrant; DROP TABLE verification.SignatureAttachmentDeletion; DROP TABLE verification.SignatureSubmission; DROP TABLE verification.SignatureUploadAttempt; DELETE verification.SchemaMigration WHERE Version>=10");
            await f.Execute("""
                CREATE TRIGGER verification_wi11_ddl_fault ON DATABASE FOR CREATE_TABLE AS
                BEGIN
                    IF EVENTDATA().value('(/EVENT_INSTANCE/SchemaName)[1]','nvarchar(128)')='verification'
                       AND EVENTDATA().value('(/EVENT_INSTANCE/ObjectName)[1]','nvarchar(128)')='SignatureUploadAttempt'
                        THROW 51044,'Synthetic upload migration fault',1;
                END
                """);
            migrationFailure = await Record.ExceptionAsync(() => new SchemaMigrator(f.Database).ApplyAsync());
            versionAfterFailure = await f.Scalar("SELECT MAX(Version) FROM verification.SchemaMigration");
            schoolAfterFailure = await f.SchoolState();
        }
        finally
        {
            await f.Execute("DROP TRIGGER IF EXISTS verification_wi11_ddl_fault ON DATABASE");
            await new SchemaMigrator(f.Database).ApplyAsync();
        }
        var versionAfterRetry = await f.Scalar("SELECT MAX(Version) FROM verification.SchemaMigration");
        var schoolAfterRetry = await f.SchoolState();
        var ledgerAfterRetry = await f.Scalar("SELECT * FROM verification.SchemaMigration WHERE Version<=9 ORDER BY Version FOR JSON PATH");
        var attemptsAfterRetry = await f.Count();

        Assert.Contains(Assert.IsType<SqlException>(migrationFailure).Errors.Cast<SqlError>(), x => x.Number == 51044);
        Assert.Equal(9, versionAfterFailure);
        Assert.Equal(before, schoolAfterFailure);
        Assert.Equal(18, versionAfterRetry);
        Assert.Equal(before, schoolAfterRetry);
        Assert.Equal(ledger, ledgerAfterRetry);
        Assert.Equal(0, attemptsAfterRetry);
    }

    private sealed class Fixture : IAsyncDisposable
    {
        public IsolatedSqlDatabase Database { get; } = new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
        public VerificationActor Actor { get; } = new("fixture-issuer", Guid.NewGuid(), "fixture-user");
        public string Period { get; } = "upload-" + Guid.NewGuid().ToString("N");
        public string School => $"verificationPeriods/{Period}/schoolVerifications/s1";
        public byte[][] Bytes { get; } = [[97, 98, 99], [0, 255]];
        public SignatureUploadPlan Plan { get; private set; } = null!;
        public SqlSignatureUploadJournal Journal => new(Database);
        public static async Task<Fixture> Create()
        {
            var f = new Fixture(); await new SchemaMigrator(f.Database).ApplyAsync();
            await f.Execute("INSERT verification.SchoolVerification(PeriodId,SchoolId,HasSubmittedSignature) VALUES(@period,'s1',0),(@period,'s2',0)");
            f.Plan = new(Guid.NewGuid(), f.School, 1, "summary-fixture-v1", f.Bytes.Select((b, i) => new SignatureUploadFilePlan($"核章-{i}.bin", "application/octet-stream", b.Length, Convert.ToHexString(SHA256.HashData(b)))).ToArray());
            return f;
        }
        public async Task Execute(string sql)
        { await using var c = await Database.OpenAsync(); using var cmd = new SqlCommand(sql, c); if (sql.Contains("@period", StringComparison.Ordinal)) cmd.Parameters.AddWithValue("@period", Period); await cmd.ExecuteNonQueryAsync(); }
        public async Task<object?> Scalar(string sql)
        { await using var c = await Database.OpenAsync(); using var cmd = new SqlCommand(sql, c); if (sql.Contains("@period", StringComparison.Ordinal)) cmd.Parameters.AddWithValue("@period", Period); return await cmd.ExecuteScalarAsync(); }
        public async Task<int> Count() => (int)(await Scalar("SELECT COUNT(*) FROM verification.SignatureUploadAttempt WHERE PeriodId=@period"))!;
        public async Task<string> SchoolState() => (string)(await Scalar("SELECT * FROM verification.SchoolVerification WHERE PeriodId=@period ORDER BY SchoolId FOR JSON PATH,INCLUDE_NULL_VALUES"))!;
        public async ValueTask DisposeAsync() => await Execute("DELETE verification.IdempotencyRecord WHERE Operation='PrepareSignatureUpload' AND ResourceName IN('verificationPeriods/'+@period+'/schoolVerifications/s1','verificationPeriods/'+@period+'/schoolVerifications/s2'); DELETE verification.AuditEvent WHERE Operation='StoreSignatureFiles' AND RequestId IN(SELECT AttemptId FROM verification.SignatureUploadAttempt WHERE PeriodId=@period); DELETE verification.SignatureUploadAttempt WHERE PeriodId=@period; DELETE verification.SchoolVerification WHERE PeriodId=@period");
    }
}
