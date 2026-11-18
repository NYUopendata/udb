using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Application;

public sealed class SchoolProgressReadService(ResourceAuthorizer authorizer, ISchoolProgressReadRepository repository,
    SchoolProgressReadPolicy policy, TimeProvider clock)
{
    public async Task<SchoolProgressReadResult> GetAsync(VerificationActor actor, string name, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationTarget.TryParse(name, out var target) || target!.Kind != VerificationTargetKind.SchoolVerification)
            return new(SchoolProgressReadOutcome.InvalidRequest);
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadSchoolProgress, target, cancellationToken);
        if (access.Status != AccessStatus.Allowed)
            return new(access.Status == AccessStatus.Unavailable ? SchoolProgressReadOutcome.AccessUnavailable : SchoolProgressReadOutcome.Denied);

        SchoolProgressReadSnapshot? snapshot;
        try { snapshot = await repository.ReadAsync(target.Name, cancellationToken); }
        catch (VerificationPersistenceUnavailableException) { return new(SchoolProgressReadOutcome.PersistenceUnavailable); }
        if (snapshot is null) return new(SchoolProgressReadOutcome.NotFound);
        return Project(target, snapshot, policy, clock);
    }

    // Shared projection only; callers must establish current authorization before invoking it.
    internal static SchoolProgressReadResult Project(VerificationTarget target, SchoolProgressReadSnapshot snapshot,
        SchoolProgressReadPolicy policy, TimeProvider clock)
    {
        if (snapshot.Facts is null || snapshot.Facts.Name != target.Name || string.IsNullOrWhiteSpace(snapshot.ETag)
            || snapshot.FirstStage is null || snapshot.FirstStage.Name != $"verificationPeriods/{target.Period}/stages/first"
            || string.IsNullOrWhiteSpace(snapshot.FirstStage.ETag) || snapshot.FirstStage.OpenTime >= snapshot.FirstStage.CloseTime)
            return Unavailable(SchoolSnapshotProblem.InvalidSnapshot);
        // Check age after the read; a slow dependency cannot spend the freshness allowance unnoticed.
        var age = clock.GetUtcNow() - snapshot.SnapshotTime;
        if (age < TimeSpan.Zero) return Unavailable(SchoolSnapshotProblem.SnapshotFromFuture);
        if (age > policy.MaximumSnapshotAge) return Unavailable(SchoolSnapshotProblem.SnapshotTooOld);
        var progress = SchoolProgress.Evaluate(snapshot.Facts);
        if (progress.State == SchoolProgressState.DataUnavailable) return Unavailable(SchoolSnapshotProblem.InvalidSnapshot);

        var period = snapshot.SnapshotTime < snapshot.FirstStage.OpenTime ? SchoolPeriodState.NotOpen
            : snapshot.SnapshotTime >= snapshot.FirstStage.CloseTime ? SchoolPeriodState.Ended : SchoolPeriodState.Open;
        var reasons = new List<SchoolProgressStatusReason>();
        if (progress.Reason == ProgressReason.PendingChecks) reasons.Add(SchoolProgressStatusReason.PendingChecks);
        if (progress.Reason == ProgressReason.AwaitingSignature) reasons.Add(SchoolProgressStatusReason.AwaitingSignature);
        if (period == SchoolPeriodState.NotOpen) reasons.Add(SchoolProgressStatusReason.PeriodNotOpen);
        if (period == SchoolPeriodState.Ended && progress.State is SchoolProgressState.NotStarted or SchoolProgressState.InProgress)
            reasons.Add(SchoolProgressStatusReason.PeriodEndedIncomplete);
        return new(SchoolProgressReadOutcome.Success, new(target.Name, snapshot.ETag, snapshot.Facts.RequirementRevision,
            snapshot.SnapshotTime.ToUniversalTime(), period, progress, reasons.ToArray()));
    }
    private static SchoolProgressReadResult Unavailable(SchoolSnapshotProblem problem)
        => new(SchoolProgressReadOutcome.DataUnavailable, SnapshotProblem: problem);
}
