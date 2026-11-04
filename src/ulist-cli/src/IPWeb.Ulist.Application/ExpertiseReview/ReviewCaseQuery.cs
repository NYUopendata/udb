namespace IPWeb.Ulist.Application.ExpertiseReview;

public interface IReviewCaseQuery
{
    Task<PreparedReview> PrepareAsync(ReviewScope scope, ReviewSettings settings, ReviewRules rules,
        CancellationToken cancellationToken = default);
}
