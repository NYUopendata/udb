using System.IO.Compression;
using System.Security.Cryptography;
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
    public async Task PublishAsync(StoredImport stored, string destination, CancellationToken cancellationToken)
    {
        if (Convert.ToHexStringLower(SHA256.HashData(stored.ReportArchive)) != stored.ArchiveSha256)
            throw new InvalidDataException("ReportArchiveHashMismatch");
        destination = Path.GetFullPath(destination);
        using var bytes = new MemoryStream(stored.ReportArchive, writable: false);
        using var zip = new ZipArchive(bytes, ZipArchiveMode.Read);
        if (zip.Entries.Count != Names.Count || !zip.Entries.Select(e => e.FullName).ToHashSet(StringComparer.Ordinal).SetEquals(Names))
            throw new InvalidDataException("InvalidReportArchiveEntries");
        var parent = Path.GetDirectoryName(destination)!;
        Directory.CreateDirectory(parent);
        var staging = Path.Combine(parent, ".ulist-commit-" + Guid.NewGuid().ToString("N"));
        PrivateDirectory(staging);
        try
        {
            foreach (var entry in zip.Entries)
            {
                await using var source = entry.Open();
                var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None };
                if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
                await using var target = new FileStream(Path.Combine(staging, entry.FullName), options);
                await source.CopyToAsync(target, cancellationToken);
            }
            if (Directory.Exists(destination))
            {
                if (File.GetAttributes(destination).HasFlag(FileAttributes.ReparsePoint) ||
                    !Directory.EnumerateFileSystemEntries(destination).Select(Path.GetFileName).ToHashSet().SetEquals(Names))
                    throw new IOException("ResultDirectoryExists");
                foreach (var name in Names)
                {
                    var file = Path.Combine(destination, name);
                    if (File.GetAttributes(file).HasFlag(FileAttributes.ReparsePoint) || !File.Exists(file)) throw new IOException("ResultDirectoryExists");
                    await using var existing = File.OpenRead(file);
                    await using var expected = File.OpenRead(Path.Combine(staging, name));
                    var existingHash = await SHA256.HashDataAsync(existing, cancellationToken);
                    var expectedHash = await SHA256.HashDataAsync(expected, cancellationToken);
                    if (!existingHash.SequenceEqual(expectedHash))
                        throw new IOException("ResultDirectoryExists");
                }
                return; // Exact original report already published; do not rewrite it.
            }
            cancellationToken.ThrowIfCancellationRequested();
            Directory.Move(staging, destination);
        }
        finally { if (Directory.Exists(staging)) Directory.Delete(staging, true); }
    }
}
