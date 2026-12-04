using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.Application.ExpertiseReview;

public sealed record ReviewPriceQuote(ReviewStage Stage,string Model,string Currency,string Version,ReviewTokenRates Rates);
public sealed record ReviewResponseAssessment(ReviewAttemptStatus? Status,bool StopDispatch,DateTimeOffset? RetryNotBefore,
    string? ErrorCode,string? UsageJson,decimal? EstimatedCost,string? Currency,string? PriceVersion,string? CostIssue);
