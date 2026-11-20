using System.Data;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed partial class SqlSignatureUploadJournal
{
    public async Task<SignatureStorageRecordStatus> RecordStorageAsync(VerificationActor actor, PreparedSignatureUpload attempt,
        SignatureStorageObservation observation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(attempt); ArgumentNullException.ThrowIfNull(observation);
        cancellationToken.ThrowIfCancellationRequested();
        var school = SignatureUploadPlanValidation.ValidateScope(actor, attempt.SchoolName, attempt.AttemptId);
        if (observation.RunId == Guid.Empty || !Enum.IsDefined(observation.Outcome)
            || observation.FailedFileId == Guid.Empty || observation.TemporaryId == Guid.Empty
            || (observation.Outcome == SignatureStorageOutcome.FilesVerified && observation.FailedFileId is not null)
            || (observation.Outcome == SignatureStorageOutcome.CleanupRequired) != (observation.TemporaryId is not null))
            throw new ArgumentException("Invalid signature storage observation.");
        // Snapshot the caller's collection before database I/O, then compare with the committed manifest.
        var supplied = JsonSerializer.Serialize(attempt, Json);
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(cancellationToken);
            var result = await new SqlSignatureUploadManifestStore(c, t)
                .RecordStorageAsync(actor, attempt, observation, school, supplied, cancellationToken);
            if (result == SignatureStorageRecordStatus.Stored) await t.CommitAsync(cancellationToken);
            return result;
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }
}
