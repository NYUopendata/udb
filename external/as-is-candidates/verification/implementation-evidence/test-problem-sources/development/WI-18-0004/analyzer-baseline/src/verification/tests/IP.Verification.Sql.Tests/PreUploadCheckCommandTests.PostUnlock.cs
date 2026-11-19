using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Single_check_unlock_allows_only_that_school_check_and_keeps_progress_verifiable()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var school = SummaryParent(s.F); var progress = NativeProgress(s);
        var signed = (await progress.ReadAsync(school, default))!;
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        var grant = new CreateUnlockGrant(school, "REPORT_CHECK", school + "/reportChecks/c1",
            "核准重新檢核", signed.ETag, Guid.NewGuid());
        Assert.Equal(UnlockGrantCreateOutcome.Success,
            (await UnlockService(s.F.Db, progress, new AdminUnlockAccess(admin, school)).CreateAsync(admin, grant)).Outcome);
        var other = await s.F.OtherFacts(); var before = await s.F.Facts();
        Assert.Equal(PreUploadCheckWriteStatus.Committed,
            (await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write(check: "c2"))).Status);
        Assert.NotEqual(before, await s.F.Facts());
        other = await s.F.OtherFacts();
        var respond = await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write());
        Assert.Equal(PreUploadCheckWriteStatus.Committed, respond.Status);
        Assert.Equal(other, await s.F.OtherFacts());
        var yellow = (await progress.ReadAsync(school, default))!;
        Assert.Equal(SchoolProgressState.InProgress, SchoolProgress.Evaluate(yellow.Facts).State);
        Assert.Equal(ProgressSignatureState.AwaitingSignature, SchoolProgress.Evaluate(yellow.Facts).SignatureState);
        Assert.Equal(signed.Facts.RequirementRevision + 3, yellow.Facts.RequirementRevision);
        Assert.Equal(2, yellow.Facts.Reports!.Count);
        Assert.Equal(4, await s.F.Count("SchoolSignatureEvidence"));
        Assert.Equal(true, await s.F.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"));
        Assert.Equal(1, await s.F.Count("SignatureSubmission"));

        Assert.Equal(PreUploadCheckWriteStatus.Committed,
            (await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write(PreUploadCheckOperation.Withdraw))).Status);
        var pending = (await progress.ReadAsync(school, default))!;
        Assert.Equal(SchoolProgressState.InProgress, SchoolProgress.Evaluate(pending.Facts).State);
        Assert.Equal(1, SchoolProgress.Evaluate(pending.Facts).PendingCount);
        Assert.Equal(5, await s.F.Count("SchoolSignatureEvidence"));
        await s.F.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,-1,SYSUTCDATETIME()) WHERE PeriodId=@p AND Stage='first'");
        var closed = await s.F.Facts();
        Assert.Equal(PreUploadCheckWriteStatus.PeriodClosed,
            (await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write())).Status);
        Assert.Equal(closed, await s.F.Facts());
    }

    [Theory]
    [InlineData("SCHOOL_PERIOD", 2, 0)]
    [InlineData("REPORT_CHECK", 2, 0)]
    public async Task Batch_items_use_same_unlock_scope_and_keep_partial_success(string scope, int success, int failure)
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var school = SummaryParent(s.F); var progress = NativeProgress(s);
        var signed = (await progress.ReadAsync(school, default))!;
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        var request = new CreateUnlockGrant(school, scope, scope == "REPORT_CHECK" ? school + "/reportChecks/c1" : null,
            "核准重新檢核", signed.ETag, Guid.NewGuid());
        Assert.Equal(UnlockGrantCreateOutcome.Success,
            (await UnlockService(s.F.Db, progress, new AdminUnlockAccess(admin, school)).CreateAsync(admin, request)).Outcome);
        var batch = new BatchFixture(s.F);
        try
        {
            var operation = await batch.Admit(await batch.Request());
            var result = await ExecutionService(batch, new ExecutionAccess(batch.Parent)).ExecuteAsync(s.F.Actor, operation.Journal.Name);
            Assert.Equal(BatchExecutionOutcome.Finished, result.Outcome);
            Assert.Equal(success, result.Operation!.SucceededCount);
            Assert.Equal(failure, result.Operation.FailedCount);
            if (failure != 0) Assert.Equal(BatchItemFailure.PostUploadPolicyRequired, result.Operation.Items[1].Failure);
            Assert.Equal(success + 2, await s.F.Count("CheckResponseHistory"));
            Assert.Equal(success + 2, await s.F.Count("SchoolSignatureEvidence"));
            Assert.Equal(SchoolProgressState.InProgress,
                SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
        }
        finally { await s.F.Execute("DELETE verification.BatchRespondItem WHERE PeriodId=@p; DELETE verification.BatchRespondOperation WHERE PeriodId=@p"); }
    }

    [Fact]
    public async Task Forged_pending_unlock_evidence_without_matching_audit_cannot_authorize_edit()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var school = SummaryParent(s.F); var progress = NativeProgress(s);
        var signed = (await progress.ReadAsync(school, default))!;
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        Assert.Equal(UnlockGrantCreateOutcome.Success,
            (await UnlockService(s.F.Db, progress, new AdminUnlockAccess(admin, school)).CreateAsync(admin,
                new(school, "SCHOOL_PERIOD", null, "核准重新檢核", signed.ETag, Guid.NewGuid()))).Outcome);
        Assert.Equal(PreUploadCheckWriteStatus.Committed,
            (await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write())).Status);
        var grant = (Guid)(await s.F.Scalar("SELECT GrantId FROM verification.UnlockGrant WHERE PeriodId=@p"))!;
        await s.F.Execute("UPDATE verification.SchoolSignatureEvidence SET SourceRevision=N'native-unlock-check-v1:"
            + grant.ToString("N") + ":11111111111141118111111111111111' WHERE PeriodId=@p AND EvidenceId=(SELECT CurrentSignatureEvidenceId FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1')");
        var before = await s.F.Facts();
        Assert.Equal(PreUploadCheckWriteStatus.DataUnavailable,
            (await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write())).Status);
        Assert.Equal(before, await s.F.Facts());
        Assert.Equal(SchoolProgressState.DataUnavailable,
            SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
    }

    private static SqlSchoolProgressReadRepository NativeProgress(SignatureFixture s)
        => new(s.F.Db, new SqlNativeSignatureEvidenceVerifier(s.F.Db, s.Disk, TimeSpan.FromSeconds(5)));
}
