using System.IO.Compression;
using System.Security.Cryptography;
namespace IPWeb.Ulist.Infrastructure;

internal static class ResultArchivePublisher
{
    private static void PrivateDirectory(string path)
    {
        if (OperatingSystem.IsWindows()) Directory.CreateDirectory(path);
        else Directory.CreateDirectory(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }
    public static async Task PublishAsync(byte[] archive, string archiveSha256, string destination, IReadOnlySet<string> names, CancellationToken cancellationToken)
    {
        if (Convert.ToHexStringLower(SHA256.HashData(archive)) != archiveSha256)
            throw new InvalidDataException("ReportArchiveHashMismatch");
        destination = Path.GetFullPath(destination);
        using var bytes = new MemoryStream(archive, writable: false);
        using var zip = new ZipArchive(bytes, ZipArchiveMode.Read);
        if (zip.Entries.Count != names.Count || !zip.Entries.Select(e => e.FullName).ToHashSet(StringComparer.Ordinal).SetEquals(names))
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
                    !Directory.EnumerateFileSystemEntries(destination).Select(Path.GetFileName).ToHashSet().SetEquals(names))
                    throw new IOException("ResultDirectoryExists");
                foreach (var name in names)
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
