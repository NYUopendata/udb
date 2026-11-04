using System.Collections.ObjectModel;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class ReviewAttemptExecutorTests
{
    private sealed class Harness : IReviewRunLease,IReviewArtifactStore,IReviewAttemptStore,IReviewResultStore,IReviewAttemptEvaluator,IReviewTransport
    {
        public List<string> Calls {get;}=[];
        public Guid RunId {get;}=Guid.NewGuid();public Guid OwnerId {get;}=Guid.NewGuid();
        public CancellationTokenSource Lost {get;}=new();public CancellationToken LostToken=>Lost.Token;
        public ReviewLeaseLossReason LossReason=>Lost.IsCancellationRequested?ReviewLeaseLossReason.ProbeFailed:ReviewLeaseLossReason.None;
        public string? Fault {get;set;} public Action? OnSend {get;set;}
        public ReviewAttemptStartDisposition Disposition {get;set;}=ReviewAttemptStartDisposition.Created;
        public ReviewAttemptCompletion? Finished {get;private set;} public ReviewResponseReceipt? Saved {get;private set;}
        public ReviewResultProjection? Projected {get;private set;}
        public ReviewAttemptKey Key {get;}=new(new(10,ReviewStage.Decision,""),1);
        public ReviewArtifactRef RequestRef {get;}=new("request",new string('a',64));
        public StoredReviewRun Run=>new(RunId,"Prepared",new("run","input","rules","settings","{}","{}",
            ReviewPreparation.CanonicalJson(new ReviewSettings(1,new("choice","model"),new("per-option","remark"),new())),new ReadOnlyCollection<FrozenReviewCase>([])),[new(10,1,"pending","pending",new byte[8])]);
        public ReviewRequestReceipt Request=>new(1,RunId,OwnerId,Key,new string('b',64),"test",[123,125]);
        public ReviewAttemptExecutor Executor=>new(this,this,this,this,this,this);
        public Task CheckAsync(CancellationToken ct=default)
        {
            Calls.Add("check");ct.ThrowIfCancellationRequested();
            if(Fault=="lease"){Lost.Cancel();throw new ReviewRunLeaseLostException();}return Task.CompletedTask;
        }
        public ValueTask DisposeAsync(){Lost.Dispose();return ValueTask.CompletedTask;}
        public Task<T> ReadJsonAsync<T>(ReviewArtifactRef reference,CancellationToken ct=default) where T:class
        {Calls.Add("read");ct.ThrowIfCancellationRequested();return Task.FromResult((Request as T)!);}
        public Task<ReviewArtifactRef?> FindAsync(string relativePath,CancellationToken ct=default)=>throw new NotSupportedException();
        public Task<ReviewArtifactRef> WriteJsonAsync<T>(string path,T value,CancellationToken ct=default)
        {
            Calls.Add("write");Assert.False(ct.IsCancellationRequested);
            if(Fault=="write")throw new IOException("private path must not escape");
            Saved=(value as ReviewResponseReceipt)!;return Task.FromResult(new ReviewArtifactRef(path,new string('c',64)));
        }
        public void ValidateRequest(StoredReviewRun run,ReviewRequestReceipt request,ReviewResultState? state=null)
        {Calls.Add("validate");if(Fault=="validate")throw new ReviewAttemptConflictException("AttemptEvidenceMismatch");}
        public Task<ReviewAttemptStart> StartAsync(ReviewArtifactRef request,byte[] version,CancellationToken ct=default)
        {
            Calls.Add("start");ct.ThrowIfCancellationRequested();
            if(Fault=="start")throw new ReviewAttemptCommitUnknownException(RunId,Key,new IOException());
            return Task.FromResult(new ReviewAttemptStart(Disposition,new(1,Key,"Started","hash",request,DateTimeOffset.UtcNow)));
        }
        public Task<ReviewHttpExchange> SendAsync(ReviewStage stage,ReadOnlyMemory<byte> body,int timeoutSeconds,CancellationToken ct=default)
        {
            Calls.Add("send");Assert.False(ct.IsCancellationRequested);OnSend?.Invoke();
            if(Fault=="transport")throw new IOException("private endpoint");
            return Task.FromResult(new ReviewHttpExchange([123,125],new(ReviewHttpOutcome.Received,12,200,CompletedAt:DateTimeOffset.UtcNow)));
        }
        public Task<ReviewEvaluatedAttempt> EvaluateAsync(StoredReviewRun run,StoredReviewAttemptStart started,ReviewArtifactRef response,ReviewResultState? state=null,CancellationToken ct=default)
        {
            Calls.Add("evaluate");Assert.NotNull(Saved);Assert.False(ct.IsCancellationRequested);
            if(Fault=="evaluate")throw new InvalidDataException("bad artifact");
            var status=Fault=="invalid"?ReviewAttemptStatus.InvalidResponse:ReviewAttemptStatus.Succeeded;
            return Task.FromResult(new ReviewEvaluatedAttempt(new(status,12,200,ResponseArtifact:response),new(null,false,null,null,null,null,null,null,"UsageMissing"),
                status==ReviewAttemptStatus.Succeeded?new Classification("ok",["A"],new Dictionary<string,double>(),null,null,""):null,null));
        }
        public Task<StoredReviewAttempt> FinishAsync(ReviewAttemptKey key,ReviewAttemptCompletion completion,CancellationToken ct=default)
        {
            Calls.Add("finish");Assert.False(ct.IsCancellationRequested);Finished=completion;
            if(Fault=="finish")throw new ReviewAttemptCommitUnknownException(RunId,key,new IOException());
            return Task.FromResult(new StoredReviewAttempt(new(1,key,"Started","hash",RequestRef,DateTimeOffset.UtcNow),completion,DateTimeOffset.UtcNow));
        }
        Task<StoredReviewAttempt?> IReviewAttemptStore.GetAsync(ReviewAttemptKey key,CancellationToken ct)=>throw new NotSupportedException();
        public Task<ReviewResultState?> GetAsync(long id,CancellationToken ct=default)
        {Calls.Add("result");return Task.FromResult<ReviewResultState?>(new(id,new(1,null,[],[]),null,null,true,new byte[8]));}
        public Task<ReviewResultState> ProjectAsync(long id,ReviewResultProjection projection,byte[] version,CancellationToken ct=default)
        {
            Calls.Add("project");Assert.Equal(ReviewAttemptStatus.Succeeded,Finished!.Status);
            if(Fault=="project")throw new ReviewAttemptConflictException("ResultVersionConflict");
            Projected=projection;return Task.FromResult(new ReviewResultState(id,projection,projection.Model,null,false,version));
        }
    }
    [Fact]
    public async Task ExecutesInEvidenceOrderAndProjectsOnlyAfterFinish()
    {
        await using var h=new Harness();var outcome=await h.Executor.ExecuteAsync(h.Run,h.RequestRef);
        Assert.Equal(new[]{"read","result","validate","start","check","send","write","evaluate","finish","project"},h.Calls);
        Assert.Equal(ReviewAttemptStartDisposition.Created,outcome.Disposition);
        Assert.Equal(h.Key,h.Saved!.Attempt);Assert.Equal(h.RunId,h.Saved.RunId);
        Assert.Equal(h.Finished!.ResponseArtifact,Assert.Single(h.Projected!.Sources).ResponseArtifact);
    }
    [Theory]
    [InlineData(ReviewAttemptStartDisposition.AlreadyRecorded)]
    [InlineData(ReviewAttemptStartDisposition.JobComplete)]
    public async Task ExistingAttemptNeverSendsAgain(ReviewAttemptStartDisposition disposition)
    {
        await using var h=new Harness{Disposition=disposition};var result=await h.Executor.ExecuteAsync(h.Run,h.RequestRef);
        Assert.Equal(disposition,result.Disposition);Assert.Null(result.Evaluation);Assert.DoesNotContain("send",h.Calls);
    }
    [Theory]
    [InlineData("validate")]
    [InlineData("start")]
    [InlineData("lease")]
    public async Task FailureBeforeSendNeverCallsHttp(string fault)
    {
        await using var h=new Harness{Fault=fault};
        var ex=await Record.ExceptionAsync(()=>h.Executor.ExecuteAsync(h.Run,h.RequestRef));
        Assert.NotNull(ex);Assert.Equal(fault switch{"validate"=>typeof(ReviewAttemptConflictException),"start"=>typeof(ReviewAttemptCommitUnknownException),_=>typeof(ReviewRunLeaseLostException)},ex.GetType());
        Assert.DoesNotContain("send",h.Calls);Assert.Null(h.Projected);
    }
    [Fact]
    public async Task CancellationBeforeWorkDoesNotRegisterOrSend()
    {
        await using var h=new Harness();using var ct=new CancellationTokenSource();ct.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>h.Executor.ExecuteAsync(h.Run,h.RequestRef,ct.Token));
        Assert.DoesNotContain("start",h.Calls);Assert.DoesNotContain("send",h.Calls);
    }
    [Fact]
    public async Task CancellationAfterSendStillSavesAndFinishesReceivedEvidence()
    {
        await using var h=new Harness();using var ct=new CancellationTokenSource();h.OnSend=ct.Cancel;
        await h.Executor.ExecuteAsync(h.Run,h.RequestRef,ct.Token);
        Assert.NotNull(h.Saved);Assert.Equal(ReviewAttemptStatus.Succeeded,h.Finished!.Status);Assert.Single(h.Calls,x=>x=="send");
    }
    [Theory]
    [InlineData("write",ReviewAttemptStatus.ArtifactPending)]
    [InlineData("transport",ReviewAttemptStatus.Unknown)]
    public async Task InterruptedEvidenceIsNotRetriedOrProjected(string fault,ReviewAttemptStatus status)
    {
        await using var h=new Harness{Fault=fault};var ex=await Assert.ThrowsAsync<InvalidOperationException>(()=>h.Executor.ExecuteAsync(h.Run,h.RequestRef));
        Assert.DoesNotContain("private",ex.ToString());Assert.Equal(status,h.Finished!.Status);
        Assert.Single(h.Calls,x=>x=="send");Assert.DoesNotContain("evaluate",h.Calls);Assert.Null(h.Projected);
    }
    [Theory]
    [InlineData("evaluate")]
    [InlineData("finish")]
    [InlineData("project")]
    public async Task SavedResponseSurvivesLaterFailureWithoutAnotherHttp(string fault)
    {
        await using var h=new Harness{Fault=fault};await Assert.ThrowsAnyAsync<Exception>(()=>h.Executor.ExecuteAsync(h.Run,h.RequestRef));
        Assert.NotNull(h.Saved);Assert.Single(h.Calls,x=>x=="send");Assert.Null(h.Projected);
    }
    [Fact]
    public async Task InvalidResponseFinishesWithoutInventedProjection()
    {
        await using var h=new Harness{Fault="invalid"};await h.Executor.ExecuteAsync(h.Run,h.RequestRef);
        Assert.Equal(ReviewAttemptStatus.InvalidResponse,h.Finished!.Status);Assert.Null(h.Projected);
    }
}
