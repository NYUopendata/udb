namespace IP.Verification.Domain;

internal sealed class SchoolVerification
{
    private readonly string id;
    private readonly int? expectedCheckCount;
    private readonly Dictionary<string, ReportCheck> checks = new(StringComparer.Ordinal);
    private readonly SignatureRequirement signature;
    internal SchoolVerification(SchoolState state)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(state.Id);
        ArgumentNullException.ThrowIfNull(state.Checks);
        if (state.ExpectedCheckCount is < 0) throw new ArgumentOutOfRangeException(nameof(state));
        expectedCheckCount = state.ExpectedCheckCount;
        id = state.Id;
        signature = new(state.RequirementRevision, state.HasSignatureHistory, state.SubmittedRequirementRevision);
        foreach (var check in state.Checks)
            if (!checks.TryAdd(check.Id, new ReportCheck(check))) throw new ArgumentException("Duplicate loaded check.");
    }
    internal CheckResult Change(CheckAction action, string checkId, string version, string? data, string? comment, WorkWindow window, DateTimeOffset now)
    {
        if (!checks.TryGetValue(checkId, out var check)) throw new InvalidOperationException("Check is outside loaded scope.");
        var decision = check.CanChange(action, version, data, window, now);
        if (decision != CheckDecision.Applied) return new(decision);
        if (!signature.CanAdvance || !check.CanAdvance(action)) return new(CheckDecision.RevisionExhausted);
        check.Apply(action);
        signature.Invalidate();
        return new(CheckDecision.Applied, new(check.Snapshot, signature.Revision, signature.RequiresFreshEvidence, comment));
    }
    internal void CloseReport(string report)
    {
        foreach (var check in checks.Values)
            if (check.Snapshot.ReportId == report) check.CloseReport();
    }
    internal SignatureDecision PrepareSignature()
    {
        if (expectedCheckCount is null || expectedCheckCount != checks.Count) return SignatureDecision.IncompleteScope;
        if (checks.Count == 0) return SignatureDecision.NotApplicable;
        return checks.Values.All(IsCompleted) ? SignatureDecision.Ready : SignatureDecision.ChecksIncomplete;
    }
    private bool IsCompleted(ReportCheck check) => check.Snapshot.Completed;
    internal bool MatchesRequirement(long revision) => signature.Revision == revision;
    internal void AcceptSignature() => signature.Accept();
    internal SchoolState Snapshot() => new(id, signature.Revision, signature.HasHistory,
        Array.AsReadOnly(checks.Values.Select(CheckSnapshot).ToArray()), expectedCheckCount, signature.SubmittedRevision);
    private CheckState CheckSnapshot(ReportCheck check) => check.Snapshot;
}

internal sealed class SignatureRequirement
{
    internal long Revision { get; private set; }
    internal bool HasHistory { get; private set; }
    internal long? SubmittedRevision { get; private set; }
    internal bool RequiresFreshEvidence { get; private set; }
    internal bool CanAdvance => Revision < long.MaxValue;
    internal SignatureRequirement(long revision, bool hasHistory, long? submittedRevision)
    {
        if (revision <= 0) throw new ArgumentOutOfRangeException(nameof(revision));
        if (submittedRevision is { } submitted && (submitted <= 0 || submitted > revision || !hasHistory))
            throw new ArgumentException("Invalid signature requirement history.");
        Revision = revision;
        HasHistory = hasHistory;
        SubmittedRevision = submittedRevision;
    }
    internal void Accept()
    {
        SubmittedRevision = Revision;
        HasHistory = true;
        RequiresFreshEvidence = false;
    }
    internal void Invalidate()
    {
        Revision = checked(Revision + 1);
        RequiresFreshEvidence = HasHistory;
        SubmittedRevision = null;
    }
}

internal sealed class WorkWindow
{
    private readonly DateTimeOffset open;
    private readonly DateTimeOffset close;
    internal WorkWindow(DateTimeOffset open, DateTimeOffset close)
    {
        if (open >= close) throw new ArgumentException("Invalid work window.");
        this.open = open; this.close = close;
    }
    internal StageState Snapshot(VerificationStage stage) => new(stage, open, close);
    internal CheckDecision At(DateTimeOffset now) => now < open ? CheckDecision.NotOpen
        : now >= close ? CheckDecision.Closed : CheckDecision.Applied;
}

internal sealed class ReportCheck
{
    internal CheckState Snapshot { get; private set; }
    private bool changed;
    internal ReportCheck(CheckState state)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(state.Id);
        ArgumentException.ThrowIfNullOrWhiteSpace(state.Version);
        ArgumentException.ThrowIfNullOrWhiteSpace(state.DataRevision);
        if (state.ResponseRevision < 0 || (state.CurrentResponseRevision is { } current && (current <= 0 || current != state.ResponseRevision))
            || (state.Completed && state.CurrentResponseRevision is null))
            throw new ArgumentException("Invalid check state.");
        Snapshot = state;
    }
    internal CheckDecision CanChange(CheckAction action, string version, string? data, WorkWindow window, DateTimeOffset now)
    {
        if (changed || Snapshot.Version != version) return CheckDecision.VersionConflict;
        if (action == CheckAction.Respond && Snapshot.DataRevision != data) return CheckDecision.DataRevisionConflict;
        var time = window.At(now);
        if (time != CheckDecision.Applied) return time;
        if (Snapshot.ReportClosed) return CheckDecision.ReportClosed;
        if (action == CheckAction.Withdraw && !Snapshot.Completed) return CheckDecision.NotCompleted;
        return CheckDecision.Applied;
    }
    internal void CloseReport() => Snapshot = Snapshot with { ReportClosed = true };
    internal bool CanAdvance(CheckAction action) => action != CheckAction.Respond || Snapshot.ResponseRevision < long.MaxValue;
    internal void Apply(CheckAction action)
    {
        var respond = action == CheckAction.Respond;
        var revision = respond ? checked(Snapshot.ResponseRevision + 1) : Snapshot.ResponseRevision;
        Snapshot = Snapshot with { ResponseRevision = revision, CurrentResponseRevision = respond ? revision : null, Completed = respond };
        changed = true;
    }
}
