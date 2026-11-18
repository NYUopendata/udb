using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

public enum SignatureAttachmentDeletionStatus
{
    Deleted, Replayed, CleanupPending, InvalidRequest, Denied, AccessUnavailable,
    NotFound, NotCurrent, AlreadyDeleted, RequestIdReused, PeriodNotOpen, PeriodClosed, DataUnavailable
}

public sealed record SignatureAttachmentDeletionRequest(string SchoolName, Guid SubmissionId, Guid AttachmentId, Guid RequestId);

public sealed record SignatureAttachmentDeletionReceipt(Guid DeletionId, string SchoolName, Guid SubmissionId,
    Guid AttachmentId, int FileSizeBytes, string FileSha256, VerificationActor Actor, DateTimeOffset RequestedAt,
    DateTimeOffset? ContentDeletedAt);

public sealed record SignatureAttachmentDeletionResult(SignatureAttachmentDeletionStatus Status,
    SignatureAttachmentDeletionReceipt? Receipt = null);

public interface ISignatureAttachmentDeletionRepository
{
    Task<SignatureAttachmentDeletionResult> DeleteAsync(VerificationActor actor, SignatureAttachmentDeletionRequest request,
        CancellationToken cancellationToken = default);
}
