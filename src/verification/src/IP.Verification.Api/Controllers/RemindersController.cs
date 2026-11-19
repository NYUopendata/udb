using System.Text.Json;
using System.Globalization;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Reminders;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class RemindersController(ReminderRuntime runtime) : ControllerBase
{
    [HttpPost("/v1/verificationPeriods/{period}/schoolVerifications/{school}/reminders")]
    [VerificationAccess(VerificationOperation.CreateReminder)]
    public async Task<IActionResult> Create(string period, string school, [FromBody] JsonElement body,
        CancellationToken cancellationToken)
    {
        if (Request.Query.Keys.Any(key => key != "requestId") || !Single("requestId", out var text)
            || text is null || text.Length != 36 || !Guid.TryParseExact(text, "D", out var requestId)
            || body.ValueKind != JsonValueKind.Object || body.EnumerateObject().Any())
            return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.Creates is null) return StatusCode(503, ApiErrors.ReminderCreateUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>()
            ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await runtime.Creates.CreateAsync(actor,
            new($"verificationPeriods/{period}/schoolVerifications/{school}", requestId), cancellationToken);
        return result.Outcome switch
        {
            ReminderCreateOutcome.Skipped => Ok(ReminderResource.From(result.Resource!)),
            ReminderCreateOutcome.PendingPolicy => StatusCode(503, ApiErrors.ReminderPolicyPending()),
            ReminderCreateOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            ReminderCreateOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            ReminderCreateOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            ReminderCreateOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            ReminderCreateOutcome.DataUnavailable => StatusCode(503, ApiErrors.SchoolProgressDataUnavailable()),
            ReminderCreateOutcome.VersionConflict => StatusCode(409, ApiErrors.VersionConflict()),
            ReminderCreateOutcome.RequestIdReused => BadRequest(ApiErrors.RequestIdReused()),
            ReminderCreateOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            _ => throw new InvalidOperationException("Unknown reminder create result.")
        };
    }

    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/reminders")]
    [VerificationAccess(VerificationOperation.ReadReminder)]
    public async Task<IActionResult> List(string period, string school, CancellationToken cancellationToken)
    {
        if (Request.Query.Keys.Any(key => key is not ("pageSize" or "pageToken" or "filter" or "orderBy"))
            || !Single("pageSize", out var sizeText) || !Single("pageToken", out var token)
            || !Single("filter", out var filter) || !Single("orderBy", out var order))
            return BadRequest(ApiErrors.InvalidRequest());
        var size = 0;
        if (sizeText is not null && !int.TryParse(sizeText, NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out size)) return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.Lists is null) return StatusCode(503, ApiErrors.ReminderReadUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>()
            ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await runtime.Lists.ListAsync(actor, new ReminderListRequest(
            $"verificationPeriods/{period}/schoolVerifications/{school}", size,
            token ?? "", filter ?? "", order ?? ""), cancellationToken);
        return result.Outcome switch
        {
            ReminderListOutcome.Success => Ok(new ReminderListResponse(
                result.Reminders.Select(ReminderResource.From).ToArray(), result.NextPageToken)),
            ReminderListOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            ReminderListOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            ReminderListOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            ReminderListOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            ReminderListOutcome.DataUnavailable => StatusCode(503, ApiErrors.ReminderDataUnavailable()),
            ReminderListOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            _ => throw new InvalidOperationException("Unknown reminder list result.")
        };
    }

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

    private bool Single(string key, out string? value)
    {
        value = null;
        if (!Request.Query.TryGetValue(key, out var values)) return true;
        if (values.Count != 1) return false;
        value = values[0] ?? "";
        return true;
    }
}

public sealed record ReminderListResponse(IReadOnlyList<ReminderResource> Reminders, string NextPageToken);

public sealed record ReminderAttemptResource(string AttemptId, int AttemptOrdinal, string State,
    string StartedTime, string? FinishedTime, string? AcceptedTime, string? ErrorCode,
    string? ProviderReceiptId, string? ProviderRequestId, string? ProviderTraceId);

public sealed record ReminderResource(string Name, string RequestId, string ProgressEtag,
    string RequirementRevision, string Reason, int OutstandingCheckCount, string State,
    string CreateTime, JsonElement? RecipientSnapshot, JsonElement? ContentSnapshot,
    IReadOnlyList<ReminderAttemptResource> Attempts)
{
    public static ReminderResource From(ReminderRequestReceipt receipt) => new(
        receipt.SchoolName + "/reminders/" + receipt.ReminderId.ToString("N"),
        receipt.RequestId.ToString("D"), receipt.ProgressETag,
        receipt.RequirementRevision.ToString(CultureInfo.InvariantCulture), receipt.Reason, 0,
        "SKIPPED", StageTimestamp.Format(receipt.CreatedAt), null, null, []);

    public static ReminderResource From(ReminderStatusView view) => new(view.Name, view.RequestId.ToString("D"),
        view.ProgressETag, view.RequirementRevision.ToString(System.Globalization.CultureInfo.InvariantCulture),
        view.Reason, view.OutstandingCheckCount, view.Status, StageTimestamp.Format(view.CreatedAt),
        Snapshot(view.RecipientSnapshotJson), Snapshot(view.ContentSnapshotJson),
        view.Attempts.Select(x => new ReminderAttemptResource(x.AttemptId.ToString("D"), x.Ordinal, x.State,
            StageTimestamp.Format(x.StartedAt), x.FinishedAt is { } finished ? StageTimestamp.Format(finished) : null,
            x.AcceptedAt is { } accepted ? StageTimestamp.Format(accepted) : null, x.ErrorCode,
            x.ProviderReceiptId, x.ProviderRequestId?.ToString("D"), x.ProviderTraceId)).ToArray());

    private static JsonElement? Snapshot(string? json)
    {
        if (json is null) return null;
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
