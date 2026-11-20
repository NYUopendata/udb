using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Signature_commit_persists_whole_group_and_replay_does_not_restore_after_withdrawal()
    {
        await using var s = await SignatureFixture.Create(); var other = await s.F.OtherFacts(); var audits = await s.F.Audits();
        var result = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, result.Status); Assert.NotNull(result.Receipt);
        Assert.Equal(s.Stored.VerifiedAttempt!.RequirementRevision, result.Receipt.RequirementRevision);
        Assert.Equal(s.F.Actor, result.Receipt.Actor); Assert.Equal(1, await s.F.Count("SignatureSubmission"));
        Assert.Equal(true, await s.F.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"));
        Assert.Equal(1, await s.F.Count("SchoolSignatureEvidence")); Assert.Equal(audits + 1, await s.F.Audits());
        Assert.Equal(other, await s.F.OtherFacts()); var before = await s.F.Facts();
        var again = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Replayed, again.Status); Assert.Equal(result.Receipt, again.Receipt); Assert.Equal(before, await s.F.Facts());
        var withdraw = await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write(PreUploadCheckOperation.Withdraw));
        Assert.Equal(PreUploadCheckWriteStatus.Committed, withdraw.Status);
        Assert.NotEqual(before, await s.F.Facts());
        Assert.Equal(SchoolProgressState.InProgress,
            SchoolProgress.Evaluate((await NativeProgress(s).ReadAsync(SummaryParent(s.F), default))!.Facts).State);
        var afterWithdraw = await s.F.Facts();
        Assert.Equal(SignatureSubmissionCommitStatus.Replayed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        Assert.Equal(afterWithdraw, await s.F.Facts());
    }

    [Theory]
    [InlineData(true)] [InlineData(false)]
    public async Task Signature_and_withdraw_serialize_both_commit_orders_without_two_effective_results(bool uploadFirst)
    {
        await using var s = await SignatureFixture.Create(); var withdraw = await s.F.Write(PreUploadCheckOperation.Withdraw);
        SignatureSubmissionCommitResult upload; PreUploadCheckWriteResult undone;
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        if (uploadFirst)
        {
            var gate = new SignatureReadGate(s.Disk);
            var pending = s.Repo(gate).CommitAsync(s.F.Actor, s.Request, stop.Token);
            Task<PreUploadCheckWriteResult>? waiting = null;
            try
            {
                Assert.Same(gate.Entered.Task, await Task.WhenAny(gate.Entered.Task, pending).WaitAsync(stop.Token));
                waiting = s.F.Repo.ExecuteAsync(s.F.Actor, withdraw, stop.Token);
                await Task.Delay(100, stop.Token); Assert.False(waiting.IsCompleted);
            }
            finally { gate.Release.TrySetResult(); await pending; if (waiting is not null) await waiting; }
            upload = await pending; undone = await waiting!;
            Assert.Equal(SignatureSubmissionCommitStatus.Committed, upload.Status);
            Assert.Equal(PreUploadCheckWriteStatus.Committed, undone.Status);
        }
        else
        {
            await using var c = await s.F.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
            using (var hold = new SqlCommand("SELECT COUNT(*) FROM verification.AuditEvent WITH(TABLOCKX,HOLDLOCK)", c, t)) await hold.ExecuteScalarAsync();
            var waiting = s.F.Repo.ExecuteAsync(s.F.Actor, withdraw, stop.Token);
            Task<SignatureSubmissionCommitResult>? pending = null;
            try
            {
                // Test-only dirty read proves withdrawal holds the root and has reached its late audit write.
                var expected = s.Stored.VerifiedAttempt!.RequirementRevision + 1;
                while ((long)(await s.F.Scalar("SELECT RequirementRevision FROM verification.SchoolVerification WITH(READUNCOMMITTED) WHERE PeriodId=@p AND SchoolId='s1'"))! != expected)
                    await Task.Delay(20, stop.Token);
                pending = s.Repo().CommitAsync(s.F.Actor, s.Request, stop.Token);
                await Task.Delay(100, stop.Token); Assert.False(pending.IsCompleted);
            }
            finally { await t.RollbackAsync(); await waiting; if (pending is not null) await pending; }
            undone = await waiting; upload = await pending!;
            Assert.Equal(PreUploadCheckWriteStatus.Committed, undone.Status);
            Assert.Equal(SignatureSubmissionCommitStatus.ChecksIncomplete, upload.Status);
        }
        Assert.Equal(uploadFirst ? 1 : 0, await s.F.Count("SignatureSubmission"));
        Assert.Equal(uploadFirst, await s.F.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"));
    }

    [Fact]
    public async Task Signature_late_audit_failure_rolls_back_receipt_evidence_and_lock_but_retry_keeps_files()
    {
        await using var s = await SignatureFixture.Create(); var before = await s.F.Facts();
        await s.F.Execute("""
            CREATE TRIGGER verification.wi11_submission_fault ON verification.AuditEvent AFTER INSERT AS
            BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE Operation='CreateSignatureSubmission') THROW 51046,'Synthetic submission fault',1; END
            """);
        try { Assert.Contains((await Assert.ThrowsAsync<SqlException>(() => s.Repo().CommitAsync(s.F.Actor, s.Request))).Errors.Cast<SqlError>(), x => x.Number == 51046); }
        finally { await s.F.Execute("DROP TRIGGER verification.wi11_submission_fault"); }
        Assert.Equal(before, await s.F.Facts()); Assert.Equal(0, await s.F.Count("SignatureSubmission"));
        foreach (var file in s.Stored.VerifiedAttempt!.Files) Assert.NotNull(await s.Disk.ReadAsync(new(file.Id, file.File.SizeBytes, file.File.Sha256), default));
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
    }

    [Fact]
    public async Task Signature_audit_crossing_deadline_rolls_back_all_completion_facts()
    {
        await using var s = await SignatureFixture.Create();
        await s.F.Execute("CREATE TRIGGER verification.wi11_submission_delay ON verification.AuditEvent AFTER INSERT AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE Operation='CreateSignatureSubmission') WAITFOR DELAY '00:00:02'; END");
        try
        {
            await s.F.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,1,SYSUTCDATETIME()) WHERE PeriodId=@p");
            await s.RefreshManifest(); var before = await s.F.Facts();
            var pending = s.Repo().CommitAsync(s.F.Actor, s.Request); var observedPendingLock = false;
            try
            {
                while (!pending.IsCompleted)
                {
                    if ((bool)(await s.F.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WITH(READUNCOMMITTED) WHERE PeriodId=@p AND SchoolId='s1'"))!)
                    { observedPendingLock = true; break; }
                    await Task.Delay(20);
                }
            }
            finally { await pending; }
            Assert.True(observedPendingLock, "The transaction must reach its uncommitted lock update before the late deadline.");
            Assert.Equal(SignatureSubmissionCommitStatus.PeriodClosed, (await pending).Status);
            Assert.Equal(before, await s.F.Facts()); Assert.Equal(0, await s.F.Count("SignatureSubmission"));
        }
        finally { await s.F.Execute("DROP TRIGGER verification.wi11_submission_delay"); }
    }

    [Theory]
    [InlineData("source", SignatureSubmissionCommitStatus.ChecksIncomplete)]
    [InlineData("summary", SignatureSubmissionCommitStatus.SummaryOutdated)]
    [InlineData("ended", SignatureSubmissionCommitStatus.PeriodClosed)]
    [InlineData("empty", SignatureSubmissionCommitStatus.SignatureNotApplicable)]
    public async Task Signature_revalidates_actual_school_snapshot_after_files_were_saved(string change, SignatureSubmissionCommitStatus expected)
    {
        await using var s = await SignatureFixture.Create();
        await s.F.Execute(change switch
        {
            "source" => "UPDATE verification.ReportCheck SET DataRevision=N'changed-source' WHERE PeriodId=@p AND CheckId='c2'",
            "summary" => "UPDATE verification.SchoolVerification SET RequirementRevision=RequirementRevision+1 WHERE PeriodId=@p AND SchoolId='s1'",
            "ended" => "UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,-1,SYSUTCDATETIME()) WHERE PeriodId=@p",
            _ => "INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s1',2,0,SYSUTCDATETIME(),N'empty-v2'); UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=2 WHERE PeriodId=@p AND SchoolId='s1'"
        });
        var before = await s.F.Facts(); Assert.Equal(expected, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        Assert.Equal(before, await s.F.Facts()); Assert.Equal(0, await s.F.Count("SignatureSubmission"));
    }

    [Fact]
    public async Task Signature_missing_file_or_revoked_authorization_never_commits_even_with_prior_verified_storage()
    {
        await using var s = await SignatureFixture.Create(); var before = await s.F.Facts();
        Assert.Equal(SignatureSubmissionCommitStatus.FilesUnavailable, (await s.Repo(new SignatureMissingFile()).CommitAsync(s.F.Actor, s.Request)).Status);
        Assert.Equal(before, await s.F.Facts());
        var gate = new SignatureReadGate(s.Disk); using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var pending = s.Repo(gate).CommitAsync(s.F.Actor, s.Request, stop.Token);
        try { await gate.Entered.Task.WaitAsync(stop.Token); s.Access.Active = false; }
        finally { gate.Release.TrySetResult(); }
        Assert.Equal(SignatureSubmissionCommitStatus.Denied, (await pending).Status);
        Assert.Equal(before, await s.F.Facts()); Assert.Equal(0, await s.F.Count("SignatureSubmission"));
    }

    [Fact]
    public async Task Signature_v10_forward_upgrade_failure_preserves_manifest_and_retries_without_fabricating_submissions()
    {
        await using var s = await SignatureFixture.Create(); var before = await s.F.Facts();
        var prior = await s.F.Scalar("SELECT CONCAT(ScriptHash,SchemaHash) FROM verification.SchemaMigration WHERE Version=10");
        try
        {
            await s.F.Execute("""
                SET XACT_ABORT ON;
                BEGIN TRANSACTION;
                IF EXISTS(SELECT 1 FROM verification.SchoolApplicabilityChange WITH(TABLOCKX,HOLDLOCK))
                    OR EXISTS(SELECT 1 FROM verification.ReminderAttempt WITH(TABLOCKX,HOLDLOCK))
                    OR EXISTS(SELECT 1 FROM verification.ReminderRequest WITH(TABLOCKX,HOLDLOCK))
                    OR EXISTS(SELECT 1 FROM verification.SourceChangePair WITH(TABLOCKX,HOLDLOCK))
                    OR EXISTS(SELECT 1 FROM verification.SourceChangeReceipt WITH(TABLOCKX,HOLDLOCK))
                    OR EXISTS(SELECT 1 FROM verification.UnlockGrant WITH(TABLOCKX,HOLDLOCK))
                    OR EXISTS(SELECT 1 FROM verification.SignatureAttachmentDeletion WITH(TABLOCKX,HOLDLOCK))
                    OR EXISTS(SELECT 1 FROM verification.SignatureSubmission WITH(TABLOCKX,HOLDLOCK))
                    THROW 51048,'Migration fixture refuses to remove nonempty tables',1;
                DROP TABLE verification.SchoolApplicabilityChange;
                DROP TABLE verification.ReminderAttempt;
                DROP TABLE verification.ReminderRequest;
                DROP TABLE verification.SourceChangePair;
                DROP TABLE verification.SourceChangeReceipt;
                DROP TABLE verification.UnlockGrant;
                DROP TABLE verification.SignatureAttachmentDeletion;
                DROP TABLE verification.SignatureSubmission;
                DELETE verification.SchemaMigration WHERE Version>=11;
                COMMIT;
                """);
            await s.F.Execute("""
                CREATE TRIGGER verification_wi11_submission_ddl_fault ON DATABASE FOR CREATE_TABLE AS
                BEGIN IF EVENTDATA().value('(/EVENT_INSTANCE/SchemaName)[1]','nvarchar(128)')='verification'
                    AND EVENTDATA().value('(/EVENT_INSTANCE/ObjectName)[1]','nvarchar(128)')='SignatureSubmission'
                    THROW 51047,'Synthetic submission migration fault',1; END
                """);
            Assert.Contains((await Assert.ThrowsAsync<SqlException>(() => new SchemaMigrator(s.F.Db).ApplyAsync())).Errors.Cast<SqlError>(), x => x.Number == 51047);
            Assert.Equal(10, await s.F.Scalar("SELECT MAX(Version) FROM verification.SchemaMigration")); Assert.Equal(before, await s.F.Facts());
        }
        finally { await s.F.Execute("DROP TRIGGER IF EXISTS verification_wi11_submission_ddl_fault ON DATABASE"); await new SchemaMigrator(s.F.Db).ApplyAsync(); }
        Assert.Equal(18, await s.F.Scalar("SELECT MAX(Version) FROM verification.SchemaMigration"));
        Assert.Equal(prior, await s.F.Scalar("SELECT CONCAT(ScriptHash,SchemaHash) FROM verification.SchemaMigration WHERE Version=10"));
        Assert.Equal(before, await s.F.Facts()); Assert.Equal(1, await s.F.Count("SignatureUploadAttempt")); Assert.Equal(0, await s.F.Count("SignatureSubmission"));
    }

    private sealed class SignatureFixture : IAsyncDisposable
    {
        public Fixture F = null!; public SignatureUploadAccess Access = null!;
        private readonly string root = Path.Combine(Path.GetTempPath(), "verification-submission-" + Guid.NewGuid().ToString("N"));
        public string Root => root;
        public LocalSignatureFileStore Disk => new(root);
        public SignatureGroupStorageResult Stored = null!;
        public SignatureSubmissionCommit Request => new(SummaryParent(F), Stored.AttemptId);
        public SqlSignatureSubmissionRepository Repo(ISignatureFileStore? files = null) => new(F.Db, new(Access), files ?? Disk, TimeSpan.FromSeconds(10));
        public static async Task<SignatureFixture> Create()
        {
            var s = new SignatureFixture { F = await Fixture.Create() }; s.Access = new(s.F);
            try { await SummaryComplete(s.F); await s.RefreshManifest(); return s; }
            catch { await s.DisposeAsync(); throw; }
        }
        public async Task RefreshManifest()
        {
            var summary = (await SummaryService(F).GetAsync(F.Actor, SummaryParent(F) + "/summary")).Resource!;
            var storage = new SignatureGroupStorageService(new(Access), new SqlSignatureUploadJournal(F.Db), Disk, TimeSpan.FromSeconds(5));
            Stored = await storage.StoreAsync(F.Actor, new(Guid.NewGuid(), SummaryParent(F), summary.SignatureRequirementRevision, summary.ETag,
                [new("核章一.bin", "application/octet-stream", new byte[] { 1, 2 }), new("核章二.bin", "application/octet-stream", new byte[] { 3 })]));
            Assert.Equal(SignatureGroupStorageOutcome.FilesVerified, Stored.Outcome);
        }
        public async ValueTask DisposeAsync() { try { await F.DisposeAsync(); } finally { if (Directory.Exists(root)) Directory.Delete(root, true); } }
    }
    private sealed class SignatureUploadAccess(Fixture f) : IAccessGrantSource
    {
        public bool Active = true;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken ct)
            => Task.FromResult<AccessSnapshot?>(new(actor, actor == f.Actor, ["s1"], [new(BusinessRole.School, VerificationOperation.UploadSignature, SummaryParent(f), Active)]));
    }
    private sealed class SignatureReadGate(ISignatureFileStore inner) : ISignatureFileStore
    {
        public TaskCompletionSource Entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public Task<StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> bytes, CancellationToken ct) => inner.SaveAsync(id, bytes, ct);
        public async Task<byte[]?> ReadAsync(StoredSignatureFile expected, CancellationToken ct)
        { Entered.TrySetResult(); await Release.Task.WaitAsync(ct); return await inner.ReadAsync(expected, ct); }
    }
    private sealed class SignatureMissingFile : ISignatureFileStore
    {
        public Task<StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> bytes, CancellationToken ct) => throw new InvalidOperationException();
        public Task<byte[]?> ReadAsync(StoredSignatureFile expected, CancellationToken ct) => Task.FromResult<byte[]?>(null);
    }
}
