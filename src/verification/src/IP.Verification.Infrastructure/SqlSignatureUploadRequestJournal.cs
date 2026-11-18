using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlSignatureUploadRequestJournal : ISignatureUploadRequestJournal
{
    private const string Operation = "PrepareSignatureUpload";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
    private readonly IsolatedSqlDatabase database;
    private readonly TimeSpan minimumRetention;

    public SqlSignatureUploadRequestJournal(IsolatedSqlDatabase database, TimeSpan minimumRetention)
    {
        if (minimumRetention <= TimeSpan.Zero || minimumRetention >= DateTimeOffset.MaxValue - DateTimeOffset.UtcNow)
            throw new ArgumentOutOfRangeException(nameof(minimumRetention));
        this.database = database; this.minimumRetention = minimumRetention;
    }

    public async Task<SignatureUploadPrepareResult> PrepareRequestAsync(VerificationActor actor, SignatureUploadRequestPlan request,
        CancellationToken cancellationToken = default)
        => await Execute(actor, request, true, cancellationToken) ?? throw new InvalidOperationException("Missing preparation result.");

    public Task<SignatureUploadPrepareResult?> FindRequestAsync(VerificationActor actor, SignatureUploadRequestPlan request,
        CancellationToken cancellationToken = default) => Execute(actor, request, false, cancellationToken);

    private async Task<SignatureUploadPrepareResult?> Execute(VerificationActor actor, SignatureUploadRequestPlan request,
        bool create, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request); cancellationToken.ThrowIfCancellationRequested();
        if (request.RequestId is Guid id)
        {
            var text = id.ToString("D");
            if (text[14] != '4' || !"89ab".Contains(text[19])) throw new ArgumentException("requestId must be UUIDv4 when supplied.");
        }
        var plan = SignatureUploadPlanValidation.Copy(actor,
            new(Guid.NewGuid(), request.SchoolName, request.RequirementRevision, request.SummaryEtag, request.Files));
        var school = SignatureUploadPlanValidation.ValidateScope(actor, plan.SchoolName, plan.AttemptId);
        if (request.RequestId is null)
            return create ? await new SqlSignatureUploadJournal(database).PrepareAsync(actor, plan, cancellationToken) : null;
        var key = SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new[] {
            actor.Issuer, actor.Subject.ToString("D"), Operation, plan.SchoolName, request.RequestId.Value.ToString("D") }));
        var payload = Payload(plan);
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            // Same root -> binding -> manifest order for every request; no file I/O inside this transaction.
            using (var root = new SqlCommand("SET XACT_ABORT ON; SELECT 1 FROM verification.SchoolVerification WITH(HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school", c, t))
            {
                Put(root, "@period", SqlDbType.VarChar, school.Period, 63); Put(root, "@school", SqlDbType.VarChar, school.School!, 63);
                if (await root.ExecuteScalarAsync(cancellationToken) is null)
                    return create ? new(SignatureUploadPrepareStatus.SchoolNotFound) : null;
            }
            Binding? binding = null;
            using (var lookup = new SqlCommand("""
                SELECT ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson
                FROM verification.IdempotencyRecord WITH(UPDLOCK,HOLDLOCK) WHERE KeyHash=@key
                """, c, t))
            {
                Put(lookup, "@key", SqlDbType.Binary, key, 32);
                await using var r = await lookup.ExecuteReaderAsync(cancellationToken);
                if (await r.ReadAsync(cancellationToken))
                {
                    if (r.GetString(0) != actor.Issuer || r.GetGuid(1) != actor.Subject || r.GetString(2) != Operation
                        || r.GetString(3) != plan.SchoolName || r.GetGuid(4) != request.RequestId) throw Corrupt();
                    if (!CryptographicOperations.FixedTimeEquals((byte[])r[5], payload)) return new(SignatureUploadPrepareStatus.Conflict);
                    binding = Decode(r.GetString(6));
                }
            }
            if (binding is not null)
            {
                // An expired but retained mapping still owns its attempt. Expiry alone does not license duplication.
                var stored = await SqlSignatureUploadJournal.LoadForSubmissionAsync(c, t, actor, school, binding.AttemptId, cancellationToken);
                if (stored is null || binding.ManifestHash != Convert.ToHexString(stored.Value.Hash)) throw Corrupt();
                var a = stored.Value.Attempt;
                if (!CryptographicOperations.FixedTimeEquals(payload, Payload(new(a.AttemptId, a.SchoolName,
                    a.RequirementRevision, a.SummaryEtag, a.Files.Select(x => x.File).ToArray())))) throw Corrupt();
                return new(SignatureUploadPrepareStatus.Existing, a);
            }
            if (!create) return null;
            var prepared = await SqlSignatureUploadJournal.PrepareWithinTransactionAsync(c, t, actor, plan, school, cancellationToken);
            if (prepared.Status != SignatureUploadPrepareStatus.Created || prepared.Attempt is null)
                throw new InvalidOperationException("Unable to reserve a new server-owned signature attempt.");
            var manifest = await SqlSignatureUploadJournal.LoadForSubmissionAsync(c, t, actor, school, plan.AttemptId, cancellationToken)
                ?? throw Corrupt();
            using (var insert = new SqlCommand("""
                INSERT verification.IdempotencyRecord(KeyHash,ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,
                    PayloadHash,ResponseJson,CreatedAtUtc,ExpiresAtUtc)
                VALUES(@key,@issuer,@subject,@operation,@school,@request,@payload,@response,@now,@expires)
                """, c, t))
            {
                Put(insert, "@key", SqlDbType.Binary, key, 32); Put(insert, "@issuer", SqlDbType.NVarChar, actor.Issuer, -1);
                Put(insert, "@subject", SqlDbType.UniqueIdentifier, actor.Subject); Put(insert, "@operation", SqlDbType.VarChar, Operation, 64);
                Put(insert, "@school", SqlDbType.VarChar, plan.SchoolName, 256); Put(insert, "@request", SqlDbType.UniqueIdentifier, request.RequestId.Value);
                Put(insert, "@payload", SqlDbType.Binary, payload, 32);
                Put(insert, "@response", SqlDbType.NVarChar, JsonSerializer.Serialize(new Binding(1, plan.AttemptId, Convert.ToHexString(manifest.Hash)), Json), -1);
                Put(insert, "@now", SqlDbType.DateTime2, prepared.Attempt.CreatedAt.UtcDateTime);
                Put(insert, "@expires", SqlDbType.DateTime2, prepared.Attempt.CreatedAt.Add(minimumRetention).UtcDateTime);
                await insert.ExecuteNonQueryAsync(cancellationToken);
            }
            await t.CommitAsync(cancellationToken);
            return prepared;
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

    private sealed record Binding(int FormatVersion, Guid AttemptId, string ManifestHash);
    private static Binding Decode(string json)
    {
        try
        {
            var value = JsonSerializer.Deserialize<Binding>(json, Json);
            return value is not null && value.FormatVersion == 1 && value.AttemptId != Guid.Empty
                && value.ManifestHash is { Length: 64 } && value.ManifestHash.All(Uri.IsHexDigit) ? value : throw Corrupt();
        }
        catch (JsonException) { throw Corrupt(); }
    }
    private static byte[] Payload(SignatureUploadPlan plan) => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
        new { plan.SchoolName, plan.RequirementRevision, plan.SummaryEtag, plan.Files }, Json));
    private static InvalidOperationException Corrupt() => new("Signature request binding integrity failure.");
    private static void Put(SqlCommand c, string name, SqlDbType type, object value, int size = 0)
    { var p = size == 0 ? c.Parameters.Add(name, type) : c.Parameters.Add(name, type, size); p.Value = value; }
}
