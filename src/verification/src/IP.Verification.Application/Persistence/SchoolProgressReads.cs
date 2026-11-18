using IP.Verification.Application.Progress;

namespace IP.Verification.Application.Persistence;

// One complete school-period snapshot. No caller-specific report scope may enter this contract.
// Facts, etag, time and First period must be obtained under one consistent read boundary.
public sealed record SchoolProgressReadSnapshot(SchoolProgressFacts Facts, string ETag,
    DateTimeOffset SnapshotTime, StageSnapshot? FirstStage);
public interface ISchoolProgressReadRepository
{
    // null means the authorized school-period is known not to exist, not a missing dependency.
    // Missing completeness/signature evidence must remain unknown; never synthesize an empty set.
    Task<SchoolProgressReadSnapshot?> ReadAsync(string schoolName, CancellationToken cancellationToken);
}

public sealed record SchoolProgressReadPolicy
{
    public SchoolProgressReadPolicy(TimeSpan maximumSnapshotAge)
    {
        if (maximumSnapshotAge <= TimeSpan.Zero) throw new ArgumentException("An explicit positive snapshot age limit is required.");
        MaximumSnapshotAge = maximumSnapshotAge;
    }
    public TimeSpan MaximumSnapshotAge { get; }
}
public enum SchoolProgressReadOutcome { Success, InvalidRequest, Denied, AccessUnavailable, NotFound, PersistenceUnavailable, DataUnavailable }
public enum SchoolSnapshotProblem { None, InvalidSnapshot, SnapshotFromFuture, SnapshotTooOld }
public enum SchoolPeriodState { NotOpen, Open, Ended }
public enum SchoolProgressStatusReason { PendingChecks, AwaitingSignature, PeriodNotOpen, PeriodEndedIncomplete }
// Aggregate only: no individual report identities, comments or actors are disclosed by this read.
public sealed record SchoolProgressView(string Name, string ETag, long RequirementRevision, DateTimeOffset SnapshotTime,
    SchoolPeriodState PeriodState, SchoolProgressResult Progress, IReadOnlyList<SchoolProgressStatusReason> StatusReasons);
public sealed record SchoolProgressReadResult(SchoolProgressReadOutcome Outcome, SchoolProgressView? Resource = null,
    SchoolSnapshotProblem SnapshotProblem = SchoolSnapshotProblem.None);
