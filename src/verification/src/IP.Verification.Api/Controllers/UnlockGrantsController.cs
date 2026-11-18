using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class UnlockGrantsController(UnlockGrantRuntime runtime) : ControllerBase
{
    [HttpPost("/v1/verificationPeriods/{period}/schoolVerifications/{school}/unlockGrants")]
    [VerificationAccess(VerificationOperation.CreateUnlockGrant)]
    public async Task<IActionResult> Create(string period, string school, [FromBody] CreateUnlockGrantBody body,
        CancellationToken cancellationToken)
    {
        if (Request.Query.Keys.Any(key => key is not ("schoolVerificationEtag" or "requestId"))
            || !Single("schoolVerificationEtag", out var etag) || string.IsNullOrWhiteSpace(etag)
            || !Single("requestId", out var text)) return BadRequest(ApiErrors.InvalidRequest());
        Guid? requestId = null;
        if (text is not null)
        {
            if (text.Length != 36 || !Guid.TryParseExact(text, "D", out var parsed)) return BadRequest(ApiErrors.InvalidRequest());
            requestId = parsed;
        }
        if (runtime.Service is null) return StatusCode(503, ApiErrors.UnlockUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await runtime.Service.CreateAsync(actor, new($"verificationPeriods/{period}/schoolVerifications/{school}",
            body.Scope ?? "", body.ReportCheck, body.Reason ?? "", etag!, requestId), cancellationToken);
        return result.Outcome switch
        {
            UnlockGrantCreateOutcome.Success => Ok(UnlockGrantResource.From(result.Resource!)),
            UnlockGrantCreateOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            UnlockGrantCreateOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            UnlockGrantCreateOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            UnlockGrantCreateOutcome.RequestIdReused => BadRequest(ApiErrors.RequestIdReused()),
            UnlockGrantCreateOutcome.VersionConflict => StatusCode(409, ApiErrors.VersionConflict()),
            UnlockGrantCreateOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            UnlockGrantCreateOutcome.PeriodNotOpen => BadRequest(ApiErrors.PeriodNotOpen()),
            UnlockGrantCreateOutcome.PeriodClosed => BadRequest(ApiErrors.PeriodClosed()),
            UnlockGrantCreateOutcome.NotSigned => BadRequest(ApiErrors.UnlockNotSigned()),
            UnlockGrantCreateOutcome.DataUnavailable => StatusCode(503, ApiErrors.SchoolProgressDataUnavailable()),
            UnlockGrantCreateOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            _ => throw new InvalidOperationException("Unknown unlock creation result.")
        };
    }

    private bool Single(string key, out string? value)
    {
        value = null;
        if (!Request.Query.TryGetValue(key, out var values)) return true;
        if (values.Count != 1 || string.IsNullOrEmpty(values[0])) return false;
        value = values[0]; return true;
    }
}

public sealed record CreateUnlockGrantBody(string? Scope, string? ReportCheck, string? Reason);
public sealed record UnlockGrantResource(string Name, string Scope, string? ReportCheck, string Reason,
    string Etag, string State, string CreateTime, string ExpireTime, CheckResponseActorResource Actor)
{
    public static UnlockGrantResource From(UnlockGrantSnapshot value) => new(value.Name, value.Scope,
        value.ReportCheck, value.Reason, value.ETag, "ACTIVE", StageTimestamp.Format(value.CreateTime),
        StageTimestamp.Format(value.ExpireTime), new(value.Actor.Issuer,
            value.Actor.Subject.ToString("D"), value.Actor.LegacyUserKey));
}
