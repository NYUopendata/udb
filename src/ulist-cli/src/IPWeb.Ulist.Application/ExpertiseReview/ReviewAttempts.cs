namespace IPWeb.Ulist.Application.ExpertiseReview;

public enum ReviewStage { Decision, Remarks }
public sealed record ReviewJob(long ResultId, ReviewStage Stage, string OptionCode);
public sealed record ReviewAttemptKey(ReviewJob Job, int Number);
public sealed record ReviewArtifactRef(string Path, string Sha256);
public sealed record ReviewRequestReceipt(int SchemaVersion, Guid RunId, Guid OwnerId, ReviewAttemptKey Attempt,
    string InputHash, string Actor, byte[] Body, string? UnknownRetryReason = null, bool AcknowledgePossibleDuplicateCost = false, ReviewPriceQuote? Price = null);
public sealed record ReviewResponseReceipt(int SchemaVersion, Guid RunId, ReviewAttemptKey Attempt, string RequestHash, byte[] Body,
    ReviewHttpMetadata? Http = null);

public enum ReviewAttemptStartDisposition { Created, AlreadyRecorded, JobComplete }
public sealed record StoredReviewAttemptStart(long AttemptId, ReviewAttemptKey Key, string Status,
    string RequestHash, ReviewArtifactRef? RequestArtifact, DateTimeOffset StartedAt);
public sealed record ReviewAttemptStart(ReviewAttemptStartDisposition Disposition, StoredReviewAttemptStart? Attempt);
public sealed class ReviewAttemptConflictException(string code) : Exception("ExpertiseReview." + code);
public sealed class ReviewAttemptCommitUnknownException(Guid runId, ReviewAttemptKey key, Exception inner)
    : Exception("ExpertiseReview.AttemptCommitOutcomeUnknown", inner)
{
    public Guid RunId { get; } = runId;
    public ReviewAttemptKey Key { get; } = key;
}

public enum ReviewAttemptStatus { Started, Succeeded, RetryableFailure, FatalFailure, Refused, InvalidResponse, Unknown, ArtifactPending }
public sealed record ReviewAttemptCompletion(ReviewAttemptStatus Status, long? ElapsedMs = null, int? HttpStatus = null,
    string? ErrorCode = null, string? ProviderRequestId = null, string? UsageJson = null, decimal? EstimatedCost = null,
    string? Currency = null, string? PriceVersion = null, ReviewArtifactRef? ResponseArtifact = null);
public sealed record StoredReviewAttempt(StoredReviewAttemptStart Start, ReviewAttemptCompletion Completion, DateTimeOffset? FinishedAt);
