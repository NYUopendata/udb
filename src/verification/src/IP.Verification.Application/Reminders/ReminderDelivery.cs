namespace IP.Verification.Application.Reminders;

public enum ReminderDeliveryState { Queued, Skipped, Dispatching, Accepted, Failed, Unknown }

// One dispatch attempt. Persistence, recipients, rate limits and retry authorization are separate concerns.
public sealed record ReminderDelivery
{
    private ReminderDelivery(ReminderDeliveryState state, string? attemptId = null,
        DateTimeOffset? startedAt = null, DateTimeOffset? finishedAt = null,
        DateTimeOffset? acceptedAt = null, string? errorCode = null)
        => (State, AttemptId, StartedAt, FinishedAt, AcceptedAt, ErrorCode)
            = (state, attemptId, startedAt, finishedAt, acceptedAt, errorCode);

    public ReminderDeliveryState State { get; }
    public string? AttemptId { get; }
    public DateTimeOffset? StartedAt { get; }
    public DateTimeOffset? FinishedAt { get; }
    public DateTimeOffset? AcceptedAt { get; }
    public string? ErrorCode { get; }

    public static ReminderDelivery Queued => new(ReminderDeliveryState.Queued);
    public static ReminderDelivery Skipped => new(ReminderDeliveryState.Skipped);

    public ReminderDelivery StartAttempt(string attemptId, DateTimeOffset startedAt)
    {
        if (State != ReminderDeliveryState.Queued) throw new InvalidOperationException("Only a queued reminder may start an attempt.");
        if (string.IsNullOrWhiteSpace(attemptId)) throw new ArgumentException("An attempt ID is required.", nameof(attemptId));
        return new(ReminderDeliveryState.Dispatching, attemptId, startedAt);
    }

    public ReminderDelivery RecordAccepted(DateTimeOffset acceptedAt)
    {
        RequireDispatchingAndTime(acceptedAt);
        return new(ReminderDeliveryState.Accepted, AttemptId, StartedAt, acceptedAt, acceptedAt);
    }

    public ReminderDelivery RecordFailed(string errorCode, DateTimeOffset finishedAt)
    {
        RequireDispatchingAndTime(finishedAt);
        if (string.IsNullOrWhiteSpace(errorCode)) throw new ArgumentException("A failure code is required.", nameof(errorCode));
        return new(ReminderDeliveryState.Failed, AttemptId, StartedAt, finishedAt, errorCode: errorCode);
    }

    public ReminderDelivery RecordUnknown(string errorCode, DateTimeOffset finishedAt)
    {
        RequireDispatchingAndTime(finishedAt);
        if (string.IsNullOrWhiteSpace(errorCode)) throw new ArgumentException("An uncertainty code is required.", nameof(errorCode));
        return new(ReminderDeliveryState.Unknown, AttemptId, StartedAt, finishedAt, errorCode: errorCode);
    }

    private void RequireDispatchingAndTime(DateTimeOffset completedAt)
    {
        if (State != ReminderDeliveryState.Dispatching || StartedAt is null || completedAt < StartedAt)
            throw new InvalidOperationException("Only an active attempt can record a result at or after its start.");
    }
}
