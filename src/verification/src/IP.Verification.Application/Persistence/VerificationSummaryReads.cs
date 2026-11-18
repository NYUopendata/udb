namespace IP.Verification.Application.Persistence;

// Full current school assignment, before any personal visibility filtering. All roots,
// checks, configurations and immutable current responses share one consistent read boundary.
public sealed record SummaryCheckSnapshot(ReportCheckReadSnapshot Read, CheckResponseView? Response);
public sealed record VerificationSummaryReadSnapshot(string SchoolName, long RequirementRevision,
    long ApplicabilityRevision, string SourceRevision, DateTimeOffset EstablishedAt, int ExpectedCount,
    StageSnapshot? FirstStage, DateTimeOffset SnapshotTime, IReadOnlyList<SummaryCheckSnapshot>? Checks);
public interface IVerificationSummaryReadRepository
{
    // null only for known school-period absence. Unknown/incomplete assignment evidence is
    // not a known empty assignment. No per-actor filtering or independent per-row reads.
    Task<VerificationSummaryReadSnapshot?> ReadAsync(string schoolName, CancellationToken cancellationToken);
}
public sealed record VerificationSummaryEntry(string ReportCheck, string ReportConfig, string ReportId,
    string DataRevision, long ResponseRevision, string Comment);
public sealed record VerificationSummaryView(string Name, string School, string Period, long SignatureRequirementRevision,
    string ETag, DateTimeOffset GeneratedTime, IReadOnlyList<VerificationSummaryEntry> Entries);
public enum VerificationSummaryOutcome
{
    Success, InvalidRequest, Denied, AccessUnavailable, PersistenceUnavailable, NotFound,
    DataUnavailable, SignatureNotApplicable, ChecksIncomplete, SummaryOutdated
}
public sealed record VerificationSummaryResult(VerificationSummaryOutcome Outcome, VerificationSummaryView? Resource = null);
