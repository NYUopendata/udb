using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Application.Reminders;

public enum ReminderCreateOutcome
{
    Skipped, PendingPolicy, InvalidRequest, Denied, AccessUnavailable,
    NotFound, DataUnavailable, VersionConflict, RequestIdReused, PersistenceUnavailable
}

public sealed record ReminderCreateResult(ReminderCreateOutcome Outcome,
    ReminderRequestReceipt? Resource = null, bool Replayed = false);

// The pending-work path is deliberately closed until recipient and retry policy is approved.
public sealed class ReminderCreateService(ResourceAuthorizer authorizer, ISchoolProgressReadRepository progress,
    IReminderRequestJournal journal, SchoolProgressReadPolicy policy, TimeProvider clock)
{
    public async Task<ReminderCreateResult> CreateAsync(VerificationActor actor, CreateReminderRequest? request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (actor is null || actor.Issuer is null || actor.Issuer.Length > 128
            || request is null || !VerificationTarget.TryParse(request.SchoolName, out var target)
            || target!.Kind != VerificationTargetKind.SchoolVerification || !ValidRequestId(request.RequestId))
            return new(ReminderCreateOutcome.InvalidRequest);
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.CreateReminder, target, cancellationToken);
        if (access.Status != AccessStatus.Allowed) return AccessFailure(access.Status);
        try
        {
            var replay = await journal.FindReplayAsync(access.Actor!, request, cancellationToken);
            if (replay is not null)
                return replay.SchoolName != target.Name || replay.RequestId != request.RequestId
                    ? new(ReminderCreateOutcome.DataUnavailable)
                    : replay.Reason == "SKIPPED" ? new(ReminderCreateOutcome.Skipped, replay, true)
                    : new(ReminderCreateOutcome.RequestIdReused);

            var snapshot = await progress.ReadAsync(target.Name, cancellationToken);
            if (snapshot is null) return new(ReminderCreateOutcome.NotFound);
            var read = SchoolProgressReadService.Project(target, snapshot, policy, clock);
            var plan = ReminderPlanning.Evaluate(read);
            if (plan.Outcome == ReminderPlanningOutcome.Unavailable) return new(ReminderCreateOutcome.DataUnavailable);
            if (plan.Outcome != ReminderPlanningOutcome.Skipped) return new(ReminderCreateOutcome.PendingPolicy);

            // A slow progress read may outlive the caller's current grant.
            access = await authorizer.AuthorizeAsync(actor, VerificationOperation.CreateReminder, target, cancellationToken);
            if (access.Status != AccessStatus.Allowed) return AccessFailure(access.Status);
            var recorded = await journal.RecordSkippedAsync(access.Actor!, request, snapshot, cancellationToken);
            return recorded.Status switch
            {
                ReminderJournalStatus.Committed or ReminderJournalStatus.Replayed => new(ReminderCreateOutcome.Skipped,
                    recorded.Resource ?? throw new InvalidOperationException("Reminder receipt is missing."),
                    recorded.Status == ReminderJournalStatus.Replayed),
                ReminderJournalStatus.RequestIdReused => new(ReminderCreateOutcome.RequestIdReused),
                ReminderJournalStatus.VersionConflict => new(ReminderCreateOutcome.VersionConflict),
                ReminderJournalStatus.NotFound => new(ReminderCreateOutcome.NotFound),
                ReminderJournalStatus.DataUnavailable => new(ReminderCreateOutcome.DataUnavailable),
                _ => throw new InvalidOperationException("Unknown reminder journal result.")
            };
        }
        catch (VerificationPersistenceUnavailableException) { return new(ReminderCreateOutcome.PersistenceUnavailable); }
    }

    private static bool ValidRequestId(Guid id)
    { var text = id.ToString("D"); return text[14] == '4' && "89ab".Contains(text[19]); }
    private static ReminderCreateResult AccessFailure(AccessStatus status)
        => new(status == AccessStatus.Unavailable ? ReminderCreateOutcome.AccessUnavailable : ReminderCreateOutcome.Denied);
}
