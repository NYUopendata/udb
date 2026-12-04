using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed class ReviewAttemptEvaluator(ReviewArtifactStore artifacts) : IReviewAttemptEvaluator
{
    public void ValidateRequest(StoredReviewRun run,ReviewRequestReceipt request,ReviewResultState? state=null)
    {
        static ReviewAttemptConflictException Mismatch()=>new("AttemptEvidenceMismatch");
        if(request.SchemaVersion!=1||request.RunId!=run.RunId||request.Attempt is null||request.Attempt.Job is null||request.Body is null)throw Mismatch();
        var row=run.Results.SingleOrDefault(x=>x.ResultId==request.Attempt.Job.ResultId)??throw Mismatch();
        var frozen=run.Snapshot.Cases.SingleOrDefault(x=>x.Source.QcRptSeq==row.QcRptSeq)??throw Mismatch();
        if(request.InputHash!=frozen.InputHash)throw Mismatch();
        var settings=ReviewPreparation.ParseSettings(run.Snapshot.SettingsJson);
        if(request.Attempt.Number<1||request.Attempt.Number>settings.Execution.MaxAttempts)throw Mismatch();
        var job=request.Attempt.Job;
        byte[] expected;
        if(job.Stage==ReviewStage.Decision)
        {
            if(job.OptionCode!="")throw Mismatch();
            expected=ReviewRequestBuilder.Decision(run.Snapshot,frozen.CaseId);
        }
        else if(job.Stage==ReviewStage.Remarks)
        {
            // The caller supplies the result read from IReviewResultStore, never a new model prediction.
            if(state?.ResultId!=row.ResultId||state.Classification is null)throw Mismatch();
            expected=ReviewRequestBuilder.Remark(run.Snapshot,frozen.CaseId,state.Classification,job.OptionCode);
        }
        else throw Mismatch();
        if(!request.Body.AsSpan().SequenceEqual(expected))throw Mismatch();
    }
    public async Task<ReviewEvaluatedAttempt> EvaluateAsync(StoredReviewRun run, StoredReviewAttemptStart started,
        ReviewArtifactRef response, ReviewResultState? state = null, CancellationToken ct = default)
    {
        static ReviewAttemptConflictException Mismatch()=>new("AttemptEvidenceMismatch");
        if(started.RequestArtifact is null)throw Mismatch();
        var request=await artifacts.ReadJsonAsync<ReviewRequestReceipt>(started.RequestArtifact,ct);
        var receipt=await artifacts.ReadJsonAsync<ReviewResponseReceipt>(response,ct);
        if(request.SchemaVersion!=1||receipt.SchemaVersion!=1||request.RunId!=run.RunId||receipt.RunId!=run.RunId
            ||request.Attempt!=started.Key||receipt.Attempt!=started.Key||request.Body is null
            ||Convert.ToHexStringLower(SHA256.HashData(request.Body))!=started.RequestHash||receipt.RequestHash!=started.RequestHash)
            throw Mismatch();
        ValidateRequest(run,request,state);
        var settings=ReviewPreparation.ParseSettings(run.Snapshot.SettingsJson);
        var rules=JsonSerializer.Deserialize<ReviewRules>(run.Snapshot.RulesJson,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase})!;
        var job=request.Attempt.Job;
        var assessment=ReviewResponseInspector.Inspect(receipt,request.Price,
            job.Stage==ReviewStage.Decision?settings.Decision.Model:settings.Remarks.Model,settings.Execution.MaxAttempts);
        var status=assessment.Status;var error=assessment.ErrorCode;
        Classification? model=null;RemarkResult? remark=null;
        if(status is null)
        {
            using var document=JsonDocument.Parse(request.Body);
            try
            {
                if(job.Stage==ReviewStage.Decision)
                {
                    model=settings.Decision.Method=="choice"
                        ?ReviewResponseParser.Choice(receipt.Body,document.RootElement,rules.Standards)
                        :ReviewResponseParser.Predicate(receipt.Body,document.RootElement,settings.Decision.Threshold!.Value,rules.Standards);
                    status=model.Status=="refusal"?ReviewAttemptStatus.Refused:ReviewAttemptStatus.Succeeded;
                }
                else
                {
                    remark=ReviewResponseParser.Remark(receipt.Body,document.RootElement);
                    status=remark.Status=="refusal"?ReviewAttemptStatus.Refused:ReviewAttemptStatus.Succeeded;
                }
                if(status==ReviewAttemptStatus.Refused)error="ModelRefused";
            }
            catch(ReviewResponseFormatException)
            {
                status=ReviewAttemptStatus.InvalidResponse;error="InvalidModelResponse";
            }
        }
        var http=receipt.Http;
        var completion=new ReviewAttemptCompletion(status.Value,http?.ElapsedMs,http?.HttpStatus,error,http?.ProviderRequestId,
            assessment.UsageJson,assessment.EstimatedCost,assessment.Currency,assessment.PriceVersion,response);
        return new(completion,assessment,model,remark);
    }
}
