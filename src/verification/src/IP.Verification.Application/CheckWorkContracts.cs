using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Application;

public enum PreUploadCheckOperation { Respond, Withdraw }
// Internal policy input after authentication/authorization, request validation and receipt lookup.
public sealed record PreUploadCheckCommand(PreUploadCheckOperation Operation, string Name, string ETag,
    string? DataRevision = null, string? Comment = null);
// Must be established from complete durable submission history inside the mutation transaction.
// A prior submission requires a trusted current evidence pointer; the repository validates it.
public sealed record SchoolSubmissionHistory(string SchoolName, long RequirementRevision, bool HasEverSubmitted,
    bool HasEffectiveUnlock = false);
public enum PreUploadCheckOutcome
{
    Ready, InvalidRequest, NotFound, DataUnavailable, VersionConflict, DataRevisionConflict,
    PeriodNotOpen, PeriodClosed, ReportClosed, PostUploadPolicyRequired, CheckNotCompleted
}
// A transition plan is not a committed resource, ETag, history record or authorization grant.
public sealed record PreUploadCheckTransition(string Name, string DataRevision, string State,
    long ResponseRevision, long? CurrentResponseRevision, long RequirementRevision, string? NewResponseComment, bool InvalidateSignature = false);
public sealed record PreUploadCheckDecision(PreUploadCheckOutcome Outcome, PreUploadCheckTransition? Transition = null);
