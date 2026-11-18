using System.ComponentModel.DataAnnotations;
using IP.Verification.Application.Persistence;
using System.Text.Json.Serialization;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class ReportConfigsController(ReportConfigurationService service, ReportConfigCreationService creation, ReportConfigUpdateService update) : ControllerBase
{
    [HttpPost("/v1/verificationPeriods/{period}/reportConfigs")]
    [VerificationAccess(VerificationOperation.CreateReportConfig)]
    public async Task<IActionResult> Create(string period, [FromBody] CreateReportConfigBody body, CancellationToken cancellationToken)
    {
        if (!SingleQuery("reportConfigId", out var id) || !SingleQuery("requestId", out var requestText))
            return BadRequest(ApiErrors.InvalidRequest());
        Guid? requestId = null;
        if (requestText is not null)
        {
            if (requestText.Length != 36 || !Guid.TryParseExact(requestText, "D", out var parsed)) return BadRequest(ApiErrors.InvalidRequest());
            requestId = parsed;
        }
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await creation.CreateAsync(actor, new($"verificationPeriods/{period}", id, body.Report!, body.Section!, body.DisplayOrder!.Value, requestId), cancellationToken);
        return result.Outcome switch
        {
            ConfigCreationOutcome.Success => Ok(ReportConfigResource.From(result.Resource!)),
            ConfigCreationOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            ConfigCreationOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            ConfigCreationOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            ConfigCreationOutcome.CatalogNotFound => NotFound(ApiErrors.CatalogNotFound()),
            ConfigCreationOutcome.CatalogUnavailable => StatusCode(503, ApiErrors.CatalogUnavailable()),
            ConfigCreationOutcome.CatalogIneligible => BadRequest(ApiErrors.CatalogIneligible()),
            ConfigCreationOutcome.AlreadyExists => StatusCode(409, ApiErrors.ConfigExists()),
            ConfigCreationOutcome.RequestIdReused => BadRequest(ApiErrors.RequestIdReused()),
            ConfigCreationOutcome.StageMissing => BadRequest(ApiErrors.StageMissing()),
            ConfigCreationOutcome.PeriodClosed => BadRequest(ApiErrors.PeriodClosed()),
            ConfigCreationOutcome.UnboundChecks => BadRequest(ApiErrors.UnboundChecks()),
            ConfigCreationOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            _ => throw new InvalidOperationException("Unknown creation result.")
        };
    }

    private bool SingleQuery(string name, out string? value)
    {
        value = null;
        if (!Request.Query.TryGetValue(name, out var values)) return true;
        if (values.Count != 1 || string.IsNullOrEmpty(values[0])) return false;
        value = values[0]; return true;
    }

    [HttpGet("/v1/verificationPeriods/{period}/reportConfigs/{config}")]
    [VerificationAccess(VerificationOperation.ReadReportConfig)]
    public async Task<IActionResult> Get(string period, string config, CancellationToken cancellationToken)
    {
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        return ToResponse(await service.GetAsync(actor, $"verificationPeriods/{period}/reportConfigs/{config}", cancellationToken));
    }

    [HttpPatch("/v1/verificationPeriods/{period}/reportConfigs/{config}")]
    [VerificationAccess(VerificationOperation.UpdateReportConfig)]
    public async Task<IActionResult> Update(string period, string config, [FromBody] UpdateReportConfigBody body, CancellationToken cancellationToken)
    {
        // Read the raw query collection: model binding can collapse omitted and explicitly empty masks.
        if (Request.Query.Keys.Any(key => key != "updateMask")) return BadRequest(ApiErrors.InvalidRequest());
        IReadOnlyList<string>? mask = null;
        if (Request.Query.TryGetValue("updateMask", out var values))
        {
            if (values.Count != 1) return BadRequest(ApiErrors.InvalidRequest());
            var text = values[0] ?? "";
            mask = text.Length == 0 ? [] : text.Split(',');
        }
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await update.UpdateAsync(actor, new($"verificationPeriods/{period}/reportConfigs/{config}",
            body.Etag!, body.DisplayOrder, body.Report, body.Section, mask), cancellationToken);
        return result.Outcome switch
        {
            ConfigUpdateOutcome.Success => Ok(ReportConfigResource.From(result.Resource!)),
            ConfigUpdateOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            ConfigUpdateOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            ConfigUpdateOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            ConfigUpdateOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            ConfigUpdateOutcome.VersionConflict => StatusCode(409, ApiErrors.VersionConflict()),
            ConfigUpdateOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            _ => throw new InvalidOperationException("Unknown update result.")
        };
    }

    [HttpPost("/v1/verificationPeriods/{period}/reportConfigs/{config}:close")]
    [VerificationAccess(VerificationOperation.CloseReportConfig)]
    public async Task<IActionResult> Close(string period, string config, [FromBody] CloseReportConfigBody body,
        CancellationToken cancellationToken)
    {
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await service.CloseAsync(actor, new($"verificationPeriods/{period}/reportConfigs/{config}",
            body.Etag!, body.Reason!, body.RequestId), cancellationToken);
        return ToResponse(result);
    }

    private IActionResult ToResponse(ConfigurationCommandResult result)
    {
        return result.Status switch
        {
            ConfigurationCommandStatus.Success => Ok(ReportConfigResource.From(result.Resource!)),
            ConfigurationCommandStatus.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            ConfigurationCommandStatus.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            ConfigurationCommandStatus.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            ConfigurationCommandStatus.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            ConfigurationCommandStatus.VersionConflict => StatusCode(409, ApiErrors.VersionConflict()),
            ConfigurationCommandStatus.AlreadyClosed => BadRequest(ApiErrors.ConfigClosed()),
            ConfigurationCommandStatus.RequestIdReused => BadRequest(ApiErrors.RequestIdReused()),
            ConfigurationCommandStatus.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            _ => throw new InvalidOperationException("Unknown command result.")
        };
    }
}

public sealed record CloseReportConfigBody(string? Etag, string? Reason, Guid? RequestId);
public sealed record ReportConfigResource(string Name, string Report, string Section, string State, string Etag,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DateTimeOffset? UpdateTime,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? DisplayOrder,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DateTimeOffset? CreateTime)
{
    public static ReportConfigResource From(ReportConfigSnapshot value) => new(value.Name, "reports/" + value.ReportId,
        value.Stage, value.State, value.ETag, value.UpdateTime ?? value.ClosedAt ?? value.CreateTime, value.DisplayOrder, value.CreateTime);
}

public sealed record CreateReportConfigBody([Required] string? Report, [Required] string? Section, [Required] int? DisplayOrder);

public sealed record UpdateReportConfigBody(string? Etag,
    [property: JsonNumberHandling(JsonNumberHandling.Strict)] int? DisplayOrder, string? Report, string? Section);
