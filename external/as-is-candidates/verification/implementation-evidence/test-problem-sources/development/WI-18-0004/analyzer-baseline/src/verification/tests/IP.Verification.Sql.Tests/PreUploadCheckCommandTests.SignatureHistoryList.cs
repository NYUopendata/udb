using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Internal_history_list_uses_a_stable_school_bound_checkpoint_across_replacement()
    {
        await using var s = await SignatureFixture.Create();
        var school = SummaryParent(s.F);
        var history = new SqlSignatureSubmissionHistoryRepository(s.F.Db, s.Disk, TimeSpan.FromSeconds(5));
        var originalIds = new List<Guid>();
        for (var i = 0; i < 3; i++)
        {
            var result = await s.Repo().CommitAsync(s.F.Actor, s.Request);
            Assert.Equal(SignatureSubmissionCommitStatus.Committed, result.Status);
            originalIds.Add(Guid.ParseExact(result.Receipt!.Name.Split('/')[^1], "N"));
            await s.RefreshManifest();
        }

        var first = await history.ListAsync(school, 1);
        Assert.Equal(SignatureSubmissionHistoryStatus.Found, first.Status);
        Assert.Equal(originalIds[0], Guid.ParseExact(first.Submissions!.Single().Name.Split('/')[^1], "N"));
        Assert.NotNull(first.NextCursor);

        var later = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, later.Status);
        var second = await history.ListAsync(school, 1, first.NextCursor);
        var third = await history.ListAsync(school, 1, second.NextCursor);
        Assert.Equal(originalIds[1], Guid.ParseExact(second.Submissions!.Single().Name.Split('/')[^1], "N"));
        Assert.Equal(originalIds[2], Guid.ParseExact(third.Submissions!.Single().Name.Split('/')[^1], "N"));
        Assert.NotNull(second.NextCursor);
        Assert.Null(third.NextCursor);
        Assert.Equal(4, (await history.ListAsync(school, 10)).Submissions!.Count);
        await Assert.ThrowsAsync<ArgumentException>(() => history.ListAsync(school.Replace("/s1", "/s2", StringComparison.Ordinal), 1, first.NextCursor));
    }

    [Fact]
    public async Task Internal_history_list_retains_deleted_digest_but_fails_closed_on_corrupt_page()
    {
        await using var s = await SignatureFixture.Create();
        var first = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, first.Status);
        var school = SummaryParent(s.F);
        var submission = Guid.ParseExact(first.Receipt!.Name.Split('/')[^1], "N");
        var file = s.Stored.VerifiedAttempt!.Files[0];
        var history = new SqlSignatureSubmissionHistoryRepository(s.F.Db, s.Disk, TimeSpan.FromSeconds(5));
        var deleting = new SqlSignatureAttachmentDeletionRepository(s.F.Db,
            new ResourceAuthorizer(new SignatureDeleteAccess(s.F)), new FailingContentDeleter(), TimeSpan.FromSeconds(5));
        Assert.Equal(SignatureAttachmentDeletionStatus.CleanupPending,
            (await deleting.DeleteAsync(s.F.Actor, new(school, submission, file.Id, Guid.NewGuid()))).Status);
        var listed = await history.ListAsync(school, 10);
        Assert.Equal(SignatureSubmissionHistoryStatus.Found, listed.Status);
        var deleted = Assert.Single(listed.Submissions!).Files.Single(x => x.Id == file.Id);
        Assert.True(deleted.Deleted);
        Assert.Equal(file.File.Sha256, deleted.Sha256);

        await s.F.Execute("UPDATE verification.SignatureUploadAttempt SET ManifestJson=N'{}' WHERE PeriodId=@p");
        var corrupt = await history.ListAsync(school, 10);
        Assert.Equal(SignatureSubmissionHistoryStatus.DataUnavailable, corrupt.Status);
        Assert.Null(corrupt.Submissions);
    }
}
