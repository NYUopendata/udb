using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.Application.ExpertiseReview;

public sealed record ReviewEvaluatedAttempt(ReviewAttemptCompletion Completion, ReviewResponseAssessment Assessment,
    Classification? Model, RemarkResult? Remark);
