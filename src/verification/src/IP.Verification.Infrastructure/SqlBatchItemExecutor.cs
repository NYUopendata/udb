using System.Data;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlBatchItemExecutor : IBatchItemExecutor, IBatchItemRunner
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly IsolatedSqlDatabase database;
    private readonly SqlPreUploadCheckRepository commands;
    public SqlBatchItemExecutor(IsolatedSqlDatabase database, TimeSpan itemRequestIdRetention)
    { this.database = database; commands = new(database, itemRequestIdRetention); }

    public Task<BatchItemExecutionResult> RunAsync(VerificationActor actor, BatchItemExecutionRequest request,
        CancellationToken cancellationToken = default) => ExecuteChecked(actor, request, true, cancellationToken);
    public Task<BatchItemExecutionResult> ExecuteAsync(VerificationActor actor, BatchItemExecutionRequest request,
        CancellationToken cancellationToken = default) => ExecuteChecked(actor, request, false, cancellationToken);

    private async Task<BatchItemExecutionResult> ExecuteChecked(VerificationActor actor, BatchItemExecutionRequest request,
        bool reconcileStorageFault, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (actor is null || actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer) || string.IsNullOrWhiteSpace(actor.LegacyUserKey))
            throw new ArgumentException("A current verified actor is required.");
        if (request is null || !VerificationOperationName.TryParse(request.Name, out var operation) || request.Index < 0 || request.ExpectedRevision <= 0
            || (request.Rejection is not null && request.Rejection is not (BatchItemFailure.Denied or BatchItemFailure.AccessUnavailable)))
            return new(BatchItemExecutionStatus.InvalidRequest);
        try { return await ExecuteObserved(actor, request, operation!, reconcileStorageFault, cancellationToken); }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

    private sealed class ExecutionObservation
    {
        public BatchOperationSnapshot? Before;
        public bool CommandStarted;
    }
    private async Task<BatchItemExecutionResult> ExecuteObserved(VerificationActor actor, BatchItemExecutionRequest request,
        VerificationOperationName operation, bool reconcileStorageFault, CancellationToken ct)
    {
        var observation = reconcileStorageFault ? new ExecutionObservation() : null;
        try { return await ExecuteTransaction(actor, request, operation, observation, ct); }
        catch (SqlException e) when (!ct.IsCancellationRequested && observation?.CommandStarted == true
            && observation.Before is not null && e.Errors.Cast<SqlError>().Any(x =>
                x.Number is -2 or 1205 or 1222 or 1101 or 1105 or 9002 or 40501 or 50000 || x.Class >= 20))
        {
            // ExecuteTransaction's connection/transaction scopes have exited. A NEW school X lock
            // must still fence all surviving writers before the complete journal proves the outcome.
            // Recovery failures escape this catch; do not recursively retry recovery or the command.
            return await ReconcileStorageFault(actor, request, operation, observation.Before, ct);
        }
    }

    private async Task<BatchItemExecutionResult> ReconcileStorageFault(VerificationActor actor, BatchItemExecutionRequest request,
        VerificationOperationName operation, BatchOperationSnapshot before, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        await using var c = await database.OpenAsync(ct);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(ct);
        var exists = await SqlBatchRespondRepository.School(c, t, operation.Parent, true, ct);
        var read = await SqlBatchRespondRepository.ReadLocked(c, t, operation, exists, ct);
        if (read.Status != BatchJournalReadStatus.Found) return new(BatchItemExecutionStatus.JournalCorrupt);
        var saved = read.Operation!; var journal = saved.Journal; var original = before.Journal;
        if (journal.Actor != original.Actor || journal.Actor.Issuer != actor.Issuer || journal.Actor.Subject != actor.Subject
            || journal.Request.Parent != original.Request.Parent || journal.Request.RequestId != original.Request.RequestId
            || !journal.Request.Requests.SequenceEqual(original.Request.Requests) || journal.Items.Count != original.Items.Count)
            return new(BatchItemExecutionStatus.JournalCorrupt);
        var item = journal.Items[request.Index];
        if (item.State is BatchItemState.Succeeded or BatchItemState.Failed) return new(BatchItemExecutionStatus.AlreadyTerminal, saved);
        if (saved.State != BatchOperationState.Running) return new(BatchItemExecutionStatus.OperationStopped);
        if (item.State != BatchItemState.Pending) return new(BatchItemExecutionStatus.OutcomeUnknown);
        if (journal.Revision != request.ExpectedRevision) return new(BatchItemExecutionStatus.VersionConflict);
        // Same complete validated durable snapshot + exclusive school lock + observed atomic attempt:
        // no effects could commit without the terminal item/revision, and no old writer can remain.
        // This is NOT proof from a missing/expired single-item receipt or an exception message.
        if (JsonSerializer.Serialize(saved, Json) != JsonSerializer.Serialize(before, Json))
            return new(BatchItemExecutionStatus.JournalCorrupt);
        var after = await Publish(c, t, operation, saved, request.Index, null, null, BatchItemFailure.StorageRolledBack, ct);
        await t.CommitAsync(ct);
        return new(BatchItemExecutionStatus.Applied, after);
    }

    private async Task<BatchItemExecutionResult> ExecuteTransaction(VerificationActor actor, BatchItemExecutionRequest request,
        VerificationOperationName operation, ExecutionObservation? observation, CancellationToken ct)
    {
        VerificationResourceName.TryParse(operation.Parent, out var parent);
        await using var c = await database.OpenAsync(ct);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(ct);
        // Preserve the global stage -> configs -> school order before taking journal locks.
        var stage = await SqlReportCheckReadRepository.Stage(c, t, parent!.Period, ct);
        await SqlReportCheckReadRepository.Configs(c, t, parent.Period, ct);
        var exists = await SqlBatchRespondRepository.School(c, t, operation.Parent, true, ct);
        var read = await SqlBatchRespondRepository.ReadLocked(c, t, operation, exists, ct);
        if (read.Status != BatchJournalReadStatus.Found) return new(read.Status == BatchJournalReadStatus.NotFound
            ? BatchItemExecutionStatus.NotFound : BatchItemExecutionStatus.JournalCorrupt);
        var saved = read.Operation!; var journal = saved.Journal;
        if (journal.Actor.Issuer != actor.Issuer || journal.Actor.Subject != actor.Subject) return new(BatchItemExecutionStatus.IdentityMismatch);
        if (request.Index >= journal.Items.Count) return new(BatchItemExecutionStatus.InvalidRequest);
        var item = journal.Items[request.Index];
        // Terminal items are immutable, including failures and success later withdrawn elsewhere.
        if (item.State is BatchItemState.Succeeded or BatchItemState.Failed) return new(BatchItemExecutionStatus.AlreadyTerminal, saved);
        if (saved.State != BatchOperationState.Running) return new(BatchItemExecutionStatus.OperationStopped);
        if (item.State == BatchItemState.Running) return new(BatchItemExecutionStatus.OutcomeUnknown);
        if (journal.Revision != request.ExpectedRevision) return new(BatchItemExecutionStatus.VersionConflict);
        if (journal.Revision == long.MaxValue) return new(BatchItemExecutionStatus.JournalCorrupt);

        // No durable claim is published ahead of its effects. A successful final transaction
        // contains command+audit+optional shared receipt+item outcome+operation revision together.
        using (var save = new SqlCommand("SAVE TRANSACTION BatchItemWork", c, t)) await save.ExecuteNonQueryAsync(ct);
        var write = PreUploadCheckInput.Normalize(journal.Request.Requests[request.Index]);
        var failure = request.Rejection ?? (write is null ? BatchItemFailure.InvalidRequest : (BatchItemFailure?)null);
        PersistedCheckMutation? receipt = null; var newMutation = false; Guid? attempt = null;
        if (failure is null)
        {
            if (observation is not null) { observation.Before = saved; observation.CommandStarted = true; }
            attempt = Guid.NewGuid();
            var scope = SqlBatchRespondRepository.SchoolOf(operation.Parent);
            using (var claim = new SqlCommand("""
                UPDATE verification.BatchRespondItem SET State='RUNNING',AttemptId=@attempt
                WHERE PeriodId=@period AND SchoolId=@school AND OperationId=@operation AND ItemIndex=@index AND State='PENDING';
                IF @@ROWCOUNT<>1 THROW 51052,'Batch item claim changed',1;
                """, c, t))
            {
                claim.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = scope.Period;
                claim.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = scope.School!;
                claim.Parameters.Add("@operation", SqlDbType.VarChar, 63).Value = operation.OperationId;
                claim.Parameters.Add("@index", SqlDbType.Int).Value = request.Index;
                claim.Parameters.Add("@attempt", SqlDbType.UniqueIdentifier).Value = attempt.Value;
                await claim.ExecuteNonQueryAsync(ct);
            }
            var result = await commands.ExecuteWithinTransactionAsync(c, t, actor, write!, ct);
            if (result.Status is PreUploadCheckWriteStatus.Committed or PreUploadCheckWriteStatus.Replayed)
            { receipt = result.Receipt; newMutation = result.Status == PreUploadCheckWriteStatus.Committed; }
            else
            {
                failure = Failure(result.Status);
                await Rewind(c, t, ct); attempt = null;
            }
        }
        var after = await Publish(c, t, operation, saved, request.Index, attempt, receipt, failure, ct);
        // Include delays in batch item/header persistence and full receipt validation in the deadline.
        if (newMutation)
        {
            var now = await SqlBatchRespondRepository.Now(c, t, ct);
            if (stage is null) throw new InvalidOperationException("Missing locked mutation stage.");
            if (now < stage.OpenTime || now >= stage.CloseTime)
            {
                await Rewind(c, t, ct);
                after = await Publish(c, t, operation, saved, request.Index, null, null,
                    now < stage.OpenTime ? BatchItemFailure.PeriodNotOpen : BatchItemFailure.PeriodClosed, ct);
            }
        }
        await t.CommitAsync(ct);
        // No late cancellation, authorization, or read may relabel this known commit as rollback.
        return new(BatchItemExecutionStatus.Applied, after);
    }

    private async Task<BatchOperationSnapshot> Publish(SqlConnection c, SqlTransaction t, VerificationOperationName operation,
        BatchOperationSnapshot before, int index, Guid? attempt, PersistedCheckMutation? receipt, BatchItemFailure? failure, CancellationToken ct)
    {
        if ((receipt is null) == (failure is null)) throw new InvalidOperationException("Batch result must have exactly one outcome.");
        var now = await SqlBatchRespondRepository.Now(c, t, ct);
        var scope = SqlBatchRespondRepository.SchoolOf(operation.Parent);
        using (var update = new SqlCommand("""
            UPDATE verification.BatchRespondItem SET State=@state,AttemptId=NULL,SuccessJson=@receipt,FailureCode=@failure,CompletedAtUtc=@now
            WHERE PeriodId=@period AND SchoolId=@school AND OperationId=@operation AND ItemIndex=@index
              AND ((@attempt IS NULL AND State='PENDING' AND AttemptId IS NULL) OR (State='RUNNING' AND AttemptId=@attempt));
            IF @@ROWCOUNT<>1 THROW 51053,'Batch item result changed',1;
            UPDATE verification.BatchRespondOperation SET Revision=Revision+1,
              State=CASE WHEN EXISTS(SELECT 1 FROM verification.BatchRespondItem WHERE PeriodId=@period AND SchoolId=@school AND OperationId=@operation AND State IN ('PENDING','RUNNING')) THEN 'RUNNING' ELSE 'COMPLETED' END,
              CompletedAtUtc=CASE WHEN EXISTS(SELECT 1 FROM verification.BatchRespondItem WHERE PeriodId=@period AND SchoolId=@school AND OperationId=@operation AND State IN ('PENDING','RUNNING')) THEN NULL ELSE @now END
            WHERE PeriodId=@period AND SchoolId=@school AND OperationId=@operation AND Revision=@revision AND State='RUNNING';
            IF @@ROWCOUNT<>1 THROW 51054,'Batch operation revision changed',1;
            """, c, t))
        {
            update.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = scope.Period;
            update.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = scope.School!;
            update.Parameters.Add("@operation", SqlDbType.VarChar, 63).Value = operation.OperationId;
            update.Parameters.Add("@index", SqlDbType.Int).Value = index;
            update.Parameters.Add("@state", SqlDbType.VarChar, 16).Value = receipt is null ? "FAILED" : "SUCCEEDED";
            update.Parameters.Add("@receipt", SqlDbType.NVarChar, -1).Value = receipt is null ? DBNull.Value : JsonSerializer.Serialize(receipt, Json);
            update.Parameters.Add("@failure", SqlDbType.VarChar, 32).Value = failure is { } f ? SqlBatchRespondRepository.FailureCode(f) : DBNull.Value;
            update.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            update.Parameters.Add("@revision", SqlDbType.BigInt).Value = before.Journal.Revision;
            update.Parameters.Add("@attempt", SqlDbType.UniqueIdentifier).Value = (object?)attempt ?? DBNull.Value;
            await update.ExecuteNonQueryAsync(ct);
        }
        var read = await SqlBatchRespondRepository.ReadLocked(c, t, operation, true, ct); var after = read.Operation;
        if (read.Status != BatchJournalReadStatus.Found || after is null || after.Journal.Revision != before.Journal.Revision + 1
            || after.Journal.Actor != before.Journal.Actor || after.Journal.Request.Parent != before.Journal.Request.Parent
            || after.Journal.Request.RequestId != before.Journal.Request.RequestId
            || !after.Journal.Request.Requests.SequenceEqual(before.Journal.Request.Requests)
            || after.Journal.Items[index].Success != receipt || after.Journal.Items[index].Failure != failure
            || !after.Journal.Items.Where(x => x.Index != index).SequenceEqual(before.Journal.Items.Where(x => x.Index != index)))
            throw new InvalidOperationException("Invalid atomic batch item result.");
        return after;
    }
    private static async Task Rewind(SqlConnection c, SqlTransaction t, CancellationToken ct)
    { using var rewind = new SqlCommand("ROLLBACK TRANSACTION BatchItemWork", c, t); await rewind.ExecuteNonQueryAsync(ct); }
    private static BatchItemFailure Failure(PreUploadCheckWriteStatus status) => status switch
    {
        PreUploadCheckWriteStatus.NotFound => BatchItemFailure.NotFound,
        PreUploadCheckWriteStatus.DataUnavailable => BatchItemFailure.DataUnavailable,
        PreUploadCheckWriteStatus.VersionConflict => BatchItemFailure.VersionConflict,
        PreUploadCheckWriteStatus.DataRevisionConflict => BatchItemFailure.DataRevisionConflict,
        PreUploadCheckWriteStatus.RequestIdReused => BatchItemFailure.RequestIdReused,
        PreUploadCheckWriteStatus.PeriodNotOpen => BatchItemFailure.PeriodNotOpen,
        PreUploadCheckWriteStatus.PeriodClosed => BatchItemFailure.PeriodClosed,
        PreUploadCheckWriteStatus.ReportClosed => BatchItemFailure.ReportClosed,
        PreUploadCheckWriteStatus.PostUploadPolicyRequired => BatchItemFailure.PostUploadPolicyRequired,
        _ => throw new InvalidOperationException("Unexpected batch item command outcome.")
    };
}
