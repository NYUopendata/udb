using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

// DesiredReportConfigs is the complete target set for one school. The repository resolves
// report/data bindings from current trusted sources; the caller cannot provide completion facts.
public sealed record ChangeSchoolApplicability(string SchoolName,
    IReadOnlyList<string> DesiredReportConfigs, string SchoolVerificationEtag,
    string Reason, Guid? RequestId);

public sealed record SchoolApplicabilityChangeSnapshot(string SchoolName,
    long ApplicabilityRevision, long SignatureRequirementRevision,
    int ExpectedReportCount, string ETag, DateTimeOffset UpdateTime);

public enum SchoolApplicabilityChangeStatus
{
    Committed, Replayed, Unchanged, RequestIdReused, NotFound, VersionConflict,
    PeriodNotOpen, PeriodClosed, ConfigurationChanged, DataUnavailable
}

public sealed record SchoolApplicabilityChangeResult(SchoolApplicabilityChangeStatus Status,
    SchoolApplicabilityChangeSnapshot? Resource = null);

public interface ISchoolApplicabilityChangeRepository
{
    // One school transaction must lock/recheck the current stage, configs, school and receipt;
    // preserve old checks/history; reset only reintroduced checks; write new membership, signature
    // requirement/evidence invalidation and audit atomically. Same-set request is a no-op.
    Task<SchoolApplicabilityChangeResult> ChangeAsync(VerificationActor actor,
        ChangeSchoolApplicability request, CancellationToken cancellationToken);
}
