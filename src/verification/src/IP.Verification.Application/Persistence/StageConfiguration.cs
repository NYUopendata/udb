using IP.Verification.Application.Authorization;
using IP.Verification.Contracts;

namespace IP.Verification.Application.Persistence;

public sealed record CreateVerificationStage(string Parent, string StageId,
    DateTimeOffset OpenTime, DateTimeOffset CloseTime, Guid? RequestId);
public sealed record StageSnapshot(string Name, DateTimeOffset OpenTime, DateTimeOffset CloseTime,
    string ETag, DateTimeOffset? CreateTime);
public sealed record StageCreationWrite(string Name, DateTimeOffset OpenTime, DateTimeOffset CloseTime, Guid? RequestId)
{
    public string Parent => Name[..Name.LastIndexOf("/stages/", StringComparison.Ordinal)];
    public bool IsValid() => VerificationStageName.TryParse(Name, out _) && OpenTime < CloseTime
        && ReportConfigCreationWrite.ValidRequestId(RequestId);
}
public enum StageCreateStatus { Committed, Replayed, AlreadyExists, RequestIdReused }
public sealed record StageCreateResult(StageCreateStatus Status, StageSnapshot? Resource = null);
public interface IStageRepository
{
    Task<StageSnapshot?> ReadAsync(string name, CancellationToken cancellationToken);
    // Only unexpired Replayed / RequestIdReused results are valid here. A replay never changes current policy.
    Task<StageCreateResult?> FindReplayAsync(VerificationActor actor, StageCreationWrite request, CancellationToken cancellationToken);
    // Insert-only, never upsert. Unique period+fixed stage, policy/audit/receipt in one transaction.
    Task<StageCreateResult> CreateAsync(VerificationActor actor, StageCreationWrite request,
        string catalogRevision, CancellationToken cancellationToken);
}
