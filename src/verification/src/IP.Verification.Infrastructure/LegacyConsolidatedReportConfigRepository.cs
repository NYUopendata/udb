using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Application authorization precedes every call, including replay. Local guarded database only.
public sealed class LegacyConsolidatedReportConfigRepository : IReportConfigRepository
{
    private readonly LegacyConsolidatedSqlDatabase database;
    private readonly LegacyFormCloseCoordinator coordinator;

    public LegacyConsolidatedReportConfigRepository(LegacyConsolidatedSqlDatabase database, TimeSpan retention)
    {
        this.database = database;
        coordinator = new(retention);
    }

    public async Task<ReportConfigSnapshot?> ReadAsync(string name, CancellationToken cancellationToken = default)
    {
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var result = await new LegacyFormResourceReader().ReadAsync(connection, transaction, name, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<ConfigCloseResult> CloseAsync(VerificationActor actor, CloseReportConfig request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(request);
        var identifiers = new LegacyResourceIdentifier();
        if (!ReportConfigName.TryParse(request.Name, out var resource) ||
            !identifiers.TryDecode(resource!.Period, out var period) ||
            !identifiers.TryDecode(resource.Config, out var form)) return new(ConfigCloseStatus.NotFound);
        var before = ParseVersion(request.ETag);
        if (request.RequestId is Guid requested)
        {
            var id = requested.ToString("D");
            if (id[14] != '4' || !"89ab".Contains(id[19]))
                throw new ArgumentException("requestId must be UUIDv4 when supplied.");
        }
        var binding = await ReadAsync(request.Name, cancellationToken);
        if (binding is null) return new(ConfigCloseStatus.NotFound);
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        using (var stage = new SqlCommand("SELECT SECTION FROM dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WHERE PERIOD_KEY=@period AND SECTION=@section", connection, transaction))
        {
            stage.Parameters.Add("@period", SqlDbType.VarChar, 12).Value = period;
            stage.Parameters.Add("@section", SqlDbType.NVarChar, 12).Value = binding.Stage == "first" ? "First" : "Second";
            if (await stage.ExecuteScalarAsync(cancellationToken) is not string) return new(ConfigCloseStatus.NotFound);
        }
        using (var gate = new SqlCommand("SELECT QA_OPENDATA_STAT_KEY FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WITH(UPDLOCK,HOLDLOCK) WHERE QA_OPENDATA_STAT_KEY=@key AND PERIOD_KEY=@period", connection, transaction))
        {
            gate.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = form;
            gate.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
            if (await gate.ExecuteScalarAsync(cancellationToken) is not string) return new(ConfigCloseStatus.NotFound);
        }
        var current = await new LegacyFormResourceReader().ReadAsync(connection, transaction, request.Name, cancellationToken);
        if (current is null) return new(ConfigCloseStatus.NotFound);
        if (current.Stage != binding.Stage || current.ReportId != binding.ReportId) return new(ConfigCloseStatus.VersionConflict);
        var userSerial = await UserSerial(connection, transaction, actor.LegacyUserKey, cancellationToken);
        var trace = request.RequestId ?? Guid.NewGuid();
        var result = await coordinator.CloseAsync(connection, transaction, form, before, actor, userSerial,
            request.Reason, trace, cancellationToken);
        if (result.Status == "RequestIdReused") return new(ConfigCloseStatus.RequestIdReused);
        if (result.Status == "NotFound") return new(ConfigCloseStatus.NotFound);
        if (result.Status == "PreconditionFailed")
        {
            if (current.ETag != request.ETag) return new(ConfigCloseStatus.VersionConflict);
            if (current.State == "CLOSED") return new(ConfigCloseStatus.AlreadyClosed);
            throw new InvalidOperationException("Legacy FORM cannot advance its modification serial.");
        }
        var response = await new LegacyFormCloseReceiptReader().ReadAsync(connection, transaction,
            request.Name, period, form, actor, trace, result.Version!, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new(result.Status == "Written" ? ConfigCloseStatus.Committed : ConfigCloseStatus.Replayed, response);
    }

    private byte[] ParseVersion(string etag)
    {
        if (etag is null || etag.Length != 14 || etag[0] != '"' || etag[^1] != '"')
            throw new ArgumentException("A valid configuration version is required.");
        var bytes = new byte[8];
        if (!Convert.TryFromBase64String(etag[1..^1], bytes, out var count) || count != 8 ||
            Convert.ToBase64String(bytes) != etag[1..^1]) throw new ArgumentException("A canonical version is required.");
        return bytes;
    }

    private async Task<int> UserSerial(SqlConnection connection, SqlTransaction transaction, string key, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(key) || key.Length > 12) throw new ArgumentException("Legacy actor key required.");
        using var query = new SqlCommand("SELECT USER_KEY,USER_SERIAL_KEY FROM dbo.SYS_B_USER WHERE USER_KEY=@key AND ACTIVE='Y'", connection, transaction);
        query.Parameters.Add("@key", SqlDbType.VarChar, 12).Value = key;
        await using var reader = await query.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token) || reader.GetString(0) != key || reader.GetInt32(1) < 1)
            throw new InvalidOperationException("Active legacy audit actor is unavailable.");
        var serial = reader.GetInt32(1);
        if (await reader.ReadAsync(token)) throw new InvalidOperationException("Legacy audit actor is ambiguous.");
        return serial;
    }
}
