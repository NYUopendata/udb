using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using System.Text.Json;

namespace IP.Verification.Application.Reminders;

public enum ReminderStatusReadOutcome
{
    Success, InvalidRequest, Denied, AccessUnavailable, NotFound, DataUnavailable, PersistenceUnavailable
}

public sealed record ReminderStatusView(string Name, Guid RequestId, string ProgressETag,
    long RequirementRevision, string Reason, int OutstandingCheckCount, string Status,
    DateTimeOffset CreatedAt, string? RecipientSnapshotJson, string? ContentSnapshotJson,
    IReadOnlyList<ReminderAttemptFact> Attempts);

public sealed record ReminderStatusReadResult(ReminderStatusReadOutcome Outcome, ReminderStatusView? Resource = null);

public sealed class ReminderStatusReadService(ResourceAuthorizer authorizer, IReminderStatusRepository repository)
{
    public async Task<ReminderStatusReadResult> GetAsync(VerificationActor actor, string? name,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var parsed = ParseName(name);
        if (parsed is null) return new(ReminderStatusReadOutcome.InvalidRequest);
        var (school, id) = parsed.Value;
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadReminder, school!, cancellationToken);
        if (access.Status != AccessStatus.Allowed) return AccessFailure(access.Status);
        ReminderStatusFact? fact;
        try { fact = await repository.ReadAsync(school!.Name, id, cancellationToken); }
        catch (VerificationPersistenceUnavailableException) { return new(ReminderStatusReadOutcome.PersistenceUnavailable); }
        access = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadReminder, school!, cancellationToken);
        if (access.Status != AccessStatus.Allowed) return AccessFailure(access.Status);
        if (fact is null) return new(ReminderStatusReadOutcome.NotFound);
        return Project(school!.Name, id, fact);
    }

    internal static ReminderStatusReadResult Project(string schoolName, Guid id, ReminderStatusFact fact)
    {
        if (fact.ReminderId != id || fact.SchoolName != schoolName || fact.RequestId == Guid.Empty
            || string.IsNullOrWhiteSpace(fact.ProgressETag) || fact.RequirementRevision <= 0
            || fact.Attempts is null || fact.CreatedAt == default)
            return new(ReminderStatusReadOutcome.DataUnavailable);

        string status;
        if (fact.IntentState == "SKIPPED" && fact.Reason == "SKIPPED"
            && fact.OutstandingCheckCount == 0 && fact.Attempts.Count == 0
            && fact.RecipientSnapshotJson is null && fact.ContentSnapshotJson is null)
            status = "SKIPPED";
        else if (fact.IntentState == "QUEUED" && fact.Reason is "OUTSTANDING_CHECKS" or "AWAITING_SIGNATURE"
            && (fact.Reason == "OUTSTANDING_CHECKS" ? fact.OutstandingCheckCount > 0 : fact.OutstandingCheckCount == 0)
            && ValidSnapshot(fact.RecipientSnapshotJson) && ValidSnapshot(fact.ContentSnapshotJson))
        {
            status = "QUEUED";
            for (var i = 0; i < fact.Attempts.Count; i++)
            {
                var attempt = fact.Attempts[i];
                if (attempt.Ordinal != i + 1 || attempt.AttemptId == Guid.Empty
                    || attempt.StartedAt < fact.CreatedAt || attempt.State is not ("DISPATCHING" or "ACCEPTED" or "FAILED" or "UNKNOWN")
                    || attempt.ProviderRequestId == Guid.Empty
                    || attempt.ProviderReceiptId is { Length: > 320 }
                    || attempt.ProviderTraceId is { Length: > 200 }
                    || i < fact.Attempts.Count - 1 && attempt.State is ("DISPATCHING" or "ACCEPTED")
                    || attempt.State == "DISPATCHING" && (attempt.FinishedAt is not null || attempt.AcceptedAt is not null || attempt.ErrorCode is not null
                        || attempt.ProviderReceiptId is not null || attempt.ProviderRequestId is not null || attempt.ProviderTraceId is not null)
                    || attempt.State == "ACCEPTED" && (attempt.AcceptedAt is null || attempt.FinishedAt is null || attempt.ErrorCode is not null
                        || attempt.AcceptedAt < attempt.StartedAt || attempt.AcceptedAt > attempt.FinishedAt)
                    || attempt.State is ("FAILED" or "UNKNOWN") && (attempt.FinishedAt is null || attempt.AcceptedAt is not null || string.IsNullOrWhiteSpace(attempt.ErrorCode))
                    || attempt.FinishedAt is { } finish && finish < attempt.StartedAt)
                    return new(ReminderStatusReadOutcome.DataUnavailable);
                status = attempt.State;
            }
        }
        else return new(ReminderStatusReadOutcome.DataUnavailable);

        return new(ReminderStatusReadOutcome.Success, new(schoolName + "/reminders/" + id.ToString("N"), fact.RequestId, fact.ProgressETag,
            fact.RequirementRevision, fact.Reason, fact.OutstandingCheckCount, status, fact.CreatedAt,
            fact.RecipientSnapshotJson, fact.ContentSnapshotJson, fact.Attempts));
    }

    private static ReminderStatusReadResult AccessFailure(AccessStatus status)
        => new(status == AccessStatus.Unavailable ? ReminderStatusReadOutcome.AccessUnavailable : ReminderStatusReadOutcome.Denied);

    private static bool ValidSnapshot(string? json)
    {
        if (json is null) return false;
        try
        {
            using var document = JsonDocument.Parse(json);
            return document.RootElement.ValueKind == JsonValueKind.Object;
        }
        catch (JsonException) { return false; }
    }

    private static (VerificationTarget School, Guid Id)? ParseName(string? name)
    {
        const string marker = "/reminders/";
        var offset = name?.LastIndexOf(marker, StringComparison.Ordinal) ?? -1;
        return offset > 0 && Guid.TryParseExact(name![(offset + marker.Length)..], "N", out var id)
            && id != Guid.Empty && name[(offset + marker.Length)..] == id.ToString("N")
            && VerificationTarget.TryParse(name[..offset], out var school)
            && school!.Kind == VerificationTargetKind.SchoolVerification ? (school, id) : null;
    }
}
