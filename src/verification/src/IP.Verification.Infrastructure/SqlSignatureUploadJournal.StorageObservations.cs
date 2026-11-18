using System.Data;
using System.Text.Json;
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
        return await Guard(async () =>
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(cancellationToken);
            byte[] version;
            using (var root = new SqlCommand("SELECT Version FROM verification.SchoolVerification WITH(HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school", c, t))
            {
                Scope(root, school);
                if (await root.ExecuteScalarAsync(cancellationToken) is not byte[] found) return SignatureStorageRecordStatus.NotFound;
                version = found;
            }
            var stored = await Load(c, t, attempt.AttemptId, true, cancellationToken);
            if (stored is null) return SignatureStorageRecordStatus.NotFound;
            if (!Matches(stored, actor, school)) return SignatureStorageRecordStatus.Conflict;
            var committed = Decode(stored, attempt.AttemptId);
            if (supplied != JsonSerializer.Serialize(committed, Json)
                || (observation.FailedFileId is Guid id && !committed.Files.Any(x => x.Id == id)))
                return SignatureStorageRecordStatus.Conflict;
            var reason = JsonSerializer.Serialize(new
            {
                formatVersion = 1, attemptId = attempt.AttemptId, manifestHash = Convert.ToHexString(stored.Hash),
                outcome = observation.Outcome.ToString(), failedFileId = observation.FailedFileId, temporaryId = observation.TemporaryId
            }, Json);
            using (var prior = new SqlCommand("SELECT ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,RequestId,Reason FROM verification.AuditEvent WITH(UPDLOCK,HOLDLOCK) WHERE AuditId=@run", c, t))
            {
                Put(prior, "@run", SqlDbType.UniqueIdentifier, observation.RunId);
                await using var reader = await prior.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                    return reader.GetString(0) == actor.Issuer && reader.GetGuid(1) == actor.Subject && reader.GetString(2) == actor.LegacyUserKey
                        && reader.GetString(3) == "StoreSignatureFiles" && reader.GetString(4) == school.Name
                        && reader.GetGuid(5) == attempt.AttemptId && !reader.IsDBNull(6) && reader.GetString(6) == reason
                        ? SignatureStorageRecordStatus.Existing : SignatureStorageRecordStatus.Conflict;
            }
            using (var insert = new SqlCommand("""
                INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,
                    BeforeVersion,AfterVersion,Reason,RequestId)
                VALUES(@run,@issuer,@subject,@user,'StoreSignatureFiles',@name,@version,@version,@reason,@attempt)
                """, c, t))
            {
                Put(insert, "@run", SqlDbType.UniqueIdentifier, observation.RunId);
                Put(insert, "@issuer", SqlDbType.NVarChar, actor.Issuer, -1);
                Put(insert, "@subject", SqlDbType.UniqueIdentifier, actor.Subject);
                Put(insert, "@user", SqlDbType.NVarChar, actor.LegacyUserKey, -1);
                Put(insert, "@name", SqlDbType.VarChar, school.Name, 256);
                Put(insert, "@version", SqlDbType.Binary, version, 8);
                Put(insert, "@reason", SqlDbType.NVarChar, reason, -1);
                Put(insert, "@attempt", SqlDbType.UniqueIdentifier, attempt.AttemptId);
                await insert.ExecuteNonQueryAsync(cancellationToken);
            }
            await t.CommitAsync(cancellationToken);
            return SignatureStorageRecordStatus.Stored;
        }, cancellationToken);
    }
}
