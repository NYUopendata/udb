using System.Buffers;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlBatchRespondRepository(IsolatedSqlDatabase database, BatchAdmissionPolicy policy) : IBatchRespondRepository
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
    private static readonly IReadOnlyDictionary<string, BatchItemFailure> Failures = new Dictionary<string, BatchItemFailure>(StringComparer.Ordinal)
    {
        ["INVALID_REQUEST"] = BatchItemFailure.InvalidRequest, ["DENIED"] = BatchItemFailure.Denied,
        ["ACCESS_UNAVAILABLE"] = BatchItemFailure.AccessUnavailable, ["NOT_FOUND"] = BatchItemFailure.NotFound,
        ["DATA_UNAVAILABLE"] = BatchItemFailure.DataUnavailable, ["VERSION_CONFLICT"] = BatchItemFailure.VersionConflict,
        ["DATA_REVISION_CONFLICT"] = BatchItemFailure.DataRevisionConflict, ["REQUEST_ID_REUSED"] = BatchItemFailure.RequestIdReused,
        ["PERIOD_NOT_OPEN"] = BatchItemFailure.PeriodNotOpen, ["PERIOD_CLOSED"] = BatchItemFailure.PeriodClosed,
        ["REPORT_CLOSED"] = BatchItemFailure.ReportClosed, ["POST_UPLOAD_POLICY_REQUIRED"] = BatchItemFailure.PostUploadPolicyRequired,
        ["STORAGE_ROLLED_BACK"] = BatchItemFailure.StorageRolledBack
    };

    public async Task<BatchAdmissionResult> AdmitAsync(VerificationActor actor, BatchRespondRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!ValidActor(actor)) throw new ArgumentException("A verified actor is required.");
        var normalized = Normalize(request);
        if (normalized is null) return new(BatchAdmissionStatus.InvalidRequest);
        try { return await AdmitTransaction(actor, normalized, cancellationToken); }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (Unavailable(e)) { throw new VerificationPersistenceUnavailableException(); }
    }
    public async Task<BatchJournalReadResult> ReadAsync(string name, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationOperationName.TryParse(name, out var operation)) throw new ArgumentException("A canonical operation name is required.");
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            var exists = await School(c, t, operation!.Parent, false, cancellationToken);
            var result = await ReadLocked(c, t, operation, exists, cancellationToken);
            await t.CommitAsync(cancellationToken); return result;
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (Unavailable(e)) { throw new VerificationPersistenceUnavailableException(); }
    }

    private async Task<BatchAdmissionResult> AdmitTransaction(VerificationActor actor, BatchRespondRequest request, CancellationToken ct)
    {
        await using var c = await database.OpenAsync(ct);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(ct);
        var exists = await School(c, t, request.Parent, true, ct);
        var json = JsonSerializer.Serialize(request, Json); var payload = SHA256.HashData(Encoding.UTF8.GetBytes(json));
        byte[]? key = request.RequestId is { } id ? RequestKey(actor, request.Parent, id) : null;
        if (key is not null)
        {
            // Scope lookup also detects a damaged key hash: do not create a second operation just
            // because its original hash was corrupted. Compare issuer ordinally after SQL filtering.
            var candidates = new List<string>();
            using (var find = Scope(c, t, request.Parent, """
                SELECT OperationId,ActorIssuer FROM verification.BatchRespondOperation WITH(UPDLOCK,HOLDLOCK)
                WHERE PeriodId=@period AND SchoolId=@school AND RequestId=@request AND ActorSubject=@subject
                    AND ActorIssuer COLLATE Latin1_General_100_BIN2=@issuer COLLATE Latin1_General_100_BIN2
                """))
            {
                Put(find, "@request", SqlDbType.UniqueIdentifier, request.RequestId!.Value);
                Put(find, "@subject", SqlDbType.UniqueIdentifier, actor.Subject); Put(find, "@issuer", SqlDbType.NVarChar, actor.Issuer, -1);
                await using var rows = await find.ExecuteReaderAsync(ct);
                while (await rows.ReadAsync(ct)) if (rows.GetString(1) == actor.Issuer) candidates.Add(rows.GetString(0));
            }
            if (candidates.Count > 1) return new(BatchAdmissionStatus.DataUnavailable);
            if (candidates.Count == 1)
            {
                if (!VerificationOperationName.TryParse(request.Parent + "/operations/" + candidates[0], out var previous)) return new(BatchAdmissionStatus.DataUnavailable);
                var saved = await ReadLocked(c, t, previous!, exists, ct);
                if (saved.Status != BatchJournalReadStatus.Found) return new(BatchAdmissionStatus.DataUnavailable);
                if (JsonSerializer.Serialize(saved.Operation!.Journal.Request, Json) != json) return new(BatchAdmissionStatus.RequestIdReused);
                // Retained operations remain historical even after the minimum guarantee elapsed.
                // Neither replay nor a lower new-admission limit renews or discards this journal.
                return new(BatchAdmissionStatus.Replayed, saved.Operation);
            }
            using var collision = new SqlCommand("SELECT COUNT(*) FROM verification.BatchRespondOperation WITH(UPDLOCK,HOLDLOCK) WHERE RequestKeyHash=@key", c, t);
            Put(collision, "@key", SqlDbType.Binary, key, 32);
            if ((int)(await collision.ExecuteScalarAsync(ct))! != 0) return new(BatchAdmissionStatus.DataUnavailable);
        }
        if (request.Requests.Count > policy.MaximumItems) return new(BatchAdmissionStatus.InvalidRequest);
        if (!exists) return new(BatchAdmissionStatus.ParentNotFound);
        var operationId = Guid.NewGuid().ToString("N"); var now = await Now(c, t, ct);
        var expires = key is null ? (DateTimeOffset?)null : now.Add(policy.RequestIdRetention);
        using (var insert = Scope(c, t, request.Parent, """
            INSERT verification.BatchRespondOperation(PeriodId,SchoolId,OperationId,ActorIssuer,ActorSubject,LegacyUserKey,
                RequestId,RequestKeyHash,RequestIdExpiresAtUtc,PayloadHash,RequestJson,TotalCount,CreatedAtUtc)
            VALUES(@period,@school,@operation,@issuer,@subject,@user,@request,@key,@expires,@payload,@json,@total,@now)
            """))
        {
            Put(insert, "@operation", SqlDbType.VarChar, operationId, 63); Put(insert, "@issuer", SqlDbType.NVarChar, actor.Issuer, -1);
            Put(insert, "@subject", SqlDbType.UniqueIdentifier, actor.Subject); Put(insert, "@user", SqlDbType.NVarChar, actor.LegacyUserKey, -1);
            Put(insert, "@request", SqlDbType.UniqueIdentifier, (object?)request.RequestId ?? DBNull.Value);
            Put(insert, "@key", SqlDbType.Binary, (object?)key ?? DBNull.Value, 32);
            Put(insert, "@expires", SqlDbType.DateTime2, (object?)expires?.UtcDateTime ?? DBNull.Value);
            Put(insert, "@payload", SqlDbType.Binary, payload, 32); Put(insert, "@json", SqlDbType.NVarChar, json, -1);
            Put(insert, "@total", SqlDbType.Int, request.Requests.Count); Put(insert, "@now", SqlDbType.DateTime2, now.UtcDateTime);
            await insert.ExecuteNonQueryAsync(ct);
        }
        for (var i = 0; i < request.Requests.Count; i++)
        {
            VerificationResourceName.TryParse(request.Requests[i].Command.Name, out var check);
            using var insert = Scope(c, t, request.Parent, """
                INSERT verification.BatchRespondItem(PeriodId,SchoolId,OperationId,ItemIndex,CheckId)
                VALUES(@period,@school,@operation,@index,@check)
                """);
            Put(insert, "@operation", SqlDbType.VarChar, operationId, 63); Put(insert, "@index", SqlDbType.Int, i);
            Put(insert, "@check", SqlDbType.VarChar, check!.Check!, 63); await insert.ExecuteNonQueryAsync(ct);
        }
        VerificationOperationName.TryParse(request.Parent + "/operations/" + operationId, out var name);
        var read = await ReadLocked(c, t, name!, true, ct);
        if (read.Status != BatchJournalReadStatus.Found || read.Operation!.State != BatchOperationState.Running
            || read.Operation.Journal.Revision != 1 || read.Operation.Journal.Items.Any(x => x.State != BatchItemState.Pending))
            return new(BatchAdmissionStatus.DataUnavailable); // Disposal rolls back incomplete/corrupt admission.
        await t.CommitAsync(ct);
        // A known commit is not relabelled as failure by a late cancellation or access check.
        return new(BatchAdmissionStatus.Created, read.Operation);
    }

    private sealed record Header(int Format, long Revision, VerificationActor Actor, Guid? RequestId, byte[]? Key,
        DateTimeOffset? Expires, byte[] Payload, string Json, int Total, string State, string? Error,
        DateTimeOffset Created, DateTimeOffset? Completed, DateTimeOffset? RetainUntil);
    private static async Task<BatchJournalReadResult> ReadLocked(SqlConnection c, SqlTransaction t,
        VerificationOperationName operation, bool schoolExists, CancellationToken ct)
    {
        Header? header = null;
        using (var query = Operation(c, t, operation, """
            SELECT FormatVersion,Revision,ActorIssuer,ActorSubject,LegacyUserKey,RequestId,RequestKeyHash,RequestIdExpiresAtUtc,
                PayloadHash,RequestJson,TotalCount,State,ErrorJson,CreatedAtUtc,CompletedAtUtc,RetainUntilUtc
            FROM verification.BatchRespondOperation WHERE PeriodId=@period AND SchoolId=@school AND OperationId=@operation
            """))
        {
            await using var row = await query.ExecuteReaderAsync(ct);
            if (await row.ReadAsync(ct)) header = new(row.GetInt32(0), row.GetInt64(1), new(row.GetString(2), row.GetGuid(3), row.GetString(4)),
                row.IsDBNull(5) ? null : row.GetGuid(5), row.IsDBNull(6) ? null : (byte[])row[6], Date(row, 7), (byte[])row[8], row.GetString(9),
                row.GetInt32(10), row.GetString(11), row.IsDBNull(12) ? null : row.GetString(12), Date(row, 13)!.Value, Date(row, 14), Date(row, 15));
        }
        if (header is null) return new(BatchJournalReadStatus.NotFound);
        if (!schoolExists || header.Format != 1 || header.Revision <= 0 || header.Total <= 0 || !ValidActor(header.Actor)) return Corrupt();
        var request = Decode<BatchRespondRequest>(header.Json);
        var normalized = request is null ? null : Normalize(request);
        if (normalized is null || normalized.Parent != operation.Parent || normalized.RequestId != header.RequestId
            || normalized.Requests.Count != header.Total || JsonSerializer.Serialize(normalized, Json) != header.Json
            || !CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(header.Json)), header.Payload)) return Corrupt();
        if (header.RequestId is { } requestId)
        {
            if (header.Key is null || header.Expires is null || header.Expires <= header.Created
                || !CryptographicOperations.FixedTimeEquals(RequestKey(header.Actor, operation.Parent, requestId), header.Key)) return Corrupt();
        }
        else if (header.Key is not null || header.Expires is not null) return Corrupt();
        using (var count = Operation(c, t, operation, "SELECT COUNT_BIG(*) FROM verification.BatchRespondItem WHERE PeriodId=@period AND SchoolId=@school AND OperationId=@operation"))
            if ((long)(await count.ExecuteScalarAsync(ct))! != header.Total) return Corrupt();
        var items = new List<BatchItemJournal>(); var completionTimes = new List<DateTimeOffset?>();
        using (var query = Operation(c, t, operation, """
            SELECT ItemIndex,CheckId,State,AttemptId,SuccessJson,FailureCode,CompletedAtUtc FROM verification.BatchRespondItem
            WHERE PeriodId=@period AND SchoolId=@school AND OperationId=@operation ORDER BY ItemIndex
            """))
        {
            await using var rows = await query.ExecuteReaderAsync(ct);
            while (await rows.ReadAsync(ct))
            {
                var state = rows.GetString(2) switch { "PENDING" => BatchItemState.Pending, "RUNNING" => BatchItemState.Running,
                    "SUCCEEDED" => BatchItemState.Succeeded, "FAILED" => BatchItemState.Failed, _ => (BatchItemState)(-1) };
                var receiptJson = rows.IsDBNull(4) ? null : rows.GetString(4);
                var receipt = receiptJson is null ? null : Decode<PersistedCheckMutation>(receiptJson);
                BatchItemFailure? failure = null;
                if (!rows.IsDBNull(5)) { if (!Failures.TryGetValue(rows.GetString(5), out var value)) return Corrupt(); failure = value; }
                if (receiptJson is not null && receipt is null) return Corrupt();
                items.Add(new(rows.GetInt32(0), operation.Parent + "/reportChecks/" + rows.GetString(1), state,
                    rows.IsDBNull(3) ? null : rows.GetGuid(3), receipt, failure)); completionTimes.Add(Date(rows, 6));
            }
        }
        var journal = new BatchRespondJournal(header.Format, operation.Name, header.Revision, header.Actor, normalized, items.AsReadOnly());
        var recovery = BatchRespondRecoveryPolicy.Evaluate(journal, []);
        if (recovery.Outcome != BatchRecoveryOutcome.Valid) return Corrupt();
        var now = await Now(c, t, ct);
        if (header.Created == default || header.Created > now || header.Completed < header.Created || header.Completed > now
            || (header.RetainUntil is not null && (header.Completed is null || header.RetainUntil < header.Completed || header.RetainUntil < header.Expires))) return Corrupt();
        for (var i = 0; i < items.Count; i++)
        {
            var terminal = items[i].State is BatchItemState.Succeeded or BatchItemState.Failed; var at = completionTimes[i];
            if (terminal != (at is not null) || at < header.Created || at > now || at > header.Completed
                || (items[i].Success is { } receipt && receipt.UpdateTime > at)) return Corrupt();
        }
        var stateValue = header.State switch { "RUNNING" => BatchOperationState.Running, "COMPLETED" => BatchOperationState.Completed,
            "FAILED" => BatchOperationState.Failed, _ => (BatchOperationState)(-1) };
        var error = header.Error is null ? null : Decode<BatchOperationFailure>(header.Error);
        if (stateValue == BatchOperationState.Running ? header.Completed is not null || header.Error is not null
            : stateValue == BatchOperationState.Completed ? header.Completed is null || header.Error is not null || !recovery.Plan!.NormallyCompleted
            : stateValue == BatchOperationState.Failed ? header.Completed is null || error is null || !Enum.IsDefined(error.Kind)
            : true) return Corrupt();
        return new(BatchJournalReadStatus.Found, new(journal, stateValue, header.Created, header.Completed, header.Expires, header.RetainUntil, error));
    }

    private static BatchRespondRequest? Normalize(BatchRespondRequest? request)
    {
        if (request is null || !VerificationResourceName.TryParse(request.Parent, out var parent) || parent!.School is null || parent.Check is not null
            || !ReportConfigCreationWrite.ValidRequestId(request.RequestId) || request.Requests is null || request.Requests.Count == 0) return null;
        var names = new HashSet<string>(StringComparer.Ordinal); var items = new List<PreUploadCheckWrite>();
        foreach (var write in request.Requests)
        {
            var command = write?.Command;
            if (command is null || command.Operation != PreUploadCheckOperation.Respond || !VerificationResourceName.TryParse(command.Name, out var check)
                || check!.Check is null || check.Period != parent.Period || check.School != parent.School || !names.Add(command.Name)
                || !ValidText(command.ETag) || !ValidText(command.DataRevision) || !ValidText(command.Comment)) return null;
            items.Add(write! with { Command = command with { Comment = command.Comment ?? "" } });
        }
        return request with { Requests = items.AsReadOnly() };
    }
    private static T? Decode<T>(string json) where T : class
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            if (!UniqueProperties(document.RootElement)) return null;
            var value = JsonSerializer.Deserialize<T>(json, Json);
            return value is not null && JsonSerializer.Serialize(value, Json) == json ? value : null;
        }
        catch (JsonException) { return null; }
    }
    private static bool UniqueProperties(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject()) if (!names.Add(property.Name) || !UniqueProperties(property.Value)) return false;
        }
        else if (element.ValueKind == JsonValueKind.Array)
            foreach (var item in element.EnumerateArray()) if (!UniqueProperties(item)) return false;
        return true;
    }
    private static bool ValidActor(VerificationActor? actor) => actor is not null && actor.Subject != Guid.Empty
        && !string.IsNullOrWhiteSpace(actor.Issuer) && !string.IsNullOrWhiteSpace(actor.LegacyUserKey) && ValidText(actor.Issuer) && ValidText(actor.LegacyUserKey);
    private static bool ValidText(string? value)
    {
        if (value is null) return true; var remaining = value.AsSpan();
        while (!remaining.IsEmpty) { if (Rune.DecodeFromUtf16(remaining, out _, out var consumed) != OperationStatus.Done) return false; remaining = remaining[consumed..]; }
        return true;
    }
    private static byte[] RequestKey(VerificationActor actor, string parent, Guid requestId)
        => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new[] { "BatchRespondReportChecks", actor.Issuer, actor.Subject.ToString("D"), parent, requestId.ToString("D") }, Json));
    private static bool Unavailable(SqlException e) => e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20);
    private static BatchJournalReadResult Corrupt() => new(BatchJournalReadStatus.DataUnavailable);
    private static DateTimeOffset? Date(SqlDataReader row, int index) => row.IsDBNull(index) ? null : SqlReportCheckReadRepository.Utc(row.GetDateTime(index));
    private static async Task<DateTimeOffset> Now(SqlConnection c, SqlTransaction t, CancellationToken ct)
    { using var cmd = new SqlCommand("SELECT SYSUTCDATETIME()", c, t); return SqlReportCheckReadRepository.Utc((DateTime)(await cmd.ExecuteScalarAsync(ct))!); }
    private static async Task<bool> School(SqlConnection c, SqlTransaction t, string parent, bool write, CancellationToken ct)
    {
        using var cmd = Scope(c, t, parent, write
            ? "SELECT COUNT(*) FROM verification.SchoolVerification WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school"
            : "SELECT COUNT(*) FROM verification.SchoolVerification WITH(HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school");
        return (int)(await cmd.ExecuteScalarAsync(ct))! == 1;
    }
    private static SqlCommand Operation(SqlConnection c, SqlTransaction t, VerificationOperationName name, string sql)
    { var cmd = Scope(c, t, name.Parent, sql); Put(cmd, "@operation", SqlDbType.VarChar, name.OperationId, 63); return cmd; }
    private static SqlCommand Scope(SqlConnection c, SqlTransaction t, string parent, string sql)
    {
        VerificationResourceName.TryParse(parent, out var scope); var cmd = new SqlCommand(sql, c, t);
        Put(cmd, "@period", SqlDbType.VarChar, scope!.Period, 63); Put(cmd, "@school", SqlDbType.VarChar, scope.School!, 63); return cmd;
    }
    private static void Put(SqlCommand cmd, string name, SqlDbType type, object value, int size = 0)
        => (size == 0 ? cmd.Parameters.Add(name, type) : cmd.Parameters.Add(name, type, size)).Value = value;
}
