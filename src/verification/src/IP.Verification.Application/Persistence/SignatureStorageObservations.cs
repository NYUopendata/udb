namespace IP.Verification.Application.Persistence;

public enum SignatureStorageOutcome { FilesVerified, Unavailable, IntegrityMismatch, ContentConflict, CleanupRequired, Cancelled, UnexpectedFailure }
public sealed record SignatureStorageObservation(Guid RunId, SignatureStorageOutcome Outcome,
    Guid? FailedFileId = null, Guid? TemporaryId = null);
public enum SignatureStorageRecordStatus { Stored, Existing, NotFound, Conflict }

public sealed record SignatureGroupFile(string DisplayName, string ContentType, ReadOnlyMemory<byte> Content);
public sealed record SignatureGroupStorageRequest(Guid AttemptId, string SchoolName, long RequirementRevision,
    string SummaryEtag, IReadOnlyList<SignatureGroupFile> Files);
public enum SignatureGroupStorageOutcome
{
    FilesVerified, InvalidRequest, Denied, AccessUnavailable, PreparationConflict, SchoolNotFound,
    JournalUnavailable, JournalInvalid, FileUnavailable, IntegrityMismatch, ContentConflict, CleanupRequired
}
// FilesVerified is an internal storage result, never a successful school submission.
public sealed record SignatureGroupStorageResult(SignatureGroupStorageOutcome Outcome, Guid AttemptId, Guid RunId,
    PreparedSignatureUpload? VerifiedAttempt = null, Guid? FailedFileId = null, Guid? TemporaryId = null);
