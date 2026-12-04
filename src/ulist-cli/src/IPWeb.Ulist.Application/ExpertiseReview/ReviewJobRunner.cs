namespace IPWeb.Ulist.Application.ExpertiseReview;

public sealed record ReviewUnknownRetry(ReviewAttemptKey Attempt,string Reason,bool AcknowledgePossibleDuplicateCost);
public sealed record ReviewJobExecution(StoredReviewAttempt? Attempt,ReviewResultState Result,bool StopDispatch,bool EvidenceRequired);

public sealed class ReviewJobRunner(IReviewRunLease lease,IReviewArtifactStore artifacts,IReviewAttemptStore attempts,
    IReviewResultStore results,ReviewAttemptExecutor executor,ReviewAttemptReconciler reconciler)
{
    public async Task<ReviewJobExecution> RunAsync(StoredReviewRun run,ReviewJob job,byte[] requestBody,string actor,
        ReviewPriceQuote? price=null,ReviewUnknownRetry? unknownRetry=null,CancellationToken ct=default)
    {
        if(run.RunId!=lease.RunId)throw new ReviewAttemptConflictException("AttemptRunMismatch");
        if(job.ResultId<1||!Enum.IsDefined(job.Stage)||job.OptionCode is null
            ||(job.Stage==ReviewStage.Decision&&job.OptionCode!="")||(job.Stage==ReviewStage.Remarks&&string.IsNullOrWhiteSpace(job.OptionCode))
            ||requestBody is null||requestBody.Length==0)throw new ArgumentException("ExpertiseReview.JobInvalid");
        requestBody=requestBody.ToArray();
        using var linked=CancellationTokenSource.CreateLinkedTokenSource(ct,lease.LostToken);ct=linked.Token;
        await lease.CheckAsync(ct);
        var settings=ReviewPreparation.ParseSettings(run.Snapshot.SettingsJson);
        var row=run.Results.SingleOrDefault(x=>x.ResultId==job.ResultId)??throw new ReviewAttemptConflictException("AttemptResultUnavailable");
        var frozen=run.Snapshot.Cases.Single(x=>x.Source.QcRptSeq==row.QcRptSeq);
        var state=await results.GetAsync(job.ResultId,ct)??throw new ReviewAttemptConflictException("AttemptResultUnavailable");
        bool Complete()=>job.Stage==ReviewStage.Decision?state.Classification?.Status=="ok"
            :state.Projection.Remarks.Any(x=>x.Code==job.OptionCode&&x.Result.Status=="ok");
        if(Complete())
        {
            var source=state.Projection.Sources.SingleOrDefault(x=>x.Attempt.Job==job);
            return new(source is null?null:await attempts.GetAsync(source.Attempt,ct),state,false,false);
        }
        StoredReviewAttempt? latest=null;ReviewResponseAssessment? assessment=null;
        for(var number=1;number<=settings.Execution.MaxAttempts;number++)
        {
            var existing=await attempts.GetAsync(new(job,number),ct);if(existing is null)break;
            var recovery=await reconciler.ReconcileAsync(run,existing.Start.Key,ct);
            latest=recovery.Attempt;state=recovery.Result;assessment=recovery.Evaluation?.Assessment;
            if(Complete())return new(latest,state,false,false);
            if(assessment?.StopDispatch==true)
            {
                executor.Dispatch?.Stop();
                return new(latest,state,true,recovery.Disposition==ReviewRecoveryDisposition.EvidenceRequired);
            }
        }
        while(true)
        {
            ct.ThrowIfCancellationRequested();
            string? reason=null;var acknowledge=false;
            if(latest is not null)
            {
                var status=latest.Completion.Status;
                if(status==ReviewAttemptStatus.FatalFailure||assessment?.StopDispatch==true)
                {executor.Dispatch?.Stop();return new(latest,state,true,false);}
                if(status==ReviewAttemptStatus.ArtifactPending)return new(latest,state,false,true);
                if(status==ReviewAttemptStatus.Unknown)
                {
                    if(unknownRetry?.Attempt!=latest.Start.Key||latest.Start.Key.Number>=settings.Execution.MaxAttempts)
                        return new(latest,state,false,true);
                    if(string.IsNullOrWhiteSpace(unknownRetry.Reason)||!unknownRetry.AcknowledgePossibleDuplicateCost)
                        throw new ReviewAttemptConflictException("UnknownRetryConfirmationRequired");
                    reason=unknownRetry.Reason;acknowledge=true;
                }
                else if(status==ReviewAttemptStatus.RetryableFailure)
                {
                    if(latest.Start.Key.Number>=settings.Execution.MaxAttempts||assessment?.RetryNotBefore is not DateTimeOffset deadline)
                        return new(latest,state,false,false);
                    if(executor.Dispatch is not null)await executor.Dispatch.WaitUntilAsync(deadline,ct);
                    else while(deadline>DateTimeOffset.UtcNow)
                    {
                        var remaining=deadline-DateTimeOffset.UtcNow;
                        if(remaining<=TimeSpan.Zero)break;
                        await Task.Delay(remaining>TimeSpan.FromDays(1)?TimeSpan.FromDays(1):remaining,ct);
                    }
                }
                else return new(latest,state,false,false);
            }
            executor.Dispatch?.ThrowIfStopped();
            var key=new ReviewAttemptKey(job,(latest?.Start.Key.Number??0)+1);
            var request=new ReviewRequestReceipt(1,run.RunId,lease.OwnerId,key,frozen.InputHash,actor,requestBody,reason,acknowledge,price);
            var path=$"{run.RunId:N}/requests/{ReviewPreparation.Hash(ReviewPreparation.CanonicalJson(request))}.json";
            var reference=await artifacts.WriteJsonAsync(path,request,ct);
            var executed=await executor.ExecuteAsync(run,reference,ct);
            if(executed.Disposition!=ReviewAttemptStartDisposition.Created)
                throw new ReviewAttemptConflictException("AttemptConcurrentChange");
            latest=await attempts.GetAsync(key,ct)??throw new ReviewAttemptConflictException("AttemptNotFound");
            state=executed.Result!;assessment=executed.Evaluation!.Assessment;
            if(Complete())return new(latest,state,false,false);
        }
    }
}
