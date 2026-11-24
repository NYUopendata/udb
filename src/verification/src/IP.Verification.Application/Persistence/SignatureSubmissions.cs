using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

// Internal finalization identity. The public optional requestId is mapped upstream, not required here.
public sealed record SignatureSubmissionCommit(string SchoolName, Guid AttemptId);
public sealed record SignatureSubmissionInspection(string SchoolName, long RequirementRevision, string SummaryEtag, Guid? AttemptId = null);
public sealed record SignatureSubmissionReceipt(string Name, Guid AttemptId, long RequirementRevision,
    string SummaryEtag, string ManifestHash, VerificationActor Actor, DateTimeOffset CreateTime, string SchoolEtag);
public enum SignatureSubmissionCommitStatus
{
    Committed, Replayed, Denied, AccessUnavailable, NotFound, DataUnavailable, SummaryOutdated,
    ChecksIncomplete, SignatureNotApplicable, PeriodNotOpen, PeriodClosed, PostUploadPolicyRequired,
    FilesUnavailable, FileIntegrityMismatch, ReadyToStore,
    // Valid API input the durable store cannot hold exactly (e.g. a legacy varchar file name); never altered.
    InvalidRequest
}
public sealed record SignatureSubmissionCommitResult(SignatureSubmissionCommitStatus Status, SignatureSubmissionReceipt? Receipt = null,
    bool IsCurrent = false);
public interface ISignatureSubmissionRepository
{
    // Read-only preflight; replays a completed attempt before evaluating new-upload eligibility. No file I/O.
    Task<SignatureSubmissionCommitResult> InspectAsync(VerificationActor actor, SignatureSubmissionInspection request, CancellationToken cancellationToken = default);
    // Commits the whole group and current school evidence together; an uncertain response must be reconciled by the same attempt.
    Task<SignatureSubmissionCommitResult> CommitAsync(VerificationActor actor, SignatureSubmissionCommit request, CancellationToken cancellationToken = default);
}
