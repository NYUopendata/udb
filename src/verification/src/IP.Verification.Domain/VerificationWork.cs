namespace IP.Verification.Domain;

internal enum CheckAction { Respond, Withdraw }
public enum CheckDecision { Applied, VersionConflict, DataRevisionConflict, NotOpen, Closed, ReportClosed, NotCompleted, RevisionExhausted }
public sealed record CheckState(string Id, string? Version, string DataRevision, long ResponseRevision, long? CurrentResponseRevision, bool Completed, bool ReportClosed, string? ReportId = null, bool Applicable = true);
public sealed record SchoolState(string Id, long RequirementRevision, bool HasSignatureHistory, IReadOnlyList<CheckState> Checks, int? ExpectedCheckCount = null, long? SubmittedRequirementRevision = null, long? ApplicabilityRevision = null, bool CompleteHistory = false, SignatureGroupState? SignatureGroup = null);
public sealed record CheckChange(CheckState Check, long RequirementRevision, bool InvalidateSignature, string? Comment);
public sealed record CheckResult(CheckDecision Decision, CheckChange? Change = null);

// A period is the aggregate identity. Loaded schools/checks are explicit command scope,
// not a claim that unloaded schools are absent or completed.
public enum SignatureDecision { Ready, Submitted, NotApplicable, IncompleteScope, ChecksIncomplete, RevisionConflict, NotOpen, Closed, FilesIncomplete }
public enum VerificationStage { First, Second }

public sealed class VerificationWork
{
    private readonly Dictionary<VerificationStage, WorkWindow> windows = new();
    private readonly Dictionary<string, WorkReport> reports = new(StringComparer.Ordinal);
    private readonly VerificationStage stage;
    private readonly Dictionary<string, SchoolVerification> schools;
    public string Period { get; }

    public VerificationWork(string period, DateTimeOffset open, DateTimeOffset close, IReadOnlyList<SchoolState> schools, VerificationStage stage = VerificationStage.First)
        : this(period, [new(stage, open, close)], schools, [], stage) { }

    public VerificationWork(string period, IReadOnlyList<StageState> stages, IReadOnlyList<SchoolState> schools,
        IReadOnlyList<ReportState> reports, VerificationStage stage = VerificationStage.First)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(period);
        ArgumentNullException.ThrowIfNull(schools);
        if (!Enum.IsDefined(stage)) throw new ArgumentOutOfRangeException(nameof(stage));
        this.stage = stage;
        Period = period;
        foreach (var item in stages)
            if (!Enum.IsDefined(item.Stage) || !windows.TryAdd(item.Stage, new(item.Open, item.Close)))
                throw new ArgumentException("Invalid or duplicate stage.");
        foreach (var report in reports)
            if (!this.reports.TryAdd(report.Id, new WorkReport(report))) throw new ArgumentException("Duplicate report.");
        this.schools = new(StringComparer.Ordinal);
        foreach (var school in schools)
            if (!this.schools.TryAdd(school.Id, new SchoolVerification(school)))
                throw new ArgumentException("Duplicate loaded school.");
    }
    public CheckResult Respond(string school, string check, string version, string dataRevision, string comment, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataRevision);
        ArgumentNullException.ThrowIfNull(comment);
        return LoadedSchool(school).Change(CheckAction.Respond, check, version, dataRevision, comment, LoadedWindow(), now);
    }
    public CheckResult Withdraw(string school, string check, string version, DateTimeOffset now)
        => LoadedSchool(school).Change(CheckAction.Withdraw, check, version, null, null, LoadedWindow(), now);
    public SignatureDecision PrepareSignature(string school) => stage == VerificationStage.Second
        ? SignatureDecision.NotApplicable : LoadedSchool(school).PrepareSignature();
    public SignatureDecision InspectSignatureUpload(string school, long requirement, DateTimeOffset now)
    {
        var eligible = PrepareSignature(school);
        if (eligible != SignatureDecision.Ready) return eligible;
        var time = LoadedWindow().At(now);
        if (time == CheckDecision.NotOpen) return SignatureDecision.NotOpen;
        if (time == CheckDecision.Closed) return SignatureDecision.Closed;
        return LoadedSchool(school).MatchesRequirement(requirement) ? SignatureDecision.Ready : SignatureDecision.RevisionConflict;
    }
    public SignatureDecision UploadSignature(string school, long requirement, int requiredFiles, int verifiedFiles, DateTimeOffset now)
        => UploadSignatureCore(school, requirement, requiredFiles, verifiedFiles, now, null);
    public SignatureDecision UploadSignature(string school, SignatureGroupState group, int verifiedFiles, DateTimeOffset now)
    {
        var restored = new SignatureGroup(group);
        if (restored.HasDeleted) return SignatureDecision.FilesIncomplete;
        return UploadSignatureCore(school, group.RequirementRevision, restored.Count, verifiedFiles, now, restored);
    }
    private SignatureDecision UploadSignatureCore(string school, long requirement, int requiredFiles, int verifiedFiles, DateTimeOffset now, SignatureGroup? group)
    {
        var eligible = InspectSignatureUpload(school, requirement, now);
        if (eligible != SignatureDecision.Ready) return eligible;
        if (requiredFiles <= 0 || verifiedFiles != requiredFiles) return SignatureDecision.FilesIncomplete;
        LoadedSchool(school).AcceptSignature(group);
        return SignatureDecision.Submitted;
    }
    public SignatureDeletionDecision DeleteSignatureAttachment(string school, Guid submission, Guid attachment, DateTimeOffset now)
    {
        var time = LoadedWindow().At(now);
        if (time == CheckDecision.NotOpen) return SignatureDeletionDecision.NotOpen;
        if (time == CheckDecision.Closed) return SignatureDeletionDecision.Closed;
        if (stage != VerificationStage.First) return SignatureDeletionDecision.NotCurrent;
        return LoadedSchool(school).DeleteSignatureAttachment(submission, attachment);
    }
    public ApplicabilityResult ChangeApplicability(string school, IReadOnlyList<DesiredReport> desired, DateTimeOffset now)
        => LoadedSchool(school).ChangeApplicability(desired, LoadedWindow(), now);
    public StageDecision CreateStage(VerificationStage selected, DateTimeOffset open, DateTimeOffset close)
    {
        if (!Enum.IsDefined(selected) || open >= close) return StageDecision.InvalidWindow;
        if (windows.ContainsKey(selected)) return StageDecision.AlreadyExists;
        windows.Add(selected, new(open, close));
        return StageDecision.Created;
    }
    public StageState ObserveStage(VerificationStage selected) => windows.TryGetValue(selected, out var value)
        ? value.Snapshot(selected) : throw new InvalidOperationException("Stage is outside loaded scope.");
    public ReportCloseResult CloseReport(string report, string version, DateTimeOffset now)
    {
        if (!reports.TryGetValue(report, out var model)) throw new InvalidOperationException("Report is outside loaded scope.");
        var result = model.Close(version, now);
        if (result.Decision == ReportCloseDecision.Closed)
            foreach (var school in schools.Values) school.CloseReport(report);
        return result;
    }
    private WorkWindow LoadedWindow() => windows.TryGetValue(stage, out var value)
        ? value : throw new InvalidOperationException("Stage is outside loaded scope.");
    public SchoolState ObserveSchool(string school) => LoadedSchool(school).Snapshot();
    private SchoolVerification LoadedSchool(string school) => schools.TryGetValue(school, out var value)
        ? value : throw new InvalidOperationException("School is outside the loaded operation scope.");
}
