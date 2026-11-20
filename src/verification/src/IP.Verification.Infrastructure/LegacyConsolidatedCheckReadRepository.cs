using System.Data;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// One serializable snapshot. Missing assignment evidence is unknown, never a fabricated complete roster.
public sealed class LegacyConsolidatedCheckReadRepository(LegacyConsolidatedSqlDatabase database) : IReportCheckReadRepository
{
    public async Task<ReportCheckReadSnapshot?> ReadAsync(string name, CancellationToken cancellationToken)
    {
        var ids = new LegacyResourceIdentifier();
        if (!VerificationResourceName.TryParse(name, out var resource) || resource!.Check is null
            || !ids.TryDecode(resource.Period, out var period) || !ids.TryDecode(resource.School!, out var school)) return null;
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var configName = $"verificationPeriods/{resource.Period}/reportConfigs/{resource.Check}";
        var reader = new LegacyFormResourceReader();
        var form = await reader.ResolveKeyAsync(connection, transaction, period, resource.Check, false, cancellationToken);
        if (form is null) return null;
        var config = await reader.ReadAsync(connection, transaction, configName, cancellationToken);
        if (config is null) return null;
        var schoolName = $"verificationPeriods/{resource.Period}/schoolVerifications/{resource.School}";
        using var command = new SqlCommand("""
            SELECT u.DATA_REVISION,u.RESPONSE_REVISION,u.CHECK_STATUS,u.ROW_VERSION,u.CURRENT_RESULT_KEY,
                u.IS_APPLICABLE,u.APPLICABILITY_GENERATION,
                s.REQUIREMENT_REVISION,s.APPLICABILITY_REVISION,s.EXPECTED_REPORT_COUNT,
                s.APPLICABILITY_SOURCE_REVISION,s.APPLICABILITY_ESTABLISHED_AT_UTC,
                w.OPEN_AT_UTC,w.CLOSE_AT_UTC,w.ROW_VERSION,
                (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY m
                 JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.QA_OPENDATA_STAT_KEY=m.QA_OPENDATA_STAT_KEY
                 WHERE f.PERIOD_KEY=@period AND f.SECTION=N'First' AND f.ACTIVE=N'Y'
                   AND m.UNIVERSITY_KEY=@school AND m.IS_APPLICABLE=1),
                SYSUTCDATETIME()
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY u
            LEFT JOIN dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE s ON s.PERIOD_KEY=@period AND s.UNIVERSITY_KEY=@school
                AND s.SECTION=N'First' AND s.REQUIREMENT_REVISION IS NOT NULL AND s.ACTIVE=N'Y'
            LEFT JOIN dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW w ON w.PERIOD_KEY=@period AND w.SECTION=N'First'
            WHERE u.QA_OPENDATA_STAT_KEY=@form AND u.UNIVERSITY_KEY=@school
            """, connection, transaction);
        command.Parameters.Add("@period", SqlDbType.VarChar, 12).Value = period;
        command.Parameters.Add("@school", SqlDbType.VarChar, 12).Value = school;
        command.Parameters.Add("@form", SqlDbType.NVarChar, 12).Value = form;
        ReportSnapshot check;
        StageSnapshot? stage;
        ReportCheckApplicability? applicability;
        DateTimeOffset now;
        string? resultKey;
        long generation;
        await using (var rows = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (!await rows.ReadAsync(cancellationToken)) return null;
            resultKey = rows.IsDBNull(4) ? null : rows.GetString(4);
            generation = rows.GetInt64(6);
            check = new(name, config.ReportId, rows.IsDBNull(0) ? "" : rows.GetString(0), rows.GetInt64(1),
                resultKey is null ? null : rows.GetInt64(1), rows.GetString(2), Version((byte[])rows[3]),
                rows.IsDBNull(7) ? 0 : rows.GetInt64(7));
            now = Utc(rows.GetDateTime(16));
            stage = rows.IsDBNull(12) ? null : new($"verificationPeriods/{resource.Period}/stages/first",
                Utc(rows.GetDateTime(12)), Utc(rows.GetDateTime(13)), Version((byte[])rows[14]), null);
            applicability = rows.IsDBNull(8) || rows.IsDBNull(9) || rows.IsDBNull(10) || rows.IsDBNull(11) ? null
                : new(schoolName, rows.GetInt64(8), rows.GetInt32(9), rows.GetInt32(15), rows.GetBoolean(5),
                    rows.GetString(10), Utc(rows.GetDateTime(11)));
            if (await rows.ReadAsync(cancellationToken)) throw new InvalidOperationException("Ambiguous school assignment.");
        }
        CurrentCheckResponse? response = null;
        if (resultKey is not null)
        {
            using var history = new SqlCommand("""
                SELECT DATA_REVISION,RECORDED_AT_UTC FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG
                WHERE QA_OPENDATA_STAT_KEY=@form AND UNIVERSITY_KEY=@school AND AUDIT_RESULT_KEY=@result
                  AND APPLICABILITY_GENERATION=@generation AND RESPONSE_REVISION=@revision AND EVENT_TYPE='RESPONDED'
                """, connection, transaction);
            history.Parameters.Add("@form", SqlDbType.NVarChar, 12).Value = form;
            history.Parameters.Add("@school", SqlDbType.VarChar, 12).Value = school;
            history.Parameters.Add("@result", SqlDbType.NVarChar, 12).Value = resultKey;
            history.Parameters.Add("@generation", SqlDbType.BigInt).Value = generation;
            history.Parameters.Add("@revision", SqlDbType.BigInt).Value = check.ResponseRevision;
            await using var rows = await history.ExecuteReaderAsync(cancellationToken);
            if (await rows.ReadAsync(cancellationToken))
            {
                response = new(name, check.ResponseRevision, rows.GetString(0), Utc(rows.GetDateTime(1)));
                if (await rows.ReadAsync(cancellationToken)) throw new InvalidOperationException("Ambiguous response history.");
            }
        }
        await transaction.CommitAsync(cancellationToken);
        return new(check, stage, config, applicability, response, now);
    }
    private string Version(byte[] value) => "\"" + Convert.ToBase64String(value) + "\"";
    private DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
