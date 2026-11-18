using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

// Null mask means infer populated fields; an empty mask is an explicit no-op.
public sealed record UpdateReportConfig(string Name, string ETag, int? DisplayOrder = null,
    string? Report = null, string? Section = null, IReadOnlyList<string>? UpdateMask = null);
// Null DisplayOrder means preserve. Immutable assertions are checked against the locked current row.
public sealed record ReportConfigUpdateWrite(string Name, string ETag, int? DisplayOrder,
    string? ExpectedReportId, string? ExpectedSection);
public enum ConfigUpdateStatus { Updated, Unchanged, NotFound, VersionConflict, ImmutableConflict }
public sealed record ConfigUpdateResult(ConfigUpdateStatus Status, ReportConfigSnapshot? Resource = null);
public interface IReportConfigUpdateRepository
{
    // Atomic: check current existence/ETag/immutable binding, change display order only when needed,
    // persist actual update time and audit with the server actor, then commit. No school mutations.
    // No-op still checks ETag/binding but must preserve rowversion, update time and audit count.
    Task<ConfigUpdateResult> UpdateAsync(VerificationActor actor, ReportConfigUpdateWrite request, CancellationToken cancellationToken);
}
