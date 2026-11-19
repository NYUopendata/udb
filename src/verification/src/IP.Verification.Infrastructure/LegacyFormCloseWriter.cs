using System.Data;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Transaction primitive only. The application must authorize, enforce period policy,
// and persist the IdentityServer audit/receipt before committing the same transaction.
internal sealed class LegacyFormCloseWriter
{
    public async Task<int?> CloseAsync(SqlConnection connection, SqlTransaction transaction,
        string formKey, byte[] expectedVersion, string legacyUserKey, int legacyUserSerial,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(formKey) || formKey.Length > 12 || expectedVersion.Length != 8 ||
            string.IsNullOrWhiteSpace(legacyUserKey) || legacyUserKey.Length > 12 || legacyUserSerial < 1)
            throw new ArgumentException("A complete FORM version and legacy audit identity are required.");
        using var command = new SqlCommand("""
            SET XACT_ABORT ON;
            DECLARE @now datetime2(7)=SYSUTCDATETIME();
            UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM
            SET CHECK_STATUS=N'Finished',CLOSED_AT_UTC=@now,
                QA_OPENDATA_STAT_SERIAL_KEY=QA_OPENDATA_STAT_SERIAL_KEY+1,
                TRX_DATE=CONVERT(nvarchar(19),DATEADD(hour,8,@now),120),
                TRX_USER_KEY=@user,TRX_USER_SERIAL_KEY=@userSerial
            WHERE QA_OPENDATA_STAT_KEY=@key AND ROW_VERSION=@version AND ACTIVE=N'Y'
                AND CHECK_STATUS=N'Processing' AND QA_OPENDATA_STAT_SERIAL_KEY<2147483647;
            IF @@ROWCOUNT=0 RETURN;
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG
                (QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
                 CHECK_STATUS,COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,
                 LOCAL_HOST_IP,LOCAL_HOST_NAME)
            SELECT QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
                CHECK_STATUS,COMMENT,ACTIVE,'Update',TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,'',''
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=@key;
            SELECT QA_OPENDATA_STAT_SERIAL_KEY FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=@key;
            """, connection, transaction);
        command.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = formKey;
        command.Parameters.Add("@version", SqlDbType.Binary, 8).Value = expectedVersion;
        command.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = legacyUserKey;
        command.Parameters.Add("@userSerial", SqlDbType.Int).Value = legacyUserSerial;
        return await command.ExecuteScalarAsync(cancellationToken) is int serial ? serial : null;
    }
}
