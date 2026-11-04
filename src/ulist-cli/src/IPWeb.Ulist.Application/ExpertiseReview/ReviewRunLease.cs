namespace IPWeb.Ulist.Application.ExpertiseReview;

public interface IReviewRunLeaseProvider
{
    Task<IReviewRunLease> AcquireAsync(Guid runId, CancellationToken cancellationToken = default);
}
public interface IReviewRunLease : IAsyncDisposable
{
    Guid RunId { get; }
    Guid OwnerId { get; }
    CancellationToken LostToken { get; }
    ReviewLeaseLossReason LossReason { get; }
    Task CheckAsync(CancellationToken cancellationToken = default);
}
public sealed record ReviewLeaseOptions(TimeSpan HeartbeatInterval, TimeSpan ProbeTimeout, TimeSpan Validity)
{
    public static ReviewLeaseOptions Default => new(TimeSpan.FromSeconds(2),TimeSpan.FromSeconds(5),TimeSpan.FromSeconds(15));
    public void Validate()
    {
        if(HeartbeatInterval<TimeSpan.FromMilliseconds(50) || HeartbeatInterval>TimeSpan.FromSeconds(60) || ProbeTimeout<TimeSpan.FromMilliseconds(50)
            || ProbeTimeout>TimeSpan.FromSeconds(30) || Validity>TimeSpan.FromMinutes(2)
            || HeartbeatInterval+ProbeTimeout>=Validity)
            throw new ArgumentException("ExpertiseReview.LeaseOptionsInvalid");
    }
}
public sealed class ReviewRunBusyException() : Exception("ExpertiseReview.RunBusy");
public enum ReviewLeaseLossReason { None, Disposed, Expired, ConnectionChanged, OwnershipChanged, ProbeFailed }
public sealed class ReviewRunLeaseLostException(ReviewLeaseLossReason reason=ReviewLeaseLossReason.ProbeFailed)
    : Exception("ExpertiseReview.RunLeaseLost")
{
    public ReviewLeaseLossReason Reason { get; } = reason;
}
