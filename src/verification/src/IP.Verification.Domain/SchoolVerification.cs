namespace IP.Verification.Domain;

internal sealed class SchoolVerification
{
    private readonly string id;
    private int? expectedCheckCount;
    private long? applicabilityRevision;
    private readonly bool completeHistory;
    private readonly Dictionary<string, ReportCheck> checks = new(StringComparer.Ordinal);
    private readonly SignatureRequirement signature;
    private SignatureGroup? signatureGroup;
    internal SchoolVerification(SchoolState state)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(state.Id);
        ArgumentNullException.ThrowIfNull(state.Checks);
        if (state.ExpectedCheckCount is < 0) throw new ArgumentOutOfRangeException(nameof(state));
        expectedCheckCount = state.ExpectedCheckCount;
        applicabilityRevision = state.ApplicabilityRevision;
        completeHistory = state.CompleteHistory;
        id = state.Id;
        signature = new(state.RequirementRevision, state.HasSignatureHistory, state.SubmittedRequirementRevision);
        if (state.SignatureGroup is { } group)
        {
            if (!state.HasSignatureHistory || group.RequirementRevision > state.RequirementRevision)
                throw new ArgumentException("Signature group is inconsistent with school history.");
            signatureGroup = new(group);
            if (signatureGroup.HasDeleted && state.SubmittedRequirementRevision is not null)
                throw new ArgumentException("Deleted group cannot be submitted.");
        }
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
    internal ApplicabilityResult ChangeApplicability(IReadOnlyList<DesiredReport> desired, WorkWindow window, DateTimeOffset now)
    {
        if (!completeHistory || applicabilityRevision is null or <= 0 || expectedCheckCount is null
            || expectedCheckCount != checks.Values.Count(IsApplicable)) return new(ApplicabilityDecision.IncompleteScope);
        var time = window.At(now);
        if (time == CheckDecision.NotOpen) return new(ApplicabilityDecision.NotOpen);
        if (time == CheckDecision.Closed) return new(ApplicabilityDecision.Closed);
        var byReport = new Dictionary<string, ReportCheck>(StringComparer.Ordinal);
        foreach (var check in checks.Values)
            if (string.IsNullOrWhiteSpace(check.Snapshot.ReportId) || !byReport.TryAdd(check.Snapshot.ReportId, check))
                return new(ApplicabilityDecision.IncompleteScope);
        var requested = new Dictionary<string, DesiredReport>(StringComparer.Ordinal);
        foreach (var report in desired)
            if (string.IsNullOrWhiteSpace(report.ReportId) || string.IsNullOrWhiteSpace(report.DataRevision)
                || !requested.TryAdd(report.ReportId, report)) return new(ApplicabilityDecision.InvalidRequest);
        var delta = new ReportMembership().Evaluate(byReport.Values.Where(IsApplicable).Select(ReportId).ToArray(),
            byReport.Keys.ToArray(), requested.Keys.ToArray());
        foreach (var report in delta.RetainedReportIds)
            if (byReport[report].Snapshot.DataRevision != requested[report].DataRevision)
                return new(ApplicabilityDecision.DataRevisionConflict);
        if (!delta.Changed) return new(ApplicabilityDecision.Unchanged, delta);
        if (!signature.CanAdvance || applicabilityRevision == long.MaxValue) return new(ApplicabilityDecision.RevisionExhausted);
        foreach (var report in delta.NewPendingReportIds)
            if (checks.ContainsKey(report)) return new(ApplicabilityDecision.IncompleteScope);
        foreach (var report in delta.RemovedReportIds) byReport[report].SetApplicability(false);
        foreach (var report in delta.ReintroducedPendingReportIds)
            byReport[report].SetApplicability(true, requested[report].DataRevision);
        foreach (var report in delta.NewPendingReportIds)
            checks.Add(report, new(new(report, null, requested[report].DataRevision, 0, null, false, false, report)));
        expectedCheckCount = delta.ExpectedReportCount;
        applicabilityRevision++;
        signature.Invalidate();
        return new(ApplicabilityDecision.Changed, delta, signature.RequiresFreshEvidence);
    }
    private string ReportId(ReportCheck check) => check.Snapshot.ReportId!;
    internal void CloseReport(string report)
    {
        foreach (var check in checks.Values)
            if (check.Snapshot.ReportId == report) check.CloseReport();
    }
    internal SignatureDecision PrepareSignature()
    {
        if (expectedCheckCount is null || expectedCheckCount != checks.Values.Count(IsApplicable)) return SignatureDecision.IncompleteScope;
        if (expectedCheckCount == 0) return SignatureDecision.NotApplicable;
        return checks.Values.Where(IsApplicable).All(IsCompleted) ? SignatureDecision.Ready : SignatureDecision.ChecksIncomplete;
    }
    private bool IsApplicable(ReportCheck check) => check.Snapshot.Applicable;
    private bool IsCompleted(ReportCheck check) => check.Snapshot.Completed;
    internal bool MatchesRequirement(long revision) => signature.Revision == revision;
    internal void AcceptSignature(SignatureGroup? group)
    {
        signature.Accept();
        signatureGroup = group;
    }
    internal SignatureDeletionDecision DeleteSignatureAttachment(Guid submission, Guid attachment)
    {
        if (signatureGroup is null || signatureGroup.RequirementRevision != signature.Revision)
            return SignatureDeletionDecision.NotCurrent;
        var result = signatureGroup.Delete(submission, attachment);
        if (result == SignatureDeletionDecision.Deleted) signature.InvalidateEvidence();
        return result;
    }
    internal SchoolState Snapshot() => new(id, signature.Revision, signature.HasHistory,
        Array.AsReadOnly(checks.Values.Select(CheckSnapshot).ToArray()), expectedCheckCount, signature.SubmittedRevision, applicabilityRevision, completeHistory, signatureGroup?.Snapshot());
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
    internal void InvalidateEvidence()
    {
        RequiresFreshEvidence = HasHistory;
        SubmittedRevision = null;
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
        if (state.Version is null ? state.ResponseRevision != 0 || state.Completed || state.CurrentResponseRevision is not null
            : string.IsNullOrWhiteSpace(state.Version)) throw new ArgumentException("Invalid check persistence version.");
        ArgumentException.ThrowIfNullOrWhiteSpace(state.DataRevision);
        if (state.ResponseRevision < 0 || (state.CurrentResponseRevision is { } current && (current <= 0 || current != state.ResponseRevision))
            || (state.Completed && state.CurrentResponseRevision is null))
            throw new ArgumentException("Invalid check state.");
        Snapshot = state;
    }
    internal CheckDecision CanChange(CheckAction action, string version, string? data, WorkWindow window, DateTimeOffset now)
    {
        if (changed || Snapshot.Version is null || Snapshot.Version != version) return CheckDecision.VersionConflict;
        if (action == CheckAction.Respond && Snapshot.DataRevision != data) return CheckDecision.DataRevisionConflict;
        var time = window.At(now);
        if (time != CheckDecision.Applied) return time;
        if (!Snapshot.Applicable) return CheckDecision.ReportClosed;
        if (Snapshot.ReportClosed) return CheckDecision.ReportClosed;
        if (action == CheckAction.Withdraw && !Snapshot.Completed) return CheckDecision.NotCompleted;
        return CheckDecision.Applied;
    }
    internal void SetApplicability(bool applicable, string? dataRevision = null)
    {
        Snapshot = dataRevision is null ? Snapshot with { Applicable = applicable }
            : Snapshot with { Applicable = applicable, DataRevision = dataRevision, Completed = false, CurrentResponseRevision = null };
        changed = true;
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
