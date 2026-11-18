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

public sealed partial class SqlSignatureUploadJournal(IsolatedSqlDatabase database) : ISignatureUploadJournal
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };

    public async Task<SignatureUploadPrepareResult> PrepareAsync(VerificationActor actor, SignatureUploadPlan plan, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var request = SignatureUploadPlanValidation.Copy(actor, plan);
        var school = SignatureUploadPlanValidation.ValidateScope(actor, request.SchoolName, request.AttemptId);
        return await Guard(async () =>
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(cancellationToken);
            var result = await PrepareWithinTransactionAsync(c, t, actor, request, school, cancellationToken);
            await t.CommitAsync(cancellationToken);
            return result;
        }, cancellationToken);
    }

    internal static async Task<SignatureUploadPrepareResult> PrepareWithinTransactionAsync(SqlConnection c, SqlTransaction t,
        VerificationActor actor, SignatureUploadPlan request, VerificationTarget school, CancellationToken cancellationToken)
    {
        // Match the root-before-journal lock order of school mutations. No school fact is updated.
        using (var exists = new SqlCommand("SELECT 1 FROM verification.SchoolVerification WITH(HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school", c, t))
        {
            Scope(exists, school);
            if (await exists.ExecuteScalarAsync(cancellationToken) is null) return new SignatureUploadPrepareResult(SignatureUploadPrepareStatus.SchoolNotFound);
        }
        var stored = await Load(c, t, request.AttemptId, true, cancellationToken);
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
            Scope(insert, school); Put(insert, "@id", SqlDbType.UniqueIdentifier, attempt.AttemptId);
            Put(insert, "@issuer", SqlDbType.NVarChar, actor.Issuer, -1); Put(insert, "@subject", SqlDbType.UniqueIdentifier, actor.Subject);
            Put(insert, "@user", SqlDbType.NVarChar, actor.LegacyUserKey, -1); Put(insert, "@revision", SqlDbType.BigInt, request.RequirementRevision);
            Put(insert, "@count", SqlDbType.Int, request.Files.Count); Put(insert, "@bytes", SqlDbType.Int, request.Files.Sum(x => x.SizeBytes));
            Put(insert, "@hash", SqlDbType.Binary, Digest(json), 32); Put(insert, "@json", SqlDbType.NVarChar, json, -1);
            Put(insert, "@now", SqlDbType.DateTime2, now.UtcDateTime); await insert.ExecuteNonQueryAsync(cancellationToken);
        }
        return new SignatureUploadPrepareResult(SignatureUploadPrepareStatus.Created, attempt);
    }

    public async Task<PreparedSignatureUpload?> FindAsync(VerificationActor actor, string schoolName, Guid attemptId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var school = SignatureUploadPlanValidation.ValidateScope(actor, schoolName, attemptId);
        return await Guard(async () =>
        {
            await using var c = await database.OpenAsync(cancellationToken);
            var stored = await Load(c, null, attemptId, false, cancellationToken);
            return stored is not null && Matches(stored, actor, school) ? Decode(stored, attemptId) : null;
        }, cancellationToken);
    }

    internal static async Task<(PreparedSignatureUpload Attempt, byte[] Hash)?> LoadForSubmissionAsync(SqlConnection c,
        SqlTransaction t, VerificationActor actor, VerificationTarget school, Guid attemptId, CancellationToken ct)
    {
        var stored = await Load(c, t, attemptId, true, ct);
        return stored is not null && Matches(stored, actor, school) ? (Decode(stored, attemptId), stored.Hash) : null;
    }

    // A verifier confirms a captured immutable manifest, not the current school root. No update locks are needed.
    internal static async Task<(PreparedSignatureUpload Attempt, byte[] Hash)?> LoadForVerificationAsync(SqlConnection c,
        SqlTransaction t, VerificationActor actor, VerificationTarget school, Guid attemptId, CancellationToken ct)
    {
        var stored = await Load(c, t, attemptId, false, ct);
        if (stored is null || !Matches(stored, actor, school)) return null;
        // Catch only the pure integrity decoder. SQL/target/programming failures outside it remain observable.
        try { return (Decode(stored, attemptId), stored.Hash); }
        catch (InvalidOperationException) { return null; }
    }

    private sealed record Stored(string Period, string School, int Format, VerificationActor Actor, long Requirement,
        int Count, int Bytes, byte[] Hash, string Json, DateTimeOffset CreatedAt);

    private static async Task<Stored?> Load(SqlConnection c, SqlTransaction? t, Guid id, bool lockForInsert, CancellationToken ct)
    {
        // Only the fixed internal lock hint varies; request values remain parameters.
        var hint = lockForInsert ? " WITH(UPDLOCK,HOLDLOCK)" : "";
        using var cmd = new SqlCommand("SELECT PeriodId,SchoolId,FormatVersion,ActorIssuer,ActorSubject,LegacyUserKey,RequirementRevision,FileCount,TotalBytes,PayloadHash,ManifestJson,CreatedAtUtc FROM verification.SignatureUploadAttempt" + hint + " WHERE AttemptId=@id", c, t);
        Put(cmd, "@id", SqlDbType.UniqueIdentifier, id);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? new(r.GetString(0), r.GetString(1), r.GetInt32(2), new(r.GetString(3), r.GetGuid(4), r.GetString(5)),
            r.GetInt64(6), r.GetInt32(7), r.GetInt32(8), (byte[])r[9], r.GetString(10), new(DateTime.SpecifyKind(r.GetDateTime(11), DateTimeKind.Utc))) : null;
    }

    private static bool Matches(Stored row, VerificationActor actor, VerificationTarget school)
        => row.Period == school.Period && row.School == school.School && row.Actor.Issuer == actor.Issuer && row.Actor.Subject == actor.Subject;

    private static PreparedSignatureUpload Decode(Stored row, Guid id)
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

    private static SignatureUploadPlan Plan(PreparedSignatureUpload a)
        => new(a.AttemptId, a.SchoolName, a.RequirementRevision, a.SummaryEtag, a.Files.Select(x => x.File).ToArray());
    private static byte[] Digest(string value) => SHA256.HashData(Encoding.UTF8.GetBytes(value));
    private static InvalidOperationException Corrupt() => new("Signature upload journal integrity failure.");
    private static void Scope(SqlCommand cmd, VerificationTarget school)
    { Put(cmd, "@period", SqlDbType.VarChar, school.Period, 63); Put(cmd, "@school", SqlDbType.VarChar, school.School!, 63); }
    private static void Put(SqlCommand cmd, string name, SqlDbType type, object value, int size = 0)
    { var parameter = size == 0 ? cmd.Parameters.Add(name, type) : cmd.Parameters.Add(name, type, size); parameter.Value = value; }

    private static async Task<T> Guard<T>(Func<Task<T>> action, CancellationToken ct)
    {
        try { return await action(); }
        catch (SqlException) when (ct.IsCancellationRequested) { throw new OperationCanceledException(ct); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }
}
