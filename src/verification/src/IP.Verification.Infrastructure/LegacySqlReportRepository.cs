using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Legacy-table response adapter for the guarded sandbox. The current HTTP command uses
// IPreUploadCheckRepository; this compatibility adapter is not registered in API DI.
public sealed class LegacySqlReportRepository : IReportRepository
{
    private const string Operation = "RespondReportCheck";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly LegacyEnhancedSqlDatabase database;
    private readonly TimeSpan retention;

    public LegacySqlReportRepository(LegacyEnhancedSqlDatabase database, TimeSpan idempotencyRetention)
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
        var requirement = await SchoolRevision(connection, transaction, resource, false, cancellationToken);
        if (requirement is null) return null;
        var current = await ReadCurrent(connection, transaction, resource, cancellationToken);
        if (current is null) return null;
        await transaction.CommitAsync(cancellationToken);
        return Snapshot(resource, current, requirement.Value);
    }

    public async Task<ResponseWriteResult> PersistResponseAsync(VerificationActor actor, ResponseWrite request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(request);
        var resource = Parse(request.Name);
        var expectedVersion = ParseETag(request.ETag);
        if (actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer) ||
            string.IsNullOrWhiteSpace(actor.LegacyUserKey) || actor.LegacyUserKey.Length > 12 ||
            string.IsNullOrWhiteSpace(request.DataRevision) || request.Comment is null)
            throw new ArgumentException("The response or legacy audit identity is incomplete.");
        if (request.RequestId is Guid requestedId)
        {
            var id = requestedId.ToString("D");
            if (id[14] != '4' || !"89ab".Contains(id[19])) throw new ArgumentException("requestId must be UUIDv4 when supplied.");
        }
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var result = await PersistWithinTransactionAsync(connection, transaction, resource, actor, request,
            expectedVersion, cancellationToken);
        if (result.Status == ResponseWriteStatus.Committed)
            await transaction.CommitAsync(cancellationToken);
        return result;
    }

    // The explicit transaction boundary also permits rollback-only SQL integration scenarios.
    internal async Task<ResponseWriteResult> PersistWithinTransactionAsync(SqlConnection connection, SqlTransaction transaction,
        VerificationResourceName resource, VerificationActor actor, ResponseWrite request, byte[] expectedVersion,
        CancellationToken token)
    {
        using (var setup = new SqlCommand("SET XACT_ABORT ON", connection, transaction))
            await setup.ExecuteNonQueryAsync(token);
        var requirement = await SchoolRevision(connection, transaction, resource, true, token);
        if (requirement is null) return new(ResponseWriteStatus.NotFound);
        var current = await ReadCurrent(connection, transaction, resource, token);
        if (current is null) return new(ResponseWriteStatus.NotFound);
        var now = await UtcNow(connection, transaction, token);
        var traceId = request.RequestId ?? Guid.NewGuid();
        var key = Digest([actor.Issuer, actor.Subject.ToString("D"), Operation, resource.Name, traceId.ToString("D")]);
        var payload = Digest([request.ETag, request.DataRevision, request.Comment]);
        if (request.RequestId is not null)
        {
            using var lookup = new SqlCommand("""
                SELECT ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,ExpiresAtUtc
                FROM verification_ext.IdempotencyRecord WITH(UPDLOCK,HOLDLOCK) WHERE KeyHash=@key
                """, connection, transaction);
            lookup.Parameters.Add("@key", SqlDbType.Binary, 32).Value = key;
            await using var reader = await lookup.ExecuteReaderAsync(token);
            if (await reader.ReadAsync(token))
            {
                if (reader.GetString(0) != actor.Issuer || reader.GetGuid(1) != actor.Subject ||
                    reader.GetString(2) != Operation || reader.GetString(3) != resource.Name ||
                    reader.GetGuid(4) != request.RequestId.Value)
                    throw new InvalidOperationException("Idempotency scope integrity failure.");
                if (reader.GetDateTime(7) > now)
                {
                    if (!CryptographicOperations.FixedTimeEquals((byte[])reader[5], payload))
                        return new(ResponseWriteStatus.RequestIdReused);
                    var receipt = JsonSerializer.Deserialize<PersistedResponse>(reader.GetString(6), Json)
                        ?? throw new InvalidOperationException("Stored response receipt is invalid.");
                    return new(ResponseWriteStatus.Replayed, receipt);
                }
            }
        }
        var policy = await WritePolicy(connection, transaction, resource, current.FormSeq, now, token);
        if (policy is not null) return new(policy.Value);
        if (!current.Version.SequenceEqual(expectedVersion)) return new(ResponseWriteStatus.VersionConflict);
        if (current.DataRevision != request.DataRevision) return new(ResponseWriteStatus.DataRevisionConflict);

        // Reuse of an expired request ID is allowed only after normal version/policy checks.
        if (request.RequestId is not null)
        {
            using var expired = new SqlCommand("DELETE verification_ext.IdempotencyRecord WHERE KeyHash=@key AND ExpiresAtUtc<=@now",
                connection, transaction);
            expired.Parameters.Add("@key", SqlDbType.Binary, 32).Value = key;
            expired.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
            await expired.ExecuteNonQueryAsync(token);
        }
        var revision = checked(current.ResponseRevision + 1);
        var localDate = new DateTimeOffset(now).ToOffset(TimeSpan.FromHours(8))
            .ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
        if (current.State == "COMPLETED")
        {
            using var clear = Command(connection, transaction, resource, """
                UPDATE verification_ext.CheckCurrent SET State='PENDING',CurrentHistoryRevision=NULL,
                    CurrentResultSeq=NULL,LegacyResultFormKey=NULL,LegacyResultSchoolKey=NULL,LegacyResultActive=NULL
                WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check AND Version=@version
                """);
            clear.Parameters.Add("@version", SqlDbType.Binary, 8).Value = expectedVersion;
            if (await clear.ExecuteNonQueryAsync(token) != 1)
                throw new InvalidOperationException("Current response changed during replacement.");
            using var old = new SqlCommand("""
                UPDATE dbo.QA_OPENDATA_STAT_AUDIT_RESULT
                    SET ACTIVE=N'N',TRX_DATE=@date,TRX_USER_KEY=@user,TRX_USER_SERIAL_KEY=1
                WHERE RPT_SEQ=@result AND QA_OPENDATA_STAT_KEY=@form AND UNIVERSITY_KEY=@schoolKey AND ACTIVE=N'Y'
                """, connection, transaction);
            old.Parameters.Add("@result", SqlDbType.Int).Value = current.ResultSeq!.Value;
            old.Parameters.Add("@form", SqlDbType.NVarChar, 50).Value = current.FormKey;
            old.Parameters.Add("@schoolKey", SqlDbType.VarChar, 12).Value = current.SchoolKey;
            old.Parameters.Add("@date", SqlDbType.NVarChar, 19).Value = localDate;
            old.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = actor.LegacyUserKey;
            if (await old.ExecuteNonQueryAsync(token) != 1)
                throw new InvalidOperationException("Legacy current RESULT is unavailable.");
        }
        var keyNumber = await AllocateLegacyKey(connection, transaction, token);
        var legacyKey = keyNumber.ToString("X12", CultureInfo.InvariantCulture);
        int resultSeq;
        using (var old = new SqlCommand("""
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_RESULT(AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,
                QA_OPENDATA_STAT_KEY,ERROR_ID,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,
                TRX_USER_SERIAL_KEY,UNIVERSITY_KEY)
            OUTPUT INSERTED.RPT_SEQ VALUES(@key,1,@form,N'已檢核',@comment,N'Y',@date,@user,1,@schoolKey)
            """, connection, transaction))
        {
            old.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = legacyKey;
            old.Parameters.Add("@form", SqlDbType.NVarChar, 50).Value = current.FormKey;
            old.Parameters.Add("@comment", SqlDbType.NVarChar, 200).Value = request.Comment.Length <= 200
                ? request.Comment : DBNull.Value;
            old.Parameters.Add("@date", SqlDbType.NVarChar, 19).Value = localDate;
            old.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = actor.LegacyUserKey;
            old.Parameters.Add("@schoolKey", SqlDbType.VarChar, 12).Value = current.SchoolKey;
            resultSeq = (int)(await old.ExecuteScalarAsync(token)
                ?? throw new InvalidOperationException("Legacy RESULT insert did not return its key."));
        }
        using (var history = Command(connection, transaction, resource, """
            INSERT verification_ext.ResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,EventKind,
                LegacyResultSeq,DataRevision,FullComment,ActorIssuer,ActorSubject,LegacyUserKey,RecordedAtUtc)
            VALUES(@period,@school,@check,@revision,'RESPONDED',@result,@data,@comment,@issuer,@subject,@user,@now)
            """))
        {
            history.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision;
            history.Parameters.Add("@result", SqlDbType.Int).Value = resultSeq;
            history.Parameters.Add("@data", SqlDbType.NVarChar, -1).Value = request.DataRevision;
            history.Parameters.Add("@comment", SqlDbType.NVarChar, -1).Value = request.Comment;
            AddActor(history, actor);
            history.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
            await history.ExecuteNonQueryAsync(token);
        }
        using (var update = Command(connection, transaction, resource, """
            UPDATE verification_ext.CheckCurrent SET ResponseRevision=@revision,CurrentHistoryRevision=@revision,
                CurrentResultSeq=@result,LegacyResultFormKey=@form,LegacyResultSchoolKey=@schoolKey,
                LegacyResultActive=N'Y',State='COMPLETED'
            WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check;
            SELECT Version FROM verification_ext.CheckCurrent
            WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check
            """))
        {
            update.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision;
            update.Parameters.Add("@result", SqlDbType.Int).Value = resultSeq;
            update.Parameters.Add("@form", SqlDbType.NVarChar, 50).Value = current.FormKey;
            update.Parameters.Add("@schoolKey", SqlDbType.VarChar, 12).Value = current.SchoolKey;
            var version = (byte[])(await update.ExecuteScalarAsync(token)
                ?? throw new InvalidOperationException("Current response projection is unavailable."));
            using var school = Command(connection, transaction, resource, """
                UPDATE verification_ext.SchoolState SET RequirementRevision=RequirementRevision+1
                OUTPUT INSERTED.RequirementRevision WHERE PeriodId=@period AND SchoolId=@school
                """);
            var requirementRevision = (long)(await school.ExecuteScalarAsync(token)
                ?? throw new InvalidOperationException("School requirement revision is unavailable."));
            using var audit = new SqlCommand("""
                INSERT verification_ext.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,
                    ResourceName,BeforeVersion,AfterVersion,RequestId,OccurredAtUtc)
                VALUES(@id,@issuer,@subject,@user,@operation,@name,@before,@after,@request,@now)
                """, connection, transaction);
            audit.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = Guid.NewGuid();
            AddActor(audit, actor);
            audit.Parameters.Add("@operation", SqlDbType.VarChar, 64).Value = Operation;
            audit.Parameters.Add("@name", SqlDbType.VarChar, 256).Value = resource.Name;
            audit.Parameters.Add("@before", SqlDbType.Binary, 8).Value = expectedVersion;
            audit.Parameters.Add("@after", SqlDbType.Binary, 8).Value = version;
            audit.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = traceId;
            audit.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
            await audit.ExecuteNonQueryAsync(token);
            var response = new PersistedResponse(resource.Name, ETag(version), request.DataRevision, revision,
                requirementRevision, actor, request.Comment, new DateTimeOffset(now));
            if (request.RequestId is not null)
            {
                using var receipt = new SqlCommand("""
                    INSERT verification_ext.IdempotencyRecord(KeyHash,ActorIssuer,ActorSubject,Operation,
                        ResourceName,RequestId,PayloadHash,ResponseJson,CreatedAtUtc,ExpiresAtUtc)
                    VALUES(@key,@issuer,@subject,@operation,@name,@request,@payload,@response,@now,@expires)
                    """, connection, transaction);
                receipt.Parameters.Add("@key", SqlDbType.Binary, 32).Value = key;
                AddActor(receipt, actor);
                receipt.Parameters.Add("@operation", SqlDbType.VarChar, 64).Value = Operation;
                receipt.Parameters.Add("@name", SqlDbType.VarChar, 256).Value = resource.Name;
                receipt.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = traceId;
                receipt.Parameters.Add("@payload", SqlDbType.Binary, 32).Value = payload;
                receipt.Parameters.Add("@response", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(response, Json);
                receipt.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
                receipt.Parameters.Add("@expires", SqlDbType.DateTime2).Value = now.Add(retention);
                await receipt.ExecuteNonQueryAsync(token);
            }
            return new(ResponseWriteStatus.Committed, response);
        }
    }

    private sealed record Current(string ReportId, string DataRevision, long ResponseRevision,
        long? CurrentHistoryRevision, string State, byte[] Version, int FormSeq, string FormKey,
        string SchoolKey, int? ResultSeq);

    private async Task<Current?> ReadCurrent(SqlConnection connection, SqlTransaction transaction,
        VerificationResourceName resource, CancellationToken token)
    {
        using var command = Command(connection, transaction, resource, """
            SELECT b.ReportId,c.DataRevision,c.ResponseRevision,c.CurrentHistoryRevision,c.State,c.Version,
                b.LegacyFormSeq,b.LegacyFormKey,s.LegacySchoolKey,c.CurrentResultSeq
            FROM verification_ext.CheckCurrent c WITH(UPDLOCK,HOLDLOCK)
            JOIN verification_ext.ReportBinding b ON b.PeriodId=c.PeriodId AND b.ConfigId=c.ConfigId
            JOIN verification_ext.SchoolBinding s ON s.PeriodId=c.PeriodId AND s.SchoolId=c.SchoolId
            WHERE c.PeriodId=@period AND c.SchoolId=@school AND c.CheckId=@check AND b.Stage='first'
            """);
        await using var reader = await command.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return null;
        return new(reader.GetString(0), reader.GetString(1), reader.GetInt64(2),
            reader.IsDBNull(3) ? null : reader.GetInt64(3), reader.GetString(4), (byte[])reader[5],
            reader.GetInt32(6), reader.GetString(7), reader.GetString(8),
            reader.IsDBNull(9) ? null : reader.GetInt32(9));
    }

    private async Task<long?> SchoolRevision(SqlConnection connection, SqlTransaction transaction,
        VerificationResourceName resource, bool write, CancellationToken token)
    {
        using var command = Command(connection, transaction, resource,
            "SELECT RequirementRevision FROM verification_ext.SchoolState " +
            (write ? "WITH(XLOCK,HOLDLOCK) " : "") + "WHERE PeriodId=@period AND SchoolId=@school");
        return await command.ExecuteScalarAsync(token) is long value ? value : null;
    }

    private async Task<ResponseWriteStatus?> WritePolicy(SqlConnection connection, SqlTransaction transaction,
        VerificationResourceName resource, int formSeq, DateTime now, CancellationToken token)
    {
        using var command = Command(connection, transaction, resource, """
            SELECT w.OpenTimeUtc,w.CloseTimeUtc,w.ClosedAtUtc,f.CHECK_STATUS,f.ACTIVE,p.ACTIVE,s.ACTIVE
            FROM verification_ext.StageWindow w
            JOIN verification_ext.PeriodBinding b ON b.PeriodId=w.PeriodId
            JOIN dbo.SYS_B_PERIOD p ON p.RPT_SEQ=b.LegacyPeriodSeq
            JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.RPT_SEQ=@form
            JOIN verification_ext.SchoolBinding sb ON sb.PeriodId=w.PeriodId AND sb.SchoolId=@school
            JOIN dbo.SBRD_UNIVERSITY_MTL s ON s.RPT_SEQ=sb.LegacySchoolSeq
            WHERE w.PeriodId=@period AND w.Stage='first'
            """);
        command.Parameters.Add("@form", SqlDbType.Int).Value = formSeq;
        await using var reader = await command.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return ResponseWriteStatus.ConfigurationMissing;
        if (reader.GetString(4) != "Y" || reader.GetString(5) != "Y" || reader.GetString(6) != "Y")
            return ResponseWriteStatus.ConfigurationMissing;
        if (reader.IsDBNull(3) || reader.GetString(3) != "Processing") return ResponseWriteStatus.ReportClosed;
        if (now < reader.GetDateTime(0)) return ResponseWriteStatus.PeriodNotOpen;
        if (!reader.IsDBNull(2) || now >= reader.GetDateTime(1)) return ResponseWriteStatus.PeriodClosed;
        return null;
    }

    private async Task<DateTime> UtcNow(SqlConnection connection, SqlTransaction transaction, CancellationToken token)
    {
        using var command = new SqlCommand("SELECT SYSUTCDATETIME()", connection, transaction);
        return DateTime.SpecifyKind((DateTime)(await command.ExecuteScalarAsync(token))!, DateTimeKind.Utc);
    }

    private async Task<long> AllocateLegacyKey(SqlConnection connection, SqlTransaction transaction, CancellationToken token)
    {
        using var command = new SqlCommand("""
            UPDATE dbo.SYS_SEQ SET NOW_VALUE=NOW_VALUE+1 OUTPUT INSERTED.NOW_VALUE
            WHERE ID='SEQ_RPT' AND NOW_VALUE IS NOT NULL AND NOW_VALUE>=0 AND NOW_VALUE<2147483647
                AND (MAX_VAL IS NULL OR NOW_VALUE<MAX_VAL)
            """, connection, transaction);
        return await command.ExecuteScalarAsync(token) is long value ? value
            : throw new InvalidOperationException("Legacy SEQ_RPT is missing or exhausted.");
    }

    private static ReportSnapshot Snapshot(VerificationResourceName resource, Current current, long requirement)
        => new(resource.Name, current.ReportId, current.DataRevision, current.ResponseRevision,
            current.CurrentHistoryRevision, current.State, ETag(current.Version), requirement);

    private SqlCommand Command(SqlConnection connection, SqlTransaction transaction,
        VerificationResourceName resource, string sql)
    {
        var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
        command.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
        command.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = resource.Check!;
        return command;
    }

    private void AddActor(SqlCommand command, VerificationActor actor)
    {
        command.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
        command.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
        command.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = actor.LegacyUserKey;
    }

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

    private static byte[] Digest(string[] values) => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(values, Json));
}
