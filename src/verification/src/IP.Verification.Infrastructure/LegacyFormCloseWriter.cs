using IP.Verification.Domain;
using System.Data;
using IP.Verification.Application.Authorization;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Transaction primitive only. The application must authorize, enforce period policy,
// and persist the idempotency receipt before committing the same transaction.
internal sealed class LegacyFormCloseWriter
{
    public async Task<int?> CloseAsync(SqlConnection connection, SqlTransaction transaction,
        string formKey, byte[] expectedVersion, VerificationActor actor, int legacyUserSerial,
        string reason, Guid requestId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(expectedVersion);
        if (string.IsNullOrWhiteSpace(formKey) || formKey.Length > 12 || expectedVersion.Length != 8 ||
            string.IsNullOrWhiteSpace(actor.LegacyUserKey) || actor.LegacyUserKey.Length > 12 || legacyUserSerial < 1 ||
            string.IsNullOrWhiteSpace(actor.Issuer) || actor.Issuer.Length > 512 || actor.Subject == Guid.Empty ||
            string.IsNullOrWhiteSpace(reason) || requestId == Guid.Empty)
            throw new ArgumentException("A complete FORM version and legacy audit identity are required.");
        ReportState state;
        string period;
        DateTimeOffset now;
        using (var read = new SqlCommand("""
            SELECT PERIOD_KEY,ROW_VERSION,CHECK_STATUS,CLOSED_AT_UTC,SYSUTCDATETIME(),FORM_KEY
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WITH(UPDLOCK,HOLDLOCK)
            WHERE QA_OPENDATA_STAT_KEY=@key AND ACTIVE=N'Y'
            """, connection, transaction))
        {
            read.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = formKey;
            await using var reader = await read.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken)) return null;
            period = reader.GetString(0);
            var status = reader.GetString(2);
            if (status is not ("Processing" or "Finished") || (status == "Finished") != !reader.IsDBNull(3))
                throw new InvalidOperationException("Invalid FORM close state.");
            state = new(reader.GetString(5), Convert.ToHexString((byte[])reader[1]), reader.IsDBNull(3) ? null
                : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(3), DateTimeKind.Utc)));
            now = new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(4), DateTimeKind.Utc));
        }
        var work = new VerificationWork(period, [], [], [state]);
        var closed = work.CloseReport(state.Id, Convert.ToHexString(expectedVersion), now);
        if (closed.Decision != ReportCloseDecision.Closed) return null;
        using var command = new SqlCommand("""
            SET XACT_ABORT ON;
            UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM
            SET CHECK_STATUS=N'Finished',CLOSED_AT_UTC=@now,UPDATED_AT_UTC=@now,
                QA_OPENDATA_STAT_SERIAL_KEY=QA_OPENDATA_STAT_SERIAL_KEY+1,
                TRX_DATE=CONVERT(nvarchar(19),DATEADD(hour,8,@now),120),
                TRX_USER_KEY=@user,TRX_USER_SERIAL_KEY=@userSerial
            WHERE QA_OPENDATA_STAT_KEY=@key AND ROW_VERSION=@version AND ACTIVE=N'Y'
                AND CHECK_STATUS=N'Processing' AND QA_OPENDATA_STAT_SERIAL_KEY<2147483647;
            IF @@ROWCOUNT=0 RETURN;
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG
                (QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
                 CHECK_STATUS,COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,
                 LOCAL_HOST_IP,LOCAL_HOST_NAME,ACTOR_ISSUER,ACTOR_SUBJECT,REQUEST_ID,CLOSE_REASON,
                 BEFORE_VERSION,AFTER_VERSION,OCCURRED_AT_UTC,RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC)
            SELECT QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
                CHECK_STATUS,COMMENT,ACTIVE,'Update',TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,'','',
                @issuer,@subject,@request,@reason,@version,ROW_VERSION,@now,RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=@key;
            SELECT QA_OPENDATA_STAT_SERIAL_KEY FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=@key;
            """, connection, transaction);
        command.Parameters.Add("@now", SqlDbType.DateTime2).Value = closed.Report!.ClosedAt!.Value.UtcDateTime;
        command.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = formKey;
        command.Parameters.Add("@version", SqlDbType.Binary, 8).Value = expectedVersion;
        command.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = actor.LegacyUserKey;
        command.Parameters.Add("@userSerial", SqlDbType.Int).Value = legacyUserSerial;
        command.Parameters.Add("@issuer", SqlDbType.NVarChar, 512).Value = actor.Issuer;
        command.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
        command.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = requestId;
        command.Parameters.Add("@reason", SqlDbType.NVarChar, -1).Value = reason;
        return await command.ExecuteScalarAsync(cancellationToken) is int serial ? serial : null;
    }
}
