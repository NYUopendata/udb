using System.Globalization;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class CheckResponsesController(SchoolProgressRuntime runtime) : ControllerBase
{
    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}/responses/{response}")]
    [VerificationAccess(VerificationOperation.ReadCheckResponseHistory)]
    public async Task<IActionResult> Get(string period, string school, string check, string response, CancellationToken cancellationToken)
    {
        if (Request.Query.Count != 0) return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.HistoryService is null) return StatusCode(503, ApiErrors.CheckResponseHistoryUnavailable());
        var result = await runtime.HistoryService.GetAsync(Actor(),
            $"verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}/responses/{response}", cancellationToken);
        return result.Outcome == CheckResponseReadOutcome.Success ? Ok(CheckResponseResource.From(result.Resource!)) : Failure(result.Outcome);
    }

    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}/responses")]
    [VerificationAccess(VerificationOperation.ReadCheckResponseHistory)]
    public async Task<IActionResult> List(string period, string school, string check, CancellationToken cancellationToken)
    {
        if (Request.Query.Keys.Any(x => x is not ("pageSize" or "pageToken" or "filter" or "orderBy"))
            || !Single("pageSize", out var sizeText) || !Single("pageToken", out var token)
            || !Single("filter", out var filter) || !Single("orderBy", out var order)) return BadRequest(ApiErrors.InvalidRequest());
        var size = 0;
        if (sizeText is not null && !int.TryParse(sizeText, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out size))
            return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.HistoryService is null) return StatusCode(503, ApiErrors.CheckResponseHistoryUnavailable());
        var page = await runtime.HistoryService.ListAsync(Actor(),
            new($"verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}", size, token ?? "", filter ?? "", order ?? ""), cancellationToken);
        return page.Outcome == CheckResponseReadOutcome.Success
            ? Ok(new ListCheckResponsesResponse(page.Responses.Select(CheckResponseResource.From).ToArray(), page.NextPageToken)) : Failure(page.Outcome);
    }
    private VerificationActor Actor() => HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
    private bool Single(string name, out string? value)
    {
        value = null;
        if (!Request.Query.TryGetValue(name, out var values)) return true;
        if (values.Count != 1) return false;
        value = values[0] ?? ""; return true;
    }
    private IActionResult Failure(CheckResponseReadOutcome outcome) => outcome switch
    {
        CheckResponseReadOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
        CheckResponseReadOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
        CheckResponseReadOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
        CheckResponseReadOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
        CheckResponseReadOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
        CheckResponseReadOutcome.DataUnavailable => StatusCode(503, ApiErrors.CheckResponseHistoryDataUnavailable()),
        _ => throw new InvalidOperationException("Unknown history read result.")
    };
}

public sealed record ListCheckResponsesResponse(IReadOnlyList<CheckResponseResource> Responses, string NextPageToken);
public sealed record CheckResponseActorResource(string Issuer, string Subject, string LegacyUserKey);
public sealed record CheckResponseResource(string Name, string Comment, string DataRevision, string ResponseRevision,
    CheckResponseActorResource Actor, DateTimeOffset CreateTime)
{
    public static CheckResponseResource From(CheckResponseView value) => new(value.Name, value.Comment, value.DataRevision,
        value.ResponseRevision.ToString(CultureInfo.InvariantCulture),
        new(value.Actor.Issuer, value.Actor.Subject.ToString("D"), value.Actor.LegacyUserKey), value.CreateTime);
}
