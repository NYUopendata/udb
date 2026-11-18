using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public enum BatchServiceOutcome { Success, InvalidRequest, Denied, AccessUnavailable, PersistenceUnavailable, NotFound, RequestIdReused, DataUnavailable }
public sealed record BatchItemView(int Index, string Name, BatchItemState State, BatchItemFailure? Failure);
public sealed record BatchSuccessView(int Index, ReportCheckView Resource);
// Application projection; the HTTP layer must map this into the standard Operation contract.
public sealed record BatchOperationView(string Name, string Parent, bool Done, int TotalCount,
    int SucceededCount, int FailedCount, int PendingCount, IReadOnlyList<BatchItemView> Items,
    IReadOnlyList<BatchSuccessView> SuccessfulResults, BatchOperationFailure? Error,
    DateTimeOffset CreateTime, DateTimeOffset? CompleteTime);
public sealed record BatchServiceResult(BatchServiceOutcome Outcome, BatchOperationView? Operation = null, bool Replayed = false);

public sealed class BatchRespondService(ResourceAuthorizer authorizer, IBatchRespondRepository repository, TimeProvider clock)
{
    public async Task<BatchServiceResult> AdmitAsync(VerificationActor actor, BatchRespondRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationTarget.TryParse(request?.Parent, out var target) || target!.Kind != VerificationTargetKind.SchoolVerification)
            return new(BatchServiceOutcome.InvalidRequest);
        var denied = await CheckAccess(actor, VerificationOperation.BatchRespondReportChecks, target, cancellationToken);
        if (denied is not null) return denied;
        var normalized = BatchRespondInput.Normalize(request);
        if (normalized is null) return new(BatchServiceOutcome.InvalidRequest);
        BatchAdmissionResult saved;
        try { saved = await repository.AdmitAsync(actor, normalized, cancellationToken); }
        catch (VerificationPersistenceUnavailableException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return new(BatchServiceOutcome.PersistenceUnavailable);
        }
        // A confirmed admission is durable. Do not report rollback due to late revocation/cancellation.
        if (saved.Status != BatchAdmissionStatus.Created)
        {
            denied = await CheckAccess(actor, VerificationOperation.BatchRespondReportChecks, target, cancellationToken);
            if (denied is not null) return denied;
        }
        if (saved.Status is BatchAdmissionStatus.Created or BatchAdmissionStatus.Replayed)
        {
            var snapshot = saved.Operation; var original = snapshot?.Journal?.Actor;
            var view = Project(snapshot, normalized.Parent, null, clock);
            var created = saved.Status == BatchAdmissionStatus.Created;
            if (view is null || original is null || original.Subject != actor.Subject || original.Issuer != actor.Issuer
                || !SameRequest(snapshot!.Journal.Request, normalized)
                || (created && (original != actor || snapshot.State != BatchOperationState.Running
                    || snapshot.Journal.Revision != 1 || view.PendingCount != view.TotalCount
                    || snapshot.Journal.Items.Any(x => x.State != BatchItemState.Pending))))
            {
                if (created) throw new InvalidOperationException("Invalid persisted batch admission result.");
                return new(BatchServiceOutcome.DataUnavailable);
            }
            return new(BatchServiceOutcome.Success, view, !created);
        }
        return saved.Status switch
        {
            BatchAdmissionStatus.InvalidRequest => new(BatchServiceOutcome.InvalidRequest),
            BatchAdmissionStatus.ParentNotFound => new(BatchServiceOutcome.NotFound),
            BatchAdmissionStatus.RequestIdReused => new(BatchServiceOutcome.RequestIdReused),
            BatchAdmissionStatus.DataUnavailable => new(BatchServiceOutcome.DataUnavailable),
            _ => throw new InvalidOperationException("Unknown batch admission outcome.")
        };
    }

    public async Task<BatchServiceResult> GetAsync(VerificationActor actor, string name, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationOperationName.TryParse(name, out var operation)
            || !VerificationTarget.TryParse(operation!.Parent, out var target)) return new(BatchServiceOutcome.InvalidRequest);
        var denied = await CheckAccess(actor, VerificationOperation.ReadBatchOperation, target!, cancellationToken);
        if (denied is not null) return denied;
        BatchJournalReadResult saved;
        try { saved = await repository.ReadAsync(name, cancellationToken); }
        catch (VerificationPersistenceUnavailableException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return new(BatchServiceOutcome.PersistenceUnavailable);
        }
        // Recheck even absence/errors after a potentially blocked database read.
        denied = await CheckAccess(actor, VerificationOperation.ReadBatchOperation, target!, cancellationToken);
        if (denied is not null) return denied;
        if (saved.Status == BatchJournalReadStatus.Found)
        {
            var view = Project(saved.Operation, operation.Parent, name, clock);
            return view is null ? new(BatchServiceOutcome.DataUnavailable) : new(BatchServiceOutcome.Success, view);
        }
        return saved.Status switch
        {
            BatchJournalReadStatus.NotFound => new(BatchServiceOutcome.NotFound),
            BatchJournalReadStatus.DataUnavailable => new(BatchServiceOutcome.DataUnavailable),
            _ => throw new InvalidOperationException("Unknown batch read outcome.")
        };
    }

    private async Task<BatchServiceResult?> CheckAccess(VerificationActor actor, VerificationOperation operation,
        VerificationTarget target, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var access = await authorizer.AuthorizeAsync(actor, operation, target, ct);
        ct.ThrowIfCancellationRequested();
        return access.Status == AccessStatus.Allowed ? null : new(access.Status == AccessStatus.Unavailable
            ? BatchServiceOutcome.AccessUnavailable : BatchServiceOutcome.Denied);
    }

    internal static BatchOperationView? Project(BatchOperationSnapshot? snapshot, string parent, string? exactName, TimeProvider clock)
    {
        var journal = snapshot?.Journal;
        if (journal is null || !VerificationOperationName.TryParse(journal.Name, out var name) || name!.Parent != parent
            || (exactName is not null && name.Name != exactName)) return null;
        var normalized = BatchRespondInput.Normalize(journal.Request);
        if (normalized is null || !SameRequest(journal.Request, normalized)) return null;
        var recovery = BatchRespondRecoveryPolicy.Evaluate(journal, []);
        if (recovery.Outcome != BatchRecoveryOutcome.Valid) return null;
        var plan = recovery.Plan!; var now = clock.GetUtcNow();
        if (snapshot!.CreateTime == default || snapshot.CreateTime > now || snapshot.CompleteTime < snapshot.CreateTime || snapshot.CompleteTime > now
            || (journal.Request.RequestId is null ? snapshot.RequestIdExpiresAt is not null
                : snapshot.RequestIdExpiresAt is null || snapshot.RequestIdExpiresAt <= snapshot.CreateTime)
            || (snapshot.RetainUntil is not null && (snapshot.CompleteTime is null || snapshot.RetainUntil < snapshot.CompleteTime || snapshot.RetainUntil < snapshot.RequestIdExpiresAt))) return null;
        var valid = snapshot.State switch
        {
            BatchOperationState.Running => snapshot.CompleteTime is null && snapshot.Error is null,
            BatchOperationState.Completed => snapshot.CompleteTime is not null && snapshot.Error is null && plan.NormallyCompleted,
            BatchOperationState.Failed => snapshot.CompleteTime is not null && snapshot.Error is not null && Enum.IsDefined(snapshot.Error.Kind),
            _ => false
        };
        if (!valid || journal.Items.Any(x => x.Success is { } success && (success.UpdateTime > now || success.UpdateTime > snapshot.CompleteTime))) return null;
        // Historical results can precede admission (single-item receipt replay). Do not recompute
        // from current checks or expose the raw command, author, attempt IDs or retention metadata.
        return new(name.Name, parent, snapshot.State != BatchOperationState.Running, plan.Items.Count,
            plan.SucceededCount, plan.FailedCount, plan.PendingCount,
            Array.AsReadOnly(plan.Items.Select(x => new BatchItemView(x.Index, x.Name, x.State, x.Failure)).ToArray()),
            Array.AsReadOnly(plan.Items.Where(x => x.Success is not null).Select(x => new BatchSuccessView(x.Index, x.Success!.Resource)).ToArray()),
            snapshot.Error, snapshot.CreateTime, snapshot.CompleteTime);
    }
    private static bool SameRequest(BatchRespondRequest left, BatchRespondRequest right)
        => left.Parent == right.Parent && left.RequestId == right.RequestId && left.Requests.SequenceEqual(right.Requests);
}
