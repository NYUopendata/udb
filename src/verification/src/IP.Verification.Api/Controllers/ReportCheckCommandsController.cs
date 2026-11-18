using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class ReportCheckCommandsController(ReportCheckCommandService service) : ControllerBase
{
    [HttpPost("/v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}:respond")]
    [VerificationAccess(VerificationOperation.RespondReportCheck)]
    public Task<IActionResult> Respond(string period, string school, string check, RespondReportCheckBody body, CancellationToken cancellationToken)
        => Execute(new(new(PreUploadCheckOperation.Respond, Name(period, school, check), body.Etag, body.DataRevision, body.Comment), body.RequestId), cancellationToken);

    [HttpPost("/v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}:withdraw")]
    [VerificationAccess(VerificationOperation.WithdrawReportCheck)]
    public Task<IActionResult> Withdraw(string period, string school, string check, WithdrawReportCheckBody body, CancellationToken cancellationToken)
        => Execute(new(new(PreUploadCheckOperation.Withdraw, Name(period, school, check), body.Etag), body.RequestId), cancellationToken);

    private static string Name(string period, string school, string check)
        => $"verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}";

    private async Task<IActionResult> Execute(PreUploadCheckWrite request, CancellationToken cancellationToken)
    {
        if (Request.Query.Count != 0) return BadRequest(ApiErrors.InvalidRequest());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await service.ExecuteAsync(actor, request, cancellationToken);
        return result.Outcome switch
        {
            // A write grant does not prove Read or permission for another mutation. No post-commit grant lookup.
            ReportCheckCommandOutcome.Success => Ok(ReportCheckResource.From(result.Resource!) with { AllowedActions = [] }),
            ReportCheckCommandOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            ReportCheckCommandOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            ReportCheckCommandOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            ReportCheckCommandOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            ReportCheckCommandOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            ReportCheckCommandOutcome.DataUnavailable => StatusCode(503, ApiErrors.ReportCheckDataUnavailable()),
            ReportCheckCommandOutcome.VersionConflict => StatusCode(409, ApiErrors.VersionConflict()),
            ReportCheckCommandOutcome.DataRevisionConflict => BadRequest(ApiErrors.DataRevisionChanged()),
            ReportCheckCommandOutcome.RequestIdReused => BadRequest(ApiErrors.RequestIdReused()),
            ReportCheckCommandOutcome.PeriodNotOpen => BadRequest(ApiErrors.PeriodNotOpen()),
            ReportCheckCommandOutcome.PeriodClosed => BadRequest(ApiErrors.PeriodClosed()),
            ReportCheckCommandOutcome.ReportClosed => BadRequest(ApiErrors.ConfigClosed()),
            ReportCheckCommandOutcome.PostUploadPolicyRequired => BadRequest(ApiErrors.CheckLocked()),
            ReportCheckCommandOutcome.CheckNotCompleted => BadRequest(ApiErrors.CheckNotCompleted()),
            _ => throw new InvalidOperationException("Unknown report check command result.")
        };
    }
}

public sealed record RespondReportCheckBody(string Etag, string DataRevision, string? Comment = null, Guid? RequestId = null);
public sealed record WithdrawReportCheckBody(string Etag, Guid? RequestId = null);
