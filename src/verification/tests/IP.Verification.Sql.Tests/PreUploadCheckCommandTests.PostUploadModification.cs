using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task School_can_withdraw_and_recheck_after_upload_until_deadline_and_must_reupload_to_complete()
    {
        await using var s = await SignatureFixture.Create();
        var first = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, first.Status);
        var school = SummaryParent(s.F); var progress = NativeProgress(s);
        Assert.Equal(SchoolProgressState.Completed, SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
        var original = await s.F.Scalar("SELECT CurrentSignatureEvidenceId FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'");
        var withdraw = await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write(PreUploadCheckOperation.Withdraw));
        Assert.Equal(PreUploadCheckWriteStatus.Committed, withdraw.Status);
        Assert.Equal(SchoolProgressState.InProgress, SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
        Assert.NotEqual(original, await s.F.Scalar("SELECT CurrentSignatureEvidenceId FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"));
        Assert.Equal(1, await s.F.Count("SignatureSubmission"));

        var respond = await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write());
        Assert.Equal(PreUploadCheckWriteStatus.Committed, respond.Status);
        var afterCheck = SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts);
        Assert.Equal(SchoolProgressState.InProgress, afterCheck.State);
        Assert.Equal(ProgressSignatureState.AwaitingSignature, afterCheck.SignatureState);
        Assert.Equal(SignatureSubmissionCommitStatus.Replayed,
            (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        Assert.Equal(SchoolProgressState.InProgress, SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
        await s.RefreshManifest();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        Assert.Equal(SchoolProgressState.Completed, SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
        Assert.Equal(2, await s.F.Count("SignatureSubmission"));
    }

    [Fact]
    public async Task Forged_post_upload_change_evidence_does_not_turn_incomplete_into_verified_progress()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        Assert.Equal(PreUploadCheckWriteStatus.Committed,
            (await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write(PreUploadCheckOperation.Withdraw))).Status);
        var school = SummaryParent(s.F); var progress = NativeProgress(s);
        Assert.NotEqual(SchoolProgressState.DataUnavailable, SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
        await s.F.Execute("""
            UPDATE verification.SchoolSignatureEvidence SET SourceRevision=N'native-post-upload-check-v1:00000000000000000000000000000001'
            WHERE PeriodId=@p AND EvidenceId=(SELECT CurrentSignatureEvidenceId FROM verification.SchoolVerification
                WHERE PeriodId=@p AND SchoolId='s1')
            """);
        Assert.Equal(SchoolProgressState.DataUnavailable,
            SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
    }
}
