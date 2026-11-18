using System.Globalization;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class SchoolVerificationsController(SchoolProgressRuntime runtime) : ControllerBase
{
    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications")]
    [VerificationAccess(VerificationOperation.ListSchoolVerifications)]
    public async Task<IActionResult> List(string period, CancellationToken cancellationToken)
    {
        if (!Single("pageSize", out var sizeText) || !Single("pageToken", out var token)
            || !Single("filter", out var filter) || !Single("orderBy", out var order)) return BadRequest(ApiErrors.InvalidRequest());
        var size = 0;
        if (sizeText is not null && !int.TryParse(sizeText, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out size))
            return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.ListService is null) return StatusCode(503, ApiErrors.SchoolProgressUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var page = await runtime.ListService.ListAsync(actor,
            new($"verificationPeriods/{period}", size, token ?? "", filter ?? "", order ?? ""), cancellationToken);
        return page.Outcome switch
        {
            SchoolProgressListOutcome.Success => Ok(new ListSchoolVerificationsResponse(page.Schools.Select(SchoolVerificationResource.From).ToArray(), page.NextPageToken)),
            SchoolProgressListOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            SchoolProgressListOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            SchoolProgressListOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            SchoolProgressListOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            SchoolProgressListOutcome.DataUnavailable => StatusCode(503, ApiErrors.SchoolProgressDataUnavailable()),
            _ => throw new InvalidOperationException("Unknown school progress list result.")
        };
    }
    private bool Single(string name, out string? value)
    {
        value = null;
        if (!Request.Query.TryGetValue(name, out var values)) return true;
        if (values.Count != 1) return false;
        value = values[0] ?? ""; return true;
    }

    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}")]
    [VerificationAccess(VerificationOperation.ReadSchoolProgress)]
    public async Task<IActionResult> Get(string period, string school, CancellationToken cancellationToken)
    {
        if (runtime.Service is null) return StatusCode(503, ApiErrors.SchoolProgressUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await runtime.Service.GetAsync(actor, $"verificationPeriods/{period}/schoolVerifications/{school}", cancellationToken);
        return result.Outcome switch
        {
            SchoolProgressReadOutcome.Success => Ok(SchoolVerificationResource.From(result.Resource!)),
            SchoolProgressReadOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            SchoolProgressReadOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            SchoolProgressReadOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            SchoolProgressReadOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            SchoolProgressReadOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            SchoolProgressReadOutcome.DataUnavailable => StatusCode(503, ApiErrors.SchoolProgressDataUnavailable()),
            _ => throw new InvalidOperationException("Unknown school progress result.")
        };
    }
}

// Successful aggregate only. Unknown evidence is an error, never zero counts or a business color.
public sealed record SchoolVerificationResource(string Name, string School, string Etag, string SignatureRequirementRevision,
    int TotalCount, int CompletedCount, int PendingCount, string ProgressState, string SignatureState,
    bool RequiresSignature, string PeriodState, IReadOnlyList<string> StatusReasons, string SnapshotTime,
    string Freshness, IReadOnlyList<string> AllowedActions)
{
    public static SchoolVerificationResource From(SchoolProgressView value)
    {
        if (!VerificationResourceName.TryParse(value.Name, out var name) || name!.School is null || name.Check is not null)
            throw new InvalidOperationException("Invalid school snapshot name.");
        var p = value.Progress;
        return new(value.Name, name.School, value.ETag, value.RequirementRevision.ToString(CultureInfo.InvariantCulture),
            p.TotalCount ?? throw Invalid(), p.CompletedCount ?? throw Invalid(), p.PendingCount ?? throw Invalid(),
            p.State switch { SchoolProgressState.NotStarted => "NOT_STARTED", SchoolProgressState.InProgress => "IN_PROGRESS", SchoolProgressState.Completed => "COMPLETED", SchoolProgressState.NoChecksRequired => "NOT_REQUIRED", _ => throw Invalid() },
            p.SignatureState switch { ProgressSignatureState.NotApplicable => "NOT_APPLICABLE", ProgressSignatureState.AwaitingChecks => "AWAITING_CHECKS", ProgressSignatureState.AwaitingSignature => "AWAITING_SIGNATURE", ProgressSignatureState.Submitted => "SUBMITTED", _ => throw Invalid() },
            p.RequiresSignature ?? throw Invalid(), value.PeriodState switch { SchoolPeriodState.NotOpen => "NOT_OPEN", SchoolPeriodState.Open => "OPEN", SchoolPeriodState.Ended => "ENDED", _ => throw Invalid() },
            value.StatusReasons.Select(x => x switch { SchoolProgressStatusReason.PendingChecks => "PENDING_CHECKS", SchoolProgressStatusReason.AwaitingSignature => "AWAITING_SIGNATURE", SchoolProgressStatusReason.PeriodNotOpen => "PERIOD_NOT_OPEN", SchoolProgressStatusReason.PeriodEndedIncomplete => "PERIOD_ENDED_INCOMPLETE", _ => throw Invalid() }).ToArray(),
            StageTimestamp.Format(value.SnapshotTime), "WITHIN_CONFIGURED_LIMIT", ["GetSchoolVerification"]);
    }
    private static InvalidOperationException Invalid() => new("Invalid successful school progress projection.");
}

public sealed record ListSchoolVerificationsResponse(IReadOnlyList<SchoolVerificationResource> SchoolVerifications, string NextPageToken);
