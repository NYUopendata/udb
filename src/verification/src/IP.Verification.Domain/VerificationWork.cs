namespace IP.Verification.Domain;

internal enum CheckAction { Respond, Withdraw }
public enum CheckDecision { Applied, VersionConflict, DataRevisionConflict, NotOpen, Closed, ReportClosed, NotCompleted, RevisionExhausted }
public sealed record CheckState(string Id, string Version, string DataRevision, long ResponseRevision, long? CurrentResponseRevision, bool Completed, bool ReportClosed);
public sealed record SchoolState(string Id, long RequirementRevision, bool HasSignatureHistory, IReadOnlyList<CheckState> Checks, int? ExpectedCheckCount = null, long? SubmittedRequirementRevision = null);
public sealed record CheckChange(CheckState Check, long RequirementRevision, bool InvalidateSignature, string? Comment);
public sealed record CheckResult(CheckDecision Decision, CheckChange? Change = null);

// A period is the aggregate identity. Loaded schools/checks are explicit command scope,
// not a claim that unloaded schools are absent or completed.
public enum SignatureDecision { Ready, Submitted, NotApplicable, IncompleteScope, ChecksIncomplete, RevisionConflict, NotOpen, Closed, FilesIncomplete }
public enum VerificationStage { First, Second }

public sealed class VerificationWork
{
    private readonly WorkWindow window;
    private readonly VerificationStage stage;
    private readonly Dictionary<string, SchoolVerification> schools;
    public string Period { get; }

    public VerificationWork(string period, DateTimeOffset open, DateTimeOffset close, IReadOnlyList<SchoolState> schools, VerificationStage stage = VerificationStage.First)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(period);
        ArgumentNullException.ThrowIfNull(schools);
        if (!Enum.IsDefined(stage)) throw new ArgumentOutOfRangeException(nameof(stage));
        this.stage = stage;
        Period = period;
        window = new(open, close);
        this.schools = new(StringComparer.Ordinal);
        foreach (var school in schools)
            if (!this.schools.TryAdd(school.Id, new SchoolVerification(school)))
                throw new ArgumentException("Duplicate loaded school.");
    }
    public CheckResult Respond(string school, string check, string version, string dataRevision, string comment, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataRevision);
        ArgumentNullException.ThrowIfNull(comment);
        return LoadedSchool(school).Change(CheckAction.Respond, check, version, dataRevision, comment, window, now);
    }
    public CheckResult Withdraw(string school, string check, string version, DateTimeOffset now)
        => LoadedSchool(school).Change(CheckAction.Withdraw, check, version, null, null, window, now);
    public SignatureDecision PrepareSignature(string school) => stage == VerificationStage.Second
        ? SignatureDecision.NotApplicable : LoadedSchool(school).PrepareSignature();
    public SignatureDecision InspectSignatureUpload(string school, long requirement, DateTimeOffset now)
    {
        var eligible = PrepareSignature(school);
        if (eligible != SignatureDecision.Ready) return eligible;
        var time = window.At(now);
        if (time == CheckDecision.NotOpen) return SignatureDecision.NotOpen;
        if (time == CheckDecision.Closed) return SignatureDecision.Closed;
        return LoadedSchool(school).MatchesRequirement(requirement) ? SignatureDecision.Ready : SignatureDecision.RevisionConflict;
    }
    public SignatureDecision UploadSignature(string school, long requirement, int requiredFiles, int verifiedFiles, DateTimeOffset now)
    {
        var eligible = InspectSignatureUpload(school, requirement, now);
        if (eligible != SignatureDecision.Ready) return eligible;
        if (requiredFiles <= 0 || verifiedFiles != requiredFiles) return SignatureDecision.FilesIncomplete;
        LoadedSchool(school).AcceptSignature();
        return SignatureDecision.Submitted;
    }
    public SchoolState ObserveSchool(string school) => LoadedSchool(school).Snapshot();
    private SchoolVerification LoadedSchool(string school) => schools.TryGetValue(school, out var value)
        ? value : throw new InvalidOperationException("School is outside the loaded operation scope.");
}
