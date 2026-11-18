using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

public enum UnlockGrantStatus
{
    Committed, Replayed, RequestIdReused, VersionConflict, NotFound,
    PeriodNotOpen, PeriodClosed, NotSigned, DataUnavailable, Denied, AccessUnavailable
}

public sealed record CreateUnlockGrant(string SchoolName, string Scope, string? ReportCheck,
    string Reason, string SchoolVerificationEtag, Guid? RequestId);

public sealed record UnlockGrantSnapshot(string Name, string Scope, string? ReportCheck, string Reason,
    string ETag, DateTimeOffset CreateTime, DateTimeOffset ExpireTime, VerificationActor Actor);

public sealed record UnlockGrantWriteResult(UnlockGrantStatus Status, UnlockGrantSnapshot? Resource = null);

public interface IUnlockGrantCreationRepository
{
    Task<UnlockGrantWriteResult?> FindReplayAsync(VerificationActor actor, CreateUnlockGrant request,
        CancellationToken cancellationToken);
    Task<UnlockGrantWriteResult> CreateAsync(VerificationActor actor, CreateUnlockGrant request,
        CancellationToken cancellationToken);
}
