using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

public sealed record CreateReminderRequest(string SchoolName, Guid RequestId);
public sealed record ReminderRequestReceipt(Guid ReminderId, string SchoolName, Guid RequestId,
    string ProgressETag, long RequirementRevision, string Reason, DateTimeOffset CreatedAt);
public enum ReminderJournalStatus { Committed, Replayed, RequestIdReused, VersionConflict, NotFound, DataUnavailable }
public sealed record ReminderJournalResult(ReminderJournalStatus Status, ReminderRequestReceipt? Resource = null);

public interface IReminderRequestJournal
{
    // Caller must hold an exact-school CreateReminder grant. Lookup is scoped to the original actor and school.
    Task<ReminderRequestReceipt?> FindReplayAsync(VerificationActor actor, CreateReminderRequest request,
        CancellationToken cancellationToken);
    // The read snapshot was already authorized and projected; the writer rechecks its complete ETag under SQL locks.
    Task<ReminderJournalResult> RecordSkippedAsync(VerificationActor actor, CreateReminderRequest request,
        SchoolProgressReadSnapshot snapshot, CancellationToken cancellationToken);
}
