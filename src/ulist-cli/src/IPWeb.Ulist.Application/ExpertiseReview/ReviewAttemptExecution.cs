namespace IPWeb.Ulist.Application.ExpertiseReview;

public interface IReviewArtifactStore
{
    Task<ReviewArtifactRef> WriteJsonAsync<T>(string relativePath,T value,CancellationToken ct=default);
    Task<T> ReadJsonAsync<T>(ReviewArtifactRef reference,CancellationToken ct=default) where T:class;
}
public interface IReviewAttemptStore
{
    Task<ReviewAttemptStart> StartAsync(ReviewArtifactRef request,byte[] expectedRowVersion,CancellationToken ct=default);
    Task<StoredReviewAttempt> FinishAsync(ReviewAttemptKey key,ReviewAttemptCompletion completion,CancellationToken ct=default);
    Task<StoredReviewAttempt?> GetAsync(ReviewAttemptKey key,CancellationToken ct=default);
}
public interface IReviewAttemptEvaluator
{
    void ValidateRequest(StoredReviewRun run,ReviewRequestReceipt request,ReviewResultState? state=null);
    Task<ReviewEvaluatedAttempt> EvaluateAsync(StoredReviewRun run,StoredReviewAttemptStart started,
        ReviewArtifactRef response,ReviewResultState? state=null,CancellationToken ct=default);
}
public sealed record ReviewAttemptExecution(ReviewAttemptStartDisposition Disposition,ReviewEvaluatedAttempt? Evaluation,
    ReviewResultState? Result);

public sealed class ReviewAttemptExecutor(IReviewRunLease lease,IReviewArtifactStore artifacts,IReviewAttemptStore attempts,
    IReviewResultStore results,IReviewAttemptEvaluator evaluator,IReviewTransport transport)
{
    public async Task<ReviewAttemptExecution> ExecuteAsync(StoredReviewRun run,ReviewArtifactRef requestReference,CancellationToken ct=default)
    {
        ct.ThrowIfCancellationRequested();
        if(run.RunId!=lease.RunId)throw new ReviewAttemptConflictException("AttemptRunMismatch");
        using var dispatch=CancellationTokenSource.CreateLinkedTokenSource(ct,lease.LostToken);
        var request=await artifacts.ReadJsonAsync<ReviewRequestReceipt>(requestReference,dispatch.Token);
        var state=await results.GetAsync(request.Attempt.Job.ResultId,dispatch.Token)
            ??throw new ReviewAttemptConflictException("AttemptResultUnavailable");
        evaluator.ValidateRequest(run,request,state);
        var settings=ReviewPreparation.ParseSettings(run.Snapshot.SettingsJson);
        var start=await attempts.StartAsync(requestReference,state.RowVersion,dispatch.Token);
        if(start.Disposition!=ReviewAttemptStartDisposition.Created)return new(start.Disposition,null,state);
        await lease.CheckAsync(dispatch.Token);
        dispatch.Token.ThrowIfCancellationRequested();
        ReviewHttpExchange exchange;
        try
        {
            exchange=await transport.SendAsync(request.Attempt.Job.Stage,request.Body,settings.Execution.TimeoutSeconds,dispatch.Token);
        }
        catch(Exception)
        {
            // A transport that unexpectedly throws cannot prove that no request was sent.
            await attempts.FinishAsync(request.Attempt,new(ReviewAttemptStatus.Unknown,ErrorCode:"TransportFailure"),CancellationToken.None);
            throw new InvalidOperationException("ExpertiseReview.TransportOutcomeUnknown");
        }
        var receipt=new ReviewResponseReceipt(1,run.RunId,request.Attempt,start.Attempt!.RequestHash,exchange.Body,exchange.Metadata);
        ReviewArtifactRef response;
        try
        {
            // Finish evidence already received even if the caller cancels or the lease is lost.
            // The store still requires a live lease for every SQL mutation.
            response=await artifacts.WriteJsonAsync($"{run.RunId:N}/{requestReference.Sha256}/response.json",receipt,CancellationToken.None);
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
        {
            var http=exchange.Metadata;
            await attempts.FinishAsync(request.Attempt,new(ReviewAttemptStatus.ArtifactPending,http.ElapsedMs,http.HttpStatus,
                "ResponseArtifactUnavailable",http.ProviderRequestId),CancellationToken.None);
            throw new InvalidOperationException("ExpertiseReview.ResponseArtifactUnavailable");
        }
        var evaluated=await evaluator.EvaluateAsync(run,start.Attempt,response,state,CancellationToken.None);
        await attempts.FinishAsync(request.Attempt,evaluated.Completion,CancellationToken.None);
        if(evaluated.Model is not null||evaluated.Remark is not null)
        {
            var job=request.Attempt.Job;
            var sources=state.Projection.Sources.Where(x=>x.Attempt.Job!=job)
                .Append(new ReviewProjectionSource(request.Attempt,response)).ToArray();
            var projection=evaluated.Model is not null
                ?state.Projection with{Model=evaluated.Model,Sources=sources}
                :state.Projection with{Remarks=state.Projection.Remarks.Where(x=>x.Code!=job.OptionCode)
                    .Append(new(job.OptionCode,evaluated.Remark!)).ToArray(),Sources=sources};
            state=await results.ProjectAsync(state.ResultId,projection,state.RowVersion,CancellationToken.None);
        }
        return new(start.Disposition,evaluated,state);
    }
}
