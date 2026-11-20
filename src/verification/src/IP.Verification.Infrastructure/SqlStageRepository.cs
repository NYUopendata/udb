using IP.Verification.Domain;
using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlStageRepository : IStageRepository
{
    private readonly IsolatedSqlDatabase database;
    private readonly TimeSpan retention;
    public SqlStageRepository(IsolatedSqlDatabase database, TimeSpan idempotencyRetention)
    {
        if (idempotencyRetention <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(idempotencyRetention));
        this.database = database; retention = idempotencyRetention;
    }

    public async Task<StageSnapshot?> ReadAsync(string name, CancellationToken cancellationToken = default)
    {
        if (!VerificationStageName.TryParse(name, out var resource)) throw new ArgumentException("Invalid stage name.");
        await using var c = await database.OpenAsync(cancellationToken);
        return await ReadStage(c, null, resource!, cancellationToken);
    }

    public async Task<StageCreateResult?> FindReplayAsync(VerificationActor actor, StageCreationWrite request, CancellationToken cancellationToken = default)
    {
        Validate(actor, request);
        if (request.RequestId is null) return null;
        await using var c = await database.OpenAsync(cancellationToken);
        return await ReadReceipt(c, null, actor, request, cancellationToken);
    }

    public async Task<StageCreateResult> CreateAsync(VerificationActor actor, StageCreationWrite request,
        string catalogRevision, CancellationToken cancellationToken = default)
    {
        Validate(actor, request);
        if (string.IsNullOrWhiteSpace(catalogRevision)) throw new ArgumentException("Trusted period revision is required.");
        VerificationStageName.TryParse(request.Name, out var name);
        await using var c = await database.OpenAsync(cancellationToken);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        // A create requestId belongs to the parent, so first and second must share this gate.
        using (var gate = new SqlCommand("""
            SET XACT_ABORT ON;
            DECLARE @result int;
            EXEC @result=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000;
            SELECT @result;
            """, c, t))
        {
            gate.Parameters.Add("@resource", SqlDbType.NVarChar, 255).Value = "verification-stage-create:" + name!.Period;
            if (Convert.ToInt32(await gate.ExecuteScalarAsync(cancellationToken)) < 0)
                throw new InvalidOperationException("Stage creation lock is unavailable.");
        }
        var replay = await ReadReceipt(c, t, actor, request, cancellationToken);
        if (replay is not null) return replay;
        var existing = await ReadStage(c, t, name!, cancellationToken);
        var selected = name!.Stage == "first" ? VerificationStage.First : VerificationStage.Second;
        var work = new VerificationWork(name.Period, existing is null ? [] : [new(selected, existing.OpenTime, existing.CloseTime)], [], []);
        var decision = work.CreateStage(selected, request.OpenTime, request.CloseTime);
        if (decision == StageDecision.AlreadyExists) return new(StageCreateStatus.AlreadyExists, existing);
        if (decision != StageDecision.Created) throw new ArgumentException("Invalid stage window.");
        var created = work.ObserveStage(selected);
        DateTime now;
        using (var clock = new SqlCommand("SELECT SYSUTCDATETIME()", c, t))
            now = DateTime.SpecifyKind((DateTime)(await clock.ExecuteScalarAsync(cancellationToken))!, DateTimeKind.Utc);
        byte[] version;
        using (var insert = new SqlCommand("""
            INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc,CreatedAtUtc,CatalogRevision)
            OUTPUT INSERTED.Version VALUES(@period,@stage,@open,@close,@now,@catalog)
            """, c, t))
        {
            insert.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = name!.Period;
            insert.Parameters.Add("@stage", SqlDbType.VarChar, 6).Value = name.Stage;
            insert.Parameters.Add("@open", SqlDbType.DateTime2).Value = created.Open.UtcDateTime;
            insert.Parameters.Add("@close", SqlDbType.DateTime2).Value = created.Close.UtcDateTime;
            insert.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
            insert.Parameters.Add("@catalog", SqlDbType.NVarChar, -1).Value = catalogRevision;
            version = (byte[])(await insert.ExecuteScalarAsync(cancellationToken))!;
        }
        var response = new StageSnapshot(request.Name, created.Open.ToUniversalTime(), created.Close.ToUniversalTime(),
            "\"" + Convert.ToBase64String(version) + "\"", new DateTimeOffset(now));
        var trace = request.RequestId ?? Guid.NewGuid();
        using (var audit = new SqlCommand("""
            INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,BeforeVersion,AfterVersion,Reason,RequestId,OccurredAtUtc)
            VALUES(@audit,@issuer,@subject,@user,'CreateVerificationStage',@name,NULL,@version,@reason,@request,@now)
            """, c, t))
        {
            audit.Parameters.Add("@audit", SqlDbType.UniqueIdentifier).Value = Guid.NewGuid();
            audit.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
            audit.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            audit.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = actor.LegacyUserKey;
            audit.Parameters.Add("@name", SqlDbType.VarChar, 256).Value = request.Name;
            audit.Parameters.Add("@version", SqlDbType.Binary, 8).Value = version;
            audit.Parameters.Add("@reason", SqlDbType.NVarChar, -1).Value = "Period catalog revision: " + catalogRevision;
            audit.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = trace;
            audit.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
            await audit.ExecuteNonQueryAsync(cancellationToken);
        }
        if (request.RequestId is not null)
        {
            using var receipt = new SqlCommand("""
                DELETE verification.IdempotencyRecord WHERE KeyHash=@key AND ExpiresAtUtc<=@now;
                INSERT verification.IdempotencyRecord(KeyHash,ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,CreatedAtUtc,ExpiresAtUtc)
                VALUES(@key,@issuer,@subject,'CreateVerificationStage',@parent,@request,@payload,@response,@now,@expires)
                """, c, t);
            receipt.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
            receipt.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            receipt.Parameters.Add("@key", SqlDbType.Binary, 32).Value = Key(actor, request);
            receipt.Parameters.Add("@parent", SqlDbType.VarChar, 256).Value = request.Parent;
            receipt.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = trace;
            receipt.Parameters.Add("@payload", SqlDbType.Binary, 32).Value = Payload(request);
            receipt.Parameters.Add("@response", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(response);
            receipt.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
            receipt.Parameters.Add("@expires", SqlDbType.DateTime2).Value = now.Add(retention);
            await receipt.ExecuteNonQueryAsync(cancellationToken);
        }
        await t.CommitAsync(cancellationToken);
        return new(StageCreateStatus.Committed, response);
    }

    private async Task<StageSnapshot?> ReadStage(SqlConnection c, SqlTransaction? t, VerificationStageName name, CancellationToken cancellationToken)
    {
        // When creating, keep the stage/key range locked through audit and receipt commit.
        var sql = t is null
            ? "SELECT OpenTimeUtc,CloseTimeUtc,Version,CreatedAtUtc FROM verification.VerificationStage WHERE PeriodId=@period AND Stage=@stage"
            : "SELECT OpenTimeUtc,CloseTimeUtc,Version,CreatedAtUtc FROM verification.VerificationStage WITH(UPDLOCK,HOLDLOCK) WHERE PeriodId=@period AND Stage=@stage";
        using var cmd = new SqlCommand(sql, c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = name.Period;
        cmd.Parameters.Add("@stage", SqlDbType.VarChar, 6).Value = name.Stage;
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;
        return new(name.Name, Utc(reader.GetDateTime(0)), Utc(reader.GetDateTime(1)),
            "\"" + Convert.ToBase64String((byte[])reader[2]) + "\"", reader.IsDBNull(3) ? null : Utc(reader.GetDateTime(3)));
    }

    private async Task<StageCreateResult?> ReadReceipt(SqlConnection c, SqlTransaction? t,
        VerificationActor actor, StageCreationWrite request, CancellationToken cancellationToken)
    {
        if (request.RequestId is null) return null;
        using var lookup = new SqlCommand("SELECT ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson FROM verification.IdempotencyRecord WHERE KeyHash=@key AND ExpiresAtUtc>SYSUTCDATETIME()", c, t);
        lookup.Parameters.Add("@key", SqlDbType.Binary, 32).Value = Key(actor, request);
        await using var reader = await lookup.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;
        if (reader.GetString(0) != actor.Issuer || reader.GetGuid(1) != actor.Subject || reader.GetString(2) != "CreateVerificationStage"
            || reader.GetString(3) != request.Parent || reader.GetGuid(4) != request.RequestId)
            throw new InvalidOperationException("Stage receipt scope integrity failure.");
        if (!CryptographicOperations.FixedTimeEquals((byte[])reader[5], Payload(request))) return new(StageCreateStatus.RequestIdReused);
        return new(StageCreateStatus.Replayed, JsonSerializer.Deserialize<StageSnapshot>(reader.GetString(6))
            ?? throw new InvalidOperationException("Stage receipt is invalid."));
    }
    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    private static void Validate(VerificationActor actor, StageCreationWrite request)
    {
        ArgumentNullException.ThrowIfNull(actor); ArgumentNullException.ThrowIfNull(request);
        if (!request.IsValid() || actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer) || string.IsNullOrWhiteSpace(actor.LegacyUserKey))
            throw new ArgumentException("Invalid stage creation request or audit identity.");
    }
    private static byte[] Key(VerificationActor actor, StageCreationWrite request)
        => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new[] { actor.Issuer, actor.Subject.ToString("D"), "CreateVerificationStage", request.Parent, request.RequestId!.Value.ToString("D") }));
    // Property names and order are part of the stored PayloadHash contract for existing receipts.
    private sealed record StagePayload(string Name, DateTimeOffset OpenTime, DateTimeOffset CloseTime);
    private static byte[] Payload(StageCreationWrite request)
        => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new StagePayload(request.Name, request.OpenTime.ToUniversalTime(), request.CloseTime.ToUniversalTime())));
}
