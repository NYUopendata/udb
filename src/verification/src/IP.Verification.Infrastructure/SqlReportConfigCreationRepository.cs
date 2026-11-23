using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlReportConfigCreationRepository : IReportConfigCreationRepository
{
    private readonly IsolatedSqlDatabase database;
    private readonly TimeSpan retention;
    public SqlReportConfigCreationRepository(IsolatedSqlDatabase database, TimeSpan idempotencyRetention)
    {
        if (idempotencyRetention <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(idempotencyRetention));
        this.database = database; retention = idempotencyRetention;
    }

    public async Task<ConfigCreateResult?> FindReplayAsync(VerificationActor actor, ReportConfigCreationWrite request, CancellationToken cancellationToken)
    {
        Validate(actor, request);
        if (request.RequestId is null) return null;
        await using var c = await database.OpenAsync(cancellationToken);
        return await ReadReceipt(c, null, actor, request, cancellationToken);
    }

    public async Task<ConfigCreateResult> CreateAsync(VerificationActor actor, ReportConfigCreationWrite request,
        string catalogRevision, CancellationToken cancellationToken)
    {
        Validate(actor, request);
        if (string.IsNullOrWhiteSpace(catalogRevision)) throw new ArgumentException("Trusted catalog revision is required.");
        ReportConfigName.TryParse(request.Name, out var name);
        await using var c = await database.OpenAsync(cancellationToken);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        // Serialize configuration creation within a period, including cross-stage duplicate IDs.
        using (var gate = new SqlCommand("""
            SET XACT_ABORT ON;
            DECLARE @result int;
            EXEC @result=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000;
            SELECT @result;
            """, c, t))
        {
            gate.Parameters.Add("@resource", SqlDbType.NVarChar, 255).Value = "verification-config-create:" + name!.Period;
            if (Convert.ToInt32(await gate.ExecuteScalarAsync(cancellationToken)) < 0)
                throw new InvalidOperationException("Configuration creation lock is unavailable.");
        }
        var replay = await ReadReceipt(c, t, actor, request, cancellationToken);
        if (replay is not null) return replay;
        DateTime close;
        using (var stage = new SqlCommand("SELECT CloseTimeUtc FROM verification.VerificationStage WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@period AND Stage=@stage", c, t))
        {
            stage.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = name!.Period;
            stage.Parameters.Add("@stage", SqlDbType.VarChar, 6).Value = request.Section;
            if (await stage.ExecuteScalarAsync(cancellationToken) is not DateTime value) return new(ConfigCreateStatus.StageMissing);
            close = value;
        }
        using (var existing = new SqlCommand("SELECT TOP(1) ConfigId,ReportId,Stage,State,Version,ClosedAtUtc,DisplayOrder,CreatedAtUtc,UpdatedAtUtc FROM verification.ReportConfig WITH(UPDLOCK,HOLDLOCK) WHERE PeriodId=@period AND (ConfigId=@config OR (Stage=@stage AND ReportId=@report)) ORDER BY CASE WHEN ConfigId=@config THEN 0 ELSE 1 END", c, t))
        {
            existing.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = name!.Period;
            existing.Parameters.Add("@config", SqlDbType.VarChar, 63).Value = name.Config;
            existing.Parameters.Add("@report", SqlDbType.VarChar, 63).Value = request.ReportId;
            existing.Parameters.Add("@stage", SqlDbType.VarChar, 6).Value = request.Section;
            await using var reader = await existing.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
                return new(ConfigCreateStatus.AlreadyExists, new(request.Parent + "/reportConfigs/" + reader.GetString(0),
                    reader.GetString(1), reader.GetString(2), reader.GetString(3), "\"" + Convert.ToBase64String((byte[])reader[4]) + "\"",
                    reader.IsDBNull(5) ? null : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(5), DateTimeKind.Utc)),
                    reader.IsDBNull(6) ? null : reader.GetInt32(6),
                    reader.IsDBNull(7) ? null : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(7), DateTimeKind.Utc)),
                    reader.IsDBNull(8) ? null : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(8), DateTimeKind.Utc))));
        }
        if (request.Section == "first")
        {
            using var orphan = new SqlCommand("SELECT COUNT(*) FROM verification.ReportCheck WITH(HOLDLOCK) WHERE PeriodId=@period AND ReportId=@report", c, t);
            orphan.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = name!.Period;
            orphan.Parameters.Add("@report", SqlDbType.VarChar, 63).Value = request.ReportId;
            if ((int)(await orphan.ExecuteScalarAsync(cancellationToken))! != 0) return new(ConfigCreateStatus.UnboundChecks);
        }
        DateTime now;
        using (var clock = new SqlCommand("SELECT SYSUTCDATETIME()", c, t))
            now = DateTime.SpecifyKind((DateTime)(await clock.ExecuteScalarAsync(cancellationToken))!, DateTimeKind.Utc);
        if (now >= close) return new(ConfigCreateStatus.PeriodClosed);
        byte[] version;
        using (var insert = new SqlCommand("""
            INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage,DisplayOrder,CreatedAtUtc,CatalogRevision,UpdatedAtUtc)
            OUTPUT INSERTED.Version VALUES(@period,@config,@report,@stage,@order,@now,@catalog,@now)
            """, c, t))
        {
            insert.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = name!.Period;
            insert.Parameters.Add("@config", SqlDbType.VarChar, 63).Value = name.Config;
            insert.Parameters.Add("@report", SqlDbType.VarChar, 63).Value = request.ReportId;
            insert.Parameters.Add("@stage", SqlDbType.VarChar, 6).Value = request.Section;
            insert.Parameters.Add("@order", SqlDbType.Int).Value = request.DisplayOrder;
            insert.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
            insert.Parameters.Add("@catalog", SqlDbType.NVarChar, -1).Value = catalogRevision;
            version = (byte[])(await insert.ExecuteScalarAsync(cancellationToken))!;
        }
        var response = new ReportConfigSnapshot(request.Name, request.ReportId, request.Section, "OPEN",
            "\"" + Convert.ToBase64String(version) + "\"", null, request.DisplayOrder, new DateTimeOffset(now), new DateTimeOffset(now));
        var trace = request.RequestId ?? Guid.NewGuid();
        using (var audit = new SqlCommand("""
            INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,BeforeVersion,AfterVersion,Reason,RequestId,OccurredAtUtc)
            VALUES(@audit,@issuer,@subject,@user,'CreateReportConfig',@name,NULL,@version,@reason,@request,@now)
            """, c, t))
        {
            audit.Parameters.Add("@audit", SqlDbType.UniqueIdentifier).Value = Guid.NewGuid();
            audit.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
            audit.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            audit.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = actor.LegacyUserKey;
            audit.Parameters.Add("@name", SqlDbType.VarChar, 256).Value = request.Name;
            audit.Parameters.Add("@version", SqlDbType.Binary, 8).Value = version;
            audit.Parameters.Add("@reason", SqlDbType.NVarChar, -1).Value = "Catalog revision: " + catalogRevision;
            audit.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = trace;
            audit.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
            await audit.ExecuteNonQueryAsync(cancellationToken);
        }
        if (request.RequestId is not null)
        {
            using var receipt = new SqlCommand("""
                DELETE verification.IdempotencyRecord WHERE KeyHash=@key AND ExpiresAtUtc<=@now;
                INSERT verification.IdempotencyRecord(KeyHash,ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,CreatedAtUtc,ExpiresAtUtc)
                VALUES(@key,@issuer,@subject,'CreateReportConfig',@parent,@request,@payload,@response,@now,@expires)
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
        return new(ConfigCreateStatus.Committed, response);
    }

    private async Task<ConfigCreateResult?> ReadReceipt(SqlConnection c, SqlTransaction? t,
        VerificationActor actor, ReportConfigCreationWrite request, CancellationToken cancellationToken)
    {
        if (request.RequestId is null) return null;
        using var lookup = new SqlCommand("SELECT ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson FROM verification.IdempotencyRecord WHERE KeyHash=@key AND ExpiresAtUtc>SYSUTCDATETIME()", c, t);
        lookup.Parameters.Add("@key", SqlDbType.Binary, 32).Value = Key(actor, request);
        await using var reader = await lookup.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;
        if (reader.GetString(0) != actor.Issuer || reader.GetGuid(1) != actor.Subject || reader.GetString(2) != "CreateReportConfig"
            || reader.GetString(3) != request.Parent || reader.GetGuid(4) != request.RequestId)
            throw new InvalidOperationException("Creation receipt scope integrity failure.");
        if (!CryptographicOperations.FixedTimeEquals((byte[])reader[5], Payload(request))) return new(ConfigCreateStatus.RequestIdReused);
        return new(ConfigCreateStatus.Replayed, JsonSerializer.Deserialize<ReportConfigSnapshot>(reader.GetString(6))
            ?? throw new InvalidOperationException("Creation receipt is invalid."));
    }
    private static void Validate(VerificationActor actor, ReportConfigCreationWrite request)
    {
        ArgumentNullException.ThrowIfNull(actor); ArgumentNullException.ThrowIfNull(request);
        if (!request.IsValid() || actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer) || string.IsNullOrWhiteSpace(actor.LegacyUserKey))
            throw new ArgumentException("Invalid configuration creation request or audit identity.");
    }
    private static byte[] Key(VerificationActor actor, ReportConfigCreationWrite request)
        => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new[] { actor.Issuer, actor.Subject.ToString("D"), "CreateReportConfig", request.Parent, request.RequestId!.Value.ToString("D") }));
    // Property names and order are part of the stored PayloadHash contract for existing receipts.
    private sealed record ConfigPayload(string Name, string ReportId, string Section, int DisplayOrder);
    private static byte[] Payload(ReportConfigCreationWrite request)
        => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new ConfigPayload(request.Name, request.ReportId, request.Section, request.DisplayOrder)));
}
