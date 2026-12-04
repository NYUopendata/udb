using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewRunCoordinatorDatabaseTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"ulist-coordinator-"+Guid.NewGuid().ToString("N"));
    public ReviewRunCoordinatorDatabaseTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private ReviewArtifactStore Artifacts=>new(root);
    private sealed record Fixture(string Cs,StoredReviewRun Run,IReviewRunLease Lease);
    private async Task<Fixture> Setup(int count=2,int workers=2,string method="per-option",string text="短文")
    {
        var cs=await ReviewRunDatabaseTests.ConnectionAsync();var initial=ReviewRunDatabaseTests.Snapshot(count);
        var settings=ReviewPreparation.ParseSettings(initial.SettingsJson);
        var rules=new ReviewRules(1,Guid.NewGuid().ToString(),new Dictionary<string,string>{{"A","無誤"},{"D","錯字"},{"K","過長"}},new Dictionary<string,string>{{"A","無誤"},{"D","錯字"},{"K","過長"},{"REVIEW","複核"}});
        var snapshot=ReviewPreparation.Prepare(new(115,"first","all",["batch-1"],count),initial.Cases.Select(x=>x.Source with{CurrentText=text}),
            settings with{Remarks=settings.Remarks with{Method=method},Execution=settings.Execution with{ResponsesWorkers=workers}},rules);
        var run=await new SqlReviewRunStore(cs).SaveAsync(snapshot,"test");return new(cs,run,await new SqlReviewRunLeaseProvider(cs).AcquireAsync(run.RunId));
    }
    private sealed class Transport(Func<ReviewStage,JsonElement,CancellationToken,Task<ReviewHttpExchange>> send) : IReviewTransport
    {
        public int Calls,ActiveRemarks,PeakRemarks;
        public async Task<ReviewHttpExchange> SendAsync(ReviewStage stage,ReadOnlyMemory<byte> bytes,int timeoutSeconds,CancellationToken ct=default)
        {
            Interlocked.Increment(ref Calls);using var document=JsonDocument.Parse(bytes);
            if(stage==ReviewStage.Remarks)
            {
                var active=Interlocked.Increment(ref ActiveRemarks);lock(this)PeakRemarks=Math.Max(PeakRemarks,active);
            }
            try{return await send(stage,document.RootElement,ct);}
            finally{if(stage==ReviewStage.Remarks)Interlocked.Decrement(ref ActiveRemarks);}
        }
    }
    private static ReviewHttpExchange Response(byte[] body,int status=200)=>new(body,new(ReviewHttpOutcome.Received,12,status,CompletedAt:DateTimeOffset.UtcNow));
    private static ReviewHttpExchange Success(ReviewStage stage,JsonElement request,string selected="A")
    {
        if(stage==ReviewStage.Decision)
        {
            var question=request.GetProperty("questions")[0];var options=question.GetProperty("choices").EnumerateArray().Select(x=>x.GetProperty("value").GetString()!).ToArray();
            return Response(JsonSerializer.SerializeToUtf8Bytes(new{answers=new[]{new{name=question.GetProperty("name").GetString(),type="choice",choice=selected,confidence=.9,
                probabilities=options.Select(x=>new{value=x,probability=x==selected?1d:0d}).ToArray()}}}));
        }
        using var input=JsonDocument.Parse(request.GetProperty("input")[0].GetProperty("content").GetString()!);
        var text=JsonSerializer.Serialize(new{remark="專長內容明確",category_supported=true,needs_review=false,evidence=new[]{new{field="current_expertise",quote=input.RootElement.GetProperty("current_expertise").GetString()}}});
        return Response(JsonSerializer.SerializeToUtf8Bytes(new{status="completed",output=new[]{new{type="message",status="completed",content=new[]{new{type="output_text",text}}}}}));
    }
    private ReviewRunCoordinator Coordinator(Fixture f,Transport transport)=>new(f.Lease,Artifacts,new SqlReviewAttemptStore(f.Lease,Artifacts),
        new SqlReviewResultStore(f.Lease,Artifacts),new ReviewAttemptEvaluator(Artifacts),transport,new ReviewRunRequests(),new SqlReviewRunStateStore(f.Lease));
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task RunCompletesWithFrozenWorkerLimitAndCompletedResumeMakesNoHttp(int workers)
    {
        var f=await Setup(workers:workers);await using var lease=f.Lease;
        var entered=0;var both=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var transport=new Transport(async(stage,request,ct)=>
        {
            if(stage==ReviewStage.Remarks&&workers==2)
            {
                if(Interlocked.Increment(ref entered)==2)both.TrySetResult();
                await both.Task.WaitAsync(TimeSpan.FromSeconds(5),ct);
            }
            return Success(stage,request);
        });
        var coordinator=Coordinator(f,transport);var result=await coordinator.RunAsync(f.Run,"test");
        Assert.Equal(ReviewRunStatus.Completed,result.Status);Assert.Equal(2,result.Cases);Assert.Equal(2,result.CompletedCases);
        Assert.Equal(2,result.DecisionJobs);Assert.Equal(2,result.RemarkJobs);Assert.Equal(4,result.SuccessfulJobs);Assert.Equal(0,result.EvidenceRequiredJobs);
        Assert.Equal(workers,transport.PeakRemarks);Assert.Equal(4,transport.Calls);
        var summary=await new SqlReviewRunSummary(f.Cs).ReadAsync(f.Run);
        Assert.Equal("Completed",summary.Status);Assert.Equal(2,summary.CompletedCases);Assert.Equal(2,summary.RemarkJobs);
        Assert.Equal(4,summary.SuccessfulJobs);Assert.Equal(4,summary.Attempts);Assert.Equal(4,summary.UnknownCostAttempts);Assert.Empty(summary.KnownCosts);
        var state=await new SqlReviewRunStateStore(lease).GetAsync();Assert.NotNull(state.StartedAt);Assert.NotNull(state.FinishedAt);
        Assert.Equal("Completed",(await new SqlReviewRunStore(f.Cs).FindByKeyAsync(f.Run.Snapshot.RunKey))!.Status);
        var replay=await coordinator.RunAsync(f.Run,"test");Assert.Equal(result,replay);Assert.Equal(4,transport.Calls);Assert.Equal(state,await new SqlReviewRunStateStore(lease).GetAsync());
    }
    [Fact]
    public async Task EmptyRunCompletesWithoutHttp()
    {
        var f=await Setup(0);await using var lease=f.Lease;var transport=new Transport((_,_,_)=>throw new InvalidOperationException());
        var result=await Coordinator(f,transport).RunAsync(f.Run,"test");Assert.Equal(ReviewRunStatus.Completed,result.Status);Assert.Equal(0,result.Cases);Assert.Equal(0,transport.Calls);
    }
    [Theory]
    [InlineData("invalid")]
    [InlineData("refusal")]
    [InlineData("unknown")]
    public async Task UnsuccessfulDecisionProducesPartialRunWithoutRemark(string variant)
    {
        var f=await Setup(1);await using var lease=f.Lease;
        var transport=new Transport((_,request,_)=>Task.FromResult(variant=="unknown"?new ReviewHttpExchange([],new(ReviewHttpOutcome.Unknown,12,ErrorCode:"Timeout")):
            Response(variant=="refusal"?JsonSerializer.SerializeToUtf8Bytes(new{answers=new[]{new{name=request.GetProperty("questions")[0].GetProperty("name").GetString(),type="refusal"}}}):[123,125])));
        var result=await Coordinator(f,transport).RunAsync(f.Run,"test");Assert.Equal(ReviewRunStatus.Partial,result.Status);Assert.Equal(0,result.CompletedCases);
        Assert.Equal(0,result.RemarkJobs);Assert.Equal(variant=="unknown"?1:0,result.EvidenceRequiredJobs);Assert.Equal(1,transport.Calls);
        Assert.Equal(ReviewRunStatus.Partial,(await new SqlReviewRunStateStore(lease).GetAsync()).Status);
    }
    [Fact]
    public async Task SingleWithMultipleCategoriesIsPartialAndMakesNoRemarkHttp()
    {
        var f=await Setup(1,method:"single",text:new string('文',36));await using var lease=f.Lease;
        var transport=new Transport((stage,request,_)=>Task.FromResult(Success(stage,request,"D")));
        var result=await Coordinator(f,transport).RunAsync(f.Run,"test");Assert.Equal(ReviewRunStatus.Partial,result.Status);Assert.Equal(1,transport.Calls);Assert.Equal(0,result.RemarkJobs);
    }
    [Fact]
    public async Task FatalDecisionStopsRemainingCasesAndPersistsFailedRun()
    {
        var f=await Setup();await using var lease=f.Lease;var transport=new Transport((_,_,_)=>Task.FromResult(Response([123,125],401)));
        var result=await Coordinator(f,transport).RunAsync(f.Run,"test");Assert.Equal(ReviewRunStatus.Failed,result.Status);Assert.Equal(1,transport.Calls);
        Assert.Equal(ReviewRunStatus.Failed,(await new SqlReviewRunStateStore(lease).GetAsync()).Status);
        Assert.Null(await new SqlReviewAttemptStore(lease,Artifacts).GetAsync(new(new(f.Run.Results[1].ResultId,ReviewStage.Decision,""),1)));
    }
    [Fact]
    public async Task FatalRemarkWaitsForAlreadyFlyingSiblingBeforeFinishingRun()
    {
        var f=await Setup();await using var lease=f.Lease;
        var both=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var entered=0;
        var transport=new Transport(async(stage,request,_)=>
        {
            if(stage==ReviewStage.Decision)return Success(stage,request);
            var n=Interlocked.Increment(ref entered);if(n==2)both.TrySetResult();await both.Task;
            if(n==1)return Response([123,125],403);await release.Task;return Success(stage,request);
        });
        var task=Coordinator(f,transport).RunAsync(f.Run,"test");
        try
        {
            await both.Task.WaitAsync(TimeSpan.FromSeconds(5));await Task.Delay(100);
            Assert.False(task.IsCompleted);Assert.Equal(ReviewRunStatus.Running,(await new SqlReviewRunStateStore(lease).GetAsync()).Status);
        }
        finally{release.TrySetResult();}
        var result=await task;Assert.Equal(ReviewRunStatus.Failed,result.Status);Assert.Equal(1,result.CompletedCases);Assert.Equal(4,transport.Calls);
    }
    [Fact]
    public async Task CancellationDrainsReceivedEvidenceBeforePersistingCancelled()
    {
        var f=await Setup(1);await using var lease=f.Lease;using var ct=new CancellationTokenSource();var entered=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var transport=new Transport(async(stage,request,token)=>
        {
            if(stage==ReviewStage.Decision)return Success(stage,request);entered.SetResult();
            try{await Task.Delay(Timeout.InfiniteTimeSpan,token);}catch(OperationCanceledException){ }
            return new([],new(ReviewHttpOutcome.Unknown,12,ErrorCode:"Cancelled",CompletedAt:DateTimeOffset.UtcNow));
        });
        var task=Coordinator(f,transport).RunAsync(f.Run,"test",ct:ct.Token);await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));ct.Cancel();
        var result=await task;Assert.Equal(ReviewRunStatus.Cancelled,result.Status);Assert.Equal(1,result.EvidenceRequiredJobs);
        Assert.Equal(ReviewRunStatus.Cancelled,(await new SqlReviewRunStateStore(lease).GetAsync()).Status);
        var attempt=await new SqlReviewAttemptStore(lease,Artifacts).GetAsync(new(new(f.Run.Results[0].ResultId,ReviewStage.Remarks,"A"),1));
        Assert.Equal(ReviewAttemptStatus.Unknown,attempt!.Completion.Status);Assert.NotNull(attempt.Completion.ResponseArtifact);
    }
    [Fact]
    public async Task LostLeaseCannotPublishFinalRunStatus()
    {
        var f=await Setup(1);await using var lease=f.Lease;
        var transport=new Transport(async(stage,request,_)=>{await lease.DisposeAsync();return Success(stage,request);});
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>Coordinator(f,transport).RunAsync(f.Run,"test"));
        Assert.Equal("Running",(await new SqlReviewRunStore(f.Cs).FindByKeyAsync(f.Run.Snapshot.RunKey))!.Status);
    }
    [Fact]
    public async Task PartialResumeRequiresExactUnknownConfirmationAndPreservesSuccessfulJobs()
    {
        var f=await Setup(1);await using var lease=f.Lease;var unknown=true;
        var transport=new Transport((stage,request,_)=>Task.FromResult(stage==ReviewStage.Remarks&&unknown
            ?new ReviewHttpExchange([],new(ReviewHttpOutcome.Unknown,12,ErrorCode:"Timeout",CompletedAt:DateTimeOffset.UtcNow))
            :Success(stage,request)));
        var coordinator=Coordinator(f,transport);var first=await coordinator.RunAsync(f.Run,"test");
        Assert.Equal(ReviewRunStatus.Partial,first.Status);Assert.Equal(2,transport.Calls);
        var started=(await new SqlReviewRunStateStore(lease).GetAsync()).StartedAt;
        unknown=false;
        var unchanged=await coordinator.RunAsync(f.Run,"test");Assert.Equal(first,unchanged);Assert.Equal(2,transport.Calls);
        var key=new ReviewAttemptKey(new(f.Run.Results[0].ResultId,ReviewStage.Remarks,"A"),1);
        var finished=await coordinator.RunAsync(f.Run,"test",unknownRetries:[new(key,"人工確認未知結果後重試",true)]);
        Assert.Equal(ReviewRunStatus.Completed,finished.Status);Assert.Equal(3,transport.Calls);Assert.Equal(0,finished.EvidenceRequiredJobs);
        Assert.Equal(started,(await new SqlReviewRunStateStore(lease).GetAsync()).StartedAt);
        var store=new SqlReviewAttemptStore(lease,Artifacts);
        Assert.Equal(ReviewAttemptStatus.Unknown,(await store.GetAsync(key))!.Completion.Status);
        Assert.Equal(ReviewAttemptStatus.Succeeded,(await store.GetAsync(key with{Number=2}))!.Completion.Status);
        Assert.Null(await store.GetAsync(new(new(key.Job.ResultId,ReviewStage.Decision,""),2)));
    }
    [Fact]
    public async Task InvalidUnknownConfirmationLeavesPreparedRunUntouched()
    {
        var f=await Setup(1);await using var lease=f.Lease;
        var transport=new Transport((_,_,_)=>throw new InvalidOperationException());
        await Assert.ThrowsAsync<ReviewAttemptConflictException>(()=>Coordinator(f,transport).RunAsync(f.Run,"test",
            unknownRetries:[new(new(new(f.Run.Results[0].ResultId,ReviewStage.Decision,""),1),"",false)]));
        Assert.Equal(0,transport.Calls);Assert.Equal(ReviewRunStatus.Prepared,(await new SqlReviewRunStateStore(lease).GetAsync()).Status);
    }
    [Fact]
    public async Task LifecycleRejectsUnprovenCompletionAndPreservesFirstStartOnResume()
    {
        var f=await Setup(1);await using var lease=f.Lease;var store=new SqlReviewRunStateStore(lease);
        Assert.Equal(ReviewRunStatus.Prepared,(await store.GetAsync()).Status);var started=await store.BeginAsync();
        await Assert.ThrowsAsync<ReviewAttemptConflictException>(()=>store.FinishAsync(ReviewRunStatus.Completed));Assert.Equal(started,await store.GetAsync());
        var partial=await store.FinishAsync(ReviewRunStatus.Partial);Assert.NotNull(partial.FinishedAt);
        var resumed=await store.BeginAsync();Assert.Equal(started.StartedAt,resumed.StartedAt);Assert.Null(resumed.FinishedAt);
        await store.FinishAsync(ReviewRunStatus.Cancelled);Assert.Equal(ReviewRunStatus.Cancelled,(await store.GetAsync()).Status);
    }
}
