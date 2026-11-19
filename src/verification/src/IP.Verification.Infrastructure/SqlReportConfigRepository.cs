using IP.Verification.Domain;
using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlReportConfigRepository : IReportConfigRepository
{
    private readonly IsolatedSqlDatabase database;
    private readonly TimeSpan retention;
    public SqlReportConfigRepository(IsolatedSqlDatabase database, TimeSpan idempotencyRetention)
    {
        if (idempotencyRetention <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(idempotencyRetention));
        this.database = database; retention = idempotencyRetention;
    }

    public async Task<ReportConfigSnapshot?> ReadAsync(string name, CancellationToken cancellationToken = default)
    {
        var resource = Parse(name);
        await using var connection = await database.OpenAsync(cancellationToken);
        return await Read(connection, null, resource, false, cancellationToken);
    }

    public async Task<ConfigCloseResult> CloseAsync(VerificationActor actor, CloseReportConfig request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(actor); ArgumentNullException.ThrowIfNull(request);
        var name = Parse(request.Name); var before = ParseETag(request.ETag);
        if (actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer) || string.IsNullOrWhiteSpace(actor.LegacyUserKey)
            || string.IsNullOrWhiteSpace(request.Reason)) throw new ArgumentException("The close request or audit identity is incomplete.");
        if (request.RequestId is Guid requested)
        {
            var id = requested.ToString("D");
            if (id[14] != '4' || !"89ab".Contains(id[19])) throw new ArgumentException("requestId must be UUIDv4 when supplied.");
        }
        var trace = request.RequestId ?? Guid.NewGuid();
        var key = Digest([actor.Issuer, actor.Subject.ToString("D"), "CloseReportConfig", name.Name, trace.ToString("D")]);
        var payload = Digest([request.ETag, request.Reason]);
        await using var connection = await database.OpenAsync(cancellationToken);
        // Immutable binding lookup outside the locking transaction; revalidated under the config lock below.
        var binding = await Read(connection, null, name, false, cancellationToken);
        if (binding is null) return new(ConfigCloseStatus.NotFound);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        using (var stage = new SqlCommand("SET XACT_ABORT ON; SELECT Stage FROM verification.VerificationStage WHERE PeriodId=@period AND Stage=@stage", connection, transaction))
        {
            stage.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = name.Period;
            stage.Parameters.Add("@stage", SqlDbType.VarChar, 6).Value = binding.Stage;
            if (await stage.ExecuteScalarAsync(cancellationToken) is not string) return new(ConfigCloseStatus.NotFound);
        }
        var current = await Read(connection, transaction, name, true, cancellationToken);
        if (current is null) return new(ConfigCloseStatus.NotFound);
        if (current.Stage != binding.Stage || current.ReportId != binding.ReportId) return new(ConfigCloseStatus.VersionConflict);
        DateTime now;
        using (var clock = new SqlCommand("SELECT SYSUTCDATETIME()", connection, transaction))
            now = DateTime.SpecifyKind((DateTime)(await clock.ExecuteScalarAsync(cancellationToken))!, DateTimeKind.Utc);
        if (request.RequestId is not null)
        {
            var expired = false;
            using var lookup = new SqlCommand("SELECT ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,ExpiresAtUtc FROM verification.IdempotencyRecord WITH(UPDLOCK,HOLDLOCK) WHERE KeyHash=@key", connection, transaction);
            lookup.Parameters.Add("@key", SqlDbType.Binary, 32).Value = key;
            await using (var reader = await lookup.ExecuteReaderAsync(cancellationToken))
            {
                if (await reader.ReadAsync(cancellationToken))
                {
                    if (reader.GetString(0) != actor.Issuer || reader.GetGuid(1) != actor.Subject || reader.GetString(2) != "CloseReportConfig"
                        || reader.GetString(3) != name.Name || reader.GetGuid(4) != trace)
                        throw new InvalidOperationException("Idempotency key scope integrity failure.");
                    expired = reader.GetDateTime(7) <= now;
                    if (!expired)
                    {
                        if (!CryptographicOperations.FixedTimeEquals((byte[])reader[5], payload)) return new(ConfigCloseStatus.RequestIdReused);
                        return new(ConfigCloseStatus.Replayed, JsonSerializer.Deserialize<ClosedReportConfig>(reader.GetString(6))
                            ?? throw new InvalidOperationException("Stored close receipt is invalid."));
                    }
                }
            }
            if (expired)
            {
                using var remove = new SqlCommand("DELETE verification.IdempotencyRecord WHERE KeyHash=@key", connection, transaction);
                remove.Parameters.Add("@key", SqlDbType.Binary, 32).Value = key; await remove.ExecuteNonQueryAsync(cancellationToken);
            }
        }
        var work = new VerificationWork(name.Period, [], [], [new(current.ReportId, current.ETag, current.ClosedAt)]);
        var closed = work.CloseReport(current.ReportId, request.ETag, new DateTimeOffset(now));
        if (closed.Decision == ReportCloseDecision.VersionConflict) return new(ConfigCloseStatus.VersionConflict);
        if (closed.Decision == ReportCloseDecision.AlreadyClosed) return new(ConfigCloseStatus.AlreadyClosed);
        var closedAt = closed.Report!.ClosedAt!.Value;
        byte[] after;
        using (var update = new SqlCommand("UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=@now,UpdatedAtUtc=@now OUTPUT INSERTED.Version WHERE PeriodId=@period AND ConfigId=@config AND Version=@before", connection, transaction))
        {
            update.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = name.Period;
            update.Parameters.Add("@config", SqlDbType.VarChar, 63).Value = name.Config;
            update.Parameters.Add("@before", SqlDbType.Binary, 8).Value = before;
            update.Parameters.Add("@now", SqlDbType.DateTime2).Value = closedAt.UtcDateTime;
            after = await update.ExecuteScalarAsync(cancellationToken) as byte[] ?? throw new InvalidOperationException("Report configuration changed during persistence.");
        }
        var response = new ClosedReportConfig(current with { State = "CLOSED", ETag = ETag(after), ClosedAt = closedAt, UpdateTime = closedAt }, actor, request.Reason);
        using (var audit = new SqlCommand("""
            INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,BeforeVersion,AfterVersion,Reason,RequestId,OccurredAtUtc)
                VALUES(@audit,@issuer,@subject,@user,'CloseReportConfig',@name,@before,@after,@reason,@request,@now)
            """, connection, transaction))
        {
            audit.Parameters.Add("@audit", SqlDbType.UniqueIdentifier).Value = Guid.NewGuid();
            audit.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
            audit.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            audit.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = actor.LegacyUserKey;
            audit.Parameters.Add("@name", SqlDbType.VarChar, 256).Value = name.Name;
            audit.Parameters.Add("@before", SqlDbType.Binary, 8).Value = before;
            audit.Parameters.Add("@after", SqlDbType.Binary, 8).Value = after;
            audit.Parameters.Add("@reason", SqlDbType.NVarChar, -1).Value = request.Reason;
            audit.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = trace;
            audit.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
            await audit.ExecuteNonQueryAsync(cancellationToken);
        }
        if (request.RequestId is not null)
        {
            using var receipt = new SqlCommand("""
                INSERT verification.IdempotencyRecord(KeyHash,ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,CreatedAtUtc,ExpiresAtUtc)
                    VALUES(@key,@issuer,@subject,'CloseReportConfig',@name,@request,@payload,@response,@now,@expires)
                """, connection, transaction);
            receipt.Parameters.Add("@key", SqlDbType.Binary, 32).Value = key;
            receipt.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
            receipt.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            receipt.Parameters.Add("@name", SqlDbType.VarChar, 256).Value = name.Name;
            receipt.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = trace;
            receipt.Parameters.Add("@payload", SqlDbType.Binary, 32).Value = payload;
            receipt.Parameters.Add("@response", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(response);
            receipt.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
            receipt.Parameters.Add("@expires", SqlDbType.DateTime2).Value = now.Add(retention);
            await receipt.ExecuteNonQueryAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
        return new(ConfigCloseStatus.Committed, response);
    }

    private static byte[] Digest(string[] values) => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(values));
    internal static byte[] ParseETag(string value)
    {
        if (value is null || value.Length != 14 || value[0] != '"' || value[^1] != '"') throw new ArgumentException("A valid configuration version is required.");
        Span<byte> bytes = stackalloc byte[8];
        if (!Convert.TryFromBase64String(value[1..^1], bytes, out var count) || count != 8 || ETag(bytes.ToArray()) != value)
            throw new ArgumentException("A valid configuration version is required.");
        return bytes.ToArray();
    }

    private static ReportConfigName Parse(string name)
    {
        if (!ReportConfigName.TryParse(name, out var value)) throw new ArgumentException("A canonical report configuration name is required.");
        return value!;
    }

    internal static async Task<ReportConfigSnapshot?> Read(SqlConnection c, SqlTransaction? t, ReportConfigName name, bool write, CancellationToken token)
    {
        using var command = new SqlCommand("SELECT ReportId,Stage,State,Version,ClosedAtUtc,DisplayOrder,CreatedAtUtc,UpdatedAtUtc FROM verification.ReportConfig "
            + (write ? "WITH(XLOCK,HOLDLOCK) " : "") + "WHERE PeriodId=@period AND ConfigId=@config", c, t);
        command.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = name.Period;
        command.Parameters.Add("@config", SqlDbType.VarChar, 63).Value = name.Config;
        await using var reader = await command.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return null;
        return new(name.Name, reader.GetString(0), reader.GetString(1), reader.GetString(2), ETag((byte[])reader[3]),
            reader.IsDBNull(4) ? null : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(4), DateTimeKind.Utc)),
            reader.IsDBNull(5) ? null : reader.GetInt32(5),
            reader.IsDBNull(6) ? null : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(6), DateTimeKind.Utc)),
            reader.IsDBNull(7) ? null : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(7), DateTimeKind.Utc)));
    }
    internal static string ETag(byte[] bytes) => "\"" + Convert.ToBase64String(bytes) + "\"";
}
