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

// Signature upload attempts on the legacy database. Uses the caller-owned connection/transaction; never commits.
// Lock order matches school mutations: the school-period SIGNATURE row, then the attempt journal.
// An attempt is a write-ahead reservation, not a submission: SIGNATURE, SIGNATURE_LOG and SYS_B_FILE are untouched.
internal sealed class LegacySignatureUploadManifestStore(SqlConnection c, SqlTransaction? t)
{
    private readonly JsonSerializerOptions json = new(JsonSerializerDefaults.Web)
        { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
    private readonly LegacyResourceIdentifier ids = new();

    internal sealed record LegacySchool(string Period, string School, string Name);

    internal LegacySchool Resolve(VerificationTarget school)
        => ids.TryDecode(school.Period, out var period) && ids.TryDecode(school.School!, out var key)
            ? new(period, key, school.Name) : throw new ArgumentException("Invalid legacy school identifier.");

    internal async Task<bool> LockSchoolAsync(LegacySchool school, CancellationToken token)
    {
        using var root = new SqlCommand("""
            SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE WITH(HOLDLOCK)
            WHERE PERIOD_KEY=@period AND UNIVERSITY_KEY=@school AND SECTION=N'First'
                AND REQUIREMENT_REVISION IS NOT NULL AND ACTIVE=N'Y'
            """, c, t);
        root.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = school.Period;
        root.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school.School;
        return (int)(await root.ExecuteScalarAsync(token))! == 1;
    }

    internal sealed record RequestBinding(Guid RequestId, byte[] Key, byte[] Payload, TimeSpan Retention);

    internal async Task<SignatureUploadPrepareResult> PrepareAsync(VerificationActor actor, SignatureUploadPlan request,
        LegacySchool school, RequestBinding? binding, CancellationToken token)
    {
        if (!await LockSchoolAsync(school, token)) return new(SignatureUploadPrepareStatus.SchoolNotFound);
        var stored = await Load(request.AttemptId, true, token);
        if (stored is not null)
        {
            if (!Matches(stored, actor, school)) return new(SignatureUploadPrepareStatus.Conflict);
            var recovered = Decode(stored, request.AttemptId, school);
            if (JsonSerializer.Serialize(Plan(recovered), json) != JsonSerializer.Serialize(request, json))
                return new(SignatureUploadPrepareStatus.Conflict);
            return new(SignatureUploadPrepareStatus.Existing, recovered);
        }
        var now = await Now(token);
        var attempt = new PreparedSignatureUpload(1, request.AttemptId, request.SchoolName, request.RequirementRevision,
            request.SummaryEtag, actor, now, request.Files.Select(x => new ReservedSignatureFile(Guid.NewGuid(), x)).ToArray());
        var manifest = JsonSerializer.Serialize(attempt, json);
        using var insert = new SqlCommand("""
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT(ATTEMPT_KEY,PERIOD_KEY,UNIVERSITY_KEY,SECTION,FORMAT_VERSION,
                ACTOR_ISSUER,ACTOR_SUBJECT,TRX_USER_KEY,REQUIREMENT_REVISION,FILE_COUNT,TOTAL_BYTES,MANIFEST_SHA256,
                MANIFEST_JSON,CREATED_AT_UTC,REQUEST_ID,REQUEST_KEY_SHA256,REQUEST_PAYLOAD_SHA256,REQUEST_EXPIRES_AT_UTC)
            VALUES(@attempt,@period,@school,N'First',1,@issuer,@subject,@user,@revision,@count,@bytes,@hash,@json,@now,
                @request,@key,@payload,@expires)
            """, c, t);
        insert.Parameters.Add("@attempt", SqlDbType.UniqueIdentifier).Value = attempt.AttemptId;
        insert.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = school.Period;
        insert.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school.School;
        insert.Parameters.Add("@issuer", SqlDbType.NVarChar, 512).Value = actor.Issuer;
        insert.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
        insert.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = actor.LegacyUserKey;
        insert.Parameters.Add("@revision", SqlDbType.BigInt).Value = request.RequirementRevision;
        insert.Parameters.Add("@count", SqlDbType.Int).Value = request.Files.Count;
        insert.Parameters.Add("@bytes", SqlDbType.Int).Value = request.Files.Sum(x => x.SizeBytes);
        insert.Parameters.Add("@hash", SqlDbType.Binary, 32).Value = Digest(manifest);
        insert.Parameters.Add("@json", SqlDbType.NVarChar, -1).Value = manifest;
        insert.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
        insert.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = (object?)binding?.RequestId ?? DBNull.Value;
        insert.Parameters.Add("@key", SqlDbType.Binary, 32).Value = (object?)binding?.Key ?? DBNull.Value;
        insert.Parameters.Add("@payload", SqlDbType.Binary, 32).Value = (object?)binding?.Payload ?? DBNull.Value;
        insert.Parameters.Add("@expires", SqlDbType.DateTime2).Value = binding is null ? DBNull.Value : now.Add(binding.Retention).UtcDateTime;
        await insert.ExecuteNonQueryAsync(token);
        return new(SignatureUploadPrepareStatus.Created, attempt);
    }

    // The binding owns its attempt even after its retention elapsed; expiry never licenses a duplicate attempt.
    // Returns the stored payload hash with an existing attempt so the caller can verify the plan it owns.
    internal async Task<(SignatureUploadPrepareResult Result, byte[] StoredPayload)?> FindBindingAsync(VerificationActor actor,
        LegacySchool school, RequestBinding binding, CancellationToken token)
    {
        Guid? attemptId = null; byte[]? payload = null;
        using (var lookup = new SqlCommand("""
            SELECT ATTEMPT_KEY,REQUEST_PAYLOAD_SHA256,REQUEST_ID,PERIOD_KEY,UNIVERSITY_KEY,ACTOR_ISSUER,ACTOR_SUBJECT
            FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT WITH(UPDLOCK,HOLDLOCK) WHERE REQUEST_KEY_SHA256=@key
            """, c, t))
        {
            lookup.Parameters.Add("@key", SqlDbType.Binary, 32).Value = binding.Key;
            await using var r = await lookup.ExecuteReaderAsync(token);
            if (await r.ReadAsync(token))
            {
                if (r.GetGuid(2) != binding.RequestId || r.GetString(3) != school.Period || r.GetString(4) != school.School
                    || r.GetString(5) != actor.Issuer || r.GetGuid(6) != actor.Subject) throw Corrupt();
                attemptId = r.GetGuid(0); payload = (byte[])r[1];
            }
        }
        if (attemptId is null) return null;
        if (!CryptographicOperations.FixedTimeEquals(payload!, binding.Payload)) return (new(SignatureUploadPrepareStatus.Conflict), payload!);
        var stored = await Load(attemptId.Value, true, token) ?? throw Corrupt();
        return (new(SignatureUploadPrepareStatus.Existing, Decode(stored, attemptId.Value, school)), payload!);
    }

    internal async Task<PreparedSignatureUpload?> FindAsync(VerificationActor actor, LegacySchool school, Guid attemptId, CancellationToken token)
    {
        var stored = await Load(attemptId, false, token);
        return stored is not null && Matches(stored, actor, school) ? Decode(stored, attemptId, school) : null;
    }

    internal async Task<(PreparedSignatureUpload Attempt, byte[] Hash)?> LoadForSubmissionAsync(VerificationActor actor,
        LegacySchool school, Guid attemptId, CancellationToken token)
    {
        var stored = await Load(attemptId, true, token);
        return stored is not null && Matches(stored, actor, school) ? (Decode(stored, attemptId, school), stored.Hash) : null;
    }

    // A history reader confirms a captured immutable manifest, not the current school row; no update locks.
    internal async Task<PreparedSignatureUpload?> LoadForVerificationAsync(VerificationActor actor, LegacySchool school,
        Guid attemptId, CancellationToken token)
    {
        var stored = await Load(attemptId, false, token);
        if (stored is null || !Matches(stored, actor, school)) return null;
        // Catch only the pure integrity decoder; SQL and programming failures outside it stay observable.
        try { return Decode(stored, attemptId, school); }
        catch (InvalidOperationException) { return null; }
    }

    internal async Task<SignatureStorageRecordStatus> RecordStorageAsync(VerificationActor actor, PreparedSignatureUpload attempt,
        SignatureStorageObservation observation, LegacySchool school, string supplied, CancellationToken token)
    {
        if (!await LockSchoolAsync(school, token)) return SignatureStorageRecordStatus.NotFound;
        var stored = await Load(attempt.AttemptId, true, token);
        if (stored is null) return SignatureStorageRecordStatus.NotFound;
        if (!Matches(stored, actor, school)) return SignatureStorageRecordStatus.Conflict;
        var committed = Decode(stored, attempt.AttemptId, school);
        if (supplied != JsonSerializer.Serialize(committed, json)
            || (observation.FailedFileId is Guid id && !committed.Files.Any(x => x.Id == id)))
            return SignatureStorageRecordStatus.Conflict;
        var reason = JsonSerializer.Serialize(new StorageReason(1, attempt.AttemptId, Convert.ToHexString(stored.Hash),
            observation.Outcome.ToString(), observation.FailedFileId, observation.TemporaryId), json);
        using (var prior = new SqlCommand("""
            SELECT ATTEMPT_KEY,ACTOR_ISSUER,ACTOR_SUBJECT,TRX_USER_KEY,REASON_JSON
            FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT_LOG WITH(UPDLOCK,HOLDLOCK) WHERE RUN_KEY=@run
            """, c, t))
        {
            prior.Parameters.Add("@run", SqlDbType.UniqueIdentifier).Value = observation.RunId;
            await using var r = await prior.ExecuteReaderAsync(token);
            if (await r.ReadAsync(token))
                return r.GetGuid(0) == attempt.AttemptId && r.GetString(1) == actor.Issuer && r.GetGuid(2) == actor.Subject
                    && r.GetString(3) == actor.LegacyUserKey && r.GetString(4) == reason
                    ? SignatureStorageRecordStatus.Existing : SignatureStorageRecordStatus.Conflict;
        }
        using var insert = new SqlCommand("""
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT_LOG(RUN_KEY,ATTEMPT_KEY,ACTOR_ISSUER,ACTOR_SUBJECT,TRX_USER_KEY,
                REASON_JSON,RECORDED_AT_UTC)
            VALUES(@run,@attempt,@issuer,@subject,@user,@reason,SYSUTCDATETIME())
            """, c, t);
        insert.Parameters.Add("@run", SqlDbType.UniqueIdentifier).Value = observation.RunId;
        insert.Parameters.Add("@attempt", SqlDbType.UniqueIdentifier).Value = attempt.AttemptId;
        insert.Parameters.Add("@issuer", SqlDbType.NVarChar, 512).Value = actor.Issuer;
        insert.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
        insert.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = actor.LegacyUserKey;
        insert.Parameters.Add("@reason", SqlDbType.NVarChar, -1).Value = reason;
        await insert.ExecuteNonQueryAsync(token);
        return SignatureStorageRecordStatus.Stored;
    }

    // Property names and order are the stored observation contract compared on replay.
    private sealed record StorageReason(int FormatVersion, Guid AttemptId, string ManifestHash, string Outcome,
        Guid? FailedFileId, Guid? TemporaryId);

    private sealed record Stored(string Period, string School, int Format, VerificationActor Actor, long Requirement,
        int Count, int Bytes, byte[] Hash, string Json, DateTimeOffset CreatedAt);

    private async Task<Stored?> Load(Guid id, bool lockForUpdate, CancellationToken token)
    {
        // Only the fixed internal lock hint varies; request values remain parameters.
        using var command = new SqlCommand("""
            SELECT PERIOD_KEY,UNIVERSITY_KEY,FORMAT_VERSION,ACTOR_ISSUER,ACTOR_SUBJECT,TRX_USER_KEY,REQUIREMENT_REVISION,
                FILE_COUNT,TOTAL_BYTES,MANIFEST_SHA256,MANIFEST_JSON,CREATED_AT_UTC
            FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT
            """ + (lockForUpdate ? " WITH(UPDLOCK,HOLDLOCK)" : "") + " WHERE ATTEMPT_KEY=@id", c, t);
        command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
        await using var r = await command.ExecuteReaderAsync(token);
        return await r.ReadAsync(token)
            ? new(r.GetString(0), r.GetString(1), r.GetInt32(2), new(r.GetString(3), r.GetGuid(4), r.GetString(5)), r.GetInt64(6),
                r.GetInt32(7), r.GetInt32(8), (byte[])r[9], r.GetString(10), new(DateTime.SpecifyKind(r.GetDateTime(11), DateTimeKind.Utc)))
            : null;
    }

    private bool Matches(Stored row, VerificationActor actor, LegacySchool school)
        => row.Period == school.Period && row.School == school.School && row.Actor.Issuer == actor.Issuer && row.Actor.Subject == actor.Subject;

    private PreparedSignatureUpload Decode(Stored row, Guid id, LegacySchool school)
    {
        if (!CryptographicOperations.FixedTimeEquals(row.Hash, Digest(row.Json))) throw Corrupt();
        try
        {
            var a = JsonSerializer.Deserialize<PreparedSignatureUpload>(row.Json, json);
            if (a is null || a.FormatVersion != 1 || row.Format != 1 || a.AttemptId != id || a.Actor != row.Actor
                || a.SchoolName != school.Name || a.RequirementRevision != row.Requirement || a.CreatedAt != row.CreatedAt
                || a.CreatedAt == default || a.CreatedAt.Offset != TimeSpan.Zero || a.Files is null || a.Files.Count != row.Count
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

    private async Task<DateTimeOffset> Now(CancellationToken token)
    {
        using var clock = new SqlCommand("SELECT SYSUTCDATETIME()", c, t);
        return new(DateTime.SpecifyKind((DateTime)(await clock.ExecuteScalarAsync(token))!, DateTimeKind.Utc));
    }
    private static byte[] Digest(string value) => SHA256.HashData(Encoding.UTF8.GetBytes(value));
    private static InvalidOperationException Corrupt() => new("Signature upload journal integrity failure.");
}
