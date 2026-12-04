namespace IPWeb.Ulist.Application;

public sealed record BatchLifecycleRequest(string BatchId, string Action, bool Commit, Guid OperationId)
{
    public void Validate()
    {
        if (BatchId.Length is < 1 or > 128 || BatchId != BatchId.Trim() || BatchId.Any(char.IsControl) ||
            Action is not ("remove" or "approve") || OperationId == Guid.Empty)
            throw new ArgumentException("InvalidBatchLifecycleRequest");
    }
}
public sealed record BatchTableChange(string Table, int OwnedRows, int AffectedRows);
public sealed record BatchLifecycleResult(Guid OperationId, string BatchId, string Action, int Year, int Semester,
    string Section, bool Committed, bool Replayed, string Status, IReadOnlyList<BatchTableChange> Tables);
public interface IBatchLifecycleStore
{
    Task<BatchLifecycleResult> ExecuteAsync(BatchLifecycleRequest request, CancellationToken cancellationToken = default);
}
