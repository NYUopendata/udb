using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class BatchOperationsController(BatchRespondService service) : ControllerBase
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

    // Standard Operations methods not yet supported by this candidate. Never
    // infer cancellation, deletion or execution from an authorized polling call.
    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/operations")]
    [VerificationAccess(VerificationOperation.ReadBatchOperation)]
    public IActionResult List() => StatusCode(501, ApiErrors.MethodUnimplemented());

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
