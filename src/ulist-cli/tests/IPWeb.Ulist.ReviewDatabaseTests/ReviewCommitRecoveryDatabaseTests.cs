using System.Data;
using System.Text.Json;
using Xunit.Abstractions;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewCommitRecoveryDatabaseTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"ulist-commit-"+Guid.NewGuid().ToString("N"));
    private readonly ITestOutputHelper output;
    public ReviewCommitRecoveryDatabaseTests(ITestOutputHelper output){this.output=output;Directory.CreateDirectory(root);}
    public void Dispose()=>Directory.Delete(root,true);
    private ReviewArtifactStore Artifacts=>new(root);
    private sealed record Fixture(string Cs,StoredReviewRun Run,ReviewAttemptKey Key);
    private static async Task<Fixture> Setup()
    {
        var cs=await ReviewRunDatabaseTests.ConnectionAsync();var run=await new SqlReviewRunStore(cs).SaveAsync(ReviewRunDatabaseTests.Snapshot(1),"test");
        return new(cs,run,new(new(run.Results[0].ResultId,ReviewStage.Decision,""),1));
    }
    private Task<ReviewArtifactRef> Request(Fixture f,IReviewRunLease lease)
        =>Artifacts.WriteJsonAsync(Guid.NewGuid()+"/request",new ReviewRequestReceipt(1,f.Run.RunId,lease.OwnerId,f.Key,f.Run.Snapshot.Cases[0].InputHash,"test",[123,125]));
    private Task<ReviewArtifactRef> Response(Fixture f)
        =>Artifacts.WriteJsonAsync(Guid.NewGuid()+"/response",new ReviewResponseReceipt(1,f.Run.RunId,f.Key,ReviewPreparation.Hash("{}"),[123,125]));
    private async Task CheckProxy(ReviewCommitFaultProxy proxy,ReviewCommitFault fault)
    {
        proxy.AssertInjected();
        if(fault==ReviewCommitFault.AfterResponseAndReconnectUnavailable)
        {
            await using var unavailable=new SqlConnection(proxy.ConnectionString);
            await Assert.ThrowsAsync<SqlException>(()=>unavailable.OpenAsync());
        }
        proxy.AssertInjected();
        output.WriteLine("commit-fault-evidence:"+JsonSerializer.Serialize(new{Fault=fault.ToString(),proxy.FaultInjected,proxy.CommitRequests,
            proxy.CommitForwarded,proxy.DroppedResponseBytes,proxy.AcceptedConnections}));
    }
    private static async Task<int> AttemptCount(Fixture f)
    {
        await using var c=new SqlConnection(f.Cs);await c.OpenAsync();await using var q=new SqlCommand("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_ATTEMPT WHERE RESULT_ID=@id",c);
        q.Parameters.Add("@id",SqlDbType.BigInt).Value=f.Key.Job.ResultId;return (int)(await q.ExecuteScalarAsync())!;
    }
    [Theory]
    [InlineData(ReviewCommitFault.BeforeRequest)]
    [InlineData(ReviewCommitFault.AfterResponse)]
    [InlineData(ReviewCommitFault.AfterResponseAndReconnectUnavailable)]
    public async Task AtomicPrepareResolvesByRunKeyWithoutDuplicateRun(ReviewCommitFault fault)
    {
        await new ReviewCaseDatabaseTests().InitializeAsync();var cs=await ReviewRunDatabaseTests.ConnectionAsync();
        var rules=ReviewCaseDatabaseTests.Rules with{Context=Guid.NewGuid().ToString()};
        var snapshot=await new SqlReviewCaseQuery(cs).PrepareAsync(ReviewCaseDatabaseTests.Scope,ReviewCaseDatabaseTests.Settings,rules);
        try
        {
            await using var proxy=await ReviewCommitFaultProxy.StartAsync(cs,fault);
            var error=await Assert.ThrowsAsync<ReviewCommitOutcomeUnknownException>(()=>new SqlReviewPreparationService(proxy.ConnectionString)
                .PrepareAsync(ReviewCaseDatabaseTests.Scope,ReviewCaseDatabaseTests.Settings,rules,"test"));
            Assert.Equal(snapshot.RunKey,error.RunKey);Assert.IsAssignableFrom<SqlException>(error.InnerException);await CheckProxy(proxy,fault);
            var existing=await new SqlReviewRunStore(cs).FindByKeyAsync(error.RunKey);
            Assert.Equal(fault!=ReviewCommitFault.BeforeRequest,existing is not null);
            var saved=await new SqlReviewPreparationService(cs).PrepareAsync(ReviewCaseDatabaseTests.Scope,ReviewCaseDatabaseTests.Settings,rules,"test");
            Assert.Equal(3,saved.Results.Count);Assert.Equal(snapshot.RunKey,saved.Snapshot.RunKey);
            if(existing is not null)Assert.Equal(existing.RunId,saved.RunId);
            Assert.Equal(saved.RunId,(await new SqlReviewRunStore(cs).FindByKeyAsync(error.RunKey))!.RunId);
        }
        finally
        {
            await using var c=new SqlConnection(cs);await c.OpenAsync();await using var q=new SqlCommand("""
                DELETE r FROM dbo.QC_EXPERTISE_AI_RESULT r JOIN dbo.QC_EXPERTISE_AI_RUN n ON n.RUN_ID=r.RUN_ID WHERE n.RUN_KEY=@key;
                DELETE dbo.QC_EXPERTISE_AI_RUN WHERE RUN_KEY=@key;
                """,c);q.Parameters.Add("@key",SqlDbType.Char,64).Value=snapshot.RunKey;await q.ExecuteNonQueryAsync();
        }
    }
    [Theory]
    [InlineData(ReviewCommitFault.BeforeRequest)]
    [InlineData(ReviewCommitFault.AfterResponse)]
    [InlineData(ReviewCommitFault.AfterResponseAndReconnectUnavailable)]
    public async Task StartedResolvesNaturalKeyAndNeverAuthorizesReplayDispatch(ReviewCommitFault fault)
    {
        var f=await Setup();await using var proxy=await ReviewCommitFaultProxy.StartAsync(f.Cs,fault);
        await using var old=await new SqlReviewRunLeaseProvider(proxy.ConnectionString).AcquireAsync(f.Run.RunId);
        var reference=await Request(f,old);var store=new SqlReviewAttemptStore(old,Artifacts);
        var error=await Assert.ThrowsAsync<ReviewAttemptCommitUnknownException>(()=>store.StartAsync(reference,f.Run.Results[0].RowVersion));
        Assert.Equal(f.Run.RunId,error.RunId);Assert.Equal(f.Key,error.Key);Assert.IsAssignableFrom<SqlException>(error.InnerException);
        Assert.True(old.LostToken.IsCancellationRequested);await CheckProxy(proxy,fault);
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>store.StartAsync(reference,f.Run.Results[0].RowVersion));
        await using var next=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);var recovered=new SqlReviewAttemptStore(next,Artifacts);
        var existing=await recovered.GetAsync(f.Key);Assert.Equal(fault!=ReviewCommitFault.BeforeRequest,existing is not null);
        if(existing is not null)
        {
            Assert.Equal(ReviewAttemptStatus.Started,existing.Completion.Status);
            Assert.Equal(ReviewAttemptStartDisposition.AlreadyRecorded,(await recovered.StartAsync(reference,f.Run.Results[0].RowVersion)).Disposition);
        }
        else
        {
            var refused=await Assert.ThrowsAsync<ReviewAttemptConflictException>(()=>recovered.StartAsync(reference,f.Run.Results[0].RowVersion));
            Assert.Equal("ExpertiseReview.AttemptOwnerMismatch",refused.Message);
            Assert.Equal(ReviewAttemptStartDisposition.Created,(await recovered.StartAsync(await Request(f,next),f.Run.Results[0].RowVersion)).Disposition);
        }
        Assert.Equal(1,await AttemptCount(f));
    }
    [Theory]
    [InlineData(ReviewCommitFault.BeforeRequest)]
    [InlineData(ReviewCommitFault.AfterResponse)]
    [InlineData(ReviewCommitFault.AfterResponseAndReconnectUnavailable)]
    public async Task FinishResolvesSavedResponseWithoutAnotherAttempt(ReviewCommitFault fault)
    {
        var f=await Setup();
        await using(var setup=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId))
            await new SqlReviewAttemptStore(setup,Artifacts).StartAsync(await Request(f,setup),f.Run.Results[0].RowVersion);
        var response=await Response(f);var completion=new ReviewAttemptCompletion(ReviewAttemptStatus.Succeeded,123,200,null,"fixture", "{\"tokens\":1}",0.01m,"USD","fixture-price",response);
        await using var proxy=await ReviewCommitFaultProxy.StartAsync(f.Cs,fault);
        await using var old=await new SqlReviewRunLeaseProvider(proxy.ConnectionString).AcquireAsync(f.Run.RunId);var store=new SqlReviewAttemptStore(old,Artifacts);
        var error=await Assert.ThrowsAsync<ReviewAttemptCommitUnknownException>(()=>store.FinishAsync(f.Key,completion));
        Assert.Equal(f.Run.RunId,error.RunId);Assert.Equal(f.Key,error.Key);Assert.IsAssignableFrom<SqlException>(error.InnerException);
        Assert.True(old.LostToken.IsCancellationRequested);await CheckProxy(proxy,fault);
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>store.FinishAsync(f.Key,completion));
        await using var next=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);var recovered=new SqlReviewAttemptStore(next,Artifacts);
        var before=(await recovered.GetAsync(f.Key))!;
        Assert.Equal(fault==ReviewCommitFault.BeforeRequest?ReviewAttemptStatus.Started:ReviewAttemptStatus.Succeeded,before.Completion.Status);
        var after=await recovered.FinishAsync(f.Key,completion);Assert.Equal(ReviewAttemptStatus.Succeeded,after.Completion.Status);
        Assert.Equal(0.01m,after.Completion.EstimatedCost);Assert.Equal(response,after.Completion.ResponseArtifact);
        if(fault!=ReviewCommitFault.BeforeRequest)Assert.Equal(before,after);
        Assert.Equal(1,await AttemptCount(f));
    }
    [Theory]
    [InlineData(ReviewCommitFault.BeforeRequest)]
    [InlineData(ReviewCommitFault.AfterResponse)]
    [InlineData(ReviewCommitFault.AfterResponseAndReconnectUnavailable)]
    public async Task ResultResolvesProjectionAndPreservesCommittedVersion(ReviewCommitFault fault)
    {
        var f=await Setup();var response=await Response(f);
        await using(var setup=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId))
        {
            var attempts=new SqlReviewAttemptStore(setup,Artifacts);await attempts.StartAsync(await Request(f,setup),f.Run.Results[0].RowVersion);
            await attempts.FinishAsync(f.Key,new(ReviewAttemptStatus.Succeeded,ResponseArtifact:response));
        }
        var projection=new ReviewResultProjection(1,new Classification("ok",["A"],new Dictionary<string,double>{{"A",1}},1,null,"無誤"),[],[new(f.Key,response)]);
        await using var proxy=await ReviewCommitFaultProxy.StartAsync(f.Cs,fault);
        await using var old=await new SqlReviewRunLeaseProvider(proxy.ConnectionString).AcquireAsync(f.Run.RunId);var store=new SqlReviewResultStore(old,Artifacts);
        var error=await Assert.ThrowsAsync<ReviewResultCommitUnknownException>(()=>store.ProjectAsync(f.Key.Job.ResultId,projection,f.Run.Results[0].RowVersion));
        Assert.Equal(f.Run.RunId,error.RunId);Assert.Equal(f.Key.Job.ResultId,error.ResultId);Assert.IsAssignableFrom<SqlException>(error.InnerException);
        Assert.True(old.LostToken.IsCancellationRequested);await CheckProxy(proxy,fault);
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>store.GetAsync(f.Key.Job.ResultId));
        await using var next=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);var recovered=new SqlReviewResultStore(next,Artifacts);
        var before=(await recovered.GetAsync(f.Key.Job.ResultId))!;
        Assert.Equal(fault!=ReviewCommitFault.BeforeRequest,before.Classification is not null);
        var after=await recovered.ProjectAsync(f.Key.Job.ResultId,projection,f.Run.Results[0].RowVersion);
        Assert.Equal("ok",after.Classification!.Status);Assert.Equal(ReviewPreparation.CanonicalJson(projection),ReviewPreparation.CanonicalJson(after.Projection));
        if(fault!=ReviewCommitFault.BeforeRequest)Assert.Equal(before.RowVersion,after.RowVersion);
        Assert.Equal(1,await AttemptCount(f));
    }
    private sealed class NoHttp : IReviewTransport
    {
        public int Calls;
        public Task<ReviewHttpExchange> SendAsync(ReviewStage stage,ReadOnlyMemory<byte> body,int timeoutSeconds,CancellationToken cancellationToken=default)
        { Calls++;throw new InvalidOperationException("UnexpectedHttp"); }
    }
    [Theory]
    [InlineData(false,ReviewCommitFault.BeforeRequest)]
    [InlineData(false,ReviewCommitFault.AfterResponse)]
    [InlineData(false,ReviewCommitFault.AfterResponseAndReconnectUnavailable)]
    [InlineData(true,ReviewCommitFault.BeforeRequest)]
    [InlineData(true,ReviewCommitFault.AfterResponse)]
    [InlineData(true,ReviewCommitFault.AfterResponseAndReconnectUnavailable)]
    public async Task RunStateCommitResolvesWithNewOwnerWithoutRepeatingCompletedRun(bool finish,ReviewCommitFault fault)
    {
        var cs=await ReviewRunDatabaseTests.ConnectionAsync();
        var run=await new SqlReviewRunStore(cs).SaveAsync(ReviewRunDatabaseTests.Snapshot(0),"test");
        ReviewRunState? original=null;
        if(finish)
        {
            await using var setup=await new SqlReviewRunLeaseProvider(cs).AcquireAsync(run.RunId);
            original=await new SqlReviewRunStateStore(setup).BeginAsync();
        }
        await using var proxy=await ReviewCommitFaultProxy.StartAsync(cs,fault);
        await using var old=await new SqlReviewRunLeaseProvider(proxy.ConnectionString).AcquireAsync(run.RunId);
        var store=new SqlReviewRunStateStore(old);
        var error=await Assert.ThrowsAsync<ReviewRunStateCommitUnknownException>(()=>finish
            ?store.FinishAsync(ReviewRunStatus.Completed):store.BeginAsync());
        Assert.Equal(run.RunId,error.RunId);Assert.IsAssignableFrom<SqlException>(error.InnerException);
        Assert.True(old.LostToken.IsCancellationRequested);await CheckProxy(proxy,fault);
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>store.GetAsync());
        await using var next=await new SqlReviewRunLeaseProvider(cs).AcquireAsync(run.RunId);
        var recovered=new SqlReviewRunStateStore(next);var observed=await recovered.GetAsync();
        var committed=fault!=ReviewCommitFault.BeforeRequest;
        Assert.Equal(finish?(committed?ReviewRunStatus.Completed:ReviewRunStatus.Running)
            :(committed?ReviewRunStatus.Running:ReviewRunStatus.Prepared),observed.Status);
        if(finish)Assert.Equal(original!.StartedAt,observed.StartedAt);
        else Assert.Equal(committed,observed.StartedAt is not null);
        Assert.Equal(finish&&committed,observed.FinishedAt is not null);
        var http=new NoHttp();
        var coordinator=new ReviewRunCoordinator(next,Artifacts,new SqlReviewAttemptStore(next,Artifacts),
            new SqlReviewResultStore(next,Artifacts),new ReviewAttemptEvaluator(Artifacts),http,new ReviewRunRequests(),recovered);
        Assert.Equal(ReviewRunStatus.Completed,(await coordinator.RunAsync(run,"test")).Status);
        var after=await recovered.GetAsync();Assert.NotNull(after.StartedAt);Assert.NotNull(after.FinishedAt);
        if(observed.StartedAt is not null)Assert.Equal(observed.StartedAt,after.StartedAt);
        if(observed.Status==ReviewRunStatus.Completed)Assert.Equal(observed,after);
        Assert.Equal(0,http.Calls);
        Assert.Equal(ReviewRunStatus.Completed,(await coordinator.RunAsync(run,"test")).Status);
        Assert.Equal(after,await recovered.GetAsync());Assert.Equal(0,http.Calls);
        output.WriteLine("run-state-recovery:"+JsonSerializer.Serialize(new{finish,Fault=fault.ToString(),Observed=observed.Status.ToString(),Final=after.Status.ToString(),http.Calls}));
    }

}
