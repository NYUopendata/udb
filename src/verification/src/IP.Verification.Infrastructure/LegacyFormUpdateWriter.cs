using System.Data;
using IP.Verification.Application.Authorization;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Transaction primitive only. The application must authorize, enforce period policy,
// and commit the FORM update and audit together.
internal sealed class LegacyFormUpdateWriter
{
    public async Task<int?> UpdateAsync(SqlConnection connection, SqlTransaction transaction,
        string formKey, byte[] expectedVersion, VerificationActor actor, int legacyUserSerial,
        int displayOrder, Guid requestId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(expectedVersion);
        if (string.IsNullOrWhiteSpace(formKey) || formKey.Length > 12 || expectedVersion.Length != 8 ||
            string.IsNullOrWhiteSpace(actor.LegacyUserKey) || actor.LegacyUserKey.Length > 12 || legacyUserSerial < 1 ||
            string.IsNullOrWhiteSpace(actor.Issuer) || actor.Issuer.Length > 512 || actor.Subject == Guid.Empty ||
            requestId == Guid.Empty)
            throw new ArgumentException("A complete FORM version and legacy audit identity are required.");
        using var command = new SqlCommand("""
            SET XACT_ABORT ON;
            DECLARE @now datetime2(7)=SYSUTCDATETIME();
            UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM
            SET DISPLAY_ORDER=@order,UPDATED_AT_UTC=@now,
                QA_OPENDATA_STAT_SERIAL_KEY=QA_OPENDATA_STAT_SERIAL_KEY+1,
                TRX_DATE=CONVERT(nvarchar(19),DATEADD(hour,8,@now),120),
                TRX_USER_KEY=@user,TRX_USER_SERIAL_KEY=@userSerial
            WHERE QA_OPENDATA_STAT_KEY=@key AND ROW_VERSION=@version AND ACTIVE=N'Y'
                AND QA_OPENDATA_STAT_SERIAL_KEY<2147483647;
            IF @@ROWCOUNT=0 RETURN;
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG
                (QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
                 CHECK_STATUS,COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,
                 LOCAL_HOST_IP,LOCAL_HOST_NAME,ACTOR_ISSUER,ACTOR_SUBJECT,REQUEST_ID,CLOSE_REASON,
                 BEFORE_VERSION,AFTER_VERSION,OCCURRED_AT_UTC,RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC)
            SELECT QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
                CHECK_STATUS,COMMENT,ACTIVE,'Update',TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,'','',
                @issuer,@subject,@request,NULL,@version,ROW_VERSION,@now,RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=@key;
            SELECT QA_OPENDATA_STAT_SERIAL_KEY FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=@key;
            """, connection, transaction);
        command.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = formKey;
        command.Parameters.Add("@version", SqlDbType.Binary, 8).Value = expectedVersion;
        command.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = actor.LegacyUserKey;
        command.Parameters.Add("@userSerial", SqlDbType.Int).Value = legacyUserSerial;
        command.Parameters.Add("@issuer", SqlDbType.NVarChar, 512).Value = actor.Issuer;
        command.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
        command.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = requestId;
        command.Parameters.Add("@order", SqlDbType.Int).Value = displayOrder;
        return await command.ExecuteScalarAsync(cancellationToken) is int serial ? serial : null;
    }
}
