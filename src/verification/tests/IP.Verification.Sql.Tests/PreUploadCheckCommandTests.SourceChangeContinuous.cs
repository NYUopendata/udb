using IP.Verification.Application;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Source_change_waiting_on_signature_commit_reopens_only_new_check_after_upload()
    {
        await using var s = await SignatureFixture.Create(); var f = s.F;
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
        try
        {
            var c1 = (await f.Read())!.Check;
            var first = new CommittedVisibleSourceChangeBatch("synthetic-source", Guid.NewGuid().ToString("N"),
                "verificationPeriods/" + f.Period, f.Actor, Enumerable.Repeat((byte)9, 32).ToArray(), 1,
                [new SourceChangeCandidate(f.Name, c1.DataRevision, c1.DataRevision + "/first")]);
            Assert.Equal(SourceChangeApplyStatus.Committed,
                (await new SqlSourceChangeApplyRepository(f.Db, new SignatureSource(first))
                    .ApplyAsync(first.SourceSystem, first.SourceBatchId, default)).Status);
            Assert.Equal(PreUploadCheckWriteStatus.Committed,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write())).Status);
            await s.RefreshManifest();
            var c2 = (await f.Read("c2"))!.Check;

            var gate = new SignatureReadGate(s.Disk);
            var upload = s.Repo(gate).CommitAsync(f.Actor, s.Request);
            await gate.Entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
            var second = new CommittedVisibleSourceChangeBatch("synthetic-source", Guid.NewGuid().ToString("N"),
                "verificationPeriods/" + f.Period, f.Actor, Enumerable.Repeat((byte)10, 32).ToArray(), 1,
                [new SourceChangeCandidate(c2.Name, c2.DataRevision, c2.DataRevision + "/second")]);
            var apply = new SqlSourceChangeApplyRepository(f.Db, new SignatureSource(second))
                .ApplyAsync(second.SourceSystem, second.SourceBatchId, default);
            try
            {
                await Task.Delay(200);
                Assert.False(apply.IsCompleted);
            }
            finally { gate.Release.TrySetResult(); }
            Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await upload).Status);
            Assert.Equal(SourceChangeApplyStatus.Committed, (await apply).Status);
            Assert.Equal(2, await f.Count("SignatureSubmission"));
            Assert.Equal(PreUploadCheckWriteStatus.PostUploadPolicyRequired,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write(PreUploadCheckOperation.Withdraw))).Status);
            Assert.Equal(PreUploadCheckWriteStatus.Committed,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write(check: "c2"))).Status);
            await s.RefreshManifest();
            Assert.Equal(SignatureSubmissionCommitStatus.Committed,
                (await s.Repo().CommitAsync(f.Actor, s.Request)).Status);
            Assert.Equal(3, await f.Count("SignatureSubmission"));
        }
        finally { await RemoveSourceFixture(f); }
    }

    [Fact]
    public async Task Consecutive_source_batches_keep_both_changed_checks_open_until_school_reseals()
    {
        await using var s = await SignatureFixture.Create(); var f = s.F;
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
        try
        {
            var c1 = (await f.Read())!.Check;
            var first = new CommittedVisibleSourceChangeBatch("synthetic-source", Guid.NewGuid().ToString("N"),
                "verificationPeriods/" + f.Period, f.Actor, Enumerable.Repeat((byte)7, 32).ToArray(), 1,
                [new SourceChangeCandidate(f.Name, c1.DataRevision, c1.DataRevision + "/first")]);
            var firstRepository = new SqlSourceChangeApplyRepository(f.Db, new SignatureSource(first));
            var firstResult = await firstRepository.ApplyAsync(first.SourceSystem, first.SourceBatchId, default);
            Assert.Equal(SourceChangeApplyStatus.Committed, firstResult.Status);
            Assert.Equal(PreUploadCheckWriteStatus.Committed,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write())).Status);

            var c2 = (await f.Read("c2"))!.Check;
            var second = new CommittedVisibleSourceChangeBatch("synthetic-source", Guid.NewGuid().ToString("N"),
                "verificationPeriods/" + f.Period, f.Actor, Enumerable.Repeat((byte)8, 32).ToArray(), 1,
                [new SourceChangeCandidate(c2.Name, c2.DataRevision, c2.DataRevision + "/second")]);
            var secondResult = await new SqlSourceChangeApplyRepository(f.Db, new SignatureSource(second))
                .ApplyAsync(second.SourceSystem, second.SourceBatchId, default);
            Assert.Equal(SourceChangeApplyStatus.Committed, secondResult.Status);
            Assert.Equal(SourceChangeApplyStatus.Replayed,
                (await firstRepository.ApplyAsync(first.SourceSystem, first.SourceBatchId, default)).Status);
            Assert.Equal(firstResult.ReceiptId,
                (await firstRepository.ApplyAsync(first.SourceSystem, first.SourceBatchId, default)).ReceiptId);

            Assert.Equal(PreUploadCheckWriteStatus.Committed,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write(PreUploadCheckOperation.Withdraw))).Status);
            Assert.Equal(PreUploadCheckWriteStatus.Committed,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write())).Status);
            Assert.Equal(PreUploadCheckWriteStatus.Committed,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write(check: "c2"))).Status);
            await s.RefreshManifest();
            Assert.Equal(SignatureSubmissionCommitStatus.Committed,
                (await s.Repo().CommitAsync(f.Actor, s.Request)).Status);
            Assert.Equal(2, await f.Count("SignatureSubmission"));
            Assert.Equal(2, await f.Count("SourceChangePair"));
            Assert.Equal(PreUploadCheckWriteStatus.PostUploadPolicyRequired,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write(PreUploadCheckOperation.Withdraw))).Status);
            Assert.Equal(PreUploadCheckWriteStatus.PostUploadPolicyRequired,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write(PreUploadCheckOperation.Withdraw, "c2"))).Status);
        }
        finally { await RemoveSourceFixture(f); }
    }

    private static Task RemoveSourceFixture(Fixture f) => f.Execute("""
                DECLARE @receipts TABLE(Id uniqueidentifier PRIMARY KEY);
                INSERT @receipts SELECT DISTINCT ReceiptId FROM verification.SourceChangePair WHERE PeriodId=@p;
                DELETE verification.SourceChangePair WHERE PeriodId=@p;
                DELETE verification.SourceChangeReceipt WHERE ReceiptId IN (SELECT Id FROM @receipts);
                UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=NULL WHERE PeriodId=@p;
                DELETE verification.PeriodSchoolRosterMember WHERE PeriodId=@p;
                DELETE verification.PeriodSchoolRosterRevision WHERE PeriodId=@p;
                DELETE verification.PeriodSchoolRoster WHERE PeriodId=@p;
                """);
}
