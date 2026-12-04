using System.Text;
using System.Text.Json.Nodes;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class ReviewResponseInspectorTests
{
    private static readonly DateTimeOffset Now=new(2026,11,4,0,0,0,TimeSpan.Zero);
    private static ReviewPriceQuote Price=>new(ReviewStage.Decision,"fixture-model","USD","synthetic-v1",new(2m,0.5m,3m,4m,5m));
    private const string Usage="{\"input_tokens\":1000,\"input_tokens_details\":{\"cached_tokens\":200,\"cache_write_tokens\":300,\"cache_write_tokens_details\":{\"ttl_30m_tokens\":100,\"ttl_12h_tokens\":200}},\"output_tokens\":100,\"output_tokens_details\":{\"reasoning_tokens\":50},\"total_tokens\":1100}";
    private static ReviewResponseReceipt Receipt(int status=200,string? raw=null,string? retry=null,int attempt=1)
        =>new(1,Guid.NewGuid(),new(new(1,ReviewStage.Decision,""),attempt),new string('a',64),Encoding.UTF8.GetBytes(raw??"{\"usage\":"+Usage+",\"answers\":[]}"),
            new(ReviewHttpOutcome.Received,123,status,"request-fixture",retry,CompletedAt:Now));
    private static ReviewResponseAssessment Inspect(ReviewResponseReceipt response,ReviewPriceQuote? price=null)=>ReviewResponseInspector.Inspect(response,price,"fixture-model",3);
    [Fact]
    public void CostUsesDisjointInputCategoriesAndDoesNotDoubleCountReasoning()
    {
        Assert.Equal(0.0027m,ReviewCostRules.Calculate(new(1000,200,100,200,100),Price.Rates));
        var result=Inspect(Receipt(),Price);
        Assert.Null(result.Status);Assert.Null(result.CostIssue);Assert.Equal(0.0027m,result.EstimatedCost);
        Assert.Equal("USD",result.Currency);Assert.Equal("synthetic-v1",result.PriceVersion);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(Usage),JsonNode.Parse(result.UsageJson!)));
    }
    [Theory]
    [InlineData(400)]
    [InlineData(401)]
    [InlineData(403)]
    [InlineData(404)]
    [InlineData(422)]
    [InlineData(301)]
    [InlineData(308)]
    public void FatalHttpStopsDispatchAndPreservesUsage(int status)
    {
        var result=Inspect(Receipt(status),Price);Assert.Equal(ReviewAttemptStatus.FatalFailure,result.Status);Assert.True(result.StopDispatch);
        Assert.NotNull(result.UsageJson);Assert.Equal(0.0027m,result.EstimatedCost);Assert.Null(result.RetryNotBefore);
    }
    [Theory]
    [InlineData("insufficient_quota")]
    [InlineData("credit_balance_exhausted")]
    [InlineData("organization_spend_limit_exceeded")]
    [InlineData("project_spend_limit_exceeded")]
    [InlineData("organization_usage_limit_exceeded")]
    public void Quota429IsFatalEvenWithRetryAfter(string code)
    {
        var result=Inspect(Receipt(429,"{\"error\":{\"code\":\""+code+"\",\"message\":\"private-marker\"}}","30"));
        Assert.Equal(ReviewAttemptStatus.FatalFailure,result.Status);Assert.True(result.StopDispatch);Assert.Null(result.RetryNotBefore);
        Assert.Equal("QuotaExhausted",result.ErrorCode);Assert.DoesNotContain("private-marker",result.ToString());
    }
    [Theory]
    [InlineData(429)]
    [InlineData(500)]
    [InlineData(502)]
    [InlineData(503)]
    [InlineData(504)]
    public void TransientHttpWaitsFullRetryAfterAndStopsAtAttemptLimit(int status)
    {
        var result=Inspect(Receipt(status,retry:"120"));Assert.Equal(ReviewAttemptStatus.RetryableFailure,result.Status);Assert.False(result.StopDispatch);
        Assert.Equal(Now.AddSeconds(120),result.RetryNotBefore);
        Assert.Null(Inspect(Receipt(status,retry:"120",attempt:3)).RetryNotBefore);
    }
    [Theory]
    [InlineData(null,2)]
    [InlineData("0",0)]
    [InlineData("Wed, 04 Nov 2026 00:01:00 GMT",60)]
    [InlineData("Tue, 03 Nov 2026 23:59:00 GMT",0)]
    public void RetryAfterSupportsSecondsDateAndAbsentBackoff(string? header,int seconds)
        =>Assert.Equal(Now.AddSeconds(seconds),Inspect(Receipt(429,retry:header,attempt:2)).RetryNotBefore);
    [Theory]
    [InlineData("bad")]
    [InlineData("-1")]
    [InlineData("1.5")]
    [InlineData("999999999999999999999999999999")]
    public void UnusableRetryAfterNeverFallsBackToEarlierRetry(string header)
    {
        var result=Inspect(Receipt(429,retry:header));Assert.Null(result.RetryNotBefore);Assert.True(result.StopDispatch);
        Assert.Equal("RetryAfterInvalid",result.ErrorCode);
    }
    [Theory]
    [InlineData("{}","UsageMissing")]
    [InlineData("{\"usage\":null}","UsageMissing")]
    [InlineData("{\"usage\":{}}","UsageIncomplete")]
    [InlineData("{\"usage\":[]}","UsageInvalid")]
    [InlineData("{\"usage\":{\"input_tokens\":true}}","UsageInvalid")]
    public void MissingOrInvalidUsageIsNotZero(string raw,string reason)
    {
        var result=Inspect(Receipt(raw:raw),Price);Assert.Null(result.EstimatedCost);Assert.Equal(reason,result.CostIssue);
    }
    [Fact]
    public void ParseFailureDoesNotEraseValidUsageAndMissingPricesRemainUnknown()
    {
        var receipt=Receipt(raw:"{\"usage\":"+Usage+",\"answers\":\"invalid\"}");var result=Inspect(receipt);
        Assert.NotNull(result.UsageJson);Assert.Null(result.EstimatedCost);Assert.Equal("PriceMissing",result.CostIssue);
    }
    [Fact]
    public void AmbiguousOrTruncatedJsonCannotInventUsage()
    {
        foreach(var raw in new[]{"{\"usage\":"+Usage, "{\"usage\":"+Usage+",\"usage\":{}}"})
        {
            var result=Inspect(Receipt(raw:raw),Price);Assert.Equal(ReviewAttemptStatus.InvalidResponse,result.Status);
            Assert.Null(result.UsageJson);Assert.Null(result.EstimatedCost);
        }
    }
    [Fact]
    public void UnknownTransportDoesNotRetryEvenIfBodyLooksComplete()
    {
        var receipt=Receipt();receipt=receipt with{Http=receipt.Http! with{Outcome=ReviewHttpOutcome.Unknown,ErrorCode="Timeout"}};
        var result=Inspect(receipt,Price);Assert.Equal(ReviewAttemptStatus.Unknown,result.Status);Assert.Null(result.RetryNotBefore);Assert.Null(result.EstimatedCost);
        Assert.NotNull(result.UsageJson);
    }
    [Theory]
    [InlineData("cached-missing","UsageIncomplete")]
    [InlineData("write-missing","UsageIncomplete")]
    [InlineData("write-details-missing","UsageIncomplete")]
    [InlineData("negative","UsageInvalid")]
    [InlineData("fraction","UsageInvalid")]
    [InlineData("overflow","UsageInvalid")]
    [InlineData("sum","UsageInvalid")]
    [InlineData("write-sum","UsageInvalid")]
    [InlineData("total","UsageInvalid")]
    [InlineData("reasoning","UsageInvalid")]
    public void InvalidTokenBreakdownKeepsEvidenceButCostUnknown(string variant,string issue)
    {
        var usage=JsonNode.Parse(Usage)!;var details=usage["input_tokens_details"]!;
        switch(variant)
        {
            case "cached-missing":details.AsObject().Remove("cached_tokens");break;
            case "write-missing":details.AsObject().Remove("cache_write_tokens");break;
            case "write-details-missing":details.AsObject().Remove("cache_write_tokens_details");break;
            case "negative":usage["input_tokens"]=-1;break;
            case "fraction":usage["input_tokens"]=1.5;break;
            case "overflow":usage["input_tokens"]=JsonNode.Parse("9223372036854775808");break;
            case "sum":details["cached_tokens"]=900;break;
            case "write-sum":details["cache_write_tokens_details"]!["ttl_30m_tokens"]=1;break;
            case "total":usage["total_tokens"]=1;break;
            case "reasoning":usage["output_tokens_details"]!["reasoning_tokens"]=101;break;
        }
        var result=Inspect(Receipt(raw:"{\"usage\":"+usage.ToJsonString()+"}"),Price);
        Assert.NotNull(result.UsageJson);Assert.Null(result.EstimatedCost);Assert.Equal(issue,result.CostIssue);
    }
    [Theory]
    [InlineData("stage")]
    [InlineData("model")]
    [InlineData("currency")]
    [InlineData("version")]
    [InlineData("rate")]
    public void MismatchedOrInvalidPriceIsNotSilentlyApplied(string variant)
    {
        var price=variant switch{"stage"=>Price with{Stage=ReviewStage.Remarks},"model"=>Price with{Model="other-model"},
            "currency"=>Price with{Currency="usd"},"version"=>Price with{Version=""},_=>Price with{Rates=Price.Rates with{Input=-1m}}};
        var result=Inspect(Receipt(),price);Assert.Null(result.EstimatedCost);Assert.Equal("PriceInvalid",result.CostIssue);Assert.NotNull(result.UsageJson);
    }
    [Fact]
    public void ExplicitZeroIsKnownButAbsentCountersAreNot()
    {
        const string raw="{\"usage\":{\"input_tokens\":0,\"output_tokens\":0,\"input_tokens_details\":{\"cached_tokens\":0,\"cache_write_tokens\":0}}}";
        var result=Inspect(Receipt(raw:raw),Price);Assert.Equal(0m,result.EstimatedCost);Assert.Null(result.CostIssue);
    }
    [Fact]
    public void SqlCapacityIsCheckedExactlyWithoutRoundingOrDecimalUnderflow()
    {
        var usage=new ReviewTokenUsage(1,0,0,0,0);
        Assert.Equal(0.00000001m,ReviewCostRules.Calculate(usage,new(0.01m,0,0,0,0)));
        foreach(var price in new[]{0.025m,0.0000000000000000000000000001m})
            Assert.Equal("CostNotRepresentable",Assert.Throws<ArgumentException>(()=>ReviewCostRules.Calculate(usage,new(price,0,0,0,0))).Message);
        Assert.Equal(0.00000001m,ReviewCostRules.Calculate(usage with{Output=1},new(0.005m,0,0,0,0.005m)));
        Assert.Equal(999999999999.99999999m,ReviewCostRules.Calculate(usage with{Input=1000000},new(999999999999.99999999m,0,0,0,0)));
        Assert.Equal("CostNotRepresentable",Assert.Throws<ArgumentException>(()=>ReviewCostRules.Calculate(usage with{Input=1000000},new(1000000000000m,0,0,0,0))).Message);
        Assert.Equal(92233720368.54775807m,ReviewCostRules.Calculate(usage with{Input=long.MaxValue},new(0.01m,0,0,0,0)));
        Assert.Equal("UsageInvalid",Assert.Throws<ArgumentException>(()=>ReviewCostRules.Calculate(new(long.MaxValue,long.MaxValue,1,0,0),Price.Rates)).Message);
    }
    [Fact]
    public void MissingTransportOrCompletionTimeCannotScheduleRetry()
    {
        var receipt=Receipt(429,retry:"30");
        Assert.Equal(ReviewAttemptStatus.Unknown,Inspect(receipt with{Http=null}).Status);
        var result=Inspect(receipt with{Http=receipt.Http! with{CompletedAt=null}});
        Assert.Null(result.RetryNotBefore);Assert.True(result.StopDispatch);Assert.Equal("ResponseTimeMissing",result.ErrorCode);
    }
    [Fact]
    public void NotSentAndUnexpectedHttpAreNotAutomaticallyRetried()
    {
        var receipt=Receipt();var notSent=Inspect(receipt with{Http=receipt.Http! with{Outcome=ReviewHttpOutcome.NotSent}});
        Assert.Equal(ReviewAttemptStatus.RetryableFailure,notSent.Status);Assert.Null(notSent.RetryNotBefore);Assert.Null(notSent.EstimatedCost);
        Assert.Equal(ReviewAttemptStatus.InvalidResponse,Inspect(Receipt(418)).Status);
    }
    [Fact]
    public void UsageSurvivesMalformedSemanticResponseAndDuplicateAnswerFields()
    {
        var receipt=Receipt(raw:"{\"usage\":"+Usage+",\"answers\":[{\"name\":\"x\",\"name\":\"y\"}]}");
        var result=Inspect(receipt,Price);Assert.Equal(ReviewAttemptStatus.InvalidResponse,result.Status);
        Assert.Equal("AmbiguousJson",result.ErrorCode);Assert.NotNull(result.UsageJson);Assert.Equal(0.0027m,result.EstimatedCost);
    }
    [Fact]
    public void UnsupportedToolBillingRemainsUnknown()
    {
        var result=Inspect(Receipt(raw:"{\"usage\":"+Usage+",\"tool_usage\":{\"web_search\":{\"num_requests\":1}}}"),Price);
        Assert.Null(result.EstimatedCost);Assert.Equal("UnsupportedToolUsage",result.CostIssue);
    }
}
