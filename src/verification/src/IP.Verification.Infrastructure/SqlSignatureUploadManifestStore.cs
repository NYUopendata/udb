using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Uses the caller-owned connection/transaction; never commits or opens a second connection.
// Manifest integrity, ownership and storage observations share this persistence boundary.
internal sealed class SqlSignatureUploadManifestStore(SqlConnection c, SqlTransaction? t)
{
    private readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };

    internal async Task<SignatureUploadPrepareResult> PrepareAsync(VerificationActor actor, SignatureUploadPlan request, VerificationTarget school, CancellationToken cancellationToken)
    {
        // Match the root-before-journal lock order of school mutations. No school fact is updated.
        using (var exists = new SqlCommand("SELECT 1 FROM verification.SchoolVerification WITH(HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school", c, t))
        {
            exists.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            exists.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
            if (await exists.ExecuteScalarAsync(cancellationToken) is null) return new SignatureUploadPrepareResult(SignatureUploadPrepareStatus.SchoolNotFound);
        }
        var stored = await Load(request.AttemptId, true, cancellationToken);
        if (stored is not null)
        {
            if (!Matches(stored, actor, school)) return new SignatureUploadPrepareResult(SignatureUploadPrepareStatus.Conflict);
            var recovered = Decode(stored, request.AttemptId);
            var prior = Plan(recovered);
            if (JsonSerializer.Serialize(prior, Json) != JsonSerializer.Serialize(request, Json))
                return new SignatureUploadPrepareResult(SignatureUploadPrepareStatus.Conflict);
            return new SignatureUploadPrepareResult(SignatureUploadPrepareStatus.Existing, recovered);
        }
        DateTimeOffset now;
        using (var clock = new SqlCommand("SELECT SYSUTCDATETIME()", c, t))
            now = new(DateTime.SpecifyKind((DateTime)(await clock.ExecuteScalarAsync(cancellationToken))!, DateTimeKind.Utc));
        var attempt = new PreparedSignatureUpload(1, request.AttemptId, request.SchoolName, request.RequirementRevision,
            request.SummaryEtag, actor, now, request.Files.Select(x => new ReservedSignatureFile(Guid.NewGuid(), x)).ToArray());
        var json = JsonSerializer.Serialize(attempt, Json);
        using (var insert = new SqlCommand("""
            INSERT verification.SignatureUploadAttempt(AttemptId,PeriodId,SchoolId,FormatVersion,ActorIssuer,ActorSubject,LegacyUserKey,
                RequirementRevision,FileCount,TotalBytes,PayloadHash,ManifestJson,CreatedAtUtc)
            VALUES(@id,@period,@school,1,@issuer,@subject,@user,@revision,@count,@bytes,@hash,@json,@now)
            """, c, t))
        {
            insert.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            insert.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!; insert.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = attempt.AttemptId;
            insert.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer; insert.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            insert.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = actor.LegacyUserKey; insert.Parameters.Add("@revision", SqlDbType.BigInt).Value = request.RequirementRevision;
            insert.Parameters.Add("@count", SqlDbType.Int).Value = request.Files.Count; insert.Parameters.Add("@bytes", SqlDbType.Int).Value = request.Files.Sum(x => x.SizeBytes);
            insert.Parameters.Add("@hash", SqlDbType.Binary, 32).Value = Digest(json); insert.Parameters.Add("@json", SqlDbType.NVarChar, -1).Value = json;
            insert.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime; await insert.ExecuteNonQueryAsync(cancellationToken);
        }
        return new SignatureUploadPrepareResult(SignatureUploadPrepareStatus.Created, attempt);
    }

    internal async Task<PreparedSignatureUpload?> FindAsync(VerificationActor actor, VerificationTarget school,
        Guid attemptId, CancellationToken cancellationToken)
    {
        var stored = await Load(attemptId, false, cancellationToken);
        return stored is not null && Matches(stored, actor, school) ? Decode(stored, attemptId) : null;
    }

    internal async Task<SignatureStorageRecordStatus> RecordStorageAsync(VerificationActor actor,
        PreparedSignatureUpload attempt, SignatureStorageObservation observation, VerificationTarget school,
        string supplied, CancellationToken cancellationToken)
    {
        byte[] version;
        using (var root = new SqlCommand("SELECT Version FROM verification.SchoolVerification WITH(HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school", c, t))
        {
            root.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            root.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
            if (await root.ExecuteScalarAsync(cancellationToken) is not byte[] found) return SignatureStorageRecordStatus.NotFound;
            version = found;
        }
        var stored = await Load(attempt.AttemptId, true, cancellationToken);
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
            prior.Parameters.Add("@run", SqlDbType.UniqueIdentifier).Value = observation.RunId;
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
            insert.Parameters.Add("@run", SqlDbType.UniqueIdentifier).Value = observation.RunId;
            insert.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
            insert.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            insert.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = actor.LegacyUserKey;
            insert.Parameters.Add("@name", SqlDbType.VarChar, 256).Value = school.Name;
            insert.Parameters.Add("@version", SqlDbType.Binary, 8).Value = version;
            insert.Parameters.Add("@reason", SqlDbType.NVarChar, -1).Value = reason;
            insert.Parameters.Add("@attempt", SqlDbType.UniqueIdentifier).Value = attempt.AttemptId;
            await insert.ExecuteNonQueryAsync(cancellationToken);
        }
        return SignatureStorageRecordStatus.Stored;
    }

    internal async Task<(PreparedSignatureUpload Attempt, byte[] Hash)?> LoadForSubmissionAsync(VerificationActor actor, VerificationTarget school, Guid attemptId, CancellationToken ct)
    {
        var stored = await Load(attemptId, true, ct);
        return stored is not null && Matches(stored, actor, school) ? (Decode(stored, attemptId), stored.Hash) : null;
    }

    // A verifier confirms a captured immutable manifest, not the current school root. No update locks are needed.
    internal async Task<(PreparedSignatureUpload Attempt, byte[] Hash)?> LoadForVerificationAsync(VerificationActor actor, VerificationTarget school, Guid attemptId, CancellationToken ct)
    {
        var stored = await Load(attemptId, false, ct);
        if (stored is null || !Matches(stored, actor, school)) return null;
        // Catch only the pure integrity decoder. SQL/target/programming failures outside it remain observable.
        try { return (Decode(stored, attemptId), stored.Hash); }
        catch (InvalidOperationException) { return null; }
    }

    private sealed record Stored(string Period, string School, int Format, VerificationActor Actor, long Requirement,
        int Count, int Bytes, byte[] Hash, string Json, DateTimeOffset CreatedAt);

    private async Task<Stored?> Load(Guid id, bool lockForInsert, CancellationToken ct)
    {
        // Only the fixed internal lock hint varies; request values remain parameters.
        var hint = lockForInsert ? " WITH(UPDLOCK,HOLDLOCK)" : "";
        using var cmd = new SqlCommand("SELECT PeriodId,SchoolId,FormatVersion,ActorIssuer,ActorSubject,LegacyUserKey,RequirementRevision,FileCount,TotalBytes,PayloadHash,ManifestJson,CreatedAtUtc FROM verification.SignatureUploadAttempt" + hint + " WHERE AttemptId=@id", c, t);
        cmd.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? new(r.GetString(0), r.GetString(1), r.GetInt32(2), new(r.GetString(3), r.GetGuid(4), r.GetString(5)),
            r.GetInt64(6), r.GetInt32(7), r.GetInt32(8), (byte[])r[9], r.GetString(10), new(DateTime.SpecifyKind(r.GetDateTime(11), DateTimeKind.Utc))) : null;
    }

    private static bool Matches(Stored row, VerificationActor actor, VerificationTarget school)
        => row.Period == school.Period && row.School == school.School && row.Actor.Issuer == actor.Issuer && row.Actor.Subject == actor.Subject;

    private PreparedSignatureUpload Decode(Stored row, Guid id)
    {
        if (!CryptographicOperations.FixedTimeEquals(row.Hash, Digest(row.Json))) throw Corrupt();
        try
        {
            var a = JsonSerializer.Deserialize<PreparedSignatureUpload>(row.Json, Json);
            if (a is null || a.FormatVersion != 1 || row.Format != 1 || a.AttemptId != id || a.Actor != row.Actor
                || a.SchoolName != $"verificationPeriods/{row.Period}/schoolVerifications/{row.School}"
                || a.RequirementRevision != row.Requirement || a.CreatedAt != row.CreatedAt || a.CreatedAt == default
                || a.CreatedAt.Offset != TimeSpan.Zero || a.Files is null || a.Files.Count != row.Count
                || a.Files.Any(x => x is null || x.Id == Guid.Empty || x.File is null)
                || a.Files.Select(x => x.Id).Distinct().Count() != a.Files.Count) throw Corrupt();
            var plan = SignatureUploadPlanValidation.Copy(a.Actor, Plan(a));
            if (plan.Files.Sum(x => x.SizeBytes) != row.Bytes || !plan.Files.SequenceEqual(a.Files.Select(x => x.File))) throw Corrupt();
            return a;
        }
        catch (Exception e) when (e is JsonException or ArgumentException) { throw Corrupt(); }
    }

    private SignatureUploadPlan Plan(PreparedSignatureUpload a)
        => new(a.AttemptId, a.SchoolName, a.RequirementRevision, a.SummaryEtag, a.Files.Select(x => x.File).ToArray());
    private static byte[] Digest(string value) => SHA256.HashData(Encoding.UTF8.GetBytes(value));
    private static InvalidOperationException Corrupt() => new("Signature upload journal integrity failure.");
}
