using IP.Verification.Application;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Committed_source_receipt_is_readable_without_source_authority_and_detects_incomplete_ledger()
    {
        await using var f = await Fixture.Create();
        await SeedSourceRoster(f);
        try
        {
            var c1 = (await f.Read())!.Check;
            var batch = new CommittedVisibleSourceChangeBatch("synthetic-source", Guid.NewGuid().ToString("N"),
                "verificationPeriods/" + f.Period, f.Actor, Enumerable.Repeat((byte)11, 32).ToArray(), 1,
                [new SourceChangeCandidate(f.Name, c1.DataRevision, c1.DataRevision + "/new")]);
            var applied = await new SqlSourceChangeApplyRepository(f.Db, new SignatureSource(batch))
                .ApplyAsync(batch.SourceSystem, batch.SourceBatchId, default);
            Assert.Equal(SourceChangeApplyStatus.Committed, applied.Status);
            Assert.Equal(SourceChangeApplyStatus.SourceUnavailable,
                (await new SqlSourceChangeApplyRepository(f.Db, new MissingSource())
                    .ApplyAsync(batch.SourceSystem, batch.SourceBatchId, default)).Status);

            var query = new SqlSourceChangeReceiptReadRepository(f.Db);
            var receipt = await query.ReadAsync(batch.SourceSystem, batch.SourceBatchId, default);
            Assert.Equal(SourceChangeReceiptLookupStatus.Found, receipt.Status);
            Assert.Equal(applied.ReceiptId, receipt.ReceiptId);
            Assert.Equal(1, receipt.AppliedPairCount);
            Assert.Equal(64, receipt.PayloadSha256!.Length);
            Assert.Equal(Convert.ToHexString(batch.SourceEvidenceSha256), receipt.SourceEvidenceSha256);
            Assert.Equal(SourceChangeReceiptLookupStatus.NotFound,
                (await query.ReadAsync(batch.SourceSystem, "unknown-batch", default)).Status);

            await f.Execute("UPDATE verification.SourceChangeReceipt SET ExpectedPairCount=2 WHERE ReceiptId=(SELECT TOP (1) ReceiptId FROM verification.SourceChangePair WHERE PeriodId=@p)");
            Assert.Equal(SourceChangeReceiptLookupStatus.DataUnavailable,
                (await query.ReadAsync(batch.SourceSystem, batch.SourceBatchId, default)).Status);
            await f.Execute("UPDATE verification.SourceChangeReceipt SET ExpectedPairCount=1 WHERE ReceiptId=(SELECT TOP (1) ReceiptId FROM verification.SourceChangePair WHERE PeriodId=@p)");
        }
        finally { await RemoveSourceFixture(f); }
    }

    [Fact]
    public async Task Source_change_committed_before_stale_signature_attempt_rejects_old_manifest()
    {
        await using var s = await SignatureFixture.Create(); var f = s.F;
        Assert.Equal(SignatureSubmissionCommitStatus.Committed,
            (await s.Repo().CommitAsync(f.Actor, s.Request)).Status);
        await SeedSourceRoster(f);
        try
        {
            var c1 = (await f.Read())!.Check;
            var first = new CommittedVisibleSourceChangeBatch("synthetic-source", Guid.NewGuid().ToString("N"),
                "verificationPeriods/" + f.Period, f.Actor, Enumerable.Repeat((byte)12, 32).ToArray(), 1,
                [new SourceChangeCandidate(f.Name, c1.DataRevision, c1.DataRevision + "/first")]);
            Assert.Equal(SourceChangeApplyStatus.Committed,
                (await new SqlSourceChangeApplyRepository(f.Db, new SignatureSource(first))
                    .ApplyAsync(first.SourceSystem, first.SourceBatchId, default)).Status);
            Assert.Equal(PreUploadCheckWriteStatus.Committed,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write())).Status);
            await s.RefreshManifest(); var oldAttempt = s.Request;

            var c2 = (await f.Read("c2"))!.Check;
            var second = new CommittedVisibleSourceChangeBatch("synthetic-source", Guid.NewGuid().ToString("N"),
                "verificationPeriods/" + f.Period, f.Actor, Enumerable.Repeat((byte)13, 32).ToArray(), 1,
                [new SourceChangeCandidate(c2.Name, c2.DataRevision, c2.DataRevision + "/second")]);
            Assert.Equal(SourceChangeApplyStatus.Committed,
                (await new SqlSourceChangeApplyRepository(f.Db, new SignatureSource(second))
                    .ApplyAsync(second.SourceSystem, second.SourceBatchId, default)).Status);
            Assert.Equal(SignatureSubmissionCommitStatus.ChecksIncomplete,
                (await s.Repo().CommitAsync(f.Actor, oldAttempt)).Status);
            Assert.Equal(1, await f.Count("SignatureSubmission"));
            Assert.Equal(PreUploadCheckWriteStatus.Committed,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write(check: "c2"))).Status);
            Assert.Equal(SignatureSubmissionCommitStatus.SummaryOutdated,
                (await s.Repo().CommitAsync(f.Actor, oldAttempt)).Status);
            await s.RefreshManifest();
            Assert.Equal(SignatureSubmissionCommitStatus.Committed,
                (await s.Repo().CommitAsync(f.Actor, s.Request)).Status);
            Assert.Equal(2, await f.Count("SignatureSubmission"));
        }
        finally { await RemoveSourceFixture(f); }
    }

    private sealed class MissingSource : ISourceChangeBatchAuthority
    {
        public Task<CommittedVisibleSourceChangeBatch?> ReadCommittedVisibleAsync(string sourceSystem,
            string sourceBatchId, CancellationToken cancellationToken)
            => Task.FromResult<CommittedVisibleSourceChangeBatch?>(null);
    }

    private static Task SeedSourceRoster(Fixture f) => f.Execute("""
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
}
