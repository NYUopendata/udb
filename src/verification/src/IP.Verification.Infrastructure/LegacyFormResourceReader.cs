using System.Data;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

internal sealed class LegacyFormResourceReader
{
    public async Task<ReportConfigSnapshot?> ReadAsync(SqlConnection connection, SqlTransaction transaction,
        string name, CancellationToken token = default)
    {
        var identifiers = new LegacyResourceIdentifier();
        if (!ReportConfigName.TryParse(name, out var resource) ||
            !identifiers.TryDecode(resource!.Period, out var period) ||
            !identifiers.TryDecode(resource.Config, out var form)) return null;
        var current = await new LegacyFormConfigurationReader().ReadAsync(connection, transaction, period, form, token);
        if (current is null) return null;
        if (current.ReportKey.Length > 12)
            throw new InvalidOperationException("Legacy FORM report key exceeds the catalog key capacity.");
        using var references = new SqlCommand("""
            SELECT p.PERIOD_KEY,d.REPORT_DISPLAY_KEY
            FROM dbo.SYS_B_PERIOD p CROSS JOIN dbo.SBR_REPORT_DISPLAY d
            WHERE p.PERIOD_KEY=@period AND d.REPORT_DISPLAY_KEY=@report
            """, connection, transaction);
        references.Parameters.Add("@period", SqlDbType.VarChar, 12).Value = period;
        references.Parameters.Add("@report", SqlDbType.VarChar, 12).Value = current.ReportKey;
        await using var reader = await references.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token))
            throw new InvalidOperationException("Legacy FORM references a missing period or report catalog entry.");
        if (reader.GetString(0) != period || reader.GetString(1) != current.ReportKey)
            throw new InvalidOperationException("Legacy FORM catalog keys are not exact matches.");
        var reportId = identifiers.Encode(reader.GetString(1));
        if (await reader.ReadAsync(token))
            throw new InvalidOperationException("Legacy FORM catalog reference is ambiguous.");
        return new(name, reportId, current.Stage, current.State,
            "\"" + Convert.ToBase64String(current.Version) + "\"", current.ClosedAt);
    }
}
