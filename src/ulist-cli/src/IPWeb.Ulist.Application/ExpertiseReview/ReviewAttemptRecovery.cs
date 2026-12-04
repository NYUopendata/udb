using System.Security.Cryptography;
namespace IPWeb.Ulist.Application.ExpertiseReview;

public enum ReviewRecoveryDisposition { Reconciled, EvidenceRequired }
public sealed record ReviewAttemptRecovery(ReviewRecoveryDisposition Disposition,StoredReviewAttempt Attempt,
    ReviewResultState Result,ReviewEvaluatedAttempt? Evaluation);

public sealed class ReviewAttemptReconciler(IReviewRunLease lease,IReviewArtifactStore artifacts,IReviewAttemptStore attempts,
    IReviewResultStore results,IReviewAttemptEvaluator evaluator)
{
    public async Task<ReviewAttemptRecovery> ReconcileAsync(StoredReviewRun run,ReviewAttemptKey key,CancellationToken ct=default)
    {
        if(run.RunId!=lease.RunId)throw new ReviewAttemptConflictException("AttemptRunMismatch");
        using var linked=CancellationTokenSource.CreateLinkedTokenSource(ct,lease.LostToken);
        ct=linked.Token;
        await lease.CheckAsync(ct);
        var old=await attempts.GetAsync(key,ct)??throw new ReviewAttemptConflictException("AttemptNotFound");
        var requestRef=old.Start.RequestArtifact??throw new ReviewAttemptConflictException("AttemptReconciliationRequired");
        var request=await artifacts.ReadJsonAsync<ReviewRequestReceipt>(requestRef,ct);
        var state=await results.GetAsync(key.Job.ResultId,ct)??throw new ReviewAttemptConflictException("AttemptResultUnavailable");
        evaluator.ValidateRequest(run,request,state);
        if(request.Attempt!=key||Convert.ToHexStringLower(SHA256.HashData(request.Body))!=old.Start.RequestHash)
            throw new ReviewAttemptConflictException("AttemptEvidenceMismatch");
        if(old.Completion.Status==ReviewAttemptStatus.Started&&request.OwnerId==lease.OwnerId)
            throw new ReviewAttemptConflictException("AttemptInFlight");
        // Registered evidence must keep its original hash. Discovery is only for the crash window before Finish.
        var response=old.Completion.ResponseArtifact??await artifacts.FindAsync(ReviewAttemptEvidence.ResponsePath(run.RunId,requestRef),ct);
        if(response is null)
        {
            if(old.Completion.Status==ReviewAttemptStatus.Started)
                old=await attempts.FinishAsync(key,new(ReviewAttemptStatus.Unknown,ErrorCode:"LostOwner"),ct);
            else if(old.Completion.Status is not (ReviewAttemptStatus.Unknown or ReviewAttemptStatus.ArtifactPending))
                throw new ReviewAttemptConflictException("AttemptReconciliationRequired");
            return new(ReviewRecoveryDisposition.EvidenceRequired,old,state,null);
        }
        var evaluation=await evaluator.EvaluateAsync(run,old.Start,response,state,ct);
        // Retain the first interruption reason; all other known fields still undergo the store's conflict checks.
        var completion=old.Completion.ErrorCode is null?evaluation.Completion:evaluation.Completion with{ErrorCode=null};
        var finished=await attempts.FinishAsync(key,completion,ct);
        evaluation=evaluation with{Completion=finished.Completion};
        state=await ReviewAttemptEvidence.ProjectAsync(results,state,key,evaluation,ct);
        return new(finished.Completion.Status is ReviewAttemptStatus.Unknown or ReviewAttemptStatus.ArtifactPending
            ?ReviewRecoveryDisposition.EvidenceRequired:ReviewRecoveryDisposition.Reconciled,finished,state,evaluation);
    }
}

internal static class ReviewAttemptEvidence
{
    internal static string ResponsePath(Guid runId,ReviewArtifactRef request)=>$"{runId:N}/{request.Sha256}/response.json";
    internal static Task<ReviewResultState> ProjectAsync(IReviewResultStore results,ReviewResultState state,ReviewAttemptKey key,
        ReviewEvaluatedAttempt evaluated,CancellationToken ct)
    {
        if(evaluated.Model is null&&evaluated.Remark is null)return Task.FromResult(state);
        var job=key.Job;
        var source=new ReviewProjectionSource(key,evaluated.Completion.ResponseArtifact!);
        var sources=state.Projection.Sources.Any(x=>x.Attempt.Job==job)
            ?state.Projection.Sources.Select(x=>x.Attempt.Job==job?source:x).ToArray()
            :state.Projection.Sources.Append(source).ToArray();
        var remarks=state.Projection.Remarks;
        if(evaluated.Remark is not null)
        {
            var remark=new IPWeb.Ulist.Domain.ExpertiseReview.OptionRemark(job.OptionCode,evaluated.Remark);
            remarks=remarks.Any(x=>x.Code==job.OptionCode)
                ?remarks.Select(x=>x.Code==job.OptionCode?remark:x).ToArray():remarks.Append(remark).ToArray();
        }
        var projection=evaluated.Model is not null
            ?state.Projection with{Model=evaluated.Model,Sources=sources}
            :state.Projection with{Remarks=remarks,Sources=sources};
        return results.ProjectAsync(state.ResultId,projection,state.RowVersion,ct);
    }
}
