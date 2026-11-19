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
        return snapshot is null ? new(ReportCheckReadOutcome.NotFound) : new ReportCheckSnapshotProjection().Project(target, snapshot, policy, clock);
    }

    private async Task<ReportCheckReadResult?> CheckAccess(VerificationActor actor, VerificationTarget target, CancellationToken token)
    {
        var decision = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadReportCheck, target, token);
        token.ThrowIfCancellationRequested();
        return decision.Status == AccessStatus.Allowed ? null : new(decision.Status == AccessStatus.Unavailable
            ? ReportCheckReadOutcome.AccessUnavailable : ReportCheckReadOutcome.Denied);
    }

}
