namespace IPWeb.Ulist.Application;

public interface ICommittedImportReport
{
    Task<byte[]> BuildAsync(PreparedImport prepared, ImportCommitReceipt receipt, IReadOnlyList<ImportRowMap> map, CancellationToken cancellationToken);
    Task PublishAsync(StoredImport stored, string destination, CancellationToken cancellationToken);
}
public sealed record ImportCommitOutcome(StoredImport Stored, bool ReportPublished);

/// <summary>重送先查收據，不重查基準；提交成功後報告失敗可從同一收據恢復。</summary>
public sealed class CommitImportService(IImportBatchStore store, ICommittedImportReport reports)
{
    public async Task<ImportCommitOutcome> ExecuteAsync(ImportCommitRequest request,
        Func<CancellationToken, Task<PreparedImport>> prepare, string destination, CancellationToken cancellationToken = default)
        {
        var stored = await store.FindAsync(request, cancellationToken);
        if (stored is null)
        {
            var prepared = await prepare(cancellationToken);
            stored = await store.CommitAsync(prepared, request,
                (receipt, map, ct) => reports.BuildAsync(prepared, receipt, map, ct), cancellationToken);
        }
        try
        {
            await reports.PublishAsync(stored, destination, cancellationToken);
            return new(stored, true);
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            // The durable receipt proves commit even when disk publication or cancellation fails.
            return new(stored, false);
        }
    }
}
