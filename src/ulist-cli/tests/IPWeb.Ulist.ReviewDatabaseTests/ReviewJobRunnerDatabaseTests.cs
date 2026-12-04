using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewJobRunnerDatabaseTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"ulist-job-"+Guid.NewGuid().ToString("N"));
    public ReviewJobRunnerDatabaseTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private ReviewArtifactStore Artifacts=>new(root);
    private sealed class Transport(Func<int,ReviewHttpExchange> send) : IReviewTransport
    {
        public List<DateTimeOffset> Sent {get;}=[];
        public Task<ReviewHttpExchange> SendAsync(ReviewStage stage,ReadOnlyMemory<byte> body,int timeoutSeconds,CancellationToken ct=default)
        {ct.ThrowIfCancellationRequested();Sent.Add(DateTimeOffset.UtcNow);return Task.FromResult(send(Sent.Count));}
    }
    private sealed record Fixture(string Cs,StoredReviewRun Run,IReviewRunLease Lease,ReviewJob Job,byte[] Body,byte[] Success);
    private async Task<Fixture> Setup(int max=3,int count=1)
    {
        var cs=await ReviewRunDatabaseTests.ConnectionAsync();var initial=ReviewRunDatabaseTests.Snapshot(count);
        var settings=ReviewPreparation.ParseSettings(initial.SettingsJson);
        var snapshot=ReviewPreparation.Prepare(new(115,"first","all",["batch-1"],count),initial.Cases.Select(x=>x.Source with{CurrentText="短文"}),
            settings with{Execution=settings.Execution with{MaxAttempts=max}},JsonSerializer.Deserialize<ReviewRules>(initial.RulesJson,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase})!);
        var run=await new SqlReviewRunStore(cs).SaveAsync(snapshot,"test");var lease=await new SqlReviewRunLeaseProvider(cs).AcquireAsync(run.RunId);
        var item=snapshot.Cases[0];var body=ReviewRequestBuilder.Decision(snapshot,item.CaseId);
        var success=JsonSerializer.SerializeToUtf8Bytes(new{answers=new[]{new{name=item.CaseId,type="choice",choice="A",confidence=.9,probabilities=new[]{new{value="A",probability=.9},new{value="REVIEW",probability=.1}}}}});
        return new(cs,run,lease,new(run.Results[0].ResultId,ReviewStage.Decision,""),body,success);
    }
    private ReviewJobRunner Runner(Fixture f,IReviewRunLease lease,IReviewTransport transport,ReviewDispatchControl? control=null)
    {
        var attempts=new SqlReviewAttemptStore(lease,Artifacts);var results=new SqlReviewResultStore(lease,Artifacts);var evaluator=new ReviewAttemptEvaluator(Artifacts);
        return new(lease,Artifacts,attempts,results,new(lease,Artifacts,attempts,results,evaluator,transport,control),new(lease,Artifacts,attempts,results,evaluator));
    }
    private static ReviewHttpExchange Received(byte[] body,int status=200,string? retry=null)=>new(body,new(ReviewHttpOutcome.Received,12,status,RetryAfter:retry,CompletedAt:DateTimeOffset.UtcNow));
    private sealed class ConcurrentTransport(Func<ReadOnlyMemory<byte>,Task<ReviewHttpExchange>> send) : IReviewTransport
    {
        public int Calls;
        public Task<ReviewHttpExchange> SendAsync(ReviewStage stage,ReadOnlyMemory<byte> body,int timeoutSeconds,CancellationToken ct=default)
        {Interlocked.Increment(ref Calls);return send(body);}
    }
    private sealed class StopAfterStart(SqlReviewAttemptStore inner,ReviewDispatchControl control) : IReviewAttemptStore
    {
        public async Task<ReviewAttemptStart> StartAsync(ReviewArtifactRef request,byte[] version,CancellationToken ct=default)
        {var started=await inner.StartAsync(request,version,ct);control.Stop();return started;}
        public Task<StoredReviewAttempt> FinishAsync(ReviewAttemptKey key,ReviewAttemptCompletion completion,CancellationToken ct=default)=>inner.FinishAsync(key,completion,ct);
        public Task<StoredReviewAttempt?> GetAsync(ReviewAttemptKey key,CancellationToken ct=default)=>inner.GetAsync(key,ct);
    }
    [Fact]
    public async Task StopAfterStartedPersistsNotSentWithoutCallingTransport()
    {
        var f=await Setup();await using var lease=f.Lease;using var control=new ReviewDispatchControl();
        var attempts=new SqlReviewAttemptStore(lease,Artifacts);var key=new ReviewAttemptKey(f.Job,1);
        var request=await Artifacts.WriteJsonAsync("before-stop",new ReviewRequestReceipt(1,f.Run.RunId,lease.OwnerId,key,f.Run.Snapshot.Cases[0].InputHash,"test",f.Body));
        var transport=new Transport(_=>throw new InvalidOperationException("must not send"));
        var executor=new ReviewAttemptExecutor(lease,Artifacts,new StopAfterStart(attempts,control),new SqlReviewResultStore(lease,Artifacts),new ReviewAttemptEvaluator(Artifacts),transport,control);
        var executed=await executor.ExecuteAsync(f.Run,request);
        Assert.Empty(transport.Sent);Assert.True(executed.Evaluation!.Assessment.StopDispatch);
        Assert.Equal(ReviewAttemptStatus.RetryableFailure,executed.Evaluation.Completion.Status);
        Assert.Equal("DispatchStopped",executed.Evaluation.Completion.ErrorCode);
        var receipt=await Artifacts.ReadJsonAsync<ReviewResponseReceipt>(executed.Evaluation.Completion.ResponseArtifact!);
        Assert.Equal(ReviewHttpOutcome.NotSent,receipt.Http!.Outcome);Assert.Empty(receipt.Body);
        Assert.Equal(executed.Evaluation.Completion,(await attempts.GetAsync(key))!.Completion);
    }
    [Fact]
    public async Task FatalClosesDispatchButAllowsInFlightResponseToFinish()
    {
        var f=await Setup(count:2);await using var lease=f.Lease;using var control=new ReviewDispatchControl();
        var other=f.Run.Snapshot.Cases[1];var otherJob=new ReviewJob(f.Run.Results[1].ResultId,ReviewStage.Decision,"");
        var otherBody=ReviewRequestBuilder.Decision(f.Run.Snapshot,other.CaseId);
        var started=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var transport=new ConcurrentTransport(async body=>
        {
            if(body.Span.SequenceEqual(f.Body))return Received([123,125],401);
            started.SetResult();await release.Task;
            return Received(JsonSerializer.SerializeToUtf8Bytes(new{answers=new[]{new{name=other.CaseId,type="choice",choice="A",confidence=.9,probabilities=new[]{new{value="A",probability=.9},new{value="REVIEW",probability=.1}}}}}));
        });
        var runner=Runner(f,lease,transport,control);
        var inFlight=runner.RunAsync(f.Run,otherJob,otherBody,"test");
        try
        {
            await started.Task.WaitAsync(TimeSpan.FromSeconds(5));
            var fatal=await runner.RunAsync(f.Run,f.Job,f.Body,"test");
            Assert.True(fatal.StopDispatch);Assert.True(control.IsStopped);Assert.False(inFlight.IsCompleted);
        }
        finally{release.TrySetResult();}
        var finished=await inFlight;Assert.Equal(ReviewAttemptStatus.Succeeded,finished.Attempt!.Completion.Status);
        var remarkJob=new ReviewJob(otherJob.ResultId,ReviewStage.Remarks,"A");
        var remarkBody=ReviewRequestBuilder.Remark(f.Run.Snapshot,other.CaseId,finished.Result.Classification!,"A");
        await Assert.ThrowsAsync<ReviewDispatchStoppedException>(()=>runner.RunAsync(f.Run,remarkJob,remarkBody,"test"));
        Assert.Equal(2,transport.Calls);Assert.Null(await new SqlReviewAttemptStore(lease,Artifacts).GetAsync(new(remarkJob,1)));
    }
    [Fact]
    public async Task FatalInterruptsAnotherJobsRetryWaitWithoutSecondAttempt()
    {
        var f=await Setup(count:2);await using var lease=f.Lease;using var control=new ReviewDispatchControl();
        var transport=new ConcurrentTransport(body=>Task.FromResult(body.Span.SequenceEqual(f.Body)?Received([123,125],429,"3600"):Received([123,125],403)));
        var runner=Runner(f,lease,transport,control);var waiting=runner.RunAsync(f.Run,f.Job,f.Body,"test");
        var attempts=new SqlReviewAttemptStore(lease,Artifacts);var deadline=DateTimeOffset.UtcNow.AddSeconds(5);
        while((await attempts.GetAsync(new(f.Job,1)))?.Completion.Status!=ReviewAttemptStatus.RetryableFailure)
        {
            Assert.True(DateTimeOffset.UtcNow<deadline);await Task.Delay(10);
        }
        var other=f.Run.Snapshot.Cases[1];var otherJob=new ReviewJob(f.Run.Results[1].ResultId,ReviewStage.Decision,"");
        var fatal=await runner.RunAsync(f.Run,otherJob,ReviewRequestBuilder.Decision(f.Run.Snapshot,other.CaseId),"test");
        Assert.True(fatal.StopDispatch);
        await Assert.ThrowsAsync<ReviewDispatchStoppedException>(()=>waiting.WaitAsync(TimeSpan.FromSeconds(2)));
        Assert.Equal(2,transport.Calls);Assert.Null(await attempts.GetAsync(new(f.Job,2)));
    }
    [Fact]
    public async Task RetryWaitsUntilProviderDeadlineAndSuccessfulResumeAddsNoHttp()
    {
        var f=await Setup();await using var lease=f.Lease;DateTimeOffset deadline=default;
        var transport=new Transport(n=>{var reply=Received(n==1?[123,125]:f.Success,n==1?429:200,n==1?"1":null);if(n==1)deadline=reply.Metadata.CompletedAt!.Value.AddSeconds(1);return reply;});
        var runner=Runner(f,lease,transport);var result=await runner.RunAsync(f.Run,f.Job,f.Body,"test");
        Assert.Equal(ReviewAttemptStatus.Succeeded,result.Attempt!.Completion.Status);Assert.Equal(2,transport.Sent.Count);Assert.True(transport.Sent[1]>=deadline);
        Assert.Equal(2,result.Attempt.Start.Key.Number);Assert.False(result.StopDispatch);Assert.False(result.EvidenceRequired);
        var again=await runner.RunAsync(f.Run,f.Job,f.Body,"test");Assert.Equal(result.Result.RowVersion,again.Result.RowVersion);Assert.Equal(2,transport.Sent.Count);
    }
    [Fact]
    public async Task RetryLimitComesFromFrozenRunAndCannotResetOnResume()
    {
        var f=await Setup(2);await using var lease=f.Lease;var transport=new Transport(_=>Received([123,125],503,"0"));
        var runner=Runner(f,lease,transport);var result=await runner.RunAsync(f.Run,f.Job,f.Body,"test");
        Assert.Equal(ReviewAttemptStatus.RetryableFailure,result.Attempt!.Completion.Status);Assert.Equal(2,result.Attempt.Start.Key.Number);
        Assert.Equal(2,transport.Sent.Count);await runner.RunAsync(f.Run,f.Job,f.Body,"test");Assert.Equal(2,transport.Sent.Count);
        Assert.Null(await new SqlReviewAttemptStore(lease,Artifacts).GetAsync(new(f.Job,3)));
    }
    [Theory]
    [InlineData("401",true)]
    [InlineData("403",true)]
    [InlineData("quota",true)]
    [InlineData("refusal",false)]
    [InlineData("invalid",false)]
    public async Task FatalRefusalAndInvalidAnswerNeverRetry(string variant,bool stop)
    {
        var f=await Setup();await using var lease=f.Lease;
        var body=variant=="quota"?JsonSerializer.SerializeToUtf8Bytes(new{error=new{code="insufficient_quota"}})
            :variant=="refusal"?JsonSerializer.SerializeToUtf8Bytes(new{answers=new[]{new{name=f.Run.Snapshot.Cases[0].CaseId,type="refusal"}}}):new byte[]{123,125};
        var transport=new Transport(_=>Received(body,variant switch{"401"=>401,"403"=>403,"quota"=>429,_=>200},"0"));
        var runner=Runner(f,lease,transport);var result=await runner.RunAsync(f.Run,f.Job,f.Body,"test");
        Assert.Equal(stop,result.StopDispatch);Assert.Single(transport.Sent);
        await runner.RunAsync(f.Run,f.Job,f.Body,"test");Assert.Single(transport.Sent);
    }
    [Fact]
    public async Task ExplicitUnknownRetryAuthorizesOnlyTheNamedAttempt()
    {
        var f=await Setup();await using var lease=f.Lease;
        var transport=new Transport(_=>new([],new(ReviewHttpOutcome.Unknown,12,ErrorCode:"Timeout",CompletedAt:DateTimeOffset.UtcNow)));
        var runner=Runner(f,lease,transport);var first=await runner.RunAsync(f.Run,f.Job,f.Body,"test");
        Assert.True(first.EvidenceRequired);Assert.Single(transport.Sent);
        await runner.RunAsync(f.Run,f.Job,f.Body,"test");Assert.Single(transport.Sent);
        var confirmation=new ReviewUnknownRetry(new(f.Job,1),"已核對仍未知",true);
        var retried=await runner.RunAsync(f.Run,f.Job,f.Body,"test",unknownRetry:confirmation);
        Assert.True(retried.EvidenceRequired);Assert.Equal(2,transport.Sent.Count);Assert.Equal(2,retried.Attempt!.Start.Key.Number);
        var receipt=await Artifacts.ReadJsonAsync<ReviewRequestReceipt>(retried.Attempt.Start.RequestArtifact!);
        Assert.Equal(confirmation.Reason,receipt.UnknownRetryReason);Assert.True(receipt.AcknowledgePossibleDuplicateCost);
        await runner.RunAsync(f.Run,f.Job,f.Body,"test",unknownRetry:confirmation);Assert.Equal(2,transport.Sent.Count);
    }
    [Fact]
    public async Task CancellationDuringDelayRegistersNoNextAttemptAndNewOwnerUsesOriginalDeadline()
    {
        var f=await Setup();await using var original=f.Lease;using var cancellation=new CancellationTokenSource();DateTimeOffset deadline=default;
        var transport=new Transport(_=>{var reply=Received([123,125],429,"1");deadline=reply.Metadata.CompletedAt!.Value.AddSeconds(1);cancellation.CancelAfter(200);return reply;});
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>Runner(f,f.Lease,transport).RunAsync(f.Run,f.Job,f.Body,"test",ct:cancellation.Token));
        Assert.Single(transport.Sent);Assert.Null(await new SqlReviewAttemptStore(f.Lease,Artifacts).GetAsync(new(f.Job,2)));
        await f.Lease.DisposeAsync();await using var next=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var successful=new Transport(_=>Received(f.Success));
        var resumed=await Runner(f,next,successful).RunAsync(f.Run,f.Job,f.Body,"test");
        Assert.Equal(ReviewAttemptStatus.Succeeded,resumed.Attempt!.Completion.Status);Assert.True(Assert.Single(successful.Sent)>=deadline);
    }
    [Fact]
    public async Task SavedSuccessIsReconciledBeforeAnyNewDispatch()
    {
        var f=await Setup();var key=new ReviewAttemptKey(f.Job,1);var item=f.Run.Snapshot.Cases[0];
        var reference=await Artifacts.WriteJsonAsync("saved-request",new ReviewRequestReceipt(1,f.Run.RunId,f.Lease.OwnerId,key,item.InputHash,"test",f.Body));
        var started=await new SqlReviewAttemptStore(f.Lease,Artifacts).StartAsync(reference,f.Run.Results[0].RowVersion);
        var reply=Received(f.Success);
        await Artifacts.WriteJsonAsync($"{f.Run.RunId:N}/{reference.Sha256}/response.json",new ReviewResponseReceipt(1,f.Run.RunId,key,started.Attempt!.RequestHash,reply.Body,reply.Metadata));
        await f.Lease.DisposeAsync();await using var next=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var transport=new Transport(_=>throw new InvalidOperationException("must not dispatch"));
        var result=await Runner(f,next,transport).RunAsync(f.Run,f.Job,f.Body,"test");
        Assert.Equal(ReviewAttemptStatus.Succeeded,result.Attempt!.Completion.Status);Assert.Empty(transport.Sent);
    }
    [Theory]
    [InlineData(false,"已核對仍未知")]
    [InlineData(true," ")]
    public async Task IncompleteUnknownConfirmationCreatesNoNextAttempt(bool acknowledge,string reason)
    {
        var f=await Setup();await using var lease=f.Lease;
        var transport=new Transport(_=>new([],new(ReviewHttpOutcome.Unknown,12,ErrorCode:"Timeout",CompletedAt:DateTimeOffset.UtcNow)));
        var runner=Runner(f,lease,transport);await runner.RunAsync(f.Run,f.Job,f.Body,"test");
        var error=await Assert.ThrowsAsync<ReviewAttemptConflictException>(()=>runner.RunAsync(f.Run,f.Job,f.Body,"test",unknownRetry:new(new(f.Job,1),reason,acknowledge)));
        Assert.Equal("ExpertiseReview.UnknownRetryConfirmationRequired",error.Message);Assert.Single(transport.Sent);
        Assert.Null(await new SqlReviewAttemptStore(lease,Artifacts).GetAsync(new(f.Job,2)));
    }
    [Fact]
    public async Task SelectedRemarkJobCompletesAndResumesWithoutAnotherHttp()
    {
        var f=await Setup();await using var lease=f.Lease;
        var decisionTransport=new Transport(_=>Received(f.Success));
        var decision=await Runner(f,lease,decisionTransport).RunAsync(f.Run,f.Job,f.Body,"test");
        var job=new ReviewJob(f.Job.ResultId,ReviewStage.Remarks,"A");
        var request=ReviewRequestBuilder.Remark(f.Run.Snapshot,f.Run.Snapshot.Cases[0].CaseId,decision.Result.Classification!,"A");
        var text=JsonSerializer.Serialize(new{remark="短文內容明確",category_supported=true,needs_review=false,evidence=new[]{new{field="current_expertise",quote="短文"}}});
        var response=JsonSerializer.SerializeToUtf8Bytes(new{status="completed",output=new[]{new{type="message",status="completed",content=new[]{new{type="output_text",text}}}}});
        var transport=new Transport(_=>Received(response));var runner=Runner(f,lease,transport);
        var result=await runner.RunAsync(f.Run,job,request,"test");
        Assert.Equal("ok",result.Result.RemarkAggregate!.Status);Assert.Equal("短文內容明確",Assert.Single(result.Result.Projection.Remarks).Result.Note);
        var replay=await runner.RunAsync(f.Run,job,request,"test");Assert.Single(transport.Sent);Assert.Equal(result.Result.RowVersion,replay.Result.RowVersion);
    }
}
