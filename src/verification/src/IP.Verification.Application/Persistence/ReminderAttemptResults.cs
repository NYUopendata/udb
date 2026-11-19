using IP.Verification.Application.Reminders;

namespace IP.Verification.Application.Persistence;

public enum ReminderAttemptRecordStatus { Recorded, AlreadyTerminal, NotFound, InvalidState }

public interface IReminderAttemptResultJournal
{
    // Finalizes an existing attempt only. It cannot create an intent, start a send, or retry.
    Task<ReminderAttemptRecordStatus> RecordAsync(Guid reminderId, Guid attemptId,
        NotificationV2SubmissionResult result, DateTimeOffset observedAt,
        CancellationToken cancellationToken = default);
}
