using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Post_unlock_response_crossing_deadline_rolls_back_every_school_change()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed,
            (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var school = SummaryParent(s.F);
        var progress = NativeProgress(s);
        var signed = (await progress.ReadAsync(school, default))!;
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        Assert.Equal(UnlockGrantCreateOutcome.Success,
            (await UnlockService(s.F.Db, progress, new AdminUnlockAccess(admin, school)).CreateAsync(admin,
                new(school, "REPORT_CHECK", s.F.Name, "重新檢核", signed.ETag, Guid.NewGuid()))).Outcome);

        var write = await s.F.Write();
        await s.F.Execute("""
            CREATE TRIGGER verification.wi12_unlocked_deadline_delay ON verification.AuditEvent AFTER INSERT AS
            BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE Operation='RespondReportCheck')
                WAITFOR DELAY '00:00:02'; END
            """);
        await s.F.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,1,SYSUTCDATETIME()) WHERE PeriodId=@p AND Stage='first'");
        var before = await s.F.Facts();
        try
        {
            Assert.Equal(PreUploadCheckWriteStatus.PeriodClosed,
                (await s.F.Repo.ExecuteAsync(s.F.Actor, write)).Status);
        }
        finally { await s.F.Execute("DROP TRIGGER verification.wi12_unlocked_deadline_delay"); }

        Assert.Equal(before, await s.F.Facts());
        Assert.Equal(1, await s.F.Count("UnlockGrant"));
        Assert.Equal(1, await s.F.Count("SignatureSubmission"));
        Assert.Equal(ProgressSignatureState.AwaitingSignature,
            SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).SignatureState);
    }

    [Theory]
    [InlineData(BusinessRole.Workgroup)]
    [InlineData(BusinessRole.SystemAdministrator)]
    public async Task Post_unlock_manager_cannot_respond_or_admit_batch_for_school(BusinessRole role)
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed,
            (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var school = SummaryParent(s.F);
        var progress = NativeProgress(s);
        var signed = (await progress.ReadAsync(school, default))!;
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        var grantAccess = new AdminUnlockAccess(admin, school) { Role = role };
        Assert.Equal(UnlockGrantCreateOutcome.Success,
            (await UnlockService(s.F.Db, progress, grantAccess).CreateAsync(admin,
                new(school, "SCHOOL_PERIOD", null, "重新檢核", signed.ETag, Guid.NewGuid()))).Outcome);

        var before = await s.F.Facts();
        var access = new CommandAccess(s.F.Name) { Role = role };
        await using (var host = new CommandHost(s.F, access))
        using (var client = host.Client(admin.Subject, admin.LegacyUserKey))
            await CheckHttp(client, await s.F.Write(), 403, "ACCESS_DENIED");
        Assert.Equal(before, await s.F.Facts());

        var batch = new BatchFixture(s.F);
        var batchBefore = await batch.Facts();
        var batchService = new BatchRespondService(
            new(new ManagerBatchAccess(batch.Parent, role)), batch.Repo, TimeProvider.System);
        Assert.Equal(BatchServiceOutcome.Denied,
            (await batchService.AdmitAsync(admin, await batch.Request())).Outcome);
        Assert.Equal(batchBefore, await batch.Facts());
        Assert.Equal(before, await s.F.Facts());
    }

    private sealed class ManagerBatchAccess(string parent, BusinessRole role) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, ["s1"],
                [new(role, VerificationOperation.BatchRespondReportChecks, parent, true)]));
    }
}
