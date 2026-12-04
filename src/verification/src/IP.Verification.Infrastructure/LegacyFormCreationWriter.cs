using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Transaction primitive: caller authorizes, validates catalog/stage, handles replay and commits.
// sequenceId is server-owned; production FORM allocation uses SEQ_RPT, isolated tests use their own row.
internal sealed class LegacyFormCreationWriter
{
    public async Task<string> CreateAsync(SqlConnection connection, SqlTransaction transaction,
        VerificationActor actor, int legacyUserSerial, ReportConfigCreationWrite request, string catalogRevision,
        string sequenceId = "SEQ_RPT", CancellationToken token = default)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(request);
        var identifiers = new LegacyResourceIdentifier();
        if (!request.IsValid() || !ReportConfigName.TryParse(request.Name, out var resource) ||
            !identifiers.TryDecode(resource!.Period, out var period) ||
            !identifiers.TryDecode(request.ReportId, out var report) ||
            string.IsNullOrWhiteSpace(actor.LegacyUserKey) || actor.LegacyUserKey.Length > 12 || legacyUserSerial < 1 ||
            string.IsNullOrWhiteSpace(actor.Issuer) || actor.Issuer.Length > 512 || actor.Subject == Guid.Empty ||
            string.IsNullOrWhiteSpace(catalogRevision))
            throw new ArgumentException("Canonical legacy references and a complete audit identity are required.");
        var key = await new LegacySequenceAllocator().AllocateAsync(connection, transaction, sequenceId, token);
        using var command = new SqlCommand("""
            SET XACT_ABORT ON;
            DECLARE @now datetime2(7)=SYSUTCDATETIME();
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM
                (QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
                 CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,
                 RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC)
            VALUES(@key,1,@period,@section,@report,N'Processing',N'Y',
                CONVERT(nvarchar(19),DATEADD(hour,8,@now),120),@user,@userSerial,@resource,@order,@now,@now);
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG
                (QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
                 CHECK_STATUS,COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,
                 LOCAL_HOST_IP,LOCAL_HOST_NAME,ACTOR_ISSUER,ACTOR_SUBJECT,REQUEST_ID,
                 BEFORE_VERSION,AFTER_VERSION,OCCURRED_AT_UTC,RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC,CATALOG_REVISION)
            SELECT QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
                CHECK_STATUS,COMMENT,ACTIVE,N'Add',TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,N'',N'',
                @issuer,@subject,@request,NULL,ROW_VERSION,@now,RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC,@catalog
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=@key;
            """, connection, transaction);
        command.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = key;
        command.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
        command.Parameters.Add("@report", SqlDbType.NVarChar, 12).Value = report;
        command.Parameters.Add("@section", SqlDbType.NVarChar, 12).Value = request.Section == "first" ? "First" : "Second";
        command.Parameters.Add("@resource", SqlDbType.VarChar, 63).Value = resource.Config;
        command.Parameters.Add("@order", SqlDbType.Int).Value = request.DisplayOrder;
        command.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = actor.LegacyUserKey;
        command.Parameters.Add("@userSerial", SqlDbType.Int).Value = legacyUserSerial;
        command.Parameters.Add("@issuer", SqlDbType.NVarChar, 512).Value = actor.Issuer;
        command.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
        command.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = (object?)request.RequestId ?? DBNull.Value;
        // Internal audit (user ruling D4): the catalog revision this creation was checked against.
        command.Parameters.Add("@catalog", SqlDbType.NVarChar, -1).Value = catalogRevision;
        await command.ExecuteNonQueryAsync(token);
        return key;
    }
}
