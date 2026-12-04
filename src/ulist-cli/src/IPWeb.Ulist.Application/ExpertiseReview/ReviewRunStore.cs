namespace IPWeb.Ulist.Application.ExpertiseReview;

public sealed record StoredReviewCase(long ResultId, int QcRptSeq, string DecisionStatus, string RemarkStatus,
    byte[] RowVersion);
public sealed record StoredReviewRun(Guid RunId, string Status, PreparedReview Snapshot,
    IReadOnlyList<StoredReviewCase> Results);

public interface IReviewRunStore
{
    Task<StoredReviewRun> SaveAsync(PreparedReview snapshot, string actor, CancellationToken cancellationToken = default);
    Task<StoredReviewRun?> FindByKeyAsync(string runKey, CancellationToken cancellationToken = default);
}

public sealed class ReviewCommitOutcomeUnknownException(string runKey, Exception innerException)
    : Exception("ExpertiseReview.CommitOutcomeUnknown", innerException)
{
    public string RunKey { get; } = runKey;
}
