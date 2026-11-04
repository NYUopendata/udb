namespace IPWeb.Ulist.Application.ExpertiseReview;

public enum ReviewStage { Decision, Remarks }
public sealed record ReviewJob(long ResultId, ReviewStage Stage, string OptionCode);
public sealed record ReviewAttemptKey(ReviewJob Job, int Number);
public sealed record ReviewArtifactRef(string Path, string Sha256);
public sealed record ReviewRequestReceipt(int SchemaVersion, Guid RunId, Guid OwnerId, ReviewAttemptKey Attempt,
    string InputHash, string Actor, byte[] Body, string? UnknownRetryReason = null, bool AcknowledgePossibleDuplicateCost = false);
public sealed record ReviewResponseReceipt(int SchemaVersion, Guid RunId, ReviewAttemptKey Attempt, string RequestHash, byte[] Body);
