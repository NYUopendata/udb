using System.Globalization;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class BatchOperationsController(BatchRespondService service, BatchOperationListRuntime lists) : ControllerBase
{
    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/operations/{operation}")]
    [VerificationAccess(VerificationOperation.ReadBatchOperation)]
    public async Task<IActionResult> Get(string period, string school, string operation, CancellationToken cancellationToken)
    {
        if (Request.Query.Count != 0) return BadRequest(ApiErrors.InvalidRequest());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await service.GetAsync(actor, Name(period, school, operation), cancellationToken);
        return result.Outcome switch
        {
            BatchServiceOutcome.Success => Content(BatchOperationJson.Format(result.Operation!), "application/json"),
            BatchServiceOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            BatchServiceOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            BatchServiceOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            BatchServiceOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            BatchServiceOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            BatchServiceOutcome.DataUnavailable => StatusCode(503, ApiErrors.BatchOperationDataUnavailable()),
            _ => throw new InvalidOperationException("Unknown batch operation read outcome.")
        };
    }

    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/operations")]
    [VerificationAccess(VerificationOperation.ReadBatchOperation)]
    public async Task<IActionResult> List(string period, string school, CancellationToken cancellationToken)
    {
        if (Request.Query.Keys.Any(x => x is not ("pageSize" or "pageToken" or "filter" or "returnPartialSuccess"))
            || !Single("pageSize", out var sizeText) || !Single("pageToken", out var token)
            || !Single("filter", out var filter) || !Single("returnPartialSuccess", out var partialText))
            return BadRequest(ApiErrors.InvalidRequest());
        var size = 0;
        if (sizeText is not null && !int.TryParse(sizeText, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out size))
            return BadRequest(ApiErrors.InvalidRequest());
        if (partialText is not (null or "true" or "false")) return BadRequest(ApiErrors.InvalidRequest());
        if (lists.Service is null) return StatusCode(503, ApiErrors.BatchOperationListUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var page = await lists.Service.ListAsync(actor,
            new($"verificationPeriods/{period}/schoolVerifications/{school}", size, token ?? "", filter ?? "", partialText == "true"), cancellationToken);
        return page.Outcome switch
        {
            BatchOperationListOutcome.Success => Content(BatchOperationJson.Format(page), "application/json"),
            BatchOperationListOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            BatchOperationListOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            BatchOperationListOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            BatchOperationListOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            BatchOperationListOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            BatchOperationListOutcome.DataUnavailable => StatusCode(503, ApiErrors.BatchOperationDataUnavailable()),
            BatchOperationListOutcome.Unimplemented => StatusCode(501, ApiErrors.MethodUnimplemented()),
            _ => throw new InvalidOperationException("Unknown batch operation list outcome.")
        };
    }
    private bool Single(string name, out string? value)
    {
        value = null;
        if (!Request.Query.TryGetValue(name, out var values)) return true;
        if (values.Count != 1) return false;
        value = values[0] ?? ""; return true;
    }

    // Unsupported standard methods never infer cancellation or execution from polling.
    [HttpDelete("/v1/verificationPeriods/{period}/schoolVerifications/{school}/operations/{operation}")]
    [HttpPost("/v1/verificationPeriods/{period}/schoolVerifications/{school}/operations/{operation}:cancel")]
    [HttpPost("/v1/verificationPeriods/{period}/schoolVerifications/{school}/operations/{operation}:wait")]
    [VerificationAccess(VerificationOperation.ReadBatchOperation)]
    public IActionResult Unsupported(string period, string school, string operation)
        => VerificationOperationName.TryParse(Name(period, school, operation), out _)
            ? StatusCode(501, ApiErrors.MethodUnimplemented()) : BadRequest(ApiErrors.InvalidRequest());

    private static string Name(string period, string school, string operation)
        => $"verificationPeriods/{period}/schoolVerifications/{school}/operations/{operation}";
}
