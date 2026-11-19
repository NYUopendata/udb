namespace IP.Verification.Application.Persistence;

public sealed record ReminderAttemptFact(Guid AttemptId, int Ordinal, string State,
    DateTimeOffset StartedAt, DateTimeOffset? FinishedAt, DateTimeOffset? AcceptedAt,
    string? ErrorCode, string? ProviderReceiptId,
    Guid? ProviderRequestId = null, string? ProviderTraceId = null);

public sealed record ReminderStatusFact(Guid ReminderId, string SchoolName, Guid RequestId,
    string ProgressETag, long RequirementRevision, string Reason, int OutstandingCheckCount,
    string IntentState, DateTimeOffset CreatedAt, string? RecipientSnapshotJson,
    string? ContentSnapshotJson, IReadOnlyList<ReminderAttemptFact> Attempts);

public interface IReminderStatusRepository
{
    Task<ReminderStatusFact?> ReadAsync(string schoolName, Guid reminderId, CancellationToken cancellationToken);
}

public sealed record ReminderListRequest(string Parent, int PageSize = 0, string PageToken = "",
    string Filter = "", string OrderBy = "");

public sealed record ReminderPosition(DateTimeOffset CreateTime, Guid ReminderId) : IComparable<ReminderPosition>
{
    public int CompareTo(ReminderPosition? other) => other is null ? 1
        : CreateTime != other.CreateTime ? CreateTime.CompareTo(other.CreateTime)
        : StringComparer.Ordinal.Compare(ReminderId.ToString("N"), other.ReminderId.ToString("N"));
    public bool IsValid() => CreateTime != default && ReminderId != Guid.Empty;
}

public sealed record ReminderListWindow(int Limit, ReminderPosition? Upper = null, ReminderPosition? After = null);
public sealed record ReminderListSnapshot(string Parent, ReminderPosition? Upper,
    IReadOnlyList<ReminderStatusFact> Reminders, bool HasMore);
public enum ReminderListReadStatus { Found, NotFound, DataUnavailable }
public sealed record ReminderListRead(ReminderListReadStatus Status, ReminderListSnapshot? Snapshot = null);
public interface IReminderListRepository
{
    Task<ReminderListRead> ReadAsync(string parent, ReminderListWindow window, CancellationToken cancellationToken);
}
