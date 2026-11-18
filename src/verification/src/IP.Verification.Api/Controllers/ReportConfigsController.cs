using System.Text.Json.Serialization;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class ReportConfigsController(ReportConfigurationService service) : ControllerBase
{
    [HttpGet("/v1/verificationPeriods/{period}/reportConfigs/{config}")]
    [VerificationAccess(VerificationOperation.ReadReportConfig)]
    public async Task<IActionResult> Get(string period, string config, CancellationToken cancellationToken)
    {
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        return ToResponse(await service.GetAsync(actor, $"verificationPeriods/{period}/reportConfigs/{config}", cancellationToken));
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
            ConfigurationCommandStatus.Success => Ok(new ReportConfigResource(result.Resource!.Name,
                "reports/" + result.Resource.ReportId, result.Resource.Stage, result.Resource.State, result.Resource.ETag,
                result.Resource.ClosedAt ?? result.Resource.CreateTime, result.Resource.DisplayOrder, result.Resource.CreateTime)),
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
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DateTimeOffset? CreateTime);
