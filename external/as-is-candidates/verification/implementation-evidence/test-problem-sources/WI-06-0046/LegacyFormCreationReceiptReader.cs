using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Caller authorizes before replay. A successful receipt is historical and does not depend on current FORM/catalog state.
internal sealed class LegacyFormCreationReceiptReader
{
    private readonly long retentionMilliseconds;
    public LegacyFormCreationReceiptReader(TimeSpan retention)
    {
        if (retention.TotalMilliseconds < 1) throw new ArgumentOutOfRangeException(nameof(retention));
        retentionMilliseconds = checked((long)retention.TotalMilliseconds);
    }

    public async Task<ConfigCreateResult?> ReadAsync(SqlConnection connection, SqlTransaction transaction,
        VerificationActor actor, ReportConfigCreationWrite request, CancellationToken token = default)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(request);
        var ids = new LegacyResourceIdentifier();
        if (!request.IsValid() || !ReportConfigName.TryParse(request.Name, out var resource) ||
            !ids.TryDecode(resource!.Period, out var period) ||
            string.IsNullOrWhiteSpace(actor.Issuer) || actor.Issuer.Length > 512 || actor.Subject == Guid.Empty)
            throw new ArgumentException("Canonical resource and complete receipt identity required.");
        if (request.RequestId is null) return null;
        using var command = new SqlCommand("""
            SELECT PERIOD_KEY,RESOURCE_ID,FORM_KEY,SECTION,DISPLAY_ORDER,AFTER_VERSION,CREATED_AT_UTC,UPDATED_AT_UTC
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG
            WHERE PERIOD_KEY=@period AND REQUEST_ID=@request AND ACTOR_SUBJECT=@subject
                AND CONVERT(varbinary(max),ACTOR_ISSUER)=CONVERT(varbinary(max),@issuer)
                AND TRX_MODE=N'Add' AND CHECK_STATUS=N'Processing'
                AND OCCURRED_AT_UTC<=SYSUTCDATETIME()
                AND DATEDIFF_BIG(millisecond,OCCURRED_AT_UTC,SYSUTCDATETIME())<@retention
            """, connection, transaction);
        command.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
        command.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = request.RequestId.Value;
        command.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
        command.Parameters.Add("@issuer", SqlDbType.NVarChar, 512).Value = actor.Issuer;
        command.Parameters.Add("@retention", SqlDbType.BigInt).Value = retentionMilliseconds;
        await using var reader = await command.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return null;
        if (reader.GetString(0) != period) throw new InvalidOperationException("Receipt period is not an exact match.");
        var name = request.Parent + "/reportConfigs/" + reader.GetString(1);
        var report = ids.Encode(reader.GetString(2));
        var stage = reader.GetString(3) switch
        {
            "First" => "first", "Second" => "second",
            _ => throw new InvalidOperationException("Unsupported creation receipt section.")
        };
        var result = new ReportConfigSnapshot(name, report, stage, "OPEN",
            "\"" + Convert.ToBase64String((byte[])reader[5]) + "\"", null, reader.GetInt32(4),
            new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(6), DateTimeKind.Utc)),
            new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(7), DateTimeKind.Utc)));
        if (await reader.ReadAsync(token)) throw new InvalidOperationException("Creation receipt is ambiguous.");
        if (name != request.Name || report != request.ReportId || stage != request.Section || result.DisplayOrder != request.DisplayOrder)
            return new(ConfigCreateStatus.RequestIdReused);
        return new(ConfigCreateStatus.Replayed, result);
    }
}
