namespace IPWeb.Ulist.Application;

public sealed record ImportCommitRequest(ImportScope Scope, string InputFingerprint, string RequestFingerprint,
    IReadOnlyList<string> Providers, string? ReplaceBatchId = null);
public sealed record ImportRowMap(string SourceRowId, string Provider, string Table, string KeyColumn, string TargetKey, string Token);
public sealed record ImportCommitReceipt(ImportScope Scope, string InputFingerprint, string RequestFingerprint,
    string CommittedAtUtc, int SourceRows, int IssueCount, IReadOnlyDictionary<string, int> CandidateTables,
    IReadOnlyDictionary<string, int> Dispositions, string ReferenceHash, string CampusHash, string RulesHash);
public sealed record StoredImport(ImportCommitReceipt Receipt, byte[] ReportArchive, string ArchiveSha256, bool AlreadyImported);
public sealed class ImportConflictException(string code) : Exception(code);
public sealed class ImportCommitUnknownException() : Exception("ImportCommitOutcomeUnknown");
public interface IImportBatchStore
{
    Task<StoredImport?> FindAsync(ImportCommitRequest request, CancellationToken cancellationToken = default);
    Task<StoredImport> CommitAsync(PreparedImport prepared, ImportCommitRequest request,
        Func<ImportCommitReceipt, IReadOnlyList<ImportRowMap>, CancellationToken, Task<byte[]>> buildReport,
        CancellationToken cancellationToken = default);
}
