using IP.Verification.Contracts;

namespace IP.Verification.Application.Persistence;

public sealed record BatchOperationListRequest(string Parent, int PageSize = 0, string PageToken = "",
    string Filter = "", bool ReturnPartialSuccess = false);
// Immutable ordering key. Upper and After are navigation bounds, not authorization grants.
public sealed record BatchOperationPosition(DateTimeOffset CreateTime, string Name) : IComparable<BatchOperationPosition>
{
    public int CompareTo(BatchOperationPosition? other)
        => other is null ? 1 : CreateTime != other.CreateTime ? CreateTime.CompareTo(other.CreateTime) : StringComparer.Ordinal.Compare(Name, other.Name);
    public bool IsValidFor(string parent) => CreateTime != default && VerificationOperationName.TryParse(Name, out var name) && name!.Parent == parent;
}
public sealed record BatchOperationWindow(int Limit, bool? Done = null, BatchOperationPosition? Upper = null, BatchOperationPosition? After = null);
public sealed record BatchOperationListSnapshot(string Parent, BatchOperationPosition? Upper,
    IReadOnlyList<BatchOperationSnapshot> Operations, bool HasMore);
public sealed record BatchOperationListRead(BatchJournalReadStatus Status, BatchOperationListSnapshot? Snapshot = null);
public interface IBatchOperationListRepository
{
    Task<BatchOperationListRead> ReadAsync(string parent, BatchOperationWindow window, CancellationToken cancellationToken = default);
}
public enum BatchOperationListOutcome { Success, InvalidRequest, Denied, AccessUnavailable, PersistenceUnavailable, NotFound, DataUnavailable, Unimplemented }
public sealed record BatchOperationListPage(BatchOperationListOutcome Outcome, IReadOnlyList<BatchOperationView> Operations, string NextPageToken = "");
