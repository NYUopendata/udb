using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

public enum PeriodWriteStatus { Allowed, ConfigurationMissing, NotOpen, PeriodClosed, ReportClosed }
public sealed record FixedPeriod(DateTimeOffset OpenTime, DateTimeOffset CloseTime);
public static class PeriodWritePolicy
{
    // Times are instants supplied by trusted configuration; the close instant is excluded.
    public static PeriodWriteStatus Evaluate(FixedPeriod? period, bool reportClosed, DateTimeOffset now)
    {
        if (period is null || period.OpenTime >= period.CloseTime) return PeriodWriteStatus.ConfigurationMissing;
        if (reportClosed) return PeriodWriteStatus.ReportClosed;
        if (now < period.OpenTime) return PeriodWriteStatus.NotOpen;
        return now >= period.CloseTime ? PeriodWriteStatus.PeriodClosed : PeriodWriteStatus.Allowed;
    }
}

// Persistence contracts, not HTTP commands. The caller must authorize the management capability.
public sealed record ReportConfigSnapshot(string Name, string ReportId, string Stage, string State,
    string ETag, DateTimeOffset? ClosedAt, int? DisplayOrder = null, DateTimeOffset? CreateTime = null, DateTimeOffset? UpdateTime = null);
public sealed record CloseReportConfig(string Name, string ETag, string Reason, Guid? RequestId);
public sealed record ClosedReportConfig(ReportConfigSnapshot Config, VerificationActor Actor, string Reason);
public enum ConfigCloseStatus { Committed, Replayed, NotFound, VersionConflict, AlreadyClosed, RequestIdReused }
public sealed record ConfigCloseResult(ConfigCloseStatus Status, ClosedReportConfig? Response = null);
public interface IReportConfigRepository
{
    Task<ReportConfigSnapshot?> ReadAsync(string name, CancellationToken cancellationToken = default);
    Task<ConfigCloseResult> CloseAsync(VerificationActor actor, CloseReportConfig request, CancellationToken cancellationToken = default);
}
