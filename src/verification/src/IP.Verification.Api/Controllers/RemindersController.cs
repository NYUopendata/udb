using System.Text.Json;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Reminders;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class RemindersController(ReminderRuntime runtime) : ControllerBase
{
    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/reminders/{reminder}")]
    [VerificationAccess(VerificationOperation.ReadReminder)]
    public async Task<IActionResult> Get(string period, string school, string reminder, CancellationToken cancellationToken)
    {
        if (Request.Query.Count != 0) return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.Reads is null) return StatusCode(503, ApiErrors.ReminderReadUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>()
            ?? throw new InvalidOperationException("Missing verified actor.");
        var name = $"verificationPeriods/{period}/schoolVerifications/{school}/reminders/{reminder}";
        var result = await runtime.Reads.GetAsync(actor, name, cancellationToken);
        return result.Outcome switch
        {
            ReminderStatusReadOutcome.Success => Ok(ReminderResource.From(result.Resource!)),
            ReminderStatusReadOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            ReminderStatusReadOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            ReminderStatusReadOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            ReminderStatusReadOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            ReminderStatusReadOutcome.DataUnavailable => StatusCode(503, ApiErrors.ReminderDataUnavailable()),
            ReminderStatusReadOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            _ => throw new InvalidOperationException("Unknown reminder read result.")
        };
    }
}

public sealed record ReminderAttemptResource(string AttemptId, int AttemptOrdinal, string State,
    string StartedTime, string? FinishedTime, string? AcceptedTime, string? ErrorCode, string? ProviderReceiptId);

public sealed record ReminderResource(string Name, string RequestId, string ProgressEtag,
    string RequirementRevision, string Reason, int OutstandingCheckCount, string State,
    string CreateTime, JsonElement? RecipientSnapshot, JsonElement? ContentSnapshot,
    IReadOnlyList<ReminderAttemptResource> Attempts)
{
    public static ReminderResource From(ReminderStatusView view) => new(view.Name, view.RequestId.ToString("D"),
        view.ProgressETag, view.RequirementRevision.ToString(System.Globalization.CultureInfo.InvariantCulture),
        view.Reason, view.OutstandingCheckCount, view.Status, StageTimestamp.Format(view.CreatedAt),
        Snapshot(view.RecipientSnapshotJson), Snapshot(view.ContentSnapshotJson),
        view.Attempts.Select(x => new ReminderAttemptResource(x.AttemptId.ToString("D"), x.Ordinal, x.State,
            StageTimestamp.Format(x.StartedAt), x.FinishedAt is { } finished ? StageTimestamp.Format(finished) : null,
            x.AcceptedAt is { } accepted ? StageTimestamp.Format(accepted) : null, x.ErrorCode,
            x.ProviderReceiptId)).ToArray());

    private static JsonElement? Snapshot(string? json)
    {
        if (json is null) return null;
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
