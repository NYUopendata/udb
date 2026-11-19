using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public enum BatchExecutionOutcome
{
    Finished, Pending, InvalidRequest, Denied, AccessUnavailable, PersistenceUnavailable,
    NotFound, DataUnavailable, VersionConflict, OutcomeUnknown, OperationStopped
}
public sealed record BatchExecutionResult(BatchExecutionOutcome Outcome, BatchOperationView? Operation = null);

// Explicit invocation only. This service neither creates a background job nor stores credentials.
public sealed class BatchExecutionService(ResourceAuthorizer authorizer, IBatchRespondRepository journals,
    IBatchItemRunner runner, TimeProvider clock)
{
    public async Task<BatchExecutionResult> ExecuteAsync(VerificationActor actor, string name, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationOperationName.TryParse(name, out var operation)
            || !VerificationTarget.TryParse(operation!.Parent, out var parent)) return new(BatchExecutionOutcome.InvalidRequest);
        var denied = await CheckParent(actor, parent!, cancellationToken);
        if (denied is not null) return denied;
        BatchJournalReadResult read;
        try { read = await journals.ReadAsync(name, cancellationToken); }
        catch (VerificationPersistenceUnavailableException)
        { cancellationToken.ThrowIfCancellationRequested(); return new(BatchExecutionOutcome.PersistenceUnavailable); }
        denied = await CheckParent(actor, parent!, cancellationToken);
        if (denied is not null) return denied;
        if (read.Status != BatchJournalReadStatus.Found) return read.Status switch
        {
            BatchJournalReadStatus.NotFound => new(BatchExecutionOutcome.NotFound),
            BatchJournalReadStatus.DataUnavailable => new(BatchExecutionOutcome.DataUnavailable),
            _ => throw new InvalidOperationException("Unknown batch journal read result.")
        };
        var saved = read.Operation;
        var view = BatchRespondService.Project(saved, operation.Parent, name, clock);
        if (view is null) return new(BatchExecutionOutcome.DataUnavailable);
        if (saved!.Journal.Actor.Issuer != actor.Issuer || saved.Journal.Actor.Subject != actor.Subject)
            return new(BatchExecutionOutcome.Denied);
        if (view.Done) return new(BatchExecutionOutcome.Finished, view);
        for (var index = 0; index < saved.Journal.Items.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var item = saved.Journal.Items[index];
            if (item.State != BatchItemState.Pending) continue; // Never redo terminal or unknown Running.
            denied = await CheckParent(actor, parent!, cancellationToken);
            if (denied is not null) return denied;
            VerificationTarget.TryParse(item.Name, out var target);
            var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.RespondReportCheck, target!, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            BatchItemFailure? rejection = access.Status == AccessStatus.Allowed ? null
                : access.Status == AccessStatus.Unavailable ? BatchItemFailure.AccessUnavailable : BatchItemFailure.Denied;
            var request = new BatchItemExecutionRequest(name, index, saved.Journal.Revision, rejection);
            BatchItemExecutionResult result;
            try { result = await runner.RunAsync(actor, request, cancellationToken); }
            catch (VerificationPersistenceUnavailableException)
            {
                cancellationToken.ThrowIfCancellationRequested();
                // Execution may have committed. No inference of rollback and no retry/next item.
                return new(BatchExecutionOutcome.OutcomeUnknown);
            }
            if (result.Status is BatchItemExecutionStatus.Applied or BatchItemExecutionStatus.AlreadyTerminal)
            {
                var after = result.Operation;
                view = BatchRespondService.Project(after, operation.Parent, name, clock);
                if (view is null || !ValidProgress(saved, after!, request, result.Status))
                    throw new InvalidOperationException("Invalid persisted batch execution result.");
                saved = after!;
                // A known final commit remains final despite a late cancellation or access change.
                if (view.Done) return new(BatchExecutionOutcome.Finished, view);
                continue;
            }
            return result.Status switch
            {
                BatchItemExecutionStatus.VersionConflict => new(BatchExecutionOutcome.VersionConflict),
                BatchItemExecutionStatus.OutcomeUnknown => new(BatchExecutionOutcome.OutcomeUnknown),
                BatchItemExecutionStatus.OperationStopped => new(BatchExecutionOutcome.OperationStopped),
                BatchItemExecutionStatus.IdentityMismatch => new(BatchExecutionOutcome.Denied),
                BatchItemExecutionStatus.NotFound => new(BatchExecutionOutcome.NotFound),
                BatchItemExecutionStatus.JournalCorrupt => new(BatchExecutionOutcome.DataUnavailable),
                _ => throw new InvalidOperationException("Unexpected batch execution outcome.")
            };
        }
        return new(BatchExecutionOutcome.Pending, view);
    }

    private async Task<BatchExecutionResult?> CheckParent(VerificationActor actor, VerificationTarget parent, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.BatchRespondReportChecks, parent, ct);
        ct.ThrowIfCancellationRequested();
        return access.Status == AccessStatus.Allowed ? null : new(access.Status == AccessStatus.Unavailable
            ? BatchExecutionOutcome.AccessUnavailable : BatchExecutionOutcome.Denied);
    }
    private static bool ValidProgress(BatchOperationSnapshot before, BatchOperationSnapshot after,
        BatchItemExecutionRequest request, BatchItemExecutionStatus status)
    {
        var old = before.Journal; var next = after.Journal;
        if (next.Actor != old.Actor || next.Request.Parent != old.Request.Parent || next.Request.RequestId != old.Request.RequestId
            || !next.Request.Requests.SequenceEqual(old.Request.Requests) || next.Items.Count != old.Items.Count
            || next.Revision <= old.Revision || next.Items[request.Index].State is not (BatchItemState.Succeeded or BatchItemState.Failed)) return false;
        if (status == BatchItemExecutionStatus.AlreadyTerminal) return true; // Another fenced writer may have advanced other items.
        for (var index = 0; index < next.Items.Count; index++)
            if (index != request.Index && next.Items[index] != old.Items[index]) return false;
        return old.Revision != long.MaxValue && next.Revision == old.Revision + 1 && after.State != BatchOperationState.Failed
            && (request.Rejection is null || next.Items[request.Index].Failure == request.Rejection);
    }
}
