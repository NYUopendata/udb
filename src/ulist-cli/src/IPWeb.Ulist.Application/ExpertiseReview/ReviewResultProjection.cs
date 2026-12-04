using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.Application.ExpertiseReview;

public sealed record ReviewProjectionSource(ReviewAttemptKey Attempt, ReviewArtifactRef ResponseArtifact);
public sealed record ReviewResultProjection(int SchemaVersion, Classification? Model,
    IReadOnlyList<OptionRemark> Remarks, IReadOnlyList<ReviewProjectionSource> Sources);
public sealed record ReviewResultState(long ResultId, ReviewResultProjection Projection, Classification? Classification,
    RemarkAggregate? RemarkAggregate, bool NeedsReview, byte[] RowVersion);
public sealed class ReviewResultCommitUnknownException(Guid runId,long resultId,Exception inner)
    : Exception("ExpertiseReview.ResultCommitOutcomeUnknown",inner)
{
    public Guid RunId {get;}=runId;
    public long ResultId {get;}=resultId;
}

public interface IReviewResultStore
{
    Task<ReviewResultState> ProjectAsync(long resultId,ReviewResultProjection projection,byte[] expectedRowVersion,CancellationToken cancellationToken=default);
    Task<ReviewResultState?> GetAsync(long resultId,CancellationToken cancellationToken=default);
}
