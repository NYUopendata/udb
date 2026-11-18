using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

// Internal data port. Callers must apply the separately approved read authorization policy
// before exposing either metadata or content through an API.
public interface ISignatureSubmissionHistoryRepository
{
    Task<SignatureSubmissionHistoryListResult> ListAsync(string schoolName, int pageSize,
        SignatureSubmissionHistoryCursor? cursor = null, CancellationToken cancellationToken = default);
    Task<SignatureSubmissionHistoryResult> ReadAsync(string schoolName, Guid submissionId,
        CancellationToken cancellationToken = default);
    Task<SignatureAttachmentContentResult> ReadAttachmentAsync(string schoolName, Guid submissionId,
        Guid attachmentId, CancellationToken cancellationToken = default);
}

// An internal keyset checkpoint, bound to one school. The public API must wrap it in an opaque token.
public sealed record SignatureSubmissionHistoryCursor(string SchoolName, string UpperSchoolVersion,
    string AfterSchoolVersion, Guid AfterSubmissionId);
public sealed record SignatureSubmissionHistoryListResult(SignatureSubmissionHistoryStatus Status,
    IReadOnlyList<SignatureSubmissionHistory>? Submissions = null,
    SignatureSubmissionHistoryCursor? NextCursor = null);

public enum SignatureSubmissionHistoryStatus { Found, NotFound, DataUnavailable }
public sealed record SignatureHistoryAttachment(Guid Id, string DisplayName, string ContentType,
    int SizeBytes, string Sha256, bool Deleted);
// IsCurrent is the school root's pointer at read time; it does not claim every file remains readable.
public sealed record SignatureSubmissionHistory(string Name, long RequirementRevision, string SummaryEtag,
    VerificationActor Actor, DateTimeOffset CreatedAt, bool IsCurrent,
    IReadOnlyList<SignatureHistoryAttachment> Files);
public sealed record SignatureSubmissionHistoryResult(SignatureSubmissionHistoryStatus Status,
    SignatureSubmissionHistory? Submission = null);

public enum SignatureAttachmentContentStatus
{
    Found, NotFound, Deleted, DataUnavailable, FilesUnavailable, IntegrityMismatch
}
public sealed record SignatureAttachmentContentResult(SignatureAttachmentContentStatus Status,
    SignatureHistoryAttachment? File = null, byte[]? Content = null);
