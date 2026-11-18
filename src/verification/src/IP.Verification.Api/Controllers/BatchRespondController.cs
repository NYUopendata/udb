using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class BatchRespondController(BatchRespondService service, IOptions<BatchExecutionOptions> execution) : ControllerBase
{
    [HttpPost("/v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks:batchRespond")]
    [VerificationAccess(VerificationOperation.BatchRespondReportChecks)]
    public async Task<IActionResult> Respond(string period, string school, BatchRespondBody body, CancellationToken cancellationToken)
    {
        if (Request.Query.Count != 0 || body.Requests is null || body.Requests.Any(x => x is null)) return BadRequest(ApiErrors.InvalidRequest());
        if (execution.Value.Mode != "Enabled") return StatusCode(503, ApiErrors.BatchExecutionUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var request = new BatchRespondRequest($"verificationPeriods/{period}/schoolVerifications/{school}", body.RequestId,
            body.Requests.Select(x => new PreUploadCheckWrite(new(PreUploadCheckOperation.Respond, x!.Name, x.ETag!, x.DataRevision, x.Comment), x.RequestId)).ToArray());
        var result = await service.AdmitAsync(actor, request, cancellationToken);
        return result.Outcome switch
        {
            BatchServiceOutcome.Success => Content(BatchOperationJson.Format(result.Operation!), "application/json"),
            BatchServiceOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            BatchServiceOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            BatchServiceOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            BatchServiceOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            BatchServiceOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            BatchServiceOutcome.RequestIdReused => BadRequest(ApiErrors.RequestIdReused()),
            BatchServiceOutcome.DataUnavailable => StatusCode(503, ApiErrors.BatchOperationDataUnavailable()),
            _ => throw new InvalidOperationException("Unknown batch admission outcome.")
        };
    }
}
public sealed record BatchRespondBody(IReadOnlyList<BatchRespondItemBody?>? Requests, Guid? RequestId = null);
// Missing business values are intentionally passed to per-item validation after admission.
public sealed record BatchRespondItemBody(string Name, string? ETag = null, string? DataRevision = null, string? Comment = null, Guid? RequestId = null);
