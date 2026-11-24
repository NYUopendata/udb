using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public enum UnlockGrantCreateOutcome
{
    Success, InvalidRequest, Denied, AccessUnavailable, RequestIdReused,
    VersionConflict, NotFound, PeriodNotOpen, PeriodClosed, NotSigned,
    DataUnavailable, PersistenceUnavailable
}

public sealed record UnlockGrantCreateResult(UnlockGrantCreateOutcome Outcome, UnlockGrantSnapshot? Resource = null);

public sealed class UnlockGrantCreationService(ResourceAuthorizer authorizer,
    ISchoolProgressReadRepository progress, IUnlockGrantCreationRepository repository,
    SchoolProgressReadPolicy policy, TimeProvider clock)
{
    public async Task<UnlockGrantCreateResult> CreateAsync(VerificationActor actor, CreateUnlockGrant? request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || !VerificationTarget.TryParse(request.SchoolName, out var target)
            || target!.Kind != VerificationTargetKind.SchoolVerification || !Valid(request, target))
            return new(UnlockGrantCreateOutcome.InvalidRequest);
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.CreateUnlockGrant, target, cancellationToken);
        if (access.Status != AccessStatus.Allowed)
            return new(access.Status == AccessStatus.Unavailable ? UnlockGrantCreateOutcome.AccessUnavailable : UnlockGrantCreateOutcome.Denied);
        try
        {
            var replay = await repository.FindReplayAsync(access.Actor!, request, cancellationToken);
            if (replay is not null) return Map(replay);
            var snapshot = await progress.ReadAsync(target.Name, cancellationToken);
            if (snapshot is null) return new(UnlockGrantCreateOutcome.NotFound);
            if (snapshot.ETag != request.SchoolVerificationEtag) return new(UnlockGrantCreateOutcome.VersionConflict);
            var age = clock.GetUtcNow() - snapshot.SnapshotTime;
            if (snapshot.FirstStage is null || snapshot.FirstStage.Name != $"verificationPeriods/{target.Period}/stages/first"
                || snapshot.FirstStage.OpenTime >= snapshot.FirstStage.CloseTime
                || snapshot.Facts.Name != target.Name || snapshot.Facts.RequirementRevision <= 0
                || age < TimeSpan.Zero || age > policy.MaximumSnapshotAge)
                return new(UnlockGrantCreateOutcome.DataUnavailable);
            var state = SchoolProgress.Evaluate(snapshot.Facts);
            if (state.State == SchoolProgressState.DataUnavailable) return new(UnlockGrantCreateOutcome.DataUnavailable);
            if (state.State != SchoolProgressState.Completed) return new(UnlockGrantCreateOutcome.NotSigned);
            if (snapshot.SnapshotTime < snapshot.FirstStage.OpenTime) return new(UnlockGrantCreateOutcome.PeriodNotOpen);
            if (snapshot.SnapshotTime >= snapshot.FirstStage.CloseTime) return new(UnlockGrantCreateOutcome.PeriodClosed);
            return Map(await repository.CreateAsync(access.Actor!, request, cancellationToken));
        }
        catch (VerificationPersistenceUnavailableException) { return new(UnlockGrantCreateOutcome.PersistenceUnavailable); }
    }

    private static bool Valid(CreateUnlockGrant value, VerificationTarget target)
    {
        if (string.IsNullOrWhiteSpace(value.Reason) || EmojiTextPolicy.ContainsEmoji(value.Reason)
            || value.SchoolVerificationEtag is null || value.SchoolVerificationEtag.Length != 66
            || value.SchoolVerificationEtag[0] != '"' || value.SchoolVerificationEtag[^1] != '"'
            || value.SchoolVerificationEtag.AsSpan(1, 64).IndexOfAnyExcept("0123456789ABCDEFabcdef") >= 0) return false;
        if (value.RequestId is Guid id)
        {
            var text = id.ToString("D");
            if (text[14] != '4' || !"89ab".Contains(text[19])) return false;
        }
        if (value.Scope == "SCHOOL_PERIOD") return value.ReportCheck is null;
        if (value.Scope != "REPORT_CHECK" || !VerificationResourceName.TryParse(value.ReportCheck, out var check)) return false;
        return check!.Check is not null && check.Period == target.Period && check.School == target.School;
    }

    private static UnlockGrantCreateResult Map(UnlockGrantWriteResult result) => result.Status switch
    {
        UnlockGrantStatus.Committed or UnlockGrantStatus.Replayed => new(UnlockGrantCreateOutcome.Success,
            result.Resource ?? throw new InvalidOperationException("Unlock grant receipt is missing.")),
        UnlockGrantStatus.RequestIdReused => new(UnlockGrantCreateOutcome.RequestIdReused),
        UnlockGrantStatus.VersionConflict => new(UnlockGrantCreateOutcome.VersionConflict),
        UnlockGrantStatus.NotFound => new(UnlockGrantCreateOutcome.NotFound),
        UnlockGrantStatus.PeriodNotOpen => new(UnlockGrantCreateOutcome.PeriodNotOpen),
        UnlockGrantStatus.PeriodClosed => new(UnlockGrantCreateOutcome.PeriodClosed),
        UnlockGrantStatus.NotSigned => new(UnlockGrantCreateOutcome.NotSigned),
        UnlockGrantStatus.DataUnavailable => new(UnlockGrantCreateOutcome.DataUnavailable),
        UnlockGrantStatus.Denied => new(UnlockGrantCreateOutcome.Denied),
        UnlockGrantStatus.AccessUnavailable => new(UnlockGrantCreateOutcome.AccessUnavailable),
        _ => throw new InvalidOperationException("Unknown unlock result.")
    };
}
