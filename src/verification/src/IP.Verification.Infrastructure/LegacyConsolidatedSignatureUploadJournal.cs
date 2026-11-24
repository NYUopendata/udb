using System.Data;
using System.Text.Json;
using System.Text.Json.Serialization;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Server-owned signature upload attempts on the legacy database: reservation before any file write,
// storage observations per run, and attempt lookup. No school fact changes here.
public sealed class LegacyConsolidatedSignatureUploadJournal(LegacyConsolidatedSqlDatabase database) : ISignatureUploadJournal
{
    private readonly JsonSerializerOptions json = new(JsonSerializerDefaults.Web)
        { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };

    public async Task<SignatureUploadPrepareResult> PrepareAsync(VerificationActor actor, SignatureUploadPlan plan, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var request = SignatureUploadPlanValidation.Copy(actor, plan);
        var target = SignatureUploadPlanValidation.ValidateScope(actor, request.SchoolName, request.AttemptId);
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(cancellationToken);
            var store = new LegacySignatureUploadManifestStore(c, t);
            var result = await store.PrepareAsync(actor, request, store.Resolve(target), null, cancellationToken);
            await t.CommitAsync(cancellationToken);
            return result;
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

    public async Task<PreparedSignatureUpload?> FindAsync(VerificationActor actor, string schoolName, Guid attemptId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var target = SignatureUploadPlanValidation.ValidateScope(actor, schoolName, attemptId);
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            var store = new LegacySignatureUploadManifestStore(c, null);
            return await store.FindAsync(actor, store.Resolve(target), attemptId, cancellationToken);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

    public async Task<SignatureStorageRecordStatus> RecordStorageAsync(VerificationActor actor, PreparedSignatureUpload attempt,
        SignatureStorageObservation observation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(attempt); ArgumentNullException.ThrowIfNull(observation);
        cancellationToken.ThrowIfCancellationRequested();
        var target = SignatureUploadPlanValidation.ValidateScope(actor, attempt.SchoolName, attempt.AttemptId);
        if (observation.RunId == Guid.Empty || !Enum.IsDefined(observation.Outcome)
            || observation.FailedFileId == Guid.Empty || observation.TemporaryId == Guid.Empty
            || (observation.Outcome == SignatureStorageOutcome.FilesVerified && observation.FailedFileId is not null)
            || (observation.Outcome == SignatureStorageOutcome.CleanupRequired) != (observation.TemporaryId is not null))
            throw new ArgumentException("Invalid signature storage observation.");
        // Snapshot the caller's collection before database I/O, then compare with the committed manifest.
        var supplied = JsonSerializer.Serialize(attempt, json);
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(cancellationToken);
            var store = new LegacySignatureUploadManifestStore(c, t);
            var result = await store.RecordStorageAsync(actor, attempt, observation, store.Resolve(target), supplied, cancellationToken);
            if (result == SignatureStorageRecordStatus.Stored) await t.CommitAsync(cancellationToken);
            return result;
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }
}
