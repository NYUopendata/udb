using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;

namespace IP.Verification.Application.Persistence;

// DesiredReportConfigs is the complete target set for one school. Completion facts are server-owned.
public sealed record ChangeSchoolApplicability(string SchoolName,
    IReadOnlyList<string> DesiredReportConfigs, string SchoolVerificationEtag,
    string Reason, Guid? RequestId);
public sealed record SchoolApplicabilityChangeWrite(ChangeSchoolApplicability Request,
    SchoolApplicabilitySourceSnapshot Source, TimeSpan MaximumSourceAge);

public sealed record SchoolApplicabilityChangeSnapshot(string SchoolName,
    long ApplicabilityRevision, long SignatureRequirementRevision,
    int ExpectedReportCount, string ETag, DateTimeOffset UpdateTime);

public enum SchoolApplicabilityChangeStatus
{
    Committed, Replayed, Unchanged, RequestIdReused, NotFound, VersionConflict,
    PeriodNotOpen, PeriodClosed, ConfigurationChanged, SourceExpired, DataUnavailable,
    Denied, AccessUnavailable
}

public sealed record SchoolApplicabilityChangeResult(SchoolApplicabilityChangeStatus Status,
    SchoolApplicabilityChangeSnapshot? Resource = null);

public interface ISchoolApplicabilityChangeRepository
{
    // A committed receipt can be replayed even when the external source is temporarily unavailable.
    Task<SchoolApplicabilityChangeResult?> FindReplayAsync(VerificationActor actor,
        ChangeSchoolApplicability request, CancellationToken cancellationToken);
    // One school transaction must lock/recheck the current stage, configs, school and receipt;
    // preserve old checks/history; reset only reintroduced checks; write new membership, signature
    // requirement/evidence invalidation and audit atomically. Same-set request is a no-op.
    Task<SchoolApplicabilityChangeResult> ChangeAsync(VerificationActor actor,
        SchoolApplicabilityChangeWrite write, CancellationToken cancellationToken);
}
