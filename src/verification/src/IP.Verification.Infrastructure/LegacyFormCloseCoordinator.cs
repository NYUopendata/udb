using System.Data;
using IP.Verification.Application.Authorization;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

internal sealed record LegacyCloseOutcome(string Status, int? Serial, byte[]? Version);

// Caller owns authorization, period policy and commit. FORM_LOG is the immutable Close receipt.
internal sealed class LegacyFormCloseCoordinator
{
    private readonly long retentionMilliseconds;
    public LegacyFormCloseCoordinator(TimeSpan retention)
    {
        if (retention.TotalMilliseconds < 1) throw new ArgumentOutOfRangeException(nameof(retention));
        retentionMilliseconds = checked((long)retention.TotalMilliseconds);
    }

    public async Task<LegacyCloseOutcome> CloseAsync(SqlConnection connection, SqlTransaction transaction,
        string formKey, byte[] expectedVersion, VerificationActor actor, int legacyUserSerial,
        string reason, Guid requestId, CancellationToken token = default)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(expectedVersion);
        if (string.IsNullOrWhiteSpace(formKey) || formKey.Length > 12 || expectedVersion.Length != 8 ||
            string.IsNullOrWhiteSpace(actor.Issuer) || actor.Issuer.Length > 512 || actor.Subject == Guid.Empty ||
            string.IsNullOrWhiteSpace(actor.LegacyUserKey) || actor.LegacyUserKey.Length > 12 || legacyUserSerial < 1 ||
            string.IsNullOrWhiteSpace(reason) || requestId == Guid.Empty)
            throw new ArgumentException("Complete Close identity, version and request are required.");
        using (var gate = new SqlCommand("SELECT QA_OPENDATA_STAT_SERIAL_KEY FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WITH(UPDLOCK,HOLDLOCK) WHERE QA_OPENDATA_STAT_KEY=@key", connection, transaction))
        {
            gate.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = formKey;
            if (await gate.ExecuteScalarAsync(token) is not int) return new("NotFound", null, null);
        }
        using (var lookup = new SqlCommand("""
            SELECT TOP(1) QA_OPENDATA_STAT_SERIAL_KEY,BEFORE_VERSION,AFTER_VERSION,CLOSE_REASON
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG
            WHERE QA_OPENDATA_STAT_KEY=@key AND REQUEST_ID=@request AND ACTOR_SUBJECT=@subject
                AND CONVERT(varbinary(max),ACTOR_ISSUER)=CONVERT(varbinary(max),@issuer)
                AND CHECK_STATUS=N'Finished' AND OCCURRED_AT_UTC<=SYSUTCDATETIME()
                AND DATEDIFF_BIG(millisecond,OCCURRED_AT_UTC,SYSUTCDATETIME())<@retention
            ORDER BY OCCURRED_AT_UTC DESC,RPT_SEQ DESC
            """, connection, transaction))
        {
            lookup.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = formKey;
            lookup.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = requestId;
            lookup.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            lookup.Parameters.Add("@issuer", SqlDbType.NVarChar, 512).Value = actor.Issuer;
            lookup.Parameters.Add("@retention", SqlDbType.BigInt).Value = retentionMilliseconds;
            await using var reader = await lookup.ExecuteReaderAsync(token);
            if (await reader.ReadAsync(token))
            {
                if (!expectedVersion.SequenceEqual((byte[])reader[1]) || reader.GetString(3) != reason)
                    return new("RequestIdReused", null, null);
                return new("Replayed", reader.GetInt32(0), (byte[])reader[2]);
            }
        }
        var serial = await new LegacyFormCloseWriter().CloseAsync(connection, transaction, formKey,
            expectedVersion, actor, legacyUserSerial, reason, requestId, token);
        if (serial is null) return new("PreconditionFailed", null, null);
        using var current = new SqlCommand("SELECT ROW_VERSION FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=@key", connection, transaction);
        current.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = formKey;
        return new("Written", serial, (byte[])(await current.ExecuteScalarAsync(token))!);
    }
}
