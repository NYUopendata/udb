using System.Globalization;
using System.Text.Json.Serialization;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class ReportChecksController(SchoolProgressRuntime runtime) : ControllerBase
{
    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks")]
    [VerificationAccess(VerificationOperation.ListReportChecks)]
    public async Task<IActionResult> List(string period, string school, CancellationToken cancellationToken)
    {
        if (Request.Query.Keys.Any(x => x is not ("pageSize" or "pageToken" or "filter" or "orderBy"))
            || !Single("pageSize", out var sizeText) || !Single("pageToken", out var token)
            || !Single("filter", out var filter) || !Single("orderBy", out var order))
            return BadRequest(ApiErrors.InvalidRequest());
        var size = 0;
        if (sizeText is not null && !int.TryParse(sizeText, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out size))
            return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.CheckListService is null) return StatusCode(503, ApiErrors.ReportCheckUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var page = await runtime.CheckListService.ListAsync(actor,
            new($"verificationPeriods/{period}/schoolVerifications/{school}", size, token ?? "", filter ?? "", order ?? ""), cancellationToken);
        return page.Outcome switch
        {
            ReportCheckListOutcome.Success => Ok(new ListReportChecksResponse(page.Checks.Select(ReportCheckResource.From).ToArray(), page.NextPageToken)),
            ReportCheckListOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            ReportCheckListOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            ReportCheckListOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            ReportCheckListOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            ReportCheckListOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            ReportCheckListOutcome.DataUnavailable => StatusCode(503, ApiErrors.ReportCheckDataUnavailable()),
            _ => throw new InvalidOperationException("Unknown report check list result.")
        };
    }
    private bool Single(string name, out string? value)
    {
        value = null;
        if (!Request.Query.TryGetValue(name, out var values)) return true;
        if (values.Count != 1) return false;
        value = values[0] ?? ""; return true;
    }

    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}")]
    [VerificationAccess(VerificationOperation.ReadReportCheck)]
    public async Task<IActionResult> Get(string period, string school, string check, CancellationToken cancellationToken)
    {
        if (Request.Query.Count != 0) return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.CheckService is null) return StatusCode(503, ApiErrors.ReportCheckUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await runtime.CheckService.GetAsync(actor,
            $"verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}", cancellationToken);
        return result.Outcome switch
        {
            ReportCheckReadOutcome.Success => Ok(ReportCheckResource.From(result.Resource!)),
            ReportCheckReadOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            ReportCheckReadOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            ReportCheckReadOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            ReportCheckReadOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            ReportCheckReadOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            ReportCheckReadOutcome.DataUnavailable => StatusCode(503, ApiErrors.ReportCheckDataUnavailable()),
            _ => throw new InvalidOperationException("Unknown report check read result.")
        };
    }
}

public sealed record ListReportChecksResponse(IReadOnlyList<ReportCheckResource> ReportChecks, string NextPageToken);

public sealed record ReportCheckResource(string Name, string ReportConfig, string Section, string DataRevision,
    string ResponseRevision, string State, string Etag, IReadOnlyList<string> AllowedActions,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? CurrentResponse)
{
    public static ReportCheckResource From(ReportCheckView value) => new(value.Name, value.ReportConfig, "first", value.DataRevision,
        value.ResponseRevision.ToString(CultureInfo.InvariantCulture), value.State switch
        {
            CheckProgressState.Pending => "PENDING",
            CheckProgressState.Completed => "COMPLETED",
            CheckProgressState.RecheckRequired => "RECHECK_REQUIRED",
            _ => throw new InvalidOperationException("Invalid report check projection state.")
        }, value.ETag, ["GetReportCheck"], value.CurrentResponse);
}
