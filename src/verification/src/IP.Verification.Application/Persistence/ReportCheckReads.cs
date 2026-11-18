using IP.Verification.Application.Progress;

namespace IP.Verification.Application.Persistence;

// Trusted repository inputs, never client DTOs. Counts cover the entire current school assignment
// before any caller-specific scope filtering. All fields belong to one consistent read boundary.
public sealed record ReportCheckApplicability(string SchoolName, long Revision, int ExpectedCount,
    int ActualCount, bool ContainsCheck, string SourceRevision, DateTimeOffset EstablishedAt);
public sealed record CurrentCheckResponse(string CheckName, long ResponseRevision, string DataRevision,
    DateTimeOffset CreateTime);
public sealed record ReportCheckReadSnapshot(ReportSnapshot Check, StageSnapshot? FirstStage,
    ReportConfigSnapshot? Config, ReportCheckApplicability? Applicability,
    CurrentCheckResponse? CurrentResponse, DateTimeOffset SnapshotTime);
public interface IReportCheckReadRepository
{
    // null only for known physical absence. Unknown applicability remains null evidence in a snapshot.
    // Existing but removed checks retain their history; this use case exposes current assignments only.
    Task<ReportCheckReadSnapshot?> ReadAsync(string name, CancellationToken cancellationToken);
}
public enum ReportCheckReadOutcome { Success, InvalidRequest, Denied, AccessUnavailable, NotFound, PersistenceUnavailable, DataUnavailable }
// CurrentResponse is an immutable history resource name, not comment/actor data or a write permission.
// ETag remains the ReportCheck row version required by future conditional commands.
public sealed record ReportCheckView(string Name, string ReportConfig, string DataRevision,
    long ResponseRevision, CheckProgressState State, string? CurrentResponse, string ETag);
public sealed record ReportCheckReadResult(ReportCheckReadOutcome Outcome, ReportCheckView? Resource = null,
    SchoolSnapshotProblem SnapshotProblem = SchoolSnapshotProblem.None);
