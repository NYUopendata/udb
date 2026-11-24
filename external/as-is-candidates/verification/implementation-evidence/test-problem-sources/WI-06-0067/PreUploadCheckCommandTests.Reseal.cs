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
    public async Task Reupload_http_returns_each_new_submission_with_current_progress()
    {
        await using var u = await UploadAppFixture.Create();
        await using var host = UploadHttpHost(u); using var client = host.Client();
        var firstRequest = await u.Request();
        var first = await UploadHttpPost(client, u, UploadHttpBody(firstRequest).ToJsonString(), firstRequest.RequestId);
        var school = SummaryParent(u.F);
        var progress = new SqlSchoolProgressReadRepository(u.F.Db,
            new SqlNativeSignatureEvidenceVerifier(u.F.Db, u.Disk, TimeSpan.FromSeconds(5)));
        var signed = (await progress.ReadAsync(school, default))!;
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        Assert.Equal(UnlockGrantCreateOutcome.Success,
            (await UnlockService(u.F.Db, progress, new AdminUnlockAccess(admin, school)).CreateAsync(admin,
                new(school, "SCHOOL_PERIOD", null, "重新核章", signed.ETag, Guid.NewGuid()))).Outcome);
        var secondRequest = await u.Request();
        var second = await UploadHttpPost(client, u, UploadHttpBody(secondRequest).ToJsonString(), secondRequest.RequestId);
        Assert.NotEqual(first.GetProperty("name").GetString(), second.GetProperty("name").GetString());
        Assert.Equal("COMPLETED", (await HistoryHttp(client, school)).GetProperty("progressState").GetString());
        Assert.NotNull(await u.F.Scalar("SELECT ConsumedSubmissionId FROM verification.UnlockGrant WHERE PeriodId=@p"));
        var thirdRequest = await u.Request();
        var third = await UploadHttpPost(client, u, UploadHttpBody(thirdRequest).ToJsonString(), thirdRequest.RequestId);
        Assert.NotEqual(second.GetProperty("name").GetString(), third.GetProperty("name").GetString());
        Assert.Equal(3, await u.F.Count("SignatureSubmission"));
        Assert.Equal("COMPLETED", (await HistoryHttp(client, school)).GetProperty("progressState").GetString());
    }

    [Fact]
    public async Task Reupload_without_current_unlock_replaces_current_group_and_keeps_history()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var first = await s.F.Scalar("SELECT CurrentSignatureEvidenceId FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'");
        await s.RefreshManifest();
        var second = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, second.Status);
        Assert.Equal(2, await s.F.Count("SignatureSubmission"));
        Assert.NotEqual(first, await s.F.Scalar("SELECT CurrentSignatureEvidenceId FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"));
        Assert.Equal(SchoolProgressState.Completed,
            SchoolProgress.Evaluate((await NativeProgress(s).ReadAsync(SummaryParent(s.F), default))!.Facts).State);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Reupload_consumes_unlock_but_allows_further_check_changes_before_deadline(bool modifyCheck)
    {
        await using var s = await SignatureFixture.Create();
        var first = await s.Repo().CommitAsync(s.F.Actor, s.Request);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, first.Status);
        var oldRequest = s.Request;
        var school = SummaryParent(s.F); var progress = NativeProgress(s);
        var signed = (await progress.ReadAsync(school, default))!;
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        Assert.Equal(UnlockGrantCreateOutcome.Success,
            (await UnlockService(s.F.Db, progress, new AdminUnlockAccess(admin, school)).CreateAsync(admin,
                new(school, "SCHOOL_PERIOD", null, "重新核章前檢核", signed.ETag, Guid.NewGuid()))).Outcome);
        if (modifyCheck)
            Assert.Equal(PreUploadCheckWriteStatus.Committed,
                (await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write())).Status);
        var awaiting = (await progress.ReadAsync(school, default))!;
        Assert.Equal(ProgressSignatureState.AwaitingSignature, SchoolProgress.Evaluate(awaiting.Facts).SignatureState);

        await s.RefreshManifest(); var newRequest = s.Request;
        Assert.NotEqual(oldRequest.AttemptId, newRequest.AttemptId);
        var second = await s.Repo().CommitAsync(s.F.Actor, newRequest);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, second.Status);
        Assert.NotNull(second.Receipt);
        Assert.NotEqual(first.Receipt!.Name, second.Receipt.Name);
        Assert.Equal(2, await s.F.Count("SignatureSubmission"));
        Assert.Equal(second.Receipt.Name.Split('/')[^1],
            ((Guid)(await s.F.Scalar("SELECT ConsumedSubmissionId FROM verification.UnlockGrant WHERE PeriodId=@p"))!).ToString("N"));
        Assert.Equal(SchoolProgressState.Completed,
            SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
        var before = await s.F.Facts();
        Assert.Equal(PreUploadCheckWriteStatus.Committed,
            (await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write())).Status);
        Assert.NotEqual(before, await s.F.Facts());
        Assert.Equal(SchoolProgressState.InProgress,
            SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
        var afterFirst = await s.F.Facts();
        await s.F.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(day,2,CloseTimeUtc) WHERE PeriodId=@p AND Stage='first'");
        Assert.Equal(PreUploadCheckWriteStatus.Committed,
            (await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write())).Status);
        Assert.NotEqual(afterFirst, await s.F.Facts());
        var afterSecond = await s.F.Facts();
        var oldReplay = await s.Repo().CommitAsync(s.F.Actor, oldRequest);
        Assert.Equal(SignatureSubmissionCommitStatus.Replayed, oldReplay.Status);
        Assert.Equal(first.Receipt, oldReplay.Receipt);
        Assert.Equal(afterSecond, await s.F.Facts());
    }

    [Fact]
    public async Task Reupload_failure_rolls_back_new_signature_and_grant_consumption()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var school = SummaryParent(s.F); var progress = NativeProgress(s);
        var signed = (await progress.ReadAsync(school, default))!;
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        Assert.Equal(UnlockGrantCreateOutcome.Success,
            (await UnlockService(s.F.Db, progress, new AdminUnlockAccess(admin, school)).CreateAsync(admin,
                new(school, "REPORT_CHECK", school + "/reportChecks/c1", "重新核章", signed.ETag, Guid.NewGuid()))).Outcome);
        await s.RefreshManifest(); var before = await s.F.Facts();
        await s.F.Execute("""
            CREATE TRIGGER verification.wi12_reseal_fault ON verification.AuditEvent AFTER INSERT AS
            BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE Operation='CreateSignatureSubmission') THROW 51049,'Synthetic reseal fault',1; END
            """);
        try
        {
            Assert.Contains((await Assert.ThrowsAsync<SqlException>(() => s.Repo().CommitAsync(s.F.Actor, s.Request))).Errors.Cast<SqlError>(),
                x => x.Number == 51049);
        }
        finally { await s.F.Execute("DROP TRIGGER verification.wi12_reseal_fault"); }
        Assert.Equal(before, await s.F.Facts());
        Assert.Equal(1, await s.F.Count("SignatureSubmission"));
        Assert.Equal(DBNull.Value, await s.F.Scalar("SELECT ConsumedSubmissionId FROM verification.UnlockGrant WHERE PeriodId=@p"));
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        Assert.NotNull(await s.F.Scalar("SELECT ConsumedSubmissionId FROM verification.UnlockGrant WHERE PeriodId=@p"));
    }
}
