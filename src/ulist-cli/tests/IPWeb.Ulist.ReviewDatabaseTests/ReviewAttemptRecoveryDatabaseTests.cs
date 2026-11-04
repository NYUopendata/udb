using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewAttemptRecoveryDatabaseTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"ulist-recover-"+Guid.NewGuid().ToString("N"));
    public ReviewAttemptRecoveryDatabaseTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private ReviewArtifactStore Artifacts=>new(root);
    private sealed record Fixture(string Cs,StoredReviewRun Run,IReviewRunLease Lease,ReviewAttemptKey Key,
        ReviewArtifactRef Request,ReviewArtifactRef? Response,StoredReviewAttempt Before);
    private async Task<Fixture> Setup(ReviewAttemptStatus status=ReviewAttemptStatus.Started,bool responseExists=true,bool registered=false,bool refusal=false)
    {
        var cs=await ReviewRunDatabaseTests.ConnectionAsync();var initial=ReviewRunDatabaseTests.Snapshot(1);
        var snapshot=ReviewPreparation.Prepare(new(115,"first","all",["batch-1"],1),initial.Cases.Select(x=>x.Source with{CurrentText="短文"}),
            ReviewPreparation.ParseSettings(initial.SettingsJson),JsonSerializer.Deserialize<ReviewRules>(initial.RulesJson,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase})!);
        var run=await new SqlReviewRunStore(cs).SaveAsync(snapshot,"test");var lease=await new SqlReviewRunLeaseProvider(cs).AcquireAsync(run.RunId);
        var attempts=new SqlReviewAttemptStore(lease,Artifacts);var item=snapshot.Cases[0];
        var key=new ReviewAttemptKey(new(run.Results[0].ResultId,ReviewStage.Decision,""),1);
        var request=await Artifacts.WriteJsonAsync("request",new ReviewRequestReceipt(1,run.RunId,lease.OwnerId,key,item.InputHash,"test",ReviewRequestBuilder.Decision(snapshot,item.CaseId)));
        var start=await attempts.StartAsync(request,run.Results[0].RowVersion);
        ReviewArtifactRef? response=null;
        if(responseExists)
        {
            var body=refusal?JsonSerializer.SerializeToUtf8Bytes(new{answers=new[]{new{name=item.CaseId,type="refusal"}}})
                :JsonSerializer.SerializeToUtf8Bytes(new{answers=new[]{new{name=item.CaseId,type="choice",choice="A",confidence=.9,probabilities=new[]{new{value="A",probability=.9},new{value="REVIEW",probability=.1}}}}});
            response=await Artifacts.WriteJsonAsync($"{run.RunId:N}/{request.Sha256}/response.json",new ReviewResponseReceipt(1,run.RunId,key,start.Attempt!.RequestHash,body,
                new(ReviewHttpOutcome.Received,12,200,CompletedAt:DateTimeOffset.UtcNow)));
        }
        if(status!=ReviewAttemptStatus.Started)
        {
            ReviewAttemptCompletion completion;
            if(status is ReviewAttemptStatus.Succeeded or ReviewAttemptStatus.Refused or ReviewAttemptStatus.InvalidResponse)
                completion=(await new ReviewAttemptEvaluator(Artifacts).EvaluateAsync(run,start.Attempt!,response!)).Completion with{Status=status};
            else completion=new(status,ErrorCode:"Interrupted",ResponseArtifact:registered?response:null);
            await attempts.FinishAsync(key,completion);
        }
        return new(cs,run,lease,key,request,response,(await attempts.GetAsync(key))!);
    }
    private ReviewAttemptReconciler Reconciler(Fixture f,IReviewRunLease lease)=>new(lease,Artifacts,new SqlReviewAttemptStore(lease,Artifacts),new SqlReviewResultStore(lease,Artifacts),new ReviewAttemptEvaluator(Artifacts));
    [Theory]
    [InlineData(ReviewAttemptStatus.Started)]
    [InlineData(ReviewAttemptStatus.Unknown)]
    [InlineData(ReviewAttemptStatus.ArtifactPending)]
    [InlineData(ReviewAttemptStatus.Succeeded)]
    public async Task NewOwnerRecoversSavedResponseAndMissingProjectionWithoutNewAttempt(ReviewAttemptStatus status)
    {
        var f=await Setup(status);await f.Lease.DisposeAsync();
        await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var reconciler=Reconciler(f,lease);var recovered=await reconciler.ReconcileAsync(f.Run,f.Key);
        Assert.Equal(ReviewRecoveryDisposition.Reconciled,recovered.Disposition);
        Assert.Equal(ReviewAttemptStatus.Succeeded,recovered.Attempt.Completion.Status);
        Assert.Equal(new[]{"A"},recovered.Result.Classification!.Codes);Assert.Equal(f.Response,recovered.Attempt.Completion.ResponseArtifact);
        if(f.Before.FinishedAt is not null)Assert.Equal(f.Before.FinishedAt,recovered.Attempt.FinishedAt);
        if(f.Before.Completion.ErrorCode is not null)Assert.Equal("Interrupted",recovered.Attempt.Completion.ErrorCode);
        var replay=await reconciler.ReconcileAsync(f.Run,f.Key);
        Assert.Equal(recovered.Result.RowVersion,replay.Result.RowVersion);Assert.Equal(recovered.Attempt,replay.Attempt);
        Assert.Null(await new SqlReviewAttemptStore(lease,Artifacts).GetAsync(f.Key with{Number=2}));
    }
    [Theory]
    [InlineData(ReviewAttemptStatus.Started,ReviewAttemptStatus.Unknown)]
    [InlineData(ReviewAttemptStatus.Unknown,ReviewAttemptStatus.Unknown)]
    [InlineData(ReviewAttemptStatus.ArtifactPending,ReviewAttemptStatus.ArtifactPending)]
    public async Task MissingUnregisteredResponseRetainsExplicitUncertainty(ReviewAttemptStatus before,ReviewAttemptStatus after)
    {
        var f=await Setup(before,false);await f.Lease.DisposeAsync();
        await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var recovered=await Reconciler(f,lease).ReconcileAsync(f.Run,f.Key);
        Assert.Equal(ReviewRecoveryDisposition.EvidenceRequired,recovered.Disposition);Assert.Equal(after,recovered.Attempt.Completion.Status);
        Assert.Null(recovered.Evaluation);Assert.Null(recovered.Result.Classification);Assert.Null(recovered.Attempt.Completion.EstimatedCost);
    }
    [Fact]
    public async Task CurrentOwnerCannotReconcileAnInFlightStartedAttempt()
    {
        var f=await Setup();await using var lease=f.Lease;
        Assert.Equal("ExpertiseReview.AttemptInFlight",(await Assert.ThrowsAsync<ReviewAttemptConflictException>(()=>Reconciler(f,lease).ReconcileAsync(f.Run,f.Key))).Message);
        Assert.Equal(f.Before,await new SqlReviewAttemptStore(lease,Artifacts).GetAsync(f.Key));
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RegisteredHashIsNeverReplacedByNewlyDiscoveredHash(bool remove)
    {
        var f=await Setup(ReviewAttemptStatus.Succeeded);await f.Lease.DisposeAsync();
        if(remove)File.Delete(Path.Combine(root,f.Response!.Path));else await File.AppendAllTextAsync(Path.Combine(root,f.Response!.Path)," ");
        await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        if(remove)await Assert.ThrowsAsync<FileNotFoundException>(()=>Reconciler(f,lease).ReconcileAsync(f.Run,f.Key));
        else await Assert.ThrowsAsync<InvalidDataException>(()=>Reconciler(f,lease).ReconcileAsync(f.Run,f.Key));
        Assert.Equal(f.Before,await new SqlReviewAttemptStore(lease,Artifacts).GetAsync(f.Key));
    }
    [Fact]
    public async Task UnregisteredResponseMustStillMatchOriginalRequest()
    {
        var f=await Setup();await f.Lease.DisposeAsync();
        var response=await Artifacts.ReadJsonAsync<ReviewResponseReceipt>(f.Response!);
        await File.WriteAllTextAsync(Path.Combine(root,f.Response!.Path),ReviewPreparation.CanonicalJson(response with{RequestHash=new string('a',64)}));
        await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        Assert.Equal("ExpertiseReview.AttemptEvidenceMismatch",(await Assert.ThrowsAsync<ReviewAttemptConflictException>(()=>Reconciler(f,lease).ReconcileAsync(f.Run,f.Key))).Message);
        Assert.Equal(f.Before,await new SqlReviewAttemptStore(lease,Artifacts).GetAsync(f.Key));
    }
    [Fact]
    public async Task TerminalStatusCannotBeRewrittenEvenWhenResponseLooksSuccessful()
    {
        var f=await Setup(ReviewAttemptStatus.InvalidResponse);await f.Lease.DisposeAsync();
        await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        await Assert.ThrowsAsync<ReviewAttemptConflictException>(()=>Reconciler(f,lease).ReconcileAsync(f.Run,f.Key));
        Assert.Equal(f.Before,await new SqlReviewAttemptStore(lease,Artifacts).GetAsync(f.Key));
    }
    [Fact]
    public async Task RecoveredRefusalRemainsTerminalAndProjectsAsRefusal()
    {
        var f=await Setup(refusal:true);await f.Lease.DisposeAsync();
        await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var recovered=await Reconciler(f,lease).ReconcileAsync(f.Run,f.Key);
        Assert.Equal(ReviewAttemptStatus.Refused,recovered.Attempt.Completion.Status);Assert.Equal("refusal",recovered.Result.Classification!.Status);
        Assert.Null(recovered.Evaluation!.Assessment.RetryNotBefore);
    }
    [Fact]
    public async Task NewOwnerRecoversRemarkUsingStoredClassification()
    {
        var f=await Setup(ReviewAttemptStatus.Succeeded);
        var attempts=new SqlReviewAttemptStore(f.Lease,Artifacts);var results=new SqlReviewResultStore(f.Lease,Artifacts);
        var evaluated=await new ReviewAttemptEvaluator(Artifacts).EvaluateAsync(f.Run,f.Before.Start,f.Response!);
        var state=await results.ProjectAsync(f.Key.Job.ResultId,new(1,evaluated.Model,[],[new(f.Key,f.Response!)]),f.Run.Results[0].RowVersion);
        var item=f.Run.Snapshot.Cases[0];var key=new ReviewAttemptKey(new(state.ResultId,ReviewStage.Remarks,"A"),1);
        var request=await Artifacts.WriteJsonAsync("remark-request",new ReviewRequestReceipt(1,f.Run.RunId,f.Lease.OwnerId,key,item.InputHash,"test",
            ReviewRequestBuilder.Remark(f.Run.Snapshot,item.CaseId,state.Classification!,"A")));
        var started=await attempts.StartAsync(request,state.RowVersion);
        var text=JsonSerializer.Serialize(new{remark="短文內容明確",category_supported=true,needs_review=false,evidence=new[]{new{field="current_expertise",quote="短文"}}});
        var body=JsonSerializer.SerializeToUtf8Bytes(new{status="completed",output=new[]{new{type="message",status="completed",content=new[]{new{type="output_text",text}}}}});
        await Artifacts.WriteJsonAsync($"{f.Run.RunId:N}/{request.Sha256}/response.json",new ReviewResponseReceipt(1,f.Run.RunId,key,started.Attempt!.RequestHash,body,new(ReviewHttpOutcome.Received,12,200)));
        await f.Lease.DisposeAsync();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var recovered=await Reconciler(f,lease).ReconcileAsync(f.Run,key);
        Assert.Equal("ok",recovered.Result.RemarkAggregate!.Status);Assert.Equal("短文內容明確",Assert.Single(recovered.Result.Projection.Remarks).Result.Note);
        Assert.Equal(ReviewPreparation.CanonicalJson(state.Projection.Model),ReviewPreparation.CanonicalJson(recovered.Result.Projection.Model));
        Assert.Equal(2,recovered.Result.Projection.Sources.Count);
        var replayDecision=await Reconciler(f,lease).ReconcileAsync(f.Run,f.Key);
        Assert.Equal(recovered.Result.RowVersion,replayDecision.Result.RowVersion);
        var replayRemark=await Reconciler(f,lease).ReconcileAsync(f.Run,key);
        Assert.Equal(recovered.Result.RowVersion,replayRemark.Result.RowVersion);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RecoveredHttpOutcomeRetainsUnknownOrOriginalRetryDeadline(bool retryable)
    {
        var f=await Setup(responseExists:false);var completed=new DateTimeOffset(2026,11,4,0,0,0,TimeSpan.Zero);
        var metadata=new ReviewHttpMetadata(retryable?ReviewHttpOutcome.Received:ReviewHttpOutcome.Unknown,12,retryable?429:null,
            RetryAfter:retryable?"60":null,ErrorCode:retryable?null:"Timeout",CompletedAt:completed);
        await Artifacts.WriteJsonAsync($"{f.Run.RunId:N}/{f.Request.Sha256}/response.json",new ReviewResponseReceipt(1,f.Run.RunId,f.Key,f.Before.Start.RequestHash,[123,125],metadata));
        await f.Lease.DisposeAsync();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var recovered=await Reconciler(f,lease).ReconcileAsync(f.Run,f.Key);
        Assert.Equal(retryable?ReviewAttemptStatus.RetryableFailure:ReviewAttemptStatus.Unknown,recovered.Attempt.Completion.Status);
        Assert.Equal(retryable?ReviewRecoveryDisposition.Reconciled:ReviewRecoveryDisposition.EvidenceRequired,recovered.Disposition);
        Assert.Equal(retryable?completed.AddSeconds(60):(DateTimeOffset?)null,recovered.Evaluation!.Assessment.RetryNotBefore);
        Assert.Null(recovered.Result.Classification);Assert.Null(recovered.Attempt.Completion.EstimatedCost);
    }
}
