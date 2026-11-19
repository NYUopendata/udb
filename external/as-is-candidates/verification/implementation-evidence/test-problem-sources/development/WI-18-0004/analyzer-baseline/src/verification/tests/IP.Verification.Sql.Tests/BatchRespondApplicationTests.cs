using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task BatchApplication_real_admission_replay_and_shared_read_do_not_execute_items()
    {
        await using var f = await BatchFixture.Create(); var access = new BatchAccess(f.Parent);
        var service = new BatchRespondService(new(access), f.Repo, TimeProvider.System);
        var request = await f.Request(); var before = await f.F.Facts();
        var first = await service.AdmitAsync(f.F.Actor, request);
        Assert.Equal(BatchServiceOutcome.Success, first.Outcome); Assert.False(first.Replayed);
        Assert.Equal(2, first.Operation!.PendingCount); Assert.False(first.Operation.Done);
        var facts = await f.Facts(); var replay = await service.AdmitAsync(f.F.Actor, request);
        Assert.Equal(BatchServiceOutcome.Success, replay.Outcome); Assert.True(replay.Replayed);
        Assert.Equal(first.Operation.Name, replay.Operation!.Name);
        var other = f.F.Actor with { Subject = Guid.NewGuid(), LegacyUserKey = "colleague" };
        var read = await service.GetAsync(other, first.Operation.Name);
        Assert.Equal(BatchServiceOutcome.Success, read.Outcome); Assert.Equal(first.Operation.Name, read.Operation!.Name);
        Assert.DoesNotContain(f.F.Actor.LegacyUserKey, JsonSerializer.Serialize(read));
        Assert.Equal(before, await f.F.Facts()); Assert.Equal(facts, await f.Facts());
        access.Active = false;
        Assert.Equal(BatchServiceOutcome.Denied, (await service.AdmitAsync(f.F.Actor, request)).Outcome);
        Assert.Equal(BatchServiceOutcome.Denied, (await service.GetAsync(other, first.Operation.Name)).Outcome);
        Assert.Equal(facts, await f.Facts());
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task BatchApplication_real_sql_read_wait_rechecks_revocation_even_for_absence(bool absent)
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request());
        var access = new BatchAccess(f.Parent); var service = new BatchRespondService(new(access), f.Repo, TimeProvider.System);
        var name = absent ? f.Parent + "/operations/missing" : saved.Journal.Name;
        await using var c = await f.F.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        await HistorySchoolLock(f.F, c, t); var pending = service.GetAsync(f.F.Actor, name);
        try { await Task.Delay(200); Assert.False(pending.IsCompleted); access.Active = false; }
        finally { await t.RollbackAsync(); }
        var result = await pending; Assert.Equal(BatchServiceOutcome.Denied, result.Outcome);
        Assert.Null(result.Operation); Assert.Equal(2, access.Calls);
    }
    [Fact]
    public async Task BatchApplication_known_real_commit_survives_late_cancellation_and_revocation()
    {
        await using var f = await BatchFixture.Create(); var access = new BatchAccess(f.Parent);
        using var stop = new CancellationTokenSource();
        var repository = new AfterBatchCommit(f.Repo, () => { access.Active = false; stop.Cancel(); });
        var service = new BatchRespondService(new(access), repository, TimeProvider.System);
        var result = await service.AdmitAsync(f.F.Actor, await f.Request(), stop.Token);
        Assert.Equal(BatchServiceOutcome.Success, result.Outcome); Assert.Equal(1, access.Calls);
        var actual = await f.Repo.ReadAsync(result.Operation!.Name);
        Assert.Equal(BatchJournalReadStatus.Found, actual.Status); Assert.Equal(2, actual.Operation!.Journal.Items.Count);
        Assert.Equal("PENDING", (await f.F.Read())!.Check!.State);
    }
    private sealed class BatchAccess(string parent) : IAccessGrantSource
    {
        public bool Active = true; public int Calls;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult<AccessSnapshot?>(new(actor, Active, ["s1"], [
                new(BusinessRole.School, VerificationOperation.BatchRespondReportChecks, parent, true),
                new(BusinessRole.School, VerificationOperation.ReadBatchOperation, parent, true)]));
        }
    }
    private sealed class AfterBatchCommit(IBatchRespondRepository inner, Action after) : IBatchRespondRepository
    {
        public async Task<BatchAdmissionResult> AdmitAsync(VerificationActor actor, BatchRespondRequest request, CancellationToken cancellationToken = default)
        { var result = await inner.AdmitAsync(actor, request, cancellationToken); after(); return result; }
        public Task<BatchJournalReadResult> ReadAsync(string name, CancellationToken cancellationToken = default) => inner.ReadAsync(name, cancellationToken);
    }
}
