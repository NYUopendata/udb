using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

internal sealed class LegacyFormCloseReceiptReader
{
    public async Task<ClosedReportConfig> ReadAsync(SqlConnection connection, SqlTransaction transaction,
        string name, string period, string form, VerificationActor actor, Guid request, byte[] version, CancellationToken token)
    {
        using var query = new SqlCommand("""
            SELECT PERIOD_KEY,FORM_KEY,SECTION,OCCURRED_AT_UTC,TRX_USER_KEY,CLOSE_REASON,
                RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG
            WHERE QA_OPENDATA_STAT_KEY=@key AND REQUEST_ID=@request AND ACTOR_SUBJECT=@subject
                AND CONVERT(varbinary(max),ACTOR_ISSUER)=CONVERT(varbinary(max),@issuer)
                AND AFTER_VERSION=@version AND CHECK_STATUS=N'Finished'
            """, connection, transaction);
        query.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = form;
        query.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = request;
        query.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
        query.Parameters.Add("@issuer", SqlDbType.NVarChar, 512).Value = actor.Issuer;
        query.Parameters.Add("@version", SqlDbType.Binary, 8).Value = version;
        await using var reader = await query.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token) || reader.GetString(0) != period)
            throw new InvalidOperationException("Close receipt is missing or outside the requested period.");
        var expectedName = $"verificationPeriods/{new LegacyResourceIdentifier().Encode(period)}/reportConfigs/{reader.GetString(6)}";
        if (name != expectedName) throw new InvalidOperationException("Close receipt resource identity mismatch.");
        var stage = reader.GetString(2) switch
        {
            "First" => "first", "Second" => "second",
            _ => throw new InvalidOperationException("Unsupported receipt section.")
        };
        var config = new ReportConfigSnapshot(name, new LegacyResourceIdentifier().Encode(reader.GetString(1)),
            stage, "CLOSED", "\"" + Convert.ToBase64String(version) + "\"",
            new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(3), DateTimeKind.Utc)),
            reader.IsDBNull(7) ? null : reader.GetInt32(7),
            reader.IsDBNull(8) ? null : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(8), DateTimeKind.Utc)),
            reader.IsDBNull(9) ? null : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(9), DateTimeKind.Utc)));
        var response = new ClosedReportConfig(config, new VerificationActor(actor.Issuer, actor.Subject, reader.GetString(4)), reader.GetString(5));
        if (await reader.ReadAsync(token)) throw new InvalidOperationException("Close receipt is ambiguous.");
        return response;
    }
}
