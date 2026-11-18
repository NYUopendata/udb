namespace IP.Verification.Application.Persistence;

// A trusted provider must bind layout, labels, ordering and external source revisions in
// ContentVersion. It renders only the supplied complete snapshot, never a personal subset.
public interface IVerificationSummaryDocumentProvider
{
    Task<VerificationSummaryDocument?> CreateAsync(VerificationSummaryView summary, CancellationToken cancellationToken);
    Task<bool> IsCurrentAsync(VerificationSummaryView summary, string contentVersion, CancellationToken cancellationToken);
}

// Provider-owned content is copied and verified before it can cross the download boundary.
// No physical path, arbitrary URL or actor is part of this contract.
public sealed record VerificationSummaryDocument(string SummaryName, string SummaryEtag, string ContentVersion,
    string MediaType, string Sha256, ReadOnlyMemory<byte> Content);
public sealed class VerificationSummaryDocumentUnavailableException : Exception;

public enum VerificationSummaryDownloadOutcome { Success, SummaryRejected, DocumentUnavailable, DocumentInvalid, DocumentOutdated }
public sealed record VerificationSummaryDownloadResult(VerificationSummaryDownloadOutcome Outcome,
    VerificationSummaryOutcome? SummaryFailure = null, VerificationSummaryDocument? Document = null);
