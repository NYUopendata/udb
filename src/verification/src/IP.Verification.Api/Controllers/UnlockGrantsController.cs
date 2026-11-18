using System.Globalization;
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
    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/unlockGrants/{grant}")]
    [VerificationAccess(VerificationOperation.ReadUnlockGrant)]
    public async Task<IActionResult> Get(string period, string school, string grant, CancellationToken cancellationToken)
    {
        if (Request.Query.Count != 0) return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.Reads is null) return StatusCode(503, ApiErrors.UnlockReadUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await runtime.Reads.GetAsync(actor,
            $"verificationPeriods/{period}/schoolVerifications/{school}/unlockGrants/{grant}", cancellationToken);
        return result.Outcome switch
        {
            UnlockGrantReadOutcome.Success => Ok(UnlockGrantResource.From(result.Resource!)),
            UnlockGrantReadOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            UnlockGrantReadOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            UnlockGrantReadOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            UnlockGrantReadOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            UnlockGrantReadOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            UnlockGrantReadOutcome.DataUnavailable => StatusCode(503, ApiErrors.UnlockDataUnavailable()),
            _ => throw new InvalidOperationException("Unknown unlock read result.")
        };
    }

    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/unlockGrants")]
    [VerificationAccess(VerificationOperation.ListUnlockGrants)]
    public async Task<IActionResult> List(string period, string school, CancellationToken cancellationToken)
    {
        if (Request.Query.Keys.Any(key => key is not ("pageSize" or "pageToken" or "filter" or "orderBy"))
            || !ListSingle("pageSize", out var sizeText) || !ListSingle("pageToken", out var token)
            || !ListSingle("filter", out var filter) || !ListSingle("orderBy", out var order))
            return BadRequest(ApiErrors.InvalidRequest());
        var size = 0;
        if (sizeText is not null && !int.TryParse(sizeText, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out size))
            return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.Reads is null) return StatusCode(503, ApiErrors.UnlockReadUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var page = await runtime.Reads.ListAsync(actor, new($"verificationPeriods/{period}/schoolVerifications/{school}",
            size, token ?? "", filter ?? "", order ?? ""), cancellationToken);
        return page.Outcome switch
        {
            UnlockGrantReadOutcome.Success => Ok(new ListUnlockGrantsResponse(page.Grants.Select(UnlockGrantResource.From).ToArray(), page.NextPageToken)),
            UnlockGrantReadOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            UnlockGrantReadOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            UnlockGrantReadOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            UnlockGrantReadOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            UnlockGrantReadOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            UnlockGrantReadOutcome.DataUnavailable => StatusCode(503, ApiErrors.UnlockDataUnavailable()),
            _ => throw new InvalidOperationException("Unknown unlock list result.")
        };
    }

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
    private bool ListSingle(string key, out string? value)
    {
        value = null;
        if (!Request.Query.TryGetValue(key, out var values)) return true;
        if (values.Count != 1) return false;
        value = values[0] ?? ""; return true;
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
    public static UnlockGrantResource From(UnlockGrantReadView value) => new(value.Name, value.Scope,
        value.ReportCheck, value.Reason, value.ETag, value.State, StageTimestamp.Format(value.CreateTime),
        StageTimestamp.Format(value.ExpireTime), new(value.Actor.Issuer,
        value.Actor.Subject.ToString("D"), value.Actor.LegacyUserKey));
}
public sealed record ListUnlockGrantsResponse(IReadOnlyList<UnlockGrantResource> UnlockGrants, string NextPageToken);
