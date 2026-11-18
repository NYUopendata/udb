namespace IP.Verification.Application.Persistence;

public sealed record ReportCheckListRequest(string Parent, int PageSize = 0, string PageToken = "", string Filter = "", string OrderBy = "");
// Complete current school assignment proof, before personal read scope or query filtering.
public sealed record ReportCheckListMembership(long Revision, int ExpectedCount, IReadOnlyList<string>? Names,
    string SourceRevision, DateTimeOffset EstablishedAt);
// Orders must come from a versioned, authoritative presentation source. Null is unknown, not zero.
public sealed record ReportCheckListEntry(ReportSnapshot Check, ReportConfigSnapshot? Config,
    CurrentCheckResponse? CurrentResponse, int? GroupOrder, int? ReportOrder);
public sealed record ReportCheckListSnapshot(string Parent, long RequirementRevision, StageSnapshot? FirstStage,
    ReportCheckListMembership? Membership, string? OrderingRevision, DateTimeOffset SnapshotTime,
    IReadOnlyList<ReportCheckListEntry>? Checks);
public interface IReportCheckListRepository
{
    // null means known school-period absence. Missing completeness/ordering stays unknown in snapshot.
    // Checks must equal the intersection of complete current membership and readableNames.
    // Every row belongs to the same snapshot; OrderingRevision binds the effective ordering source.
    Task<ReportCheckListSnapshot?> ReadAsync(string parent, IReadOnlyList<string> readableNames, CancellationToken cancellationToken);
}
public enum ReportCheckListOutcome { Success, InvalidRequest, Denied, AccessUnavailable, NotFound, PersistenceUnavailable, DataUnavailable }
public sealed record ReportCheckListPage(ReportCheckListOutcome Outcome, IReadOnlyList<ReportCheckView> Checks, string NextPageToken = "");
