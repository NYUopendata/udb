using System.Text.Json;
using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.Application.ExpertiseReview;

public enum ReviewRunStatus { Prepared, Running, Completed, Partial, Failed, Cancelled }
public sealed record ReviewRunState(ReviewRunStatus Status,DateTimeOffset? StartedAt,DateTimeOffset? FinishedAt);
public interface IReviewRunStateStore
{
    Task<ReviewRunState> GetAsync(CancellationToken ct=default);
    Task<ReviewRunState> BeginAsync(CancellationToken ct=default);
    Task<ReviewRunState> FinishAsync(ReviewRunStatus status,CancellationToken ct=default);
}
public interface IReviewRunRequests
{
    byte[] Build(StoredReviewRun run,ReviewJob job,ReviewResultState state);
}
public sealed record ReviewRunExecution(ReviewRunStatus Status,int Cases,int CompletedCases,int DecisionJobs,int RemarkJobs,
    int SuccessfulJobs,int EvidenceRequiredJobs,string? ErrorCode);
public sealed class ReviewRunStateCommitUnknownException(Guid runId,Exception inner)
    : Exception("ExpertiseReview.RunStateCommitOutcomeUnknown",inner)
{
    public Guid RunId {get;}=runId;
}
public sealed class ReviewRunCoordinator(IReviewRunLease lease,IReviewArtifactStore artifacts,IReviewAttemptStore attempts,
    IReviewResultStore results,IReviewAttemptEvaluator evaluator,IReviewTransport transport,IReviewRunRequests requests,IReviewRunStateStore states)
{
    private int executing;
    public async Task<ReviewRunExecution> RunAsync(StoredReviewRun run,string actor,ReviewPriceQuote? decisionPrice=null,
        ReviewPriceQuote? remarkPrice=null,IReadOnlyList<ReviewUnknownRetry>? unknownRetries=null,CancellationToken ct=default)
    {
        if(Interlocked.CompareExchange(ref executing,1,0)!=0)throw new ReviewRunBusyException();
        try{return await ExecuteAsync(run,actor,decisionPrice,remarkPrice,unknownRetries??[],ct);}
        finally{Volatile.Write(ref executing,0);}
    }
    private async Task<ReviewRunExecution> ExecuteAsync(StoredReviewRun run,string actor,ReviewPriceQuote? decisionPrice,
        ReviewPriceQuote? remarkPrice,IReadOnlyList<ReviewUnknownRetry> unknownRetries,CancellationToken ct)
    {
        if(run.RunId!=lease.RunId)throw new ReviewAttemptConflictException("AttemptRunMismatch");
        if(string.IsNullOrWhiteSpace(actor))throw new ArgumentException("ExpertiseReview.ActorRequired");
        var settings=ReviewPreparation.ParseSettings(run.Snapshot.SettingsJson);
        var rules=JsonSerializer.Deserialize<ReviewRules>(run.Snapshot.RulesJson,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase})!;
        var confirmations=new Dictionary<ReviewJob,ReviewUnknownRetry>();
        foreach(var retry in unknownRetries)
            if(!run.Results.Any(x=>x.ResultId==retry.Attempt.Job.ResultId)||retry.Attempt.Number<1
                ||retry.Attempt.Number>settings.Execution.MaxAttempts||!Enum.IsDefined(retry.Attempt.Job.Stage)
                ||(retry.Attempt.Job.Stage==ReviewStage.Decision?retry.Attempt.Job.OptionCode!="":string.IsNullOrWhiteSpace(retry.Attempt.Job.OptionCode))
                ||string.IsNullOrWhiteSpace(retry.Reason)
                ||!retry.AcknowledgePossibleDuplicateCost||!confirmations.TryAdd(retry.Attempt.Job,retry))
                throw new ReviewAttemptConflictException("UnknownRetryConfirmationInvalid");
        ct.ThrowIfCancellationRequested();
        using var control=new ReviewDispatchControl();
        var executor=new ReviewAttemptExecutor(lease,artifacts,attempts,results,evaluator,transport,control);
        var runner=new ReviewJobRunner(lease,artifacts,attempts,results,executor,new ReviewAttemptReconciler(lease,artifacts,attempts,results,evaluator));
        string? error=null;
        Exception? commitUnknown=null;
        bool Stopped()=>control.IsStopped||ct.IsCancellationRequested||lease.LostToken.IsCancellationRequested;
        async Task<ReviewResultState> Read(long id)=>await results.GetAsync(id,CancellationToken.None)
            ??throw new ReviewAttemptConflictException("AttemptResultUnavailable");
        IReadOnlyList<ReviewJob> Remarks(ReviewResultState state)
        {
            if(state.Classification?.Status!="ok" || settings.Remarks.Method=="single"&&state.Classification.Codes.Count!=1)return [];
            var row=run.Results.Single(x=>x.ResultId==state.ResultId);
            var frozen=run.Snapshot.Cases.Single(x=>x.Source.QcRptSeq==row.QcRptSeq);
            return ExpertiseRemarkRules.Plan(settings.Remarks.Method,frozen.CaseId,state.Classification,rules.Options.Keys.Append("K").ToHashSet(StringComparer.Ordinal))
                .Select(x=>new ReviewJob(state.ResultId,ReviewStage.Remarks,x.Code)).ToArray();
        }
        async Task Dispatch(ReviewJob job)
        {
            if(Stopped())return;
            try
            {
                var state=await Read(job.ResultId);
                var result=await runner.RunAsync(run,job,requests.Build(run,job,state),actor,
                    job.Stage==ReviewStage.Decision?decisionPrice:remarkPrice,confirmations.GetValueOrDefault(job),ct);
                if(result.StopDispatch){Interlocked.CompareExchange(ref error,"ExpertiseReview.FatalResponse",null);control.Stop();}
            }
            catch(Exception ex) when(ex is ReviewAttemptCommitUnknownException or ReviewResultCommitUnknownException)
            {
                Interlocked.CompareExchange(ref commitUnknown,ex,null);control.Stop();
            }
            catch(ReviewDispatchStoppedException){control.Stop();}
            catch(OperationCanceledException) when(ct.IsCancellationRequested||lease.LostToken.IsCancellationRequested){control.Stop();}
            catch(Exception)
            {
                // Do not abandon sibling HTTP calls or expose provider/input text in the RUN summary.
                Interlocked.CompareExchange(ref error,"ExpertiseReview.RunExecutionFailed",null);control.Stop();
            }
        }
        var initial=await states.BeginAsync(ct);
        if(initial.Status!=ReviewRunStatus.Completed)
        {
            foreach(var row in run.Results)
            {
                if(Stopped())break;
                await Dispatch(new(row.ResultId,ReviewStage.Decision,""));
            }
            if(!Stopped())await Parallel.ForEachAsync(run.Results,new ParallelOptions{MaxDegreeOfParallelism=settings.Execution.ResponsesWorkers},async(row,_)=>
            {
                if(Stopped())return;
                try
                {
                    foreach(var job in Remarks(await Read(row.ResultId)))
                    {
                        if(Stopped())break;
                        await Dispatch(job);
                    }
                }
                catch(Exception){Interlocked.CompareExchange(ref error,"ExpertiseReview.RunExecutionFailed",null);control.Stop();}
            });
        }
        // All admitted HTTP calls have drained. A lost owner cannot publish a final status.
        if(commitUnknown is not null)System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(commitUnknown).Throw();
        await lease.CheckAsync(CancellationToken.None);
        var complete=0;var remarkJobs=0;var successful=0;var evidence=0;
        foreach(var row in run.Results)
        {
            var state=await Read(row.ResultId);var remarks=Remarks(state);remarkJobs+=remarks.Count;
            if(state.Classification?.Status=="ok")successful++;
            successful+=remarks.Count(j=>state.Projection.Remarks.Any(x=>x.Code==j.OptionCode&&x.Result.Status=="ok"));
            if(state.Classification?.Status=="ok"&&state.RemarkAggregate?.Status=="ok")complete++;
            foreach(var job in new[]{new ReviewJob(row.ResultId,ReviewStage.Decision,"")}.Concat(remarks))
            {
                StoredReviewAttempt? latest=null;
                for(var n=1;n<=settings.Execution.MaxAttempts;n++)
                {
                    var attempt=await attempts.GetAsync(new(job,n),CancellationToken.None);if(attempt is null)break;latest=attempt;
                }
                if(latest?.Completion.Status is ReviewAttemptStatus.Started or ReviewAttemptStatus.Unknown or ReviewAttemptStatus.ArtifactPending)evidence++;
            }
        }
        if(initial.Status==ReviewRunStatus.Completed&&complete!=run.Results.Count)
            throw new ReviewAttemptConflictException("RunCompletionUnproven");
        var status=initial.Status==ReviewRunStatus.Completed?ReviewRunStatus.Completed
            :ct.IsCancellationRequested?ReviewRunStatus.Cancelled
            :control.IsStopped||error is not null?ReviewRunStatus.Failed
            :complete==run.Results.Count?ReviewRunStatus.Completed:ReviewRunStatus.Partial;
        if(initial.Status!=ReviewRunStatus.Completed)await states.FinishAsync(status,CancellationToken.None);
        return new(status,run.Results.Count,complete,run.Results.Count,remarkJobs,successful,evidence,error);
    }
}
