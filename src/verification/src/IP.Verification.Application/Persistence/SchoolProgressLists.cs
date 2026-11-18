namespace IP.Verification.Application.Persistence;

public sealed record SchoolProgressListRequest(string Parent, int PageSize = 0, string PageToken = "", string Filter = "", string OrderBy = "");
public sealed record SchoolProgressListEntry(string Name, string StatisticalCode, SchoolProgressReadSnapshot Snapshot);
// Proof of the complete current period roster, projected to the exact authorized school names.
// Includes schools without responses and explicitly zero applicability. All rows share SnapshotTime.
public sealed record SchoolProgressListSnapshot(string Parent, string RosterRevision, int ExpectedSchoolCount,
    DateTimeOffset SnapshotTime, IReadOnlyList<SchoolProgressListEntry>? Schools);
public interface ISchoolProgressListRepository
{
    // Establish full roster completeness independently from report/response rows, then restrict scope.
    // Null means completeness is unknown, never a known empty roster. RosterRevision changes with
    // membership or statistical-code changes, not merely progress updates. Never invent master codes.
    Task<SchoolProgressListSnapshot?> ReadAsync(string parent, IReadOnlyList<string> readableSchoolNames, CancellationToken cancellationToken);
}
public enum SchoolProgressListOutcome { Success, InvalidRequest, Denied, AccessUnavailable, PersistenceUnavailable, DataUnavailable }
public sealed record SchoolProgressListPage(SchoolProgressListOutcome Outcome, IReadOnlyList<SchoolProgressView> Schools, string NextPageToken = "");
