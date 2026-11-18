using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

// Metadata is derived from owned request bytes before entering this port, never from client size/hash claims.
public sealed record SignatureUploadRequestPlan(string SchoolName, long RequirementRevision, string SummaryEtag,
    IReadOnlyList<SignatureUploadFilePlan> Files, Guid? RequestId);

public interface ISignatureUploadRequestJournal
{
    // Read-only recovery before new-upload eligibility checks. null means no retained binding (including no requestId).
    Task<SignatureUploadPrepareResult?> FindRequestAsync(VerificationActor actor, SignatureUploadRequestPlan request,
        CancellationToken cancellationToken = default);
    // Current authorization/eligibility belongs to the caller. This commits only a reservation, not a submission.
    // A supplied requestId binds the verified principal, operation, school and entire ordered plan.
    Task<SignatureUploadPrepareResult> PrepareRequestAsync(VerificationActor actor, SignatureUploadRequestPlan request,
        CancellationToken cancellationToken = default);
}
