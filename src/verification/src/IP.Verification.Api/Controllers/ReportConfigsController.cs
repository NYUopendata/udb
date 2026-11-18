using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class ReportConfigsController(ReportConfigurationService service) : ControllerBase
{
    [HttpPost("/v1/verificationPeriods/{period}/reportConfigs/{config}:close")]
    [VerificationAccess(VerificationOperation.CloseReportConfig)]
    public async Task<IActionResult> Close(string period, string config, [FromBody] CloseReportConfigBody body,
        CancellationToken cancellationToken)
    {
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await service.CloseAsync(actor, new($"verificationPeriods/{period}/reportConfigs/{config}",
            body.Etag!, body.Reason!, body.RequestId), cancellationToken);
        return result.Status switch
        {
            ConfigurationCommandStatus.Success => Ok(new ReportConfigResource(result.Resource!.Name,
                "reports/" + result.Resource.ReportId, result.Resource.Stage, result.Resource.State, result.Resource.ETag,
                result.Resource.ClosedAt!.Value)),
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
public sealed record ReportConfigResource(string Name, string Report, string Section, string State, string Etag, DateTimeOffset UpdateTime);
