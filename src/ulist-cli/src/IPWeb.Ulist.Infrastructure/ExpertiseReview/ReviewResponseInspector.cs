using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public static class ReviewResponseInspector
{
    private static readonly HashSet<string> QuotaCodes=["insufficient_quota","credit_balance_exhausted","organization_spend_limit_exceeded","project_spend_limit_exceeded","organization_usage_limit_exceeded"];
    private static JsonElement Get(JsonElement value,string name)=>value.ValueKind==JsonValueKind.Object&&value.TryGetProperty(name,out var found)?found:default;
    private static string? Text(JsonElement value)=>value.ValueKind==JsonValueKind.String?value.GetString():null;
    private static bool Duplicates(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object)
        {
            var names=new HashSet<string>(StringComparer.Ordinal);
            foreach(var property in value.EnumerateObject())if(!names.Add(property.Name)||Duplicates(property.Value))return true;
        }
        if(value.ValueKind==JsonValueKind.Array)foreach(var item in value.EnumerateArray())if(Duplicates(item))return true;
        return false;
    }
    private static long Count(JsonElement parent,string name)
    {
        var value=Get(parent,name);
        if(value.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)throw new ArgumentException("UsageIncomplete");
        if(value.ValueKind!=JsonValueKind.Number||!value.TryGetInt64(out var count)||count<0)throw new ArgumentException("UsageInvalid");
        return count;
    }
    private static ReviewTokenUsage Tokens(JsonElement usage)
    {
        var input=Count(usage,"input_tokens");var output=Count(usage,"output_tokens");var details=Get(usage,"input_tokens_details");
        if(details.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)throw new ArgumentException("UsageIncomplete");
        if(details.ValueKind!=JsonValueKind.Object)throw new ArgumentException("UsageInvalid");
        var cached=Count(details,"cached_tokens");var written=Count(details,"cache_write_tokens");
        var writes=Get(details,"cache_write_tokens_details");long shortWrite=0,longWrite=0;
        // A reported zero total proves both write categories zero; missing positive breakdown is unknown.
        if(written!=0||writes.ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Null))
        {
            if(writes.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)throw new ArgumentException("UsageIncomplete");
            if(writes.ValueKind!=JsonValueKind.Object)throw new ArgumentException("UsageInvalid");
            shortWrite=Count(writes,"ttl_30m_tokens");longWrite=Count(writes,"ttl_12h_tokens");
            if((BigInteger)shortWrite+longWrite!=written)throw new ArgumentException("UsageInvalid");
        }
        if((BigInteger)cached+written>input)throw new ArgumentException("UsageInvalid");
        if(Get(usage,"total_tokens").ValueKind!=JsonValueKind.Undefined && (BigInteger)Count(usage,"total_tokens")!=(BigInteger)input+output)throw new ArgumentException("UsageInvalid");
        var outputDetails=Get(usage,"output_tokens_details");
        if(outputDetails.ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Null))
        {
            if(outputDetails.ValueKind!=JsonValueKind.Object)throw new ArgumentException("UsageInvalid");
            if(Get(outputDetails,"reasoning_tokens").ValueKind!=JsonValueKind.Undefined&&Count(outputDetails,"reasoning_tokens")>output)throw new ArgumentException("UsageInvalid");
        }
        return new(input,cached,shortWrite,longWrite,output);
    }
    public static ReviewResponseAssessment Inspect(ReviewResponseReceipt response,ReviewPriceQuote? price,string requestedModel,int maxAttempts)
    {
        if(response.SchemaVersion!=1||response.Body is null||response.Attempt is null||response.Attempt.Job is null||response.Attempt.Number<1
            ||!Enum.IsDefined(response.Attempt.Job.Stage)||maxAttempts is <1 or >10||string.IsNullOrWhiteSpace(requestedModel)||response.Http?.ElapsedMs<0)
            throw new ArgumentException("ExpertiseReview.ResponseAssessmentInvalid");
        JsonDocument? document=null;JsonElement root=default;string? jsonError=null,usageJson=null,costIssue=null;
        ReviewTokenUsage? tokens=null;
        try{document=JsonDocument.Parse(new UTF8Encoding(false,true).GetString(response.Body));root=document.RootElement;}
        catch(Exception ex) when(ex is JsonException or DecoderFallbackException){jsonError="InvalidJson";}
        using(document)
        {
            if(jsonError is null && root.ValueKind!=JsonValueKind.Object)jsonError="JsonObjectRequired";
            if(jsonError is null && Duplicates(root))jsonError="AmbiguousJson";
            var usage=Get(root,"usage");
            if(root.ValueKind==JsonValueKind.Object&&root.EnumerateObject().Count(x=>x.Name=="usage")>1)costIssue="UsageInvalid";
            else if(usage.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)costIssue="UsageMissing";
            else if(usage.ValueKind!=JsonValueKind.Object||Duplicates(usage))costIssue="UsageInvalid";
            else
            {
                usageJson=ReviewPreparation.CanonicalJson(usage);
                try{tokens=Tokens(usage);}catch(ArgumentException ex){costIssue=ex.Message;}
            }
            decimal? cost=null;string? currency=null,version=null;
            if(tokens is not null)
            {
                if(response.Http?.Outcome!=ReviewHttpOutcome.Received)costIssue="HttpIncomplete";
                else if(price is null)costIssue="PriceMissing";
                else if(price.Stage!=response.Attempt.Job.Stage||string.IsNullOrWhiteSpace(price.Model)||price.Model!=requestedModel||price.Rates is null
                    ||string.IsNullOrWhiteSpace(price.Version)||price.Version.Length>100||price.Version.Any(char.IsControl)
                    ||price.Currency is not {Length:3}||price.Currency.Any(c=>c is <'A' or >'Z'))costIssue="PriceInvalid";
                else if(Get(root,"tool_usage").ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Null))costIssue="UnsupportedToolUsage";
                else
                {
                    try{cost=ReviewCostRules.Calculate(tokens,price.Rates);currency=price.Currency;version=price.Version;}
                    catch(ArgumentException ex){costIssue=ex.Message;}
                }
            }
            ReviewResponseAssessment Result(ReviewAttemptStatus? status,bool stop=false,DateTimeOffset? retry=null,string? error=null)
                =>new(status,stop,retry,error,usageJson,cost,currency,version,costIssue);
            var http=response.Http;
            if(http is null)return Result(ReviewAttemptStatus.Unknown,error:"HttpMetadataMissing");
            if(http.Outcome==ReviewHttpOutcome.Unknown)return Result(ReviewAttemptStatus.Unknown,error:http.ErrorCode is "Timeout" or "Cancelled"?http.ErrorCode:"TransportFailure");
            if(http.Outcome==ReviewHttpOutcome.NotSent)return Result(ReviewAttemptStatus.RetryableFailure,
                http.ErrorCode=="DispatchStopped",error:http.ErrorCode=="DispatchStopped"?"DispatchStopped":"CancelledBeforeSend");
            if(http.Outcome!=ReviewHttpOutcome.Received||http.HttpStatus is null or <100 or >599)throw new ArgumentException("ExpertiseReview.ResponseAssessmentInvalid");
            var errorObject=Get(root,"error");
            if(QuotaCodes.Contains(Text(Get(errorObject,"code"))??"")||Text(Get(errorObject,"type"))=="insufficient_quota")
                return Result(ReviewAttemptStatus.FatalFailure,true,error:"QuotaExhausted");
            var statusCode=http.HttpStatus.Value;
            if(statusCode is >=300 and <400 or 400 or 401 or 403 or 404 or 422)return Result(ReviewAttemptStatus.FatalFailure,true,error:"Http"+statusCode);
            if(statusCode is 429 or 500 or 502 or 503 or 504)
            {
                if(response.Attempt.Number>=maxAttempts)return Result(ReviewAttemptStatus.RetryableFailure,error:"Http"+statusCode);
                if(http.CompletedAt is not DateTimeOffset completed)return Result(ReviewAttemptStatus.RetryableFailure,true,error:"ResponseTimeMissing");
                try
                {
                    DateTimeOffset retry;
                    if(http.RetryAfter is null)retry=completed.AddSeconds(1L<<(response.Attempt.Number-1));
                    else
                    {
                        var header=http.RetryAfter.Trim();
                        if(header.Length>0&&header.All(char.IsAsciiDigit)&&long.TryParse(header,NumberStyles.None,CultureInfo.InvariantCulture,out var seconds))retry=completed.AddSeconds(seconds);
                        else if(DateTimeOffset.TryParseExact(header,"r",CultureInfo.InvariantCulture,DateTimeStyles.AssumeUniversal|DateTimeStyles.AdjustToUniversal,out var date))retry=date<completed?completed:date;
                        else return Result(ReviewAttemptStatus.RetryableFailure,true,error:"RetryAfterInvalid");
                    }
                    return Result(ReviewAttemptStatus.RetryableFailure,retry:retry,error:"Http"+statusCode);
                }
                catch(ArgumentOutOfRangeException){return Result(ReviewAttemptStatus.RetryableFailure,true,error:"RetryAfterInvalid");}
            }
            if(statusCode is <200 or >=300)return Result(ReviewAttemptStatus.InvalidResponse,error:"Http"+statusCode);
            return jsonError is null?Result(null):Result(ReviewAttemptStatus.InvalidResponse,error:jsonError);
        }
    }
}
