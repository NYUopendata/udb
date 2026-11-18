using System.Net.Http.Headers;
using System.Security.Cryptography;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Application;

public sealed class VerificationSummaryDownloadService
{
    private readonly VerificationSummaryReadService summaries;
    private readonly IVerificationSummaryDocumentProvider documents;
    private readonly int maximumDocumentBytes;

    public VerificationSummaryDownloadService(VerificationSummaryReadService summaries,
        IVerificationSummaryDocumentProvider documents, int maximumDocumentBytes)
    {
        ArgumentNullException.ThrowIfNull(summaries);
        ArgumentNullException.ThrowIfNull(documents);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maximumDocumentBytes);
        this.summaries = summaries;
        this.documents = documents;
        this.maximumDocumentBytes = maximumDocumentBytes;
    }

    public async Task<VerificationSummaryDownloadResult> DownloadAsync(VerificationActor actor, string name, string etag,
        CancellationToken cancellationToken = default)
    {
        var before = await summaries.ReadForDownloadAsync(actor, name, etag, cancellationToken);
        if (before.Outcome != VerificationSummaryOutcome.Success) return Rejected(before);

        var prepared = await Prepare(before.Resource!, cancellationToken);
        // All provider I/O finishes before the final current-state and authorization read.
        // Even a known provider failure must not mask a final authorization rejection.
        var after = await summaries.ReadForDownloadAsync(actor, name, etag, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        return after.Outcome == VerificationSummaryOutcome.Success ? prepared : Rejected(after);
    }

    private async Task<VerificationSummaryDownloadResult> Prepare(VerificationSummaryView summary, CancellationToken ct)
    {
        try
        {
            var source = await documents.CreateAsync(summary, ct);
            ct.ThrowIfCancellationRequested();
            if (source is null) return new(VerificationSummaryDownloadOutcome.DocumentUnavailable);
            if (source.SummaryName != summary.Name || source.SummaryEtag != summary.ETag
                || string.IsNullOrWhiteSpace(source.ContentVersion) || source.Content.IsEmpty
                || source.Content.Length > maximumDocumentBytes || string.IsNullOrWhiteSpace(source.MediaType)
                || source.MediaType.Any(c => c < 32 || c == 127)
                || !MediaTypeHeaderValue.TryParse(source.MediaType, out var mediaType)
                || mediaType.MediaType is null || mediaType.MediaType.Contains('*'))
                return new(VerificationSummaryDownloadOutcome.DocumentInvalid);

            // Never return the provider's mutable buffer after another awaited operation.
            var bytes = source.Content.ToArray();
            var checksum = Convert.ToHexString(SHA256.HashData(bytes));
            ct.ThrowIfCancellationRequested();
            if (!string.Equals(checksum, source.Sha256, StringComparison.OrdinalIgnoreCase))
                return new(VerificationSummaryDownloadOutcome.DocumentInvalid);

            var current = await documents.IsCurrentAsync(summary, source.ContentVersion, ct);
            ct.ThrowIfCancellationRequested();
            return current
                ? new(VerificationSummaryDownloadOutcome.Success, Document: source with { Content = bytes, Sha256 = checksum, MediaType = mediaType.ToString() })
                : new(VerificationSummaryDownloadOutcome.DocumentOutdated);
        }
        catch (VerificationSummaryDocumentUnavailableException)
        {
            ct.ThrowIfCancellationRequested();
            return new(VerificationSummaryDownloadOutcome.DocumentUnavailable);
        }
    }

    private static VerificationSummaryDownloadResult Rejected(VerificationSummaryResult result)
        => new(VerificationSummaryDownloadOutcome.SummaryRejected, result.Outcome);
}
