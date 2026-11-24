namespace IP.Verification.Infrastructure;

// SIGNATURE_LOG keeps the summary version as its 32-byte digest. The ETag is "summary-v1.<SHA-256 hex>" as produced by
// VerificationSummaryReadService; anything else is not a summary version.
internal sealed class LegacySignatureSummaryDigest
{
    internal byte[] Of(string etag)
    {
        const string prefix = "\"summary-v1.";
        if (!etag.StartsWith(prefix, StringComparison.Ordinal) || !etag.EndsWith('"') || etag.Length != prefix.Length + 65)
            throw new InvalidOperationException("Unsupported summary version.");
        return Convert.FromHexString(etag[prefix.Length..^1]);
    }
}
