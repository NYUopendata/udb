using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Deleted_signature_attachment_cannot_be_used_as_the_basis_for_admin_unlock()
    {
        await using var s = await SignatureFixture.Create();
        var first = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, first.Status);
        var school = SummaryParent(s.F);
        var submission = Guid.ParseExact(first.Receipt!.Name.Split('/')[^1], "N");
        var file = s.Stored.VerifiedAttempt!.Files[0];
        var progress = NativeProgress(s);
        var signed = (await progress.ReadAsync(school, default))!;
        Assert.Equal(SchoolProgressState.Completed, SchoolProgress.Evaluate(signed.Facts).State);

        var deleting = new SqlSignatureAttachmentDeletionRepository(s.F.Db,
            new ResourceAuthorizer(new SignatureDeleteAccess(s.F)), new FailingContentDeleter(), TimeSpan.FromSeconds(5));
        Assert.Equal(SignatureAttachmentDeletionStatus.CleanupPending,
            (await deleting.DeleteAsync(s.F.Actor, new(school, submission, file.Id, Guid.NewGuid()))).Status);
        var pending = (await progress.ReadAsync(school, default))!;
        Assert.Equal(SchoolProgressState.InProgress, SchoolProgress.Evaluate(pending.Facts).State);
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        var service = UnlockService(s.F.Db, progress, new AdminUnlockAccess(admin, school));
        var request = new CreateUnlockGrant(school, "SCHOOL_PERIOD", null, "再次檢核", pending.ETag, Guid.NewGuid());
        var before = await s.F.Facts();
        Assert.Equal(UnlockGrantCreateOutcome.NotSigned, (await service.CreateAsync(admin, request)).Outcome);
        Assert.Equal(before, await s.F.Facts());
        Assert.Equal(0, await s.F.Count("UnlockGrant"));

        await s.RefreshManifest();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed,
            (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var restored = (await progress.ReadAsync(school, default))!;
        Assert.Equal(SchoolProgressState.Completed, SchoolProgress.Evaluate(restored.Facts).State);
        Assert.Equal(UnlockGrantCreateOutcome.Success,
            (await service.CreateAsync(admin, request with { SchoolVerificationEtag = restored.ETag })).Outcome);
        Assert.Equal(1, await s.F.Count("UnlockGrant"));
    }
}
