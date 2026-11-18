using System.Globalization;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class VerificationSummariesController(SchoolProgressRuntime runtime) : ControllerBase
{
    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/summary")]
    [VerificationAccess(VerificationOperation.DownloadSignatureSummary)]
    public async Task<IActionResult> Get(string period, string school, CancellationToken cancellationToken)
    {
        if (Request.Query.Count != 0) return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.SummaryService is null) return StatusCode(503, ApiErrors.VerificationSummaryUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await runtime.SummaryService.GetAsync(actor,
            $"verificationPeriods/{period}/schoolVerifications/{school}/summary", cancellationToken);
        return result.Outcome switch
        {
            VerificationSummaryOutcome.Success => Ok(VerificationSummaryResource.From(result.Resource!)),
            VerificationSummaryOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            VerificationSummaryOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            VerificationSummaryOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            VerificationSummaryOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            VerificationSummaryOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            VerificationSummaryOutcome.DataUnavailable => StatusCode(503, ApiErrors.VerificationSummaryDataUnavailable()),
            VerificationSummaryOutcome.ChecksIncomplete => BadRequest(ApiErrors.ChecksIncomplete()),
            VerificationSummaryOutcome.SignatureNotApplicable => BadRequest(ApiErrors.SignatureNotApplicable()),
            _ => throw new InvalidOperationException("Unknown verification summary result.")
        };
    }
}

public sealed record VerificationSummaryResource(string Name, string School, string Period, string SignatureRequirementRevision,
    string Etag, string GeneratedTime, IReadOnlyList<VerificationSummaryEntryResource> Entries)
{
    public static VerificationSummaryResource From(VerificationSummaryView value) => new(value.Name, value.School, value.Period,
        value.SignatureRequirementRevision.ToString(CultureInfo.InvariantCulture), value.ETag, StageTimestamp.Format(value.GeneratedTime),
        value.Entries.Select(x => new VerificationSummaryEntryResource(x.ReportCheck, x.ReportConfig, x.ReportId,
            x.DataRevision, x.ResponseRevision.ToString(CultureInfo.InvariantCulture), x.Comment)).ToArray());
}
public sealed record VerificationSummaryEntryResource(string ReportCheck, string ReportConfig, string ReportId,
    string DataRevision, string ResponseRevision, string Comment);
