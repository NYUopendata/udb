using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

public sealed record BatchAdmissionPolicy
{
    public BatchAdmissionPolicy(int maximumItems, TimeSpan requestIdRetention)
    {
        if (maximumItems <= 0) throw new ArgumentOutOfRangeException(nameof(maximumItems));
        if (requestIdRetention <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(requestIdRetention));
        MaximumItems = maximumItems; RequestIdRetention = requestIdRetention;
    }
    public int MaximumItems { get; }
    public TimeSpan RequestIdRetention { get; }
}
public enum BatchOperationState { Running, Completed, Failed }
// Stable internal fault classification, mapped to canonical Status only at a future HTTP boundary.
public enum BatchOperationFailureKind { Internal, Unavailable, CorruptJournal }
public sealed record BatchOperationFailure(BatchOperationFailureKind Kind);
public sealed record BatchOperationSnapshot(BatchRespondJournal Journal, BatchOperationState State,
    DateTimeOffset CreateTime, DateTimeOffset? CompleteTime, DateTimeOffset? RequestIdExpiresAt,
    DateTimeOffset? RetainUntil, BatchOperationFailure? Error);
public enum BatchAdmissionStatus { Created, Replayed, InvalidRequest, ParentNotFound, RequestIdReused, DataUnavailable }
public sealed record BatchAdmissionResult(BatchAdmissionStatus Status, BatchOperationSnapshot? Operation = null);
public enum BatchJournalReadStatus { Found, NotFound, DataUnavailable }
public sealed record BatchJournalReadResult(BatchJournalReadStatus Status, BatchOperationSnapshot? Operation = null);
public interface IBatchRespondRepository
{
    // Trusted internal boundary: caller must obtain current school admission/read grants.
    // Admission atomically records request+pending items; it never executes report-check commands.
    Task<BatchAdmissionResult> AdmitAsync(VerificationActor actor, BatchRespondRequest request, CancellationToken cancellationToken = default);
    Task<BatchJournalReadResult> ReadAsync(string name, CancellationToken cancellationToken = default);
}
