using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Catalog;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class LegacyConsolidatedConfigurationCatalog(LegacyConsolidatedSqlDatabase database) : IConfigurationCatalog
{
    public async Task<ConfigurationCatalogEntry?> FindAsync(string periodName, string reportName, CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = await database.OpenAsync(cancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            var result = await ReadAsync(connection, transaction, periodName, reportName, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch (SqlException) { throw new CatalogUnavailableException(); }
    }

    // Creation can re-read this snapshot inside its own transaction before writing FORM.
    internal async Task<ConfigurationCatalogEntry?> ReadAsync(SqlConnection connection, SqlTransaction transaction,
        string periodName, string reportName, CancellationToken token)
    {
        var periods = periodName?.Split('/');
        var reports = reportName?.Split('/');
        var ids = new LegacyResourceIdentifier();
        if (periods is not { Length: 2 } || periods[0] != "verificationPeriods" ||
            reports is not { Length: 2 } || reports[0] != "reports" ||
            !ids.TryDecode(periods[1], out var period) || !ids.TryDecode(reports[1], out var report)) return null;
        using var command = new SqlCommand("""
            SELECT p.PERIOD_KEY,p.PERIOD_SERIAL_KEY,p.YEAR,p.SEMESTER,p.ACTIVE,
                d.REPORT_DISPLAY_KEY,d.REPORT_DISPLAY_SERIAL_KEY,d.ACTIVE,d.DISPLAY_ON_OPENDATA
            FROM dbo.SYS_B_PERIOD p CROSS JOIN dbo.SBR_REPORT_DISPLAY d
            WHERE p.PERIOD_KEY=@period AND d.REPORT_DISPLAY_KEY=@report
            """, connection, transaction);
        command.Parameters.Add("@period", SqlDbType.VarChar, 12).Value = period;
        command.Parameters.Add("@report", SqlDbType.VarChar, 12).Value = report;
        await using var reader = await command.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return null;
        if (reader.GetString(0) != period || reader.GetString(5) != report) return null;
        var periodActive = reader.GetString(4);
        var reportActive = reader.GetString(7);
        var display = reader.IsDBNull(8) ? null : reader.GetString(8);
        var revision = Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
        {
            PeriodKey = period, PeriodSerial = reader.GetInt32(1), Year = reader.GetInt32(2), Semester = reader.GetInt32(3),
            PeriodActive = periodActive, ReportKey = report, ReportSerial = reader.GetInt32(6),
            ReportActive = reportActive, Display = display
        })));
        var result = new ConfigurationCatalogEntry(periodName!, reportName!, revision,
            periodActive == "Y", reportActive == "Y" && display is "Current" or "Test", ["first", "second"]);
        if (await reader.ReadAsync(token)) throw new CatalogUnavailableException();
        return result;
    }
}
