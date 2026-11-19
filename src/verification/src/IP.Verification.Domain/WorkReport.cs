namespace IP.Verification.Domain;

public sealed record StageState(VerificationStage Stage, DateTimeOffset Open, DateTimeOffset Close);
public enum StageDecision { Created, AlreadyExists, InvalidWindow }
public sealed record ReportState(string Id, string Version, DateTimeOffset? ClosedAt);
public enum ReportCloseDecision { Closed, VersionConflict, AlreadyClosed }
public sealed record ReportCloseResult(ReportCloseDecision Decision, ReportState? Report = null);

internal sealed class WorkReport
{
    private ReportState state;
    internal WorkReport(ReportState state)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(state.Id);
        ArgumentException.ThrowIfNullOrWhiteSpace(state.Version);
        this.state = state;
    }
    internal ReportCloseResult Close(string version, DateTimeOffset now)
    {
        if (state.Version != version) return new(ReportCloseDecision.VersionConflict);
        if (state.ClosedAt is not null) return new(ReportCloseDecision.AlreadyClosed);
        state = state with { ClosedAt = now };
        return new(ReportCloseDecision.Closed, state);
    }
}
