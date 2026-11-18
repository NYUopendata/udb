using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task UploadApplication_success_locks_once_and_lost_response_replay_ignores_later_deadline_but_requires_current_access()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request();
        var result = await u.Service().UploadAsync(u.F.Actor, request);
        Assert.Equal(SignatureUploadOutcome.Success, result.Outcome); Assert.False(result.Replayed); Assert.NotNull(result.Receipt);
        Assert.Equal(2, result.Files!.Count); Assert.Equal(1, await u.F.Count("SignatureUploadAttempt"));
        Assert.Equal(1, await u.F.Count("SignatureSubmission")); Assert.True(await u.Locked());
        await u.F.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,-1,SYSUTCDATETIME()) WHERE PeriodId=@p");
        var before = await u.F.Facts();
        var replay = await u.Service(new UploadAppForbiddenFiles()).UploadAsync(u.F.Actor, request);
        Assert.Equal(SignatureUploadOutcome.Success, replay.Outcome); Assert.True(replay.Replayed);
        Assert.Equal(result.Receipt, replay.Receipt); Assert.Equal(JsonSerializer.Serialize(result.Files), JsonSerializer.Serialize(replay.Files));
        Assert.Equal(before, await u.F.Facts());
        Assert.Equal(SignatureUploadOutcome.RequestIdReused, (await u.Service().UploadAsync(u.F.Actor, request with { SummaryEtag = "changed" })).Outcome);
        Assert.Equal(SignatureUploadOutcome.PostUploadPolicyRequired, (await u.Service().UploadAsync(u.F.Actor, request with { RequestId = Guid.NewGuid() })).Outcome);
        u.Access.Active = false;
        Assert.Equal(SignatureUploadOutcome.Denied, (await u.Service().UploadAsync(u.F.Actor, request)).Outcome);
        Assert.Equal(before, await u.F.Facts()); Assert.Equal(1, await u.F.Count("SignatureUploadAttempt"));
    }

    [Fact]
    public async Task UploadApplication_second_file_failure_keeps_one_tracked_group_and_retry_finishes_original_ids()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request(); var calls = 0;
        var files = new UploadAppFileHook(u.Disk, (id, ct) => ++calls == 2 ? Task.FromException(new IOException("Synthetic second-file failure")) : Task.CompletedTask);
        Assert.Equal(SignatureUploadOutcome.FilesUnavailable, (await u.Service(files).UploadAsync(u.F.Actor, request)).Outcome);
        Assert.False(await u.Locked()); Assert.Equal(0, await u.F.Count("SignatureSubmission")); Assert.Single(Directory.GetFiles(u.Root, "*.blob"));
        var journal = await u.Manifest(); Assert.Equal(1, await u.F.Count("SignatureUploadAttempt"));
        var done = await u.Service().UploadAsync(u.F.Actor, request);
        Assert.Equal(SignatureUploadOutcome.Success, done.Outcome); Assert.True(await u.Locked());
        Assert.Equal(journal.AttemptId, done.Receipt!.AttemptId); Assert.Equal(journal.Files.Select(x => x.Id), done.Files!.Select(x => x.Id));
        Assert.Equal(2, Directory.GetFiles(u.Root, "*.blob").Length); Assert.Equal(1, await u.F.Count("SignatureUploadAttempt"));
    }

    [Fact]
    public async Task UploadApplication_final_audit_fault_rolls_back_completion_and_retry_uses_saved_files()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request();
        await u.F.Execute("CREATE TRIGGER verification.wi11_app_fault ON verification.AuditEvent AFTER INSERT AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE Operation='CreateSignatureSubmission') THROW 51049,'Synthetic final upload failure',1; END");
        try
        {
            var error = await Assert.ThrowsAsync<SqlException>(() => u.Service().UploadAsync(u.F.Actor, request));
            Assert.Contains(error.Errors.Cast<SqlError>(), x => x.Number == 51049);
        }
        finally { await u.F.Execute("DROP TRIGGER verification.wi11_app_fault"); }
        Assert.False(await u.Locked()); Assert.Equal(0, await u.F.Count("SignatureSubmission")); Assert.Equal(0, await u.F.Count("SchoolSignatureEvidence"));
        Assert.Equal(2, Directory.GetFiles(u.Root, "*.blob").Length); var original = await u.Manifest();
        var retry = await u.Service().UploadAsync(u.F.Actor, request);
        Assert.Equal(SignatureUploadOutcome.Success, retry.Outcome); Assert.Equal(original.AttemptId, retry.Receipt!.AttemptId);
        Assert.Equal(1, await u.F.Count("SignatureSubmission")); Assert.Equal(1, await u.F.Count("SignatureUploadAttempt"));
    }

    [Fact]
    public async Task UploadApplication_preflight_rejections_never_reserve_or_write_files()
    {
        await using var u = await UploadAppFixture.Create(complete: false);
        var service = u.Service(new UploadAppForbiddenFiles());
        var request = new SignatureUploadRequest(SummaryParent(u.F), 1, "not-a-current-summary", u.Input, Guid.NewGuid());
        Assert.Equal(SignatureUploadOutcome.ChecksIncomplete, (await service.UploadAsync(u.F.Actor, request)).Outcome);
        await SummaryComplete(u.F); request = await u.Request();
        Assert.Equal(SignatureUploadOutcome.SummaryOutdated, (await service.UploadAsync(u.F.Actor, request with { SummaryEtag = "stale" })).Outcome);
        Assert.Equal(SignatureUploadOutcome.InvalidRequest, (await service.UploadAsync(u.F.Actor, request with { Files = [] })).Outcome);
        Assert.Equal(SignatureUploadOutcome.InvalidRequest, (await service.UploadAsync(u.F.Actor, request with { RequestId = Guid.Empty })).Outcome);
        u.Access.Active = false;
        Assert.Equal(SignatureUploadOutcome.Denied, (await service.UploadAsync(u.F.Actor, request)).Outcome); u.Access.Active = true;
        await u.F.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,1,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,2,SYSUTCDATETIME()) WHERE PeriodId=@p");
        Assert.Equal(SignatureUploadOutcome.PeriodNotOpen, (await service.UploadAsync(u.F.Actor, await u.Request())).Outcome);
        await u.F.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@p");
        Assert.Equal(SignatureUploadOutcome.PeriodClosed, (await service.UploadAsync(u.F.Actor, await u.Request())).Outcome);
        await u.F.Execute("INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s1',2,0,SYSUTCDATETIME(),N'zero'); UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=2 WHERE PeriodId=@p AND SchoolId='s1'");
        Assert.Equal(SignatureUploadOutcome.SignatureNotApplicable, (await service.UploadAsync(u.F.Actor, request)).Outcome);
        await u.F.Execute("UPDATE verification.SchoolVerification SET HasSubmittedSignature=NULL WHERE PeriodId=@p AND SchoolId='s1'");
        Assert.Equal(SignatureUploadOutcome.DataUnavailable, (await service.UploadAsync(u.F.Actor, request)).Outcome);
        Assert.Equal(0, await u.F.Count("SignatureUploadAttempt")); Assert.Equal(0, await u.F.Count("SignatureSubmission")); Assert.False(Directory.Exists(u.Root));
    }

    [Fact]
    public async Task UploadApplication_withdraw_during_file_save_prevents_completion_and_retry_does_not_write_more_files()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request(); var calls = 0;
        var files = new UploadAppFileHook(u.Disk, async (id, ct) =>
        {
            if (++calls == 1) Assert.Equal(PreUploadCheckWriteStatus.Committed,
                (await u.F.Repo.ExecuteAsync(u.F.Actor, await u.F.Write(PreUploadCheckOperation.Withdraw), ct)).Status);
        });
        Assert.Equal(SignatureUploadOutcome.ChecksIncomplete, (await u.Service(files).UploadAsync(u.F.Actor, request)).Outcome);
        Assert.False(await u.Locked()); Assert.Equal(0, await u.F.Count("SignatureSubmission")); Assert.Equal(2, Directory.GetFiles(u.Root, "*.blob").Length);
        var before = await u.F.Facts();
        Assert.Equal(SignatureUploadOutcome.ChecksIncomplete, (await u.Service(new UploadAppForbiddenFiles()).UploadAsync(u.F.Actor, request)).Outcome);
        Assert.Equal(before, await u.F.Facts()); Assert.Equal(1, await u.F.Count("SignatureUploadAttempt"));
    }

    [Fact]
    public async Task UploadApplication_concurrent_same_request_has_one_submission_and_both_receive_the_same_receipt()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request();
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var gate = new UploadAppFileHook(u.Disk, async (id, ct) => { entered.TrySetResult(); await release.Task.WaitAsync(ct); });
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var first = u.Service(gate).UploadAsync(u.F.Actor, request, stop.Token); SignatureUploadResult? second = null;
        try
        {
            Assert.Same(entered.Task, await Task.WhenAny(entered.Task, first).WaitAsync(stop.Token));
            second = await u.Service().UploadAsync(u.F.Actor, request, stop.Token);
            Assert.Equal(SignatureUploadOutcome.Success, second.Outcome);
        }
        finally { release.TrySetResult(); await first; }
        Assert.Equal(SignatureUploadOutcome.Success, (await first).Outcome); Assert.Equal(second!.Receipt, (await first).Receipt);
        Assert.True((await first).Replayed); Assert.False(second.Replayed);
        Assert.Equal(1, await u.F.Count("SignatureSubmission")); Assert.Equal(1, await u.F.Count("SignatureUploadAttempt"));
        Assert.Equal(2, Directory.GetFiles(u.Root, "*.blob").Length);
    }

    [Fact]
    public async Task UploadApplication_cancellation_after_first_file_is_recorded_and_new_call_resumes_the_group()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request(); var calls = 0;
        using var stop = new CancellationTokenSource();
        var files = new UploadAppFileHook(u.Disk, (id, ct) => { if (++calls == 2) stop.Cancel(); ct.ThrowIfCancellationRequested(); return Task.CompletedTask; });
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => u.Service(files).UploadAsync(u.F.Actor, request, stop.Token));
        Assert.False(await u.Locked()); Assert.Equal(0, await u.F.Count("SignatureSubmission")); Assert.Single(Directory.GetFiles(u.Root, "*.blob"));
        Assert.Equal(1, await u.F.Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName='verificationPeriods/'+@p+'/schoolVerifications/s1' AND Operation='StoreSignatureFiles' AND JSON_VALUE(Reason,'$.outcome')='Cancelled'"));
        var original = await u.Manifest(); var resumed = await u.Service().UploadAsync(u.F.Actor, request);
        Assert.Equal(SignatureUploadOutcome.Success, resumed.Outcome); Assert.Equal(original.AttemptId, resumed.Receipt!.AttemptId);
        Assert.Equal(1, await u.F.Count("SignatureUploadAttempt"));
    }

    [Fact]
    public async Task UploadApplication_owns_original_bytes_before_first_authorization_await()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request();
        var access = new UploadAppMutatingAccess(u.Access, () => u.Bytes[0][0] = 99);
        var result = await u.Service(access: access).UploadAsync(u.F.Actor, request);
        Assert.Equal(SignatureUploadOutcome.Success, result.Outcome); var first = result.Files![0];
        Assert.Equal(new byte[] { 1, 2 }, await u.Disk.ReadAsync(new(first.Id, first.File.SizeBytes, first.File.Sha256), default));
        Assert.Equal(Convert.ToHexString(SHA256.HashData(new byte[] { 1, 2 })), first.File.Sha256);
    }

    private sealed class UploadAppFixture : IAsyncDisposable
    {
        public Fixture F = null!; public SignatureUploadAccess Access = null!;
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "verification-upload-app-" + Guid.NewGuid().ToString("N"));
        public byte[][] Bytes { get; } = [[1, 2], [3]];
        public IReadOnlyList<SignatureGroupFile> Input => [new("核章一.bin", "application/octet-stream", Bytes[0]), new("核章二.bin", "application/octet-stream", Bytes[1])];
        public LocalSignatureFileStore Disk => new(Root);
        public SignatureUploadService Service(ISignatureFileStore? files = null, IAccessGrantSource? access = null)
        {
            var auth = new ResourceAuthorizer(access ?? Access); var store = files ?? Disk;
            return new(auth, new SqlSignatureUploadRequestJournal(F.Db, TimeSpan.FromHours(1)),
                new(auth, new SqlSignatureUploadJournal(F.Db), store, TimeSpan.FromSeconds(5)),
                new SqlSignatureSubmissionRepository(F.Db, auth, store, TimeSpan.FromSeconds(5)));
        }
        public static async Task<UploadAppFixture> Create(bool complete = true)
        {
            var u = new UploadAppFixture { F = await Fixture.Create() }; u.Access = new(u.F);
            try { if (complete) await SummaryComplete(u.F); return u; } catch { await u.DisposeAsync(); throw; }
        }
        public async Task<SignatureUploadRequest> Request()
        {
            var summary = (await SummaryService(F).GetAsync(F.Actor, SummaryParent(F) + "/summary")).Resource!;
            return new(SummaryParent(F), summary.SignatureRequirementRevision, summary.ETag, Input, Guid.NewGuid());
        }
        public async Task<bool> Locked() => (bool)(await F.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"))!;
        public async Task<PreparedSignatureUpload> Manifest()
        {
            var id = (Guid)(await F.Scalar("SELECT AttemptId FROM verification.SignatureUploadAttempt WHERE PeriodId=@p"))!;
            return (await new SqlSignatureUploadJournal(F.Db).FindAsync(F.Actor, SummaryParent(F), id, default))!;
        }
        public async ValueTask DisposeAsync() { try { await F.DisposeAsync(); } finally { if (Directory.Exists(Root)) Directory.Delete(Root, true); } }
    }
    private sealed class UploadAppFileHook(ISignatureFileStore inner, Func<Guid, CancellationToken, Task> beforeSave) : ISignatureFileStore
    {
        public async Task<StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> bytes, CancellationToken ct)
        { await beforeSave(id, ct); return await inner.SaveAsync(id, bytes, ct); }
        public Task<byte[]?> ReadAsync(StoredSignatureFile expected, CancellationToken ct) => inner.ReadAsync(expected, ct);
    }
    private sealed class UploadAppForbiddenFiles : ISignatureFileStore
    {
        public Task<StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> bytes, CancellationToken ct) => throw new InvalidOperationException("No file I/O allowed in this scenario.");
        public Task<byte[]?> ReadAsync(StoredSignatureFile expected, CancellationToken ct) => throw new InvalidOperationException("No file I/O allowed in this scenario.");
    }
    private sealed class UploadAppMutatingAccess(IAccessGrantSource inner, Action mutate) : IAccessGrantSource
    {
        private bool changed;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken ct)
        { if (!changed) { changed = true; mutate(); } return inner.ReadAsync(actor, ct); }
    }
}
