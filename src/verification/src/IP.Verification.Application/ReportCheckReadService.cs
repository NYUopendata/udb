using System.Globalization;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public sealed class ReportCheckReadService(ResourceAuthorizer authorizer, IReportCheckReadRepository repository,
    SchoolProgressReadPolicy policy, TimeProvider clock)
{
    public async Task<ReportCheckReadResult> GetAsync(VerificationActor actor, string name, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationTarget.TryParse(name, out var target) || target!.Kind != VerificationTargetKind.ReportCheck)
            return new(ReportCheckReadOutcome.InvalidRequest);
        var denied = await CheckAccess(actor, target, cancellationToken);
        if (denied is not null) return denied;

        ReportCheckReadSnapshot? snapshot;
        try { snapshot = await repository.ReadAsync(target.Name, cancellationToken); }
        catch (VerificationPersistenceUnavailableException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return new(ReportCheckReadOutcome.PersistenceUnavailable);
        }
        // Recheck even known absence; a scope revoked during the read must not disclose existence.
        cancellationToken.ThrowIfCancellationRequested();
        denied = await CheckAccess(actor, target, cancellationToken);
        if (denied is not null) return denied;
        return snapshot is null ? new(ReportCheckReadOutcome.NotFound) : Project(target, snapshot, policy, clock);
    }

    private async Task<ReportCheckReadResult?> CheckAccess(VerificationActor actor, VerificationTarget target, CancellationToken token)
    {
        var decision = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadReportCheck, target, token);
        token.ThrowIfCancellationRequested();
        return decision.Status == AccessStatus.Allowed ? null : new(decision.Status == AccessStatus.Unavailable
            ? ReportCheckReadOutcome.AccessUnavailable : ReportCheckReadOutcome.Denied);
    }

    // Shared projection; callers must establish current authorization and complete membership first.
    internal static ReportCheckReadResult Project(VerificationTarget target, ReportCheckReadSnapshot snapshot,
        SchoolProgressReadPolicy policy, TimeProvider clock)
        => Project(target, snapshot, policy.MaximumSnapshotAge, clock.GetUtcNow());

    // Commands may reuse consistency checks with their locked snapshot's database timestamp.
    // This projection establishes neither authorization nor permission to mutate.
    internal static ReportCheckReadResult Project(VerificationTarget target, ReportCheckReadSnapshot snapshot,
        TimeSpan maximumSnapshotAge, DateTimeOffset observedNow)
    {
        var check = snapshot.Check; var stage = snapshot.FirstStage; var app = snapshot.Applicability;
        var school = $"verificationPeriods/{target.Period}/schoolVerifications/{target.School}";
        if (check is null || check.Name != target.Name || string.IsNullOrWhiteSpace(check.ReportId)
            || string.IsNullOrWhiteSpace(check.DataRevision) || string.IsNullOrWhiteSpace(check.ETag)
            || check.RequirementRevision <= 0 || check.ResponseRevision < 0
            || stage is null || stage.Name != $"verificationPeriods/{target.Period}/stages/first"
            || string.IsNullOrWhiteSpace(stage.ETag) || stage.OpenTime >= stage.CloseTime
            || app is null || app.SchoolName != school || app.Revision <= 0
            || app.ExpectedCount < 0 || app.ActualCount != app.ExpectedCount
            || (app.ContainsCheck && app.ActualCount == 0) || string.IsNullOrWhiteSpace(app.SourceRevision)
            || app.EstablishedAt > snapshot.SnapshotTime)
            return Unavailable();

        var age = observedNow - snapshot.SnapshotTime;
        if (age < TimeSpan.Zero) return Unavailable(SchoolSnapshotProblem.SnapshotFromFuture);
        if (age > maximumSnapshotAge) return Unavailable(SchoolSnapshotProblem.SnapshotTooOld);
        // Current work only. Historical records are retained and need a separate history use case.
        if (!app.ContainsCheck) return new(ReportCheckReadOutcome.NotFound);

        var config = snapshot.Config;
        if (config is null || !ReportConfigName.TryParse(config.Name, out var configName)
            || configName!.Period != target.Period || config.ReportId != check.ReportId || config.Stage != "first"
            || string.IsNullOrWhiteSpace(config.ETag) || config.State is not ("OPEN" or "CLOSED")
            || (config.State == "CLOSED") != config.ClosedAt.HasValue || config.ClosedAt > snapshot.SnapshotTime)
            return Unavailable();

        CheckProgressState state;
        var response = snapshot.CurrentResponse;
        if (check.State == "PENDING" && check.CurrentResponseRevision is null && response is null)
            state = CheckProgressState.Pending;
        else if (check.State == "COMPLETED" && check.ResponseRevision > 0
            && check.CurrentResponseRevision == check.ResponseRevision && response is not null
            && response.CheckName == target.Name && response.ResponseRevision == check.CurrentResponseRevision
            && !string.IsNullOrWhiteSpace(response.DataRevision) && response.CreateTime <= snapshot.SnapshotTime)
            state = string.Equals(check.DataRevision, response.DataRevision, StringComparison.Ordinal)
                ? CheckProgressState.Completed : CheckProgressState.RecheckRequired;
        else return Unavailable();

        // Readability is not write eligibility. Close/deadline/signature policy belongs to commands.
        var current = state == CheckProgressState.Completed
            ? target.Name + "/responses/" + check.ResponseRevision.ToString(CultureInfo.InvariantCulture) : null;
        return new(ReportCheckReadOutcome.Success, new(target.Name, config.Name, check.DataRevision,
            check.ResponseRevision, state, current, check.ETag));
    }

    private static ReportCheckReadResult Unavailable(SchoolSnapshotProblem problem = SchoolSnapshotProblem.InvalidSnapshot)
        => new(ReportCheckReadOutcome.DataUnavailable, SnapshotProblem: problem);
}
