using System.IO.Compression;
using IPWeb.Ulist.Application;
namespace IPWeb.Ulist.Infrastructure;

/// <summary>報告先封存於交易收據；交易成功後才發布，重送使用同一份位元內容。</summary>
public sealed class CommittedImportReport : ICommittedImportReport
{
    private static readonly HashSet<string> Names = ["import-result.json", "import-result.xlsx", "import-result.xlsx.sha256",
        "reference-snapshot.json", "campus-comparison.json", "receipt.json", "row-map.jsonl"];
    private static void PrivateDirectory(string path)
    {
        if (OperatingSystem.IsWindows()) Directory.CreateDirectory(path);
        else Directory.CreateDirectory(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }
    public Task<byte[]> BuildAsync(PreparedImport prepared, ImportCommitReceipt receipt, IReadOnlyList<ImportRowMap> map, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var root = Path.Combine(Path.GetTempPath(), "ulist-commit-report-" + Guid.NewGuid().ToString("N"));
        PrivateDirectory(root);
        try
        {
            var folder = Path.Combine(root, "report");
            new ImportResultWriter().Write(prepared, folder, receipt, map);
            using var bytes = new MemoryStream();
            using (var zip = new ZipArchive(bytes, ZipArchiveMode.Create, leaveOpen: true))
                foreach (var name in Names.Order(StringComparer.Ordinal))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    zip.CreateEntryFromFile(Path.Combine(folder, name), name, CompressionLevel.Optimal);
                }
            return Task.FromResult(bytes.ToArray());
        }
        finally { Directory.Delete(root, true); }
    }
    public Task PublishAsync(StoredImport stored, string destination, CancellationToken cancellationToken)
        => ResultArchivePublisher.PublishAsync(stored.ReportArchive, stored.ArchiveSha256, destination, Names, cancellationToken);
}
