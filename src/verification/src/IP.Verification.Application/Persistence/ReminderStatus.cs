namespace IP.Verification.Application.Persistence;

public sealed record ReminderAttemptFact(Guid AttemptId, int Ordinal, string State,
    DateTimeOffset StartedAt, DateTimeOffset? FinishedAt, DateTimeOffset? AcceptedAt,
    string? ErrorCode, string? ProviderReceiptId);

public sealed record ReminderStatusFact(Guid ReminderId, string SchoolName, Guid RequestId,
    string ProgressETag, long RequirementRevision, string Reason, int OutstandingCheckCount,
    string IntentState, DateTimeOffset CreatedAt, string? RecipientSnapshotJson,
    string? ContentSnapshotJson, IReadOnlyList<ReminderAttemptFact> Attempts);

public interface IReminderStatusRepository
{
    Task<ReminderStatusFact?> ReadAsync(string schoolName, Guid reminderId, CancellationToken cancellationToken);
}
