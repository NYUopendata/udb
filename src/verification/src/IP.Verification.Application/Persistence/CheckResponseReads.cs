using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

public sealed record CheckResponseView(string Name, string Comment, string DataRevision, long ResponseRevision,
    VerificationActor Actor, DateTimeOffset CreateTime);
public sealed record CheckResponseListRequest(string Parent, int PageSize = 0, string PageToken = "", string Filter = "", string OrderBy = "");
// Internal bounded query; caller already authorized the exact parent. UpperRevision fixes a list's first-page boundary.
// ExactRevision selects Get; otherwise AfterRevision is exclusive. Repository returns at most Limit rows, in requested order.
public sealed record CheckResponseWindow(long? ExactRevision, long? UpperRevision, long? AfterRevision, bool Descending, int Limit);
// Parent and First ReportConfig establish historical ownership independently of today's applicability/completion.
// LastRevision is the immutable history sequence retained on ReportCheck, not its nullable current response pointer.
public sealed record CheckResponseReadSnapshot(string Parent, string? ReportConfig, string? Section, long LastRevision,
    DateTimeOffset SnapshotTime, IReadOnlyList<CheckResponseView>? Responses);
public interface ICheckResponseReadRepository
{
    // null only for known physical parent absence. Existing parent with no matching history returns an empty array.
    // Header and rows must share one consistent transaction. No account-active or current-applicability filter.
    Task<CheckResponseReadSnapshot?> ReadAsync(string parent, CheckResponseWindow window, CancellationToken cancellationToken);
}
public enum CheckResponseReadOutcome { Success, InvalidRequest, Denied, AccessUnavailable, NotFound, PersistenceUnavailable, DataUnavailable }
public sealed record CheckResponseReadResult(CheckResponseReadOutcome Outcome, CheckResponseView? Resource = null);
public sealed record CheckResponseListPage(CheckResponseReadOutcome Outcome, IReadOnlyList<CheckResponseView> Responses, string NextPageToken = "");
