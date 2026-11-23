using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlReportRepository : IReportRepository
{
    private const string Operation = "RespondReportCheck";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly IsolatedSqlDatabase database;
    private readonly TimeSpan retention;

    public SqlReportRepository(IsolatedSqlDatabase database, TimeSpan idempotencyRetention)
    {
        if (idempotencyRetention <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(idempotencyRetention));
        this.database = database;
        retention = idempotencyRetention;
    }

    public async Task<ReportSnapshot?> ReadAsync(string name, CancellationToken cancellationToken = default)
    {
        var resource = Parse(name);
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var revision = await SchoolRevision(connection, transaction, resource, false, cancellationToken);
        if (revision is null) return null;
        var snapshot = await ReadCheck(connection, transaction, resource, revision.Value, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return snapshot;
    }

    public async Task<ResponseWriteResult> PersistResponseAsync(VerificationActor actor, ResponseWrite request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(request);
        var resource = Parse(request.Name);
        var beforeVersion = ParseETag(request.ETag);
        if (actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer) || string.IsNullOrWhiteSpace(actor.LegacyUserKey) ||
            string.IsNullOrWhiteSpace(request.DataRevision) || request.Comment is null)
            throw new ArgumentException("The response or audit identity is incomplete.");
        if (request.RequestId is Guid requestedId)
        {
            var id = requestedId.ToString("D");
            if (id[14] != '4' || !"89ab".Contains(id[19])) throw new ArgumentException("requestId must be UUIDv4 when supplied.");
        }
        var traceId = request.RequestId ?? Guid.NewGuid();
        var key = Digest([actor.Issuer, actor.Subject.ToString("D"), Operation, resource.Name, traceId.ToString("D")]);
        var payload = Digest([request.ETag, request.DataRevision, request.Comment]);
        await using var connection = await database.OpenAsync(cancellationToken);
        // Read immutable binding without holding a check lock, then revalidate under the school lock.
        string? boundReport;
        using (var binding = new SqlCommand("SELECT ReportId FROM verification.ReportCheck WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check", connection))
        {
            binding.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
            binding.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
            binding.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = resource.Check!;
            boundReport = await binding.ExecuteScalarAsync(cancellationToken) as string;
        }
        if (boundReport is null) return new(ResponseWriteStatus.NotFound);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        using (var setup = new SqlCommand("SET XACT_ABORT ON", connection, transaction)) await setup.ExecuteNonQueryAsync(cancellationToken);
        // Shared policy locks are held until commit, so Close's exclusive config lock orders the operations.
        var policy = await ReadWritePolicy(connection, transaction, resource.Period, boundReport, cancellationToken);
        var schoolRevision = await SchoolRevision(connection, transaction, resource, true, cancellationToken);
        if (schoolRevision is null) return new(ResponseWriteStatus.NotFound);
        DateTime now;
        using (var clock = new SqlCommand("SELECT SYSUTCDATETIME()", connection, transaction))
            now = DateTime.SpecifyKind((DateTime)(await clock.ExecuteScalarAsync(cancellationToken))!, DateTimeKind.Utc);

        if (request.RequestId is not null)
        {
            bool expired = false;
            using var lookup = new SqlCommand("""
                SELECT ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,ExpiresAtUtc
                FROM verification.IdempotencyRecord WITH(UPDLOCK,HOLDLOCK) WHERE KeyHash=@key
                """, connection, transaction);
            lookup.Parameters.Add("@key", SqlDbType.Binary, 32).Value = key;
            await using (var reader = await lookup.ExecuteReaderAsync(cancellationToken))
            {
                if (await reader.ReadAsync(cancellationToken))
                {
                    if (reader.GetString(0) != actor.Issuer || reader.GetGuid(1) != actor.Subject || reader.GetString(2) != Operation ||
                        reader.GetString(3) != resource.Name || reader.GetGuid(4) != request.RequestId.Value)
                        throw new InvalidOperationException("Idempotency key scope integrity failure.");
                    expired = reader.GetDateTime(7) <= now;
                    if (!expired)
                    {
                        if (!CryptographicOperations.FixedTimeEquals((byte[])reader[5], payload)) return new(ResponseWriteStatus.RequestIdReused);
                        var receipt = JsonSerializer.Deserialize<PersistedResponse>(reader.GetString(6), Json)
                            ?? throw new InvalidOperationException("Stored response receipt is invalid.");
                        // Read-only replay: disposing this transaction releases locks without changing data.
                        return new(ResponseWriteStatus.Replayed, receipt);
                    }
                }
            }
            if (expired)
            {
                using var remove = new SqlCommand("DELETE verification.IdempotencyRecord WHERE KeyHash=@key", connection, transaction);
                remove.Parameters.Add("@key", SqlDbType.Binary, 32).Value = key;
                await remove.ExecuteNonQueryAsync(cancellationToken);
            }
        }
        var current = await ReadCheck(connection, transaction, resource, schoolRevision.Value, cancellationToken);
        if (current is null) return new(ResponseWriteStatus.NotFound);
        if (current.ReportId != boundReport) return new(ResponseWriteStatus.VersionConflict);
        using (var clock = new SqlCommand("SELECT SYSUTCDATETIME()", connection, transaction))
            now = DateTime.SpecifyKind((DateTime)(await clock.ExecuteScalarAsync(cancellationToken))!, DateTimeKind.Utc);
        var permission = policy.ReportClosed is null ? PeriodWriteStatus.ConfigurationMissing
            : PeriodWritePolicy.Evaluate(policy.Period, policy.ReportClosed.Value, new DateTimeOffset(now));
        if (permission != PeriodWriteStatus.Allowed)
            return new(permission switch
            {
                PeriodWriteStatus.NotOpen => ResponseWriteStatus.PeriodNotOpen,
                PeriodWriteStatus.PeriodClosed => ResponseWriteStatus.PeriodClosed,
                PeriodWriteStatus.ReportClosed => ResponseWriteStatus.ReportClosed,
                _ => ResponseWriteStatus.ConfigurationMissing
            });
        if (current.ETag != request.ETag) return new(ResponseWriteStatus.VersionConflict);
        if (current.DataRevision != request.DataRevision) return new(ResponseWriteStatus.DataRevisionConflict);
        var revision = checked(current.ResponseRevision + 1);
        byte[] version;
        long requirementRevision;
        using (var update = new SqlCommand("""
            INSERT verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,DataRevision,Comment,ActorIssuer,ActorSubject,LegacyUserKey,RecordedAtUtc)
                VALUES(@period,@school,@check,@revision,@data,@comment,@issuer,@subject,@user,@now);
            UPDATE verification.ReportCheck SET ResponseRevision=@revision,CurrentResponseRevision=@revision,State='COMPLETED'
                WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check AND Version=@before;
            IF @@ROWCOUNT<>1 THROW 51002,'Report version changed during persistence',1;
            UPDATE verification.SchoolVerification SET RequirementRevision=RequirementRevision+1 WHERE PeriodId=@period AND SchoolId=@school;
            SELECT c.Version,s.RequirementRevision FROM verification.ReportCheck c
                JOIN verification.SchoolVerification s ON s.PeriodId=c.PeriodId AND s.SchoolId=c.SchoolId
                WHERE c.PeriodId=@period AND c.SchoolId=@school AND c.CheckId=@check;
            """, connection, transaction))
        {
            update.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
            update.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
            update.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = resource.Check!;
            update.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
            update.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            update.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = actor.LegacyUserKey;
            update.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision;
            update.Parameters.Add("@data", SqlDbType.NVarChar, -1).Value = request.DataRevision;
            update.Parameters.Add("@comment", SqlDbType.NVarChar, -1).Value = request.Comment;
            update.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
            update.Parameters.Add("@before", SqlDbType.Binary, 8).Value = beforeVersion;
            await using var reader = await update.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken)) throw new InvalidOperationException("Missing committed projection.");
            version = (byte[])reader[0]; requirementRevision = reader.GetInt64(1);
        }
        using (var audit = new SqlCommand("""
            INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,BeforeVersion,AfterVersion,RequestId,OccurredAtUtc)
                VALUES(@audit,@issuer,@subject,@user,@operation,@name,@before,@after,@request,@now)
            """, connection, transaction))
        {
            audit.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
            audit.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            audit.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = actor.LegacyUserKey;
            audit.Parameters.Add("@audit", SqlDbType.UniqueIdentifier).Value = Guid.NewGuid();
            audit.Parameters.Add("@operation", SqlDbType.VarChar, 64).Value = Operation;
            audit.Parameters.Add("@name", SqlDbType.VarChar, 256).Value = resource.Name;
            audit.Parameters.Add("@before", SqlDbType.Binary, 8).Value = beforeVersion;
            audit.Parameters.Add("@after", SqlDbType.Binary, 8).Value = version;
            audit.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = traceId;
            audit.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
            await audit.ExecuteNonQueryAsync(cancellationToken);
        }
        var response = new PersistedResponse(resource.Name, ETag(version), request.DataRevision, revision, requirementRevision,
            actor, request.Comment, new DateTimeOffset(now));
        if (request.RequestId is not null)
        {
            using var receipt = new SqlCommand("""
                INSERT verification.IdempotencyRecord(KeyHash,ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,CreatedAtUtc,ExpiresAtUtc)
                    VALUES(@key,@issuer,@subject,@operation,@name,@request,@payload,@response,@now,@expires)
                """, connection, transaction);
            receipt.Parameters.Add("@key", SqlDbType.Binary, 32).Value = key;
            receipt.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
            receipt.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            receipt.Parameters.Add("@operation", SqlDbType.VarChar, 64).Value = Operation;
            receipt.Parameters.Add("@name", SqlDbType.VarChar, 256).Value = resource.Name;
            receipt.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = traceId;
            receipt.Parameters.Add("@payload", SqlDbType.Binary, 32).Value = payload;
            receipt.Parameters.Add("@response", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(response, Json);
            receipt.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
            receipt.Parameters.Add("@expires", SqlDbType.DateTime2).Value = now.Add(retention);
            await receipt.ExecuteNonQueryAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
        return new(ResponseWriteStatus.Committed, response);
    }

    private async Task<(FixedPeriod? Period, bool? ReportClosed)> ReadWritePolicy(
        SqlConnection connection, SqlTransaction transaction, string period, string report, CancellationToken token)
    {
        FixedPeriod? window = null;
        using (var stage = new SqlCommand("SELECT OpenTimeUtc,CloseTimeUtc FROM verification.VerificationStage WHERE PeriodId=@period AND Stage='first'", connection, transaction))
        {
            stage.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period;
            await using var reader = await stage.ExecuteReaderAsync(token);
            if (await reader.ReadAsync(token))
                window = new(new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(0), DateTimeKind.Utc)),
                    new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(1), DateTimeKind.Utc)));
        }
        using var config = new SqlCommand("SELECT State FROM verification.ReportConfig WHERE PeriodId=@period AND Stage='first' AND ReportId=@report", connection, transaction);
        config.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period;
        config.Parameters.Add("@report", SqlDbType.VarChar, 63).Value = report;
        return (window, await config.ExecuteScalarAsync(token) is string state ? state == "CLOSED" : null);
    }

    private static byte[] Digest(string[] values) => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(values, Json));

    private static VerificationResourceName Parse(string name)
    {
        if (!VerificationResourceName.TryParse(name, out var resource) || resource!.Check is null)
            throw new ArgumentException("A canonical first-stage report check name is required.");
        return resource;
    }

    private static string ETag(byte[] bytes) => "\"" + Convert.ToBase64String(bytes) + "\"";

    private static byte[] ParseETag(string value)
    {
        if (value is null || value.Length != 14 || value[0] != '"' || value[^1] != '"')
            throw new ArgumentException("A valid report version is required.");
        Span<byte> bytes = stackalloc byte[8];
        if (!Convert.TryFromBase64String(value[1..^1], bytes, out var count) || count != 8 || ETag(bytes.ToArray()) != value)
            throw new ArgumentException("A valid report version is required.");
        return bytes.ToArray();
    }

    private async Task<long?> SchoolRevision(SqlConnection connection, SqlTransaction transaction,
        VerificationResourceName resource, bool write, CancellationToken cancellation)
    {
        // All readers/writers lock the school aggregate first, then its check, in the same order.
        using var command = new SqlCommand(
            "SELECT RequirementRevision FROM verification.SchoolVerification " + (write ? "WITH(XLOCK,HOLDLOCK) " : "") +
            "WHERE PeriodId=@period AND SchoolId=@school", connection, transaction);
        command.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
        command.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
        command.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = resource.Check!;
        return await command.ExecuteScalarAsync(cancellation) is long value ? value : null;
    }

    private async Task<ReportSnapshot?> ReadCheck(SqlConnection connection, SqlTransaction transaction,
        VerificationResourceName resource, long schoolRevision, CancellationToken cancellation)
    {
        using var command = new SqlCommand("""
            SELECT ReportId,DataRevision,ResponseRevision,CurrentResponseRevision,State,Version
            FROM verification.ReportCheck WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check
            """, connection, transaction);
        command.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
        command.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
        command.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = resource.Check!;
        await using var reader = await command.ExecuteReaderAsync(cancellation);
        if (!await reader.ReadAsync(cancellation)) return null;
        return new(resource.Name, reader.GetString(0), reader.GetString(1), reader.GetInt64(2),
            reader.IsDBNull(3) ? null : reader.GetInt64(3), reader.GetString(4), ETag((byte[])reader[5]), schoolRevision);
    }
}
