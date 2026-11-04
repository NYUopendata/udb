namespace IPWeb.Ulist.Application.ExpertiseReview;

public interface IReviewPreparationService
{
    Task<StoredReviewRun> PrepareAsync(ReviewScope scope, ReviewSettings settings, ReviewRules rules,
        string actor, CancellationToken cancellationToken = default);
}
