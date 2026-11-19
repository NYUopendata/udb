namespace IP.Verification.Domain;

internal enum CheckAction { Respond, Withdraw }
public enum CheckDecision { Applied, VersionConflict, DataRevisionConflict, NotOpen, Closed, ReportClosed, NotCompleted, RevisionExhausted }
public sealed record CheckState(string Id, string Version, string DataRevision, long ResponseRevision, long? CurrentResponseRevision, bool Completed, bool ReportClosed);
public sealed record SchoolState(string Id, long RequirementRevision, bool HasSignatureHistory, IReadOnlyList<CheckState> Checks);
public sealed record CheckChange(CheckState Check, long RequirementRevision, bool InvalidateSignature, string? Comment);
public sealed record CheckResult(CheckDecision Decision, CheckChange? Change = null);

// A period is the aggregate identity. Loaded schools/checks are explicit command scope,
// not a claim that unloaded schools are absent or completed.
public sealed class VerificationWork
{
    private readonly WorkWindow window;
    private readonly Dictionary<string, SchoolVerification> schools;
    public string Period { get; }

    public VerificationWork(string period, DateTimeOffset open, DateTimeOffset close, IReadOnlyList<SchoolState> schools)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(period);
        ArgumentNullException.ThrowIfNull(schools);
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
    public SchoolState ObserveSchool(string school) => LoadedSchool(school).Snapshot();
    private SchoolVerification LoadedSchool(string school) => schools.TryGetValue(school, out var value)
        ? value : throw new InvalidOperationException("School is outside the loaded operation scope.");
}
