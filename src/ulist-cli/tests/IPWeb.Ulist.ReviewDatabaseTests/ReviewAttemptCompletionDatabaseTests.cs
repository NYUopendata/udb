using System.Data;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewAttemptCompletionDatabaseTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"ulist-finish-"+Guid.NewGuid().ToString("N"));
    public ReviewAttemptCompletionDatabaseTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private ReviewArtifactStore Artifacts=>new(root);
    private sealed record Fixture(string Cs,StoredReviewRun Run,IReviewRunLease Lease,SqlReviewAttemptStore Store,ReviewAttemptKey Key,string Hash,ReviewArtifactRef Response);
    private async Task<Fixture> Setup()
    {
        var cs=await ReviewRunDatabaseTests.ConnectionAsync();
        var run=await new SqlReviewRunStore(cs).SaveAsync(ReviewRunDatabaseTests.Snapshot(1),"test");
        var lease=await new SqlReviewRunLeaseProvider(cs).AcquireAsync(run.RunId);
        var key=new ReviewAttemptKey(new(run.Results[0].ResultId,ReviewStage.Decision,""),1);
        var request=new ReviewRequestReceipt(1,run.RunId,lease.OwnerId,key,run.Snapshot.Cases[0].InputHash,"test",[123,125]);
        var store=new SqlReviewAttemptStore(lease,Artifacts);
        var reference=await Artifacts.WriteJsonAsync(Guid.NewGuid()+"/request",request);
        var start=await store.StartAsync(reference,run.Results[0].RowVersion);
        var response=await Artifacts.WriteJsonAsync(Guid.NewGuid()+"/response",new ReviewResponseReceipt(1,run.RunId,key,start.Attempt!.RequestHash,[0xff,123,34]));
        return new(cs,run,lease,store,key,start.Attempt.RequestHash,response);
    }
    private static async Task Error(string code,Func<Task> action)
        =>Assert.Equal("ExpertiseReview."+code,(await Assert.ThrowsAsync<ReviewAttemptConflictException>(action)).Message);
    private static ReviewAttemptCompletion Completion(Fixture f,ReviewAttemptStatus status=ReviewAttemptStatus.Succeeded)
        =>new(status,123,200,null,"provider-1","{\"output_tokens\":2,\"input_tokens\":1}",0.00001234m,"USD","fixture-price-v1",f.Response);

    [Theory]
    [InlineData(ReviewAttemptStatus.Succeeded)]
    [InlineData(ReviewAttemptStatus.InvalidResponse)]
    [InlineData(ReviewAttemptStatus.Refused)]
    [InlineData(ReviewAttemptStatus.FatalFailure)]
    [InlineData(ReviewAttemptStatus.RetryableFailure)]
    public async Task PersistedOutcomesKeepUsageCostRawBytesAndDoNotAggregate(ReviewAttemptStatus status)
    {
        var f=await Setup();await using var lease=f.Lease;
        var finished=await f.Store.FinishAsync(f.Key,Completion(f,status));
        Assert.Equal(status,finished.Completion.Status);Assert.Equal(0.00001234m,finished.Completion.EstimatedCost);
        Assert.NotNull(finished.FinishedAt);Assert.Equal(123,finished.Completion.ElapsedMs);
        Assert.Equal(finished,await f.Store.GetAsync(f.Key));
        var response=await Artifacts.ReadJsonAsync<ReviewResponseReceipt>(f.Response);Assert.Equal(new byte[]{0xff,123,34},response.Body);
        var run=(await new SqlReviewRunStore(f.Cs).FindByKeyAsync(f.Run.Snapshot.RunKey))!;
        Assert.Equal("pending",run.Results[0].DecisionStatus);Assert.Equal(f.Run.Results[0].RowVersion,run.Results[0].RowVersion);
        Assert.Equal(finished,await f.Store.FinishAsync(f.Key,Completion(f,status)));
    }
    [Fact]
    public async Task MissingUsageAndCostStayNullEvenAfterInvalidResponse()
    {
        var f=await Setup();await using var lease=f.Lease;
        var result=await f.Store.FinishAsync(f.Key,new(ReviewAttemptStatus.InvalidResponse,ResponseArtifact:f.Response));
        Assert.Null(result.Completion.UsageJson);Assert.Null(result.Completion.EstimatedCost);Assert.Null(result.Completion.ElapsedMs);
        Assert.Null(result.Completion.Currency);Assert.Null(result.Completion.PriceVersion);
        Assert.Equal(result,await f.Store.GetAsync(f.Key));
    }
    [Theory]
    [InlineData(ReviewAttemptStatus.Unknown)]
    [InlineData(ReviewAttemptStatus.ArtifactPending)]
    public async Task ReconciliationFillsMissingEvidenceAndRetainsPriorErrorAndTime(ReviewAttemptStatus status)
    {
        var f=await Setup();await using var lease=f.Lease;
        var unknown=await f.Store.FinishAsync(f.Key,new(status,ErrorCode:"Interrupted"));
        Assert.Null(unknown.Completion.EstimatedCost);Assert.Null(unknown.Completion.ResponseArtifact);
        var fixedResult=await f.Store.FinishAsync(f.Key,Completion(f));
        Assert.Equal(ReviewAttemptStatus.Succeeded,fixedResult.Completion.Status);
        Assert.Equal("Interrupted",fixedResult.Completion.ErrorCode);Assert.Equal(unknown.FinishedAt,fixedResult.FinishedAt);
        Assert.Equal(fixedResult,await f.Store.FinishAsync(f.Key,Completion(f)));
    }
    [Fact]
    public async Task KnownMetadataCannotBeErasedOrChangedDuringReconciliation()
    {
        var f=await Setup();await using var lease=f.Lease;
        var pending=await f.Store.FinishAsync(f.Key,Completion(f,ReviewAttemptStatus.ArtifactPending) with{ResponseArtifact=null});
        await Error("AttemptEvidenceConflict",()=>f.Store.FinishAsync(f.Key,Completion(f) with{EstimatedCost=1m}));
        Assert.Equal(pending,await f.Store.GetAsync(f.Key));
        var fixedResult=await f.Store.FinishAsync(f.Key,new(ReviewAttemptStatus.Succeeded,ResponseArtifact:f.Response));
        Assert.Equal(pending.Completion.EstimatedCost,fixedResult.Completion.EstimatedCost);
        Assert.Equal(pending.Completion.UsageJson,fixedResult.Completion.UsageJson);
    }
    [Theory]
    [InlineData("negative")]
    [InlineData("rounding")]
    [InlineData("overflow")]
    [InlineData("currency")]
    [InlineData("price")]
    [InlineData("usage")]
    [InlineData("array")]
    [InlineData("empty")]
    [InlineData("elapsed")]
    [InlineData("http")]
    [InlineData("provider")]
    [InlineData("started")]
    [InlineData("response")]
    public async Task InvalidMetadataCannotFinishStarted(string variant)
    {
        var f=await Setup();await using var lease=f.Lease;var completion=Completion(f);
        completion=variant switch
        {
            "negative"=>completion with{EstimatedCost=-1},"rounding"=>completion with{EstimatedCost=0.000000001m},
            "overflow"=>completion with{EstimatedCost=1000000000000m},"currency"=>completion with{Currency="usd"},
            "price"=>completion with{PriceVersion=null},"usage"=>completion with{UsageJson=null},
            "array"=>completion with{UsageJson="[]"},"empty"=>completion with{UsageJson="{}"},"elapsed"=>completion with{ElapsedMs=-1},
            "http"=>completion with{HttpStatus=600},"provider"=>completion with{ProviderRequestId=new string('x',201)},
            "started"=>completion with{Status=ReviewAttemptStatus.Started},_=>completion with{ResponseArtifact=null}
        };
        await Error("AttemptCompletionInvalid",()=>f.Store.FinishAsync(f.Key,completion));
        Assert.Equal(ReviewAttemptStatus.Started,(await f.Store.GetAsync(f.Key))!.Completion.Status);await lease.CheckAsync();
    }
    [Fact]
    public async Task SuccessfulTerminalOutcomeCannotBeReplacedOrEnriched()
    {
        var f=await Setup();await using var lease=f.Lease;
        var finished=await f.Store.FinishAsync(f.Key,new(ReviewAttemptStatus.Succeeded,ResponseArtifact:f.Response));
        await Error("AttemptTerminalConflict",()=>f.Store.FinishAsync(f.Key,new(ReviewAttemptStatus.InvalidResponse,ResponseArtifact:f.Response)));
        await Error("AttemptTerminalConflict",()=>f.Store.FinishAsync(f.Key,Completion(f)));
        Assert.Equal(finished,await f.Store.GetAsync(f.Key));
    }
    [Theory]
    [InlineData("run")]
    [InlineData("job")]
    [InlineData("request")]
    [InlineData("version")]
    public async Task ResponseMustBindExactRunJobAndRequest(string variant)
    {
        var f=await Setup();await using var lease=f.Lease;
        var receipt=new ReviewResponseReceipt(1,f.Run.RunId,f.Key,f.Hash,[1]);
        receipt=variant switch{"run"=>receipt with{RunId=Guid.NewGuid()},"job"=>receipt with{Attempt=f.Key with{Number=2}},
            "request"=>receipt with{RequestHash=new string('a',64)},_=>receipt with{SchemaVersion=2}};
        var reference=await Artifacts.WriteJsonAsync(Guid.NewGuid()+"/response",receipt);
        await Error("AttemptResponseMismatch",()=>f.Store.FinishAsync(f.Key,Completion(f) with{ResponseArtifact=reference}));
        Assert.Equal(ReviewAttemptStatus.Started,(await f.Store.GetAsync(f.Key))!.Completion.Status);
    }
    [Fact]
    public async Task LostOwnerCannotFinishButNewOwnerCanReconcileExistingResponse()
    {
        var f=await Setup();await f.Lease.DisposeAsync();
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>f.Store.FinishAsync(f.Key,Completion(f)));
        await using var next=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var store=new SqlReviewAttemptStore(next,Artifacts);
        Assert.Equal(ReviewAttemptStatus.Succeeded,(await store.FinishAsync(f.Key,Completion(f))).Completion.Status);
    }
    private async Task<(ReviewAttemptKey Key,ReviewArtifactRef Response)> Retry(Fixture f,int number,bool unknown=false)
    {
        var key=f.Key with{Number=number};
        var request=new ReviewRequestReceipt(1,f.Run.RunId,f.Lease.OwnerId,key,f.Run.Snapshot.Cases[0].InputHash,"test",[123,125],
            unknown?"已核對仍未知":null,unknown);
        var reference=await Artifacts.WriteJsonAsync(Guid.NewGuid()+"/request",request);
        Assert.Equal(ReviewAttemptStartDisposition.Created,(await f.Store.StartAsync(reference,f.Run.Results[0].RowVersion)).Disposition);
        var response=await Artifacts.WriteJsonAsync(Guid.NewGuid()+"/response",new ReviewResponseReceipt(1,f.Run.RunId,key,f.Hash,[1]));
        return(key,response);
    }
    [Fact]
    public async Task FailedAndSuccessfulRetriesKeepSeparateUsageAndAdditiveCost()
    {
        var f=await Setup();await using var lease=f.Lease;
        await f.Store.FinishAsync(f.Key,Completion(f,ReviewAttemptStatus.RetryableFailure));
        var retry=await Retry(f,2);
        await f.Store.FinishAsync(retry.Key,Completion(f) with{ResponseArtifact=retry.Response});
        Assert.Equal(ReviewAttemptStatus.RetryableFailure,(await f.Store.GetAsync(f.Key))!.Completion.Status);
        Assert.Equal(ReviewAttemptStatus.Succeeded,(await f.Store.GetAsync(retry.Key))!.Completion.Status);
        await using var c=new SqlConnection(f.Cs);await c.OpenAsync();
        await using var q=new SqlCommand("SELECT SUM(a.ESTIMATED_COST) FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID WHERE r.RUN_ID=@run",c);
        q.Parameters.Add("@run",SqlDbType.UniqueIdentifier).Value=f.Run.RunId;
        Assert.Equal(0.00002468m,(decimal)(await q.ExecuteScalarAsync())!);
    }
    [Fact]
    public async Task LateRecoveredSuccessStopsNewRetryEvenWhenLatestAttemptFailed()
    {
        var f=await Setup();await using var lease=f.Lease;
        await f.Store.FinishAsync(f.Key,new(ReviewAttemptStatus.Unknown));
        var retry=await Retry(f,2,true);
        await f.Store.FinishAsync(retry.Key,Completion(f,ReviewAttemptStatus.RetryableFailure) with{ResponseArtifact=retry.Response});
        await f.Store.FinishAsync(f.Key,Completion(f));
        var request=new ReviewRequestReceipt(1,f.Run.RunId,lease.OwnerId,f.Key with{Number=3},f.Run.Snapshot.Cases[0].InputHash,"test",[123,125]);
        var reference=await Artifacts.WriteJsonAsync(Guid.NewGuid()+"/request",request);
        Assert.Equal(ReviewAttemptStartDisposition.JobComplete,(await f.Store.StartAsync(reference,f.Run.Results[0].RowVersion)).Disposition);
    }
    [Fact]
    public async Task ConcurrentDifferentOutcomesKeepOneTerminalWinner()
    {
        var f=await Setup();await using var lease=f.Lease;
        async Task<StoredReviewAttempt?> Finish(ReviewAttemptStatus status)
        {
            try{return await f.Store.FinishAsync(f.Key,Completion(f,status));}
            catch(ReviewAttemptConflictException ex){Assert.Equal("ExpertiseReview.AttemptTerminalConflict",ex.Message);return null;}
        }
        var results=await Task.WhenAll(Finish(ReviewAttemptStatus.Succeeded),Finish(ReviewAttemptStatus.Refused));
        var winner=Assert.Single(results,x=>x is not null);
        Assert.Equal(winner,await f.Store.GetAsync(f.Key));await lease.CheckAsync();
    }
    [Fact]
    public async Task TamperedResponseDoesNotFinishOrDiscardStarted()
    {
        var f=await Setup();await using var lease=f.Lease;
        await File.WriteAllTextAsync(Path.Combine(root,f.Response.Path),"{}");
        await Assert.ThrowsAsync<InvalidDataException>(()=>f.Store.FinishAsync(f.Key,Completion(f)));
        Assert.Equal(ReviewAttemptStatus.Started,(await f.Store.GetAsync(f.Key))!.Completion.Status);
    }
    [Theory]
    [InlineData("{\"tokens\":1,\"tokens\":2}")]
    [InlineData("{\"nested\":{\"tokens\":1,\"tokens\":2}}")]
    [InlineData("{")]
    public async Task AmbiguousOrInvalidUsageCannotBecomeCostEvidence(string usage)
    {
        var f=await Setup();await using var lease=f.Lease;
        await Error("AttemptCompletionInvalid",()=>f.Store.FinishAsync(f.Key,Completion(f) with{UsageJson=usage}));
        Assert.Equal(ReviewAttemptStatus.Started,(await f.Store.GetAsync(f.Key))!.Completion.Status);
    }
    [Fact]
    public async Task ExplicitZeroAndLargestExactCostArePreserved()
    {
        var f=await Setup();await using var lease=f.Lease;
        var zero=await f.Store.FinishAsync(f.Key,Completion(f,ReviewAttemptStatus.RetryableFailure) with{EstimatedCost=0m});
        Assert.Equal(0m,zero.Completion.EstimatedCost);
        var retry=await Retry(f,2);
        var maximum=await f.Store.FinishAsync(retry.Key,Completion(f) with{EstimatedCost=999999999999.99999999m,ResponseArtifact=retry.Response});
        Assert.Equal(999999999999.99999999m,maximum.Completion.EstimatedCost);
    }
    [Fact]
    public async Task MissingAttemptAndOtherRunsCannotBeFinishedOrReadAsOwn()
    {
        var f=await Setup();await using var lease=f.Lease;
        Assert.Null(await f.Store.GetAsync(f.Key with{Number=2}));
        var reference=await Artifacts.WriteJsonAsync(Guid.NewGuid()+"/response",new ReviewResponseReceipt(1,f.Run.RunId,f.Key with{Number=2},f.Hash,[1]));
        await Error("AttemptNotFound",()=>f.Store.FinishAsync(f.Key with{Number=2},Completion(f) with{ResponseArtifact=reference}));
        var other=await new SqlReviewRunStore(f.Cs).SaveAsync(ReviewRunDatabaseTests.Snapshot(1),"test");
        await using var otherLease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(other.RunId);
        var otherStore=new SqlReviewAttemptStore(otherLease,Artifacts);
        Assert.Null(await otherStore.GetAsync(f.Key));
        await Error("AttemptResponseMismatch",()=>otherStore.FinishAsync(f.Key,Completion(f)));
    }

    [Fact]
    public async Task UpdateFailureRollsBackAllCompletionFieldsAndAllowsReceiptReconciliation()
    {
        var f=await Setup();await using var lease=f.Lease;
        await using var c=new SqlConnection(f.Cs);await c.OpenAsync();
        var id=f.Key.Job.ResultId.ToString(System.Globalization.CultureInfo.InvariantCulture);
        await using(var create=new SqlCommand("CREATE TRIGGER dbo.AiAttemptFinishFailure ON dbo.QC_EXPERTISE_AI_ATTEMPT AFTER UPDATE AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE RESULT_ID="+id+") THROW 51099,'InjectedFinishFailure',1; END",c))await create.ExecuteNonQueryAsync();
        try
        {
            await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>f.Store.FinishAsync(f.Key,Completion(f)));
            Assert.True(lease.LostToken.IsCancellationRequested);
        }
        finally{await using var drop=new SqlCommand("DROP TRIGGER dbo.AiAttemptFinishFailure",c);await drop.ExecuteNonQueryAsync();}
        await using var next=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var store=new SqlReviewAttemptStore(next,Artifacts);var unchanged=await store.GetAsync(f.Key);
        Assert.Equal(ReviewAttemptStatus.Started,unchanged!.Completion.Status);Assert.Null(unchanged.Completion.UsageJson);
        Assert.Null(unchanged.Completion.EstimatedCost);Assert.Null(unchanged.FinishedAt);
        Assert.Equal(ReviewAttemptStatus.Succeeded,(await store.FinishAsync(f.Key,Completion(f))).Completion.Status);
    }
    [Fact]
    public async Task CancelledFinishDoesNotChangeStartedOrConsumeResponse()
    {
        var f=await Setup();await using var lease=f.Lease;
        using var cancelled=new CancellationTokenSource();cancelled.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>f.Store.FinishAsync(f.Key,Completion(f),cancelled.Token));
        Assert.Equal(ReviewAttemptStatus.Started,(await f.Store.GetAsync(f.Key))!.Completion.Status);
        Assert.Equal(ReviewAttemptStatus.Succeeded,(await f.Store.FinishAsync(f.Key,Completion(f))).Completion.Status);
    }

}
