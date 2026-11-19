using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Deleting_current_attachment_removes_content_and_turns_green_to_yellow_until_complete_reupload()
    {
        await using var s = await SignatureFixture.Create();
        var first = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, first.Status);
        var files = s.Stored.VerifiedAttempt!.Files;
        var access = new SignatureDeleteAccess(s.F);
        var repository = new SqlSignatureAttachmentDeletionRepository(s.F.Db, new(access), s.Disk, TimeSpan.FromSeconds(5));
        var school = SummaryParent(s.F);
        var progress = NativeProgress(s);
        Assert.Equal(SchoolProgressState.Completed, SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);

        var request = new SignatureAttachmentDeletionRequest(school,
            Guid.ParseExact(first.Receipt!.Name.Split('/')[^1], "N"), files[0].Id, Guid.NewGuid());
        var deleted = await repository.DeleteAsync(s.F.Actor, request);
        Assert.Equal(SignatureAttachmentDeletionStatus.Deleted, deleted.Status);
        Assert.NotNull(deleted.Receipt!.ContentDeletedAt);
        Assert.Null(await s.Disk.ReadAsync(new(files[0].Id, files[0].File.SizeBytes, files[0].File.Sha256), default));
        Assert.NotNull(await s.Disk.ReadAsync(new(files[1].Id, files[1].File.SizeBytes, files[1].File.Sha256), default));
        Assert.Equal(SchoolProgressState.InProgress, SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
        Assert.Equal(ProgressSignatureState.AwaitingSignature, SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).SignatureState);
        Assert.Equal(1, await s.F.Count("SignatureSubmission"));
        Assert.Equal(1, await s.F.Count("SignatureAttachmentDeletion"));
        Assert.Equal(SignatureAttachmentDeletionStatus.Replayed, (await repository.DeleteAsync(s.F.Actor, request)).Status);
        Assert.Equal(SignatureAttachmentDeletionStatus.AlreadyDeleted,
            (await repository.DeleteAsync(s.F.Actor, request with { RequestId = Guid.NewGuid() })).Status);

        var second = await repository.DeleteAsync(s.F.Actor, request with { AttachmentId = files[1].Id, RequestId = Guid.NewGuid() });
        Assert.Equal(SignatureAttachmentDeletionStatus.Deleted, second.Status);
        Assert.Equal(2, await s.F.Count("SignatureAttachmentDeletion"));
        Assert.Null(await s.Disk.ReadAsync(new(files[1].Id, files[1].File.SizeBytes, files[1].File.Sha256), default));
        Assert.Equal(SchoolProgressState.InProgress, SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);

        await s.RefreshManifest();
        var replacement = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, replacement.Status);
        Assert.Equal(2, await s.F.Count("SignatureSubmission"));
        Assert.Equal(SchoolProgressState.Completed, SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
    }

    [Fact]
    public async Task Failed_content_cleanup_stays_pending_and_replay_finishes_without_reopening_signature()
    {
        await using var s = await SignatureFixture.Create();
        var first = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, first.Status);
        var file = s.Stored.VerifiedAttempt!.Files[0];
        var request = new SignatureAttachmentDeletionRequest(SummaryParent(s.F),
            Guid.ParseExact(first.Receipt!.Name.Split('/')[^1], "N"), file.Id, Guid.NewGuid());
        var authorizer = new ResourceAuthorizer(new SignatureDeleteAccess(s.F));
        var failing = new SqlSignatureAttachmentDeletionRepository(s.F.Db, authorizer, new FailingContentDeleter(), TimeSpan.FromSeconds(5));
        var pending = await failing.DeleteAsync(s.F.Actor, request);
        Assert.Equal(SignatureAttachmentDeletionStatus.CleanupPending, pending.Status);
        Assert.Null(pending.Receipt!.ContentDeletedAt);
        Assert.NotNull(await s.Disk.ReadAsync(new(file.Id, file.File.SizeBytes, file.File.Sha256), default));
        Assert.Equal(SchoolProgressState.InProgress, SchoolProgress.Evaluate((await NativeProgress(s).ReadAsync(request.SchoolName, default))!.Facts).State);
        var retry = new SqlSignatureAttachmentDeletionRepository(s.F.Db, authorizer, s.Disk, TimeSpan.FromSeconds(5));
        var result = await retry.DeleteAsync(s.F.Actor, request);
        Assert.Equal(SignatureAttachmentDeletionStatus.Replayed, result.Status);
        Assert.NotNull(result.Receipt!.ContentDeletedAt);
        Assert.Null(await s.Disk.ReadAsync(new(file.Id, file.File.SizeBytes, file.File.Sha256), default));
        Assert.Equal(1, await s.F.Count("SignatureAttachmentDeletion"));
        Assert.Equal(SchoolProgressState.InProgress, SchoolProgress.Evaluate((await NativeProgress(s).ReadAsync(request.SchoolName, default))!.Facts).State);
    }

    [Fact]
    public async Task Delete_rejects_wrong_group_lost_access_and_closed_period_without_writes()
    {
        await using var s = await SignatureFixture.Create();
        var first = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, first.Status);
        var file = s.Stored.VerifiedAttempt!.Files[0]; var school = SummaryParent(s.F);
        var access = new SignatureDeleteAccess(s.F);
        var repository = new SqlSignatureAttachmentDeletionRepository(s.F.Db, new(access), s.Disk, TimeSpan.FromSeconds(5));
        var request = new SignatureAttachmentDeletionRequest(school,
            Guid.ParseExact(first.Receipt!.Name.Split('/')[^1], "N"), file.Id, Guid.NewGuid());
        Assert.Equal(SignatureAttachmentDeletionStatus.NotCurrent,
            (await repository.DeleteAsync(s.F.Actor, request with { SubmissionId = Guid.NewGuid() })).Status);
        access.Active = false;
        Assert.Equal(SignatureAttachmentDeletionStatus.Denied, (await repository.DeleteAsync(s.F.Actor, request)).Status);
        access.Active = true;
        await s.F.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,-1,SYSUTCDATETIME()) WHERE PeriodId=@p");
        Assert.Equal(SignatureAttachmentDeletionStatus.PeriodClosed, (await repository.DeleteAsync(s.F.Actor, request)).Status);
        Assert.Equal(0, await s.F.Count("SignatureAttachmentDeletion"));
        Assert.NotNull(await s.Disk.ReadAsync(new(file.Id, file.File.SizeBytes, file.File.Sha256), default));
    }

    private sealed class SignatureDeleteAccess(Fixture fixture) : IAccessGrantSource
    {
        public bool Active = true;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
            => Task.FromResult<AccessSnapshot?>(new(actor, actor == fixture.Actor, ["s1"],
                [new(BusinessRole.School, VerificationOperation.DeleteSignatureAttachment, SummaryParent(fixture), Active)]));
    }

    private sealed class FailingContentDeleter : ISignatureFileContentDeleter
    {
        public Task DeleteAsync(StoredSignatureFile expected, CancellationToken cancellationToken)
            => Task.FromException(new IOException("Synthetic content cleanup failure"));
    }
}
