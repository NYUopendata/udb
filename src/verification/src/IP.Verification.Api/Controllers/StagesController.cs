using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class StagesController(StageConfigurationService service) : ControllerBase
{
    [HttpPost("/v1/verificationPeriods/{period}/stages")]
    [VerificationAccess(VerificationOperation.CreateVerificationStage)]
    public async Task<IActionResult> Create(string period, [FromBody] CreateStageBody body, CancellationToken cancellationToken)
    {
        if (!SingleQuery("verificationStageId", out var id) || id is null || !SingleQuery("requestId", out var requestText)
            || !StageTimestamp.TryParse(body.OpenTime, out var open) || !StageTimestamp.TryParse(body.CloseTime, out var close))
            return BadRequest(ApiErrors.InvalidRequest());
        Guid? requestId = null;
        if (requestText is not null)
        {
            if (requestText.Length != 36 || !Guid.TryParseExact(requestText, "D", out var parsed)) return BadRequest(ApiErrors.InvalidRequest());
            requestId = parsed;
        }
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        return ToResponse(await service.CreateAsync(actor, new($"verificationPeriods/{period}", id, open, close, requestId), cancellationToken));
    }

    [HttpGet("/v1/verificationPeriods/{period}/stages/{stage}")]
    [VerificationAccess(VerificationOperation.ReadVerificationStage)]
    public async Task<IActionResult> Get(string period, string stage, CancellationToken cancellationToken)
    {
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        return ToResponse(await service.GetAsync(actor, $"verificationPeriods/{period}/stages/{stage}", cancellationToken));
    }

    private bool SingleQuery(string name, out string? value)
    {
        value = null;
        if (!Request.Query.TryGetValue(name, out var values)) return true;
        if (values.Count != 1 || string.IsNullOrEmpty(values[0])) return false;
        value = values[0]; return true;
    }

    private IActionResult ToResponse(StageResponse result) => result.Outcome switch
    {
        StageOutcome.Success => Ok(StageResource.From(result.Resource!)),
        StageOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
        StageOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
        StageOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
        StageOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
        StageOutcome.CatalogNotFound => NotFound(ApiErrors.CatalogNotFound()),
        StageOutcome.CatalogUnavailable => StatusCode(503, ApiErrors.CatalogUnavailable()),
        StageOutcome.CatalogIneligible => BadRequest(ApiErrors.CatalogIneligible()),
        StageOutcome.AlreadyExists => StatusCode(409, ApiErrors.StageExists()),
        StageOutcome.RequestIdReused => BadRequest(ApiErrors.RequestIdReused()),
        StageOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
        _ => throw new InvalidOperationException("Unknown stage result.")
    };
}

public sealed record CreateStageBody([Required] string? OpenTime, [Required] string? CloseTime);
public sealed record StageResource(string Name, string OpenTime, string CloseTime, string Audience, bool RequiresSignature, string Etag,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? CreateTime,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? UpdateTime)
{
    public static StageResource From(StageSnapshot value)
    {
        if (!VerificationStageName.TryParse(value.Name, out var name)) throw new InvalidOperationException("Invalid stage snapshot name.");
        var first = name!.Stage == "first";
        var created = value.CreateTime is { } time ? StageTimestamp.Format(time) : null;
        return new(value.Name, StageTimestamp.Format(value.OpenTime), StageTimestamp.Format(value.CloseTime),
            first ? "SCHOOL" : "INTERNAL", first, value.ETag, created, created);
    }
}
