using System.Globalization;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class ConfigurationListsController(ConfigurationListRuntime runtime) : ControllerBase
{
    [HttpGet("/v1/verificationPeriods/{period}/stages")]
    [VerificationAccess(VerificationOperation.ListVerificationStages)]
    public async Task<IActionResult> Stages(string period, CancellationToken cancellationToken)
    {
        if (!TryRequest(period, out var request)) return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.Service is null) return StatusCode(503, ApiErrors.ConfigurationListUnavailable());
        var page = await runtime.Service.ListStagesAsync(Actor(), request!, cancellationToken);
        return Respond(page, ProjectStages);
    }

    [HttpGet("/v1/verificationPeriods/{period}/reportConfigs")]
    [VerificationAccess(VerificationOperation.ListReportConfigs)]
    public async Task<IActionResult> Configs(string period, CancellationToken cancellationToken)
    {
        if (!TryRequest(period, out var request)) return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.Service is null) return StatusCode(503, ApiErrors.ConfigurationListUnavailable());
        var page = await runtime.Service.ListConfigsAsync(Actor(), request!, cancellationToken);
        return Respond(page, ProjectConfigs);
    }
    private VerificationActor Actor() => HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
    private bool TryRequest(string period, out ConfigurationListRequest? request)
    {
        request = null;
        if (!Single("pageSize", out var sizeText) || !Single("pageToken", out var token) || !Single("filter", out var filter) || !Single("orderBy", out var order)) return false;
        var size = 0;
        if (sizeText is not null && !int.TryParse(sizeText, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out size)) return false;
        request = new($"verificationPeriods/{period}", size, token ?? "", filter ?? "", order ?? ""); return true;
    }
    private bool Single(string name, out string? value)
    {
        value = null;
        if (!Request.Query.TryGetValue(name, out var values)) return true;
        if (values.Count != 1) return false;
        value = values[0] ?? ""; return true;
    }
    private object ProjectStages(ConfigurationPage<StageSnapshot> page) =>
        new ListVerificationStagesResponse(page.Items.Select(StageResource.From).ToArray(), page.NextPageToken);
    private object ProjectConfigs(ConfigurationPage<ReportConfigSnapshot> page) =>
        new ListReportConfigsResponse(page.Items.Select(ReportConfigResource.From).ToArray(), page.NextPageToken);

    private IActionResult Respond<T>(ConfigurationPage<T> page, Func<ConfigurationPage<T>, object> success) => page.Outcome switch
    {
        ConfigurationListOutcome.Success => Ok(success(page)),
        ConfigurationListOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
        ConfigurationListOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
        ConfigurationListOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
        ConfigurationListOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
        _ => throw new InvalidOperationException("Unknown configuration list result.")
    };
}
public sealed record ListVerificationStagesResponse(IReadOnlyList<StageResource> VerificationStages, string NextPageToken);
public sealed record ListReportConfigsResponse(IReadOnlyList<ReportConfigResource> ReportConfigs, string NextPageToken);
