namespace IP.Verification.Application.Persistence;

// An internal storage receipt, not authorization or proof of a committed school submission.
public sealed record StoredSignatureFile(Guid Id, int SizeBytes, string Sha256);

public interface ISignatureFileStore
{
    // Id is server-generated and bound to a durable upload attempt by the caller.
    // Same id/content may be retried; different content must never overwrite existing evidence.
    Task<StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);

    // Expected metadata comes from trusted submission/attempt records, never the download caller.
    // Missing returns null; corrupt data throws. Returned bytes belong to the caller.
    Task<byte[]?> ReadAsync(StoredSignatureFile expected, CancellationToken cancellationToken);
}

// Called only after the database has durably invalidated the current submission and
// recorded a deletion task. A missing blob is an idempotent completion, not a restored signature.
public interface ISignatureFileContentDeleter
{
    Task DeleteAsync(StoredSignatureFile expected, CancellationToken cancellationToken);
}

public sealed class SignatureFileConflictException : IOException
{
    public SignatureFileConflictException() : base("The storage identity already contains different or invalid content.") { }
}

public sealed class SignatureFileIntegrityException : IOException
{
    public SignatureFileIntegrityException() : base("Stored signature content failed integrity verification.") { }
}

public sealed class SignatureFileCleanupException(Guid temporaryId, Exception inner)
    : IOException("Temporary signature content requires cleanup reconciliation.", inner)
{
    public Guid TemporaryId { get; } = temporaryId;
}
