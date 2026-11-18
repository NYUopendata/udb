using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class VerificationSummaryDownloadsController(SummaryDownloadRuntime runtime) : ControllerBase
{
    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/summary:download")]
    [VerificationAccess(VerificationOperation.DownloadSignatureSummary)]
    public async Task<IActionResult> Download(string period, string school, CancellationToken cancellationToken)
    {
        if (Request.Query.Keys.Any(x => x != "etag") || !Request.Query.TryGetValue("etag", out var etags)
            || etags.Count != 1 || string.IsNullOrWhiteSpace(etags[0])
            || Request.ContentLength is > 0 || Request.Headers.ContainsKey("Transfer-Encoding"))
            return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.Service is null) return StatusCode(503, ApiErrors.SummaryDownloadUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await runtime.Service.DownloadAsync(actor,
            $"verificationPeriods/{period}/schoolVerifications/{school}/summary", etags[0]!, cancellationToken);
        if (result.Outcome == VerificationSummaryDownloadOutcome.Success)
        {
            var document = result.Document!;
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            // No public URL, provider-supplied filename, range processing or conditional cache validator.
            return File(document.Content.ToArray(), document.MediaType, "verification-summary", enableRangeProcessing: false);
        }
        return result.Outcome switch
        {
            VerificationSummaryDownloadOutcome.SummaryRejected => SummaryFailure(result.SummaryFailure),
            VerificationSummaryDownloadOutcome.DocumentUnavailable => StatusCode(503, ApiErrors.SummaryDocumentUnavailable()),
            VerificationSummaryDownloadOutcome.DocumentInvalid => StatusCode(503, ApiErrors.SummaryDocumentInvalid()),
            VerificationSummaryDownloadOutcome.DocumentOutdated => BadRequest(ApiErrors.SummaryOutdated()),
            _ => throw new InvalidOperationException("Unknown summary download result.")
        };
    }

    private IActionResult SummaryFailure(VerificationSummaryOutcome? outcome) => outcome switch
    {
        VerificationSummaryOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
        VerificationSummaryOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
        VerificationSummaryOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
        VerificationSummaryOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
        VerificationSummaryOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
        VerificationSummaryOutcome.DataUnavailable => StatusCode(503, ApiErrors.VerificationSummaryDataUnavailable()),
        VerificationSummaryOutcome.ChecksIncomplete => BadRequest(ApiErrors.ChecksIncomplete()),
        VerificationSummaryOutcome.SignatureNotApplicable => BadRequest(ApiErrors.SignatureNotApplicable()),
        VerificationSummaryOutcome.SummaryOutdated => Conflict(ApiErrors.VersionConflict()),
        _ => throw new InvalidOperationException("Unknown summary rejection.")
    };
}
