using IP.Verification.Application;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Source_change_invalidates_only_affected_sealed_check_and_preserves_original_submission()
    {
        await using var s = await SignatureFixture.Create();
        var f = s.F;
        Assert.Equal(SignatureSubmissionCommitStatus.Committed,
            (await s.Repo().CommitAsync(f.Actor, s.Request)).Status);
        await f.Execute("""
            INSERT verification.PeriodSchoolRoster(PeriodId) VALUES(@p);
            INSERT verification.PeriodSchoolRosterRevision(PeriodId,RosterRevision,ExpectedSchoolCount,EstablishedAtUtc,SourceRevision)
                VALUES(@p,1,2,SYSUTCDATETIME(),N'fixture-source');
            INSERT verification.PeriodSchoolRosterMember(PeriodId,RosterRevision,SchoolId,StatisticalCode)
                VALUES(@p,1,'s1',N'001'),(@p,1,'s2',N'002');
            UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=1 WHERE PeriodId=@p;
            INSERT verification.SchoolApplicabilityRevision(PeriodId,SchoolId,ApplicabilityRevision,ExpectedReportCount,EstablishedAtUtc,SourceRevision)
                VALUES(@p,'s2',1,1,SYSUTCDATETIME(),N'fixture-source');
            INSERT verification.SchoolApplicabilityMember(PeriodId,SchoolId,ApplicabilityRevision,CheckId)
                VALUES(@p,'s2',1,'c1');
            UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=1 WHERE PeriodId=@p AND SchoolId='s2';
            """);
        var check = (await f.Read())!.Check;
        var batch = new CommittedVisibleSourceChangeBatch("synthetic-source", Guid.NewGuid().ToString("N"),
            "verificationPeriods/" + f.Period, f.Actor, Enumerable.Repeat((byte)5, 32).ToArray(), 1,
            [new SourceChangeCandidate(f.Name, check.DataRevision, check.DataRevision + "/new")]);
        var repository = new SqlSourceChangeApplyRepository(f.Db, new SignatureSource(batch));
        try
        {
            var result = await repository.ApplyAsync(batch.SourceSystem, batch.SourceBatchId, default);
            Assert.Equal(SourceChangeApplyStatus.Committed, result.Status);
            Assert.Equal(1, result.AppliedPairCount);
            Assert.Equal(1, await f.Count("SignatureSubmission"));
            Assert.Equal(2, await f.Count("CheckResponseHistory"));
            Assert.Equal(true, await f.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"));
            Assert.Equal(0, (int)(await f.Scalar("SELECT COUNT(*) FROM verification.ReportCheck WHERE PeriodId=@p AND SchoolId='s1' AND CheckId='c1' AND CurrentResponseRevision IS NOT NULL"))!);
            Assert.Equal(1, (int)(await f.Scalar("SELECT COUNT(*) FROM verification.ReportCheck WHERE PeriodId=@p AND SchoolId='s1' AND CheckId='c2' AND State='COMPLETED'"))!);

            var progressReader = new SqlSchoolProgressReadRepository(f.Db,
                new SqlNativeSignatureEvidenceVerifier(f.Db, s.Disk, TimeSpan.FromSeconds(5)));
            var progress = await progressReader.ReadAsync("verificationPeriods/" + f.Period + "/schoolVerifications/s1", default);
            Assert.NotNull(progress);
            var evaluated = SchoolProgress.Evaluate(progress.Facts);
            Assert.Equal(SchoolProgressState.InProgress, evaluated.State);
            Assert.Equal(ProgressSignatureState.AwaitingChecks, evaluated.SignatureState);
            Assert.Equal(1, evaluated.CompletedCount);
            Assert.Equal(1, evaluated.PendingCount);
        }
        finally
        {
            await f.Execute("""
                DECLARE @receipt uniqueidentifier=(SELECT TOP 1 ReceiptId FROM verification.SourceChangePair WHERE PeriodId=@p);
                DELETE verification.SourceChangePair WHERE ReceiptId=@receipt;
                DELETE verification.SourceChangeReceipt WHERE ReceiptId=@receipt;
                UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=NULL WHERE PeriodId=@p;
                DELETE verification.PeriodSchoolRosterMember WHERE PeriodId=@p;
                DELETE verification.PeriodSchoolRosterRevision WHERE PeriodId=@p;
                DELETE verification.PeriodSchoolRoster WHERE PeriodId=@p;
                """);
        }
    }

    private sealed class SignatureSource(CommittedVisibleSourceChangeBatch batch) : ISourceChangeBatchAuthority
    {
        public Task<CommittedVisibleSourceChangeBatch?> ReadCommittedVisibleAsync(string system, string batchId,
            CancellationToken cancellationToken)
            => Task.FromResult<CommittedVisibleSourceChangeBatch?>(batch.SourceSystem == system && batch.SourceBatchId == batchId ? batch : null);
    }
}
