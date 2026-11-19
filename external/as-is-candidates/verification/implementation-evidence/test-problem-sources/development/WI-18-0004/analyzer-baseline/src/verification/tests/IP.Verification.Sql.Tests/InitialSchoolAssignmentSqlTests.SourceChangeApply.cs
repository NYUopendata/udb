using IP.Verification.Application;
using IP.Verification.Application.Catalog;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class InitialSchoolAssignmentSqlTests
{
    [Fact]
    public async Task Source_batch_reopens_only_two_named_pairs_in_150_school_roster_and_replay_is_idempotent()
    {
        await using var f = await Fixture.Create(150, 2);
        Assert.Equal(InitialSchoolAssignmentOutcome.Success,
            (await f.Service.InitializeAsync(f.Actor, f.Request)).Outcome);
        var snapshot = (await new SqlSourceChangeCurrentRepository(f.Db).ReadAsync(f.Parent, default))!;
        var changes = new[] { 2, 149 }.Select(school =>
        {
            var name = f.SchoolName(school) + "/reportChecks/r1";
            var old = Assert.Single(snapshot.Checks, check => check.Name == name).DataRevision;
            return new SourceChangeCandidate(name, old, old + "/next");
        }).ToArray();
        var batch = new CommittedVisibleSourceChangeBatch("synthetic-source", Guid.NewGuid().ToString("N"), f.Parent,
            f.Actor, Enumerable.Repeat((byte)7, 32).ToArray(), 2, changes);
        const string otherChecks = "SELECT * FROM verification.ReportCheck WHERE PeriodId=@p AND NOT (SchoolId IN ('s002','s149') AND CheckId='r1') ORDER BY SchoolId,CheckId FOR JSON PATH,INCLUDE_NULL_VALUES";
        const string otherSchools = "SELECT * FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId NOT IN ('s002','s149') ORDER BY SchoolId FOR JSON PATH,INCLUDE_NULL_VALUES";
        var beforeOtherChecks = await f.Scalar(otherChecks);
        var beforeOtherSchools = await f.Scalar(otherSchools);
        var source = new FixedSource(batch);
        var repository = new SqlSourceChangeApplyRepository(f.Db, source);
        try
        {
            var first = await repository.ApplyAsync(batch.SourceSystem, batch.SourceBatchId, default);
            Assert.Equal(SourceChangeApplyStatus.Committed, first.Status);
            Assert.Equal(2, first.AppliedPairCount);
            Assert.NotNull(first.ReceiptId);
            Assert.Equal(2, await f.Count("SourceChangePair"));
            Assert.Equal(2, (int)(await f.Scalar("SELECT COUNT(*) FROM verification.ReportCheck WHERE PeriodId=@p AND DataRevision LIKE N'%/next' AND State='PENDING' AND CurrentResponseRevision IS NULL"))!);
            Assert.Equal(2, (int)(await f.Scalar("SELECT COUNT(*) FROM verification.SchoolVerification WHERE PeriodId=@p AND RequirementRevision=2"))!);
            Assert.Equal(148, (int)(await f.Scalar("SELECT COUNT(*) FROM verification.SchoolVerification WHERE PeriodId=@p AND RequirementRevision=1"))!);
            Assert.Equal(beforeOtherChecks, await f.Scalar(otherChecks));
            Assert.Equal(beforeOtherSchools, await f.Scalar(otherSchools));
            var after = await f.Facts();
            var replay = await repository.ApplyAsync(batch.SourceSystem, batch.SourceBatchId, default);
            Assert.Equal(SourceChangeApplyStatus.Replayed, replay.Status);
            Assert.Equal(first.ReceiptId, replay.ReceiptId);
            Assert.Equal(after, await f.Facts());
            Assert.Equal(2, await f.Count("SourceChangePair"));

            source.Batch = batch with { Changes = [changes[0] with { NewDataRevision = changes[0].NewDataRevision + "-other" }, changes[1]] };
            Assert.Equal(SourceChangeApplyStatus.BatchIdReused,
                (await repository.ApplyAsync(batch.SourceSystem, batch.SourceBatchId, default)).Status);
            Assert.Equal(after, await f.Facts());
            source.Batch = batch with { SourceBatchId = Guid.NewGuid().ToString("N") };
            Assert.Equal(SourceChangeApplyStatus.Stale,
                (await repository.ApplyAsync(source.Batch.SourceSystem, source.Batch.SourceBatchId, default)).Status);
            Assert.Equal(after, await f.Facts());
        }
        finally
        {
            await f.Execute("DECLARE @receipt uniqueidentifier=(SELECT TOP 1 ReceiptId FROM verification.SourceChangePair WHERE PeriodId=@p); DELETE verification.SourceChangePair WHERE ReceiptId=@receipt; DELETE verification.SourceChangeReceipt WHERE ReceiptId=@receipt");
        }
    }

    [Fact]
    public async Task Failure_on_second_pair_rolls_back_first_school_receipt_check_evidence_and_audit()
    {
        await using var f = await Fixture.Create(3, 2);
        Assert.Equal(InitialSchoolAssignmentOutcome.Success,
            (await f.Service.InitializeAsync(f.Actor, f.Request)).Outcome);
        var snapshot = (await new SqlSourceChangeCurrentRepository(f.Db).ReadAsync(f.Parent, default))!;
        var changes = new[] { 1, 2 }.Select(school =>
        {
            var name = f.SchoolName(school) + "/reportChecks/r1";
            var old = Assert.Single(snapshot.Checks, check => check.Name == name).DataRevision;
            return new SourceChangeCandidate(name, old, old + "/next");
        }).ToArray();
        var batch = new CommittedVisibleSourceChangeBatch("synthetic-source", Guid.NewGuid().ToString("N"), f.Parent,
            f.Actor, Enumerable.Repeat((byte)9, 32).ToArray(), 2, changes);
        var beforeSchool = await f.Facts();
        var beforeChecks = await f.Scalar("SELECT * FROM verification.ReportCheck WHERE PeriodId=@p ORDER BY SchoolId,CheckId FOR JSON PATH,INCLUDE_NULL_VALUES");
        await f.Execute("""
            CREATE TRIGGER verification.verification_wi13_apply_fault ON verification.SourceChangePair AFTER INSERT AS
            BEGIN
                IF EXISTS(SELECT 1 FROM inserted WHERE SchoolId='s002')
                    THROW 51081,'Synthetic second-pair source failure',1;
            END
            """);
        try
        {
            var error = await Assert.ThrowsAsync<SqlException>(() => new SqlSourceChangeApplyRepository(f.Db,
                new FixedSource(batch)).ApplyAsync(batch.SourceSystem, batch.SourceBatchId, default));
            Assert.Equal(51081, error.Number);
        }
        finally { await f.Execute("DROP TRIGGER verification.verification_wi13_apply_fault"); }
        Assert.Equal(beforeSchool, await f.Facts());
        Assert.Equal(beforeChecks, await f.Scalar("SELECT * FROM verification.ReportCheck WHERE PeriodId=@p ORDER BY SchoolId,CheckId FOR JSON PATH,INCLUDE_NULL_VALUES"));
        Assert.Equal(0, await f.Count("SourceChangePair"));
        Assert.Equal(0, await f.Count("SchoolSignatureEvidence"));
        Assert.Equal(0, (int)(await f.Scalar("SELECT COUNT(*) FROM verification.SourceChangeReceipt"))!);
    }

    private sealed class FixedSource(CommittedVisibleSourceChangeBatch batch) : ISourceChangeBatchAuthority
    {
        public CommittedVisibleSourceChangeBatch Batch = batch;
        public Task<CommittedVisibleSourceChangeBatch?> ReadCommittedVisibleAsync(string system, string batchId,
            CancellationToken cancellationToken)
            => Task.FromResult<CommittedVisibleSourceChangeBatch?>(Batch.SourceSystem == system && Batch.SourceBatchId == batchId ? Batch : null);
    }
}
