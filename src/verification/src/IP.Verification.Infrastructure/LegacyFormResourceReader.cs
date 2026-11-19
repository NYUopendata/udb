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
            !identifiers.TryDecode(resource!.Period, out var period)) return null;
        var form = await ResolveKeyAsync(connection, transaction, period, resource.Config, false, token);
        if (form is null) return null;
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
            "\"" + Convert.ToBase64String(current.Version) + "\"", current.ClosedAt, current.DisplayOrder, current.CreateTime, current.UpdateTime);
    }
    internal async Task<string?> ResolveKeyAsync(SqlConnection connection, SqlTransaction transaction,
        string period, string resourceId, bool forUpdate, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(period) || period.Length > 12 ||
            string.IsNullOrWhiteSpace(resourceId) || resourceId.Length > 63)
            throw new ArgumentException("Exact period and resource identifiers are required.");
        using var query = new SqlCommand("SELECT QA_OPENDATA_STAT_KEY,PERIOD_KEY,RESOURCE_ID FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM " +
            (forUpdate ? "WITH(UPDLOCK,HOLDLOCK) " : "") +
            "WHERE PERIOD_KEY=@period AND RESOURCE_ID=@resource AND ACTIVE=N'Y'", connection, transaction);
        query.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
        query.Parameters.Add("@resource", SqlDbType.VarChar, 63).Value = resourceId;
        await using var reader = await query.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token) || reader.GetString(1) != period || reader.GetString(2) != resourceId) return null;
        return reader.GetString(0);
    }

}
