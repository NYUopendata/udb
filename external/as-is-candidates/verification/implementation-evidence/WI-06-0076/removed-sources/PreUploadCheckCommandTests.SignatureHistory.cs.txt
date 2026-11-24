using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Internal_history_reads_immutable_submission_metadata_and_verified_bytes_after_replacement()
    {
        await using var s = await SignatureFixture.Create();
        var first = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, first.Status);
        var school = SummaryParent(s.F);
        var oldId = Guid.ParseExact(first.Receipt!.Name.Split('/')[^1], "N");
        var history = new SqlSignatureSubmissionHistoryRepository(s.F.Db, s.Disk, TimeSpan.FromSeconds(5));
        var original = await history.ReadAsync(school, oldId);
        Assert.Equal(SignatureSubmissionHistoryStatus.Found, original.Status);
        Assert.True(original.Submission!.IsCurrent);
        Assert.Equal(2, original.Submission.Files.Count);
        var firstFile = original.Submission.Files[0];
        var content = await history.ReadAttachmentAsync(school, oldId, firstFile.Id);
        Assert.Equal(SignatureAttachmentContentStatus.Found, content.Status);
        Assert.Equal(new byte[] { 1, 2 }, content.Content);
        Assert.Equal(SignatureAttachmentContentStatus.NotFound,
            (await history.ReadAttachmentAsync(school, oldId, Guid.NewGuid())).Status);

        await s.RefreshManifest();
        var replacement = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, replacement.Status);
        Assert.False((await history.ReadAsync(school, oldId)).Submission!.IsCurrent);
        Assert.Equal(SignatureAttachmentContentStatus.Found,
            (await history.ReadAttachmentAsync(school, oldId, firstFile.Id)).Status);
        Assert.True((await history.ReadAsync(school,
            Guid.ParseExact(replacement.Receipt!.Name.Split('/')[^1], "N"))).Submission!.IsCurrent);
        Assert.Equal(SignatureSubmissionHistoryStatus.NotFound,
            (await history.ReadAsync(school, Guid.NewGuid())).Status);
        Assert.Equal(SignatureSubmissionHistoryStatus.NotFound,
            (await history.ReadAsync(school.Replace("/s1", "/s2", StringComparison.Ordinal), oldId)).Status);
    }

    [Fact]
    public async Task Internal_history_never_returns_deleted_content_even_when_cleanup_is_pending()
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
        var result = await deleting.DeleteAsync(s.F.Actor,
            new(school, submission, file.Id, Guid.NewGuid()));
        Assert.Equal(SignatureAttachmentDeletionStatus.CleanupPending, result.Status);
        Assert.NotNull(await s.Disk.ReadAsync(new(file.Id, file.File.SizeBytes, file.File.Sha256), default));

        var metadata = await history.ReadAsync(school, submission);
        Assert.Equal(SignatureSubmissionHistoryStatus.Found, metadata.Status);
        Assert.False(metadata.Submission!.IsCurrent);
        Assert.True(metadata.Submission.Files.Single(x => x.Id == file.Id).Deleted);
        Assert.Equal(SignatureAttachmentContentStatus.Deleted,
            (await history.ReadAttachmentAsync(school, submission, file.Id)).Status);
        Assert.Equal(SignatureAttachmentContentStatus.Found,
            (await history.ReadAttachmentAsync(school, submission, s.Stored.VerifiedAttempt.Files[1].Id)).Status);
    }

    [Fact]
    public async Task Internal_history_rejects_corrupt_manifest_and_blob_without_serving_bytes()
    {
        await using var s = await SignatureFixture.Create();
        var first = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, first.Status);
        var school = SummaryParent(s.F);
        var submission = Guid.ParseExact(first.Receipt!.Name.Split('/')[^1], "N");
        var file = s.Stored.VerifiedAttempt!.Files[0];
        var history = new SqlSignatureSubmissionHistoryRepository(s.F.Db, s.Disk, TimeSpan.FromSeconds(5));
        await File.WriteAllBytesAsync(Path.Combine(s.Root, file.Id.ToString("N") + ".blob"), [9, 9]);
        Assert.Equal(SignatureAttachmentContentStatus.IntegrityMismatch,
            (await history.ReadAttachmentAsync(school, submission, file.Id)).Status);
        await s.F.Execute("UPDATE verification.SignatureUploadAttempt SET ManifestJson=N'{}' WHERE PeriodId=@p");
        Assert.Equal(SignatureSubmissionHistoryStatus.DataUnavailable,
            (await history.ReadAsync(school, submission)).Status);
    }

    [Fact]
    public async Task Internal_history_discards_bytes_when_deletion_commits_during_file_read()
    {
        await using var s = await SignatureFixture.Create();
        var first = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, first.Status);
        var school = SummaryParent(s.F);
        var submission = Guid.ParseExact(first.Receipt!.Name.Split('/')[^1], "N");
        var file = s.Stored.VerifiedAttempt!.Files[0];
        var gate = new SignatureReadGate(s.Disk);
        var history = new SqlSignatureSubmissionHistoryRepository(s.F.Db, gate, TimeSpan.FromSeconds(5));
        var reading = history.ReadAttachmentAsync(school, submission, file.Id);
        await gate.Entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        try
        {
            var deleting = new SqlSignatureAttachmentDeletionRepository(s.F.Db,
                new ResourceAuthorizer(new SignatureDeleteAccess(s.F)), new FailingContentDeleter(), TimeSpan.FromSeconds(5));
            Assert.Equal(SignatureAttachmentDeletionStatus.CleanupPending,
                (await deleting.DeleteAsync(s.F.Actor, new(school, submission, file.Id, Guid.NewGuid()))).Status);
        }
        finally { gate.Release.TrySetResult(); }
        Assert.Equal(SignatureAttachmentContentStatus.Deleted, (await reading).Status);
    }
}
