namespace IPWeb.Ulist.Application.ExpertiseReview;

public enum ReviewHttpOutcome { Received, NotSent, Unknown }
public sealed record ReviewHttpMetadata(ReviewHttpOutcome Outcome, long ElapsedMs, int? HttpStatus = null,
    string? ProviderRequestId = null, string? RetryAfter = null, string? ErrorCode = null, DateTimeOffset? CompletedAt = null);
public sealed record ReviewHttpExchange(byte[] Body, ReviewHttpMetadata Metadata);
public interface IReviewTransport
{
    Task<ReviewHttpExchange> SendAsync(ReviewStage stage, ReadOnlyMemory<byte> body, int timeoutSeconds,
        CancellationToken cancellationToken = default);
}
