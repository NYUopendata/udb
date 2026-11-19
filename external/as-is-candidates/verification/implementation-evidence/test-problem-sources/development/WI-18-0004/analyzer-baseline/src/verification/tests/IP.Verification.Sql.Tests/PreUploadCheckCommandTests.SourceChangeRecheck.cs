using IP.Verification.Application;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Source_change_reopens_only_affected_check_while_school_can_edit_other_checks_and_resubmit_without_lock()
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
            var original = (await f.Read())!.Check;
            var originalOtherCheck = (await f.Read("c2"))!.Check;
            var batch = new CommittedVisibleSourceChangeBatch("synthetic-source", Guid.NewGuid().ToString("N"),
                "verificationPeriods/" + f.Period, f.Actor, Enumerable.Repeat((byte)6, 32).ToArray(), 1,
                [new SourceChangeCandidate(f.Name, original.DataRevision, original.DataRevision + "/new")]);
            Assert.Equal(SourceChangeApplyStatus.Committed,
                (await new SqlSourceChangeApplyRepository(f.Db, new SignatureSource(batch))
                    .ApplyAsync(batch.SourceSystem, batch.SourceBatchId, default)).Status);
            var changedCheck = (await f.Read())!.Check;
            Assert.Equal("PENDING", changedCheck.State);
            Assert.Equal(original.DataRevision + "/new", changedCheck.DataRevision);
            Assert.Null(changedCheck.CurrentResponseRevision);
            var unchangedOtherCheck = (await f.Read("c2"))!.Check;
            Assert.Equal(originalOtherCheck with { RequirementRevision = unchangedOtherCheck.RequirementRevision },
                unchangedOtherCheck);

            var beforeOther = await f.OtherFacts();
            Assert.Equal(PreUploadCheckWriteStatus.Committed,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write(check: "c2"))).Status);
            beforeOther = await f.OtherFacts();
            Assert.Equal(beforeOther, await f.OtherFacts());
            Assert.Equal(PreUploadCheckWriteStatus.Committed,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write(PreUploadCheckOperation.Respond))).Status);
            Assert.Equal(beforeOther, await f.OtherFacts());
            Assert.Equal(4, await f.Count("CheckResponseHistory"));

            var reader = new SqlSchoolProgressReadRepository(f.Db,
                new SqlNativeSignatureEvidenceVerifier(f.Db, s.Disk, TimeSpan.FromSeconds(5)));
            var pending = SchoolProgress.Evaluate((await reader.ReadAsync(SummaryParent(f), default))!.Facts);
            Assert.Equal(SchoolProgressState.InProgress, pending.State);
            Assert.Equal(ProgressSignatureState.AwaitingSignature, pending.SignatureState);

            await s.RefreshManifest();
            Assert.Equal(SignatureSubmissionCommitStatus.Committed,
                (await s.Repo().CommitAsync(f.Actor, s.Request)).Status);
            Assert.Equal(2, await f.Count("SignatureSubmission"));
            Assert.Equal(4, await f.Count("CheckResponseHistory"));
            var complete = SchoolProgress.Evaluate((await reader.ReadAsync(SummaryParent(f), default))!.Facts);
            Assert.Equal(SchoolProgressState.Completed, complete.State);
            Assert.Equal(ProgressSignatureState.Submitted, complete.SignatureState);
            Assert.Equal(PreUploadCheckWriteStatus.Committed,
                (await f.Repo.ExecuteAsync(f.Actor, await f.Write(PreUploadCheckOperation.Withdraw))).Status);
            Assert.Equal(SchoolProgressState.InProgress,
                SchoolProgress.Evaluate((await reader.ReadAsync(SummaryParent(f), default))!.Facts).State);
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
}
