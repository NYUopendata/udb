namespace IP.Verification.Application.Persistence;

// Server-supplied evidence for exactly one observed school revision; never a client assertion.
public sealed record SignatureEvidenceObservation(string SchoolName, Guid EvidenceId, long ObservedRequirementRevision,
    long? SubmittedRequirementRevision, string? SubmissionReference, DateTimeOffset VerifiedAt, string SourceRevision);
public interface ISignatureEvidenceVerifier
{
    // True only when this exact source assertion is trustworthy and still supports the observation.
    // Submission evidence includes reliable file availability/integrity. A nonempty reference is not proof.
    // Implementations own bounded dependency timeouts; false means unavailable/invalid, never no-submission.
    Task<bool> VerifyAsync(SignatureEvidenceObservation observation, CancellationToken cancellationToken);
}
public sealed class UnconfiguredSignatureEvidenceVerifier : ISignatureEvidenceVerifier
{
    public Task<bool> VerifyAsync(SignatureEvidenceObservation observation, CancellationToken cancellationToken)
    { cancellationToken.ThrowIfCancellationRequested(); return Task.FromResult(false); }
}
