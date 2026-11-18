using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

// Persistence contracts, not HTTP commands. Callers must enforce authorization and workflow policy.
public sealed record ReportSnapshot(string Name, string ReportId, string DataRevision, long ResponseRevision,
    long? CurrentResponseRevision, string State, string ETag, long RequirementRevision);
public sealed record ResponseWrite(string Name, string ETag, string DataRevision, string Comment, Guid? RequestId);
public sealed record PersistedResponse(string Name, string ETag, string DataRevision, long ResponseRevision,
    long RequirementRevision, VerificationActor Actor, string Comment, DateTimeOffset UpdateTime);
public enum ResponseWriteStatus
{
    Committed, Replayed, NotFound, VersionConflict, DataRevisionConflict, RequestIdReused,
    ConfigurationMissing, PeriodNotOpen, PeriodClosed, ReportClosed
}
public sealed record ResponseWriteResult(ResponseWriteStatus Status, PersistedResponse? Response = null);

public interface IReportRepository
{
    Task<ReportSnapshot?> ReadAsync(string name, CancellationToken cancellationToken = default);
    Task<ResponseWriteResult> PersistResponseAsync(VerificationActor actor, ResponseWrite request,
        CancellationToken cancellationToken = default);
}
