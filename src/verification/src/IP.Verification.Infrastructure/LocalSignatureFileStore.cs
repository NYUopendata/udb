using System.Security.Cryptography;
using System.ComponentModel;
using System.Runtime.InteropServices;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Infrastructure;

// Internal provider for a private, operator-controlled directory outside the web root.
// It is not registered by default and does not authorize school access or commit a submission.
public sealed class LocalSignatureFileStore : ISignatureFileStore, ISignatureFileContentDeleter
{
    private readonly string rootDirectory;

    public LocalSignatureFileStore(string rootDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rootDirectory);
        if (!Path.IsPathFullyQualified(rootDirectory)) throw new ArgumentException("An absolute storage root is required.");
        this.rootDirectory = Path.GetFullPath(rootDirectory);
        CheckDirectoryLinks();
        if (OperatingSystem.IsWindows()) Directory.CreateDirectory(this.rootDirectory);
        else Directory.CreateDirectory(this.rootDirectory, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }

    public async Task<StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (id == Guid.Empty) throw new ArgumentException("A server-generated storage identity is required.");
        if (SignatureUploadLimits.Validate([content]) != SignatureUploadLimitFailure.None)
            throw new ArgumentException("Signature file content is empty or exceeds the size limit.");
        // Snapshot before the first await; the caller cannot mutate the bytes being persisted afterward.
        var bytes = content.ToArray();
        var receipt = new StoredSignatureFile(id, bytes.Length, Convert.ToHexString(SHA256.HashData(bytes)));
        var temporaryId = Guid.NewGuid();
        var temporaryPath = Path.Combine(rootDirectory, temporaryId.ToString("N") + ".tmp");
        var finalPath = BlobPath(id);
        var temporaryCreated = false;
        Exception? operationFailure = null;
        try
        {
            CheckDirectoryLinks();
            var options = new FileStreamOptions
            {
                Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None,
                Options = FileOptions.Asynchronous
            };
            if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            await using (var file = new FileStream(temporaryPath, options))
            {
                temporaryCreated = true;
                await file.WriteAsync(bytes, cancellationToken);
                await file.FlushAsync(cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                file.Flush(flushToDisk: true);
            }
            cancellationToken.ThrowIfCancellationRequested();
            var collided = false;
            // A hard link publishes the fully flushed staging inode only if the name is
            // still absent. File.Move(overwrite: false) can race between its existence
            // check and rename on Unix, replacing another writer's published content.
            try { PublishOnce(temporaryPath, finalPath); }
            catch (IOException) when (EntryExists(finalPath)) { collided = true; }
            try
            {
                if (await ReadAsync(receipt, cancellationToken) is null)
                    throw new IOException("Signature content disappeared before storage verification.");
            }
            catch (SignatureFileIntegrityException) when (collided) { throw new SignatureFileConflictException(); }
            return receipt;
        }
        catch (UnauthorizedAccessException e)
        {
            operationFailure = e;
            throw new IOException("Signature storage access failed.", e);
        }
        catch (Exception e) { operationFailure = e; throw; }
        finally
        {
            // Only this call's staging file may be removed. Published evidence is never deleted here.
            try { if (temporaryCreated) File.Delete(temporaryPath); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                throw new SignatureFileCleanupException(temporaryId,
                    operationFailure is null ? e : new AggregateException(operationFailure, e));
            }
        }
    }

    public async Task<byte[]?> ReadAsync(StoredSignatureFile expected, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(expected);
        if (expected.Id == Guid.Empty || expected.SizeBytes is <= 0 or > SignatureUploadLimits.MaximumFileBytes
            || expected.Sha256 is not { Length: 64 } || !expected.Sha256.All(Uri.IsHexDigit))
            throw new ArgumentException("Invalid trusted storage receipt.");
        CheckDirectoryLinks();
        try
        {
            var path = BlobPath(expected.Id);
            var attributes = File.GetAttributes(path);
            if ((attributes & FileAttributes.ReparsePoint) != 0) throw new SignatureFileIntegrityException();
            if ((attributes & FileAttributes.Directory) != 0) throw new IOException("A signature file cannot be a directory.");
            await using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
                bufferSize: 4096, FileOptions.Asynchronous);
            if (file.Length != expected.SizeBytes) throw new SignatureFileIntegrityException();
            var bytes = new byte[expected.SizeBytes];
            try { await file.ReadExactlyAsync(bytes, cancellationToken); }
            catch (EndOfStreamException) { throw new SignatureFileIntegrityException(); }
            if (file.Length != expected.SizeBytes || !string.Equals(Convert.ToHexString(SHA256.HashData(bytes)),
                    expected.Sha256, StringComparison.OrdinalIgnoreCase)) throw new SignatureFileIntegrityException();
            return bytes;
        }
        catch (FileNotFoundException) { return null; }
        catch (UnauthorizedAccessException e) { throw new IOException("Signature storage access failed.", e); }
    }

    public Task DeleteAsync(StoredSignatureFile expected, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(expected);
        if (expected.Id == Guid.Empty || expected.SizeBytes is <= 0 or > SignatureUploadLimits.MaximumFileBytes
            || expected.Sha256 is not { Length: 64 } || !expected.Sha256.All(Uri.IsHexDigit))
            throw new ArgumentException("Invalid trusted storage receipt.");
        CheckDirectoryLinks();
        try
        {
            var path = BlobPath(expected.Id);
            FileAttributes attributes;
            try { attributes = File.GetAttributes(path); }
            catch (FileNotFoundException) { return Task.CompletedTask; }
            if ((attributes & FileAttributes.ReparsePoint) != 0) throw new SignatureFileIntegrityException();
            if ((attributes & FileAttributes.Directory) != 0) throw new IOException("A signature file cannot be a directory.");
            cancellationToken.ThrowIfCancellationRequested();
            File.Delete(path);
            if (EntryExists(path)) throw new IOException("Signature content remains after deletion.");
            return Task.CompletedTask;
        }
        catch (UnauthorizedAccessException e) { throw new IOException("Signature storage access failed.", e); }
    }

    private string BlobPath(Guid id) => Path.Combine(rootDirectory, id.ToString("N") + ".blob");

    private static void PublishOnce(string temporaryPath, string finalPath)
    {
        if (OperatingSystem.IsWindows())
        {
            File.Move(temporaryPath, finalPath, overwrite: false);
            return;
        }

        // POSIX link(2) creates the final name atomically and fails if it exists.
        // Both paths are in the same private directory, so they share one filesystem.
        if (Link(temporaryPath, finalPath) != 0)
            throw new IOException("Signature storage publication failed.",
                new Win32Exception(Marshal.GetLastPInvokeError()));
    }

    [DllImport("libc", EntryPoint = "link", SetLastError = true)]
    private static extern int Link(string existingPath, string newPath);

    private static bool EntryExists(string path)
    {
        try { _ = File.GetAttributes(path); return true; }
        catch (FileNotFoundException) { return false; }
    }

    private void CheckDirectoryLinks()
    {
        for (var directory = new DirectoryInfo(rootDirectory); directory is not null; directory = directory.Parent)
            if (directory.Exists && (directory.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Signature storage must not traverse directory links.");
    }
}
