using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;

namespace IP.Verification.Application.Persistence;

// No caller-supplied roster, completion, identity mapping, signature or unlock flag.
public sealed record InitializeSchoolAssignments(string Parent, Guid? RequestId);
public sealed record InitialSchoolAssignmentWrite(InitializeSchoolAssignments Request,
    InitialSchoolAssignmentPlan Plan, TimeSpan MaximumSourceAge);
public sealed record InitializedSchoolAssignments(string Parent, long RosterRevision, int SchoolCount,
    long ReportCheckCount, string SourceRevision, DateTimeOffset EstablishedAt, string ETag);
public enum InitialSchoolAssignmentStatus
{
    Committed, Replayed, AlreadyInitialized, StageMissing, PeriodEnded, ConfigurationChanged, SourceExpired
}
public sealed record InitialSchoolAssignmentResult(InitialSchoolAssignmentStatus Status,
    InitializedSchoolAssignments? Resource = null);
public interface IInitialSchoolAssignmentRepository
{
    // Receipt is actor/operation/period/request scoped and represents the original initialization only.
    Task<InitialSchoolAssignmentResult?> FindReplayAsync(VerificationActor actor,
        InitializeSchoolAssignments request, CancellationToken cancellationToken);
    // One transaction: recheck receipt; reject any existing period roster/school facts; lock/check
    // first-stage/config versions, deadline and source age using DB UTC; insert all pending checks,
    // applicability and roster revisions/pointers, audit and receipt. Never assert signature absence.
    Task<InitialSchoolAssignmentResult> CreateAsync(VerificationActor actor,
        InitialSchoolAssignmentWrite write, CancellationToken cancellationToken);
}
