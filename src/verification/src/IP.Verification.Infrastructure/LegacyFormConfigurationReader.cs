using System.Data;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

internal sealed record LegacyFormConfiguration(string Key, string PeriodKey, string ReportKey,
    string Stage, string State, int Serial, byte[] Version, DateTimeOffset? ClosedAt, int? DisplayOrder, DateTimeOffset? CreateTime, DateTimeOffset? UpdateTime);

// Keeps legacy catalog identifiers intact. Public resource names are resolved by the repository.
internal sealed class LegacyFormConfigurationReader
{
    public async Task<LegacyFormConfiguration?> ReadAsync(SqlConnection connection, SqlTransaction? transaction,
        string periodKey, string formKey, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(periodKey) || periodKey.Length > 12 ||
            string.IsNullOrWhiteSpace(formKey) || formKey.Length > 12)
            throw new ArgumentException("An exact legacy period and FORM key are required.");
        using var command = new SqlCommand("""
            SELECT QA_OPENDATA_STAT_KEY,PERIOD_KEY,FORM_KEY,SECTION,CHECK_STATUS,
                QA_OPENDATA_STAT_SERIAL_KEY,ROW_VERSION,CLOSED_AT_UTC,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM
            WHERE QA_OPENDATA_STAT_KEY=@key AND PERIOD_KEY=@period AND ACTIVE=N'Y'
            """, connection, transaction);
        command.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = formKey;
        command.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = periodKey;
        await using var reader = await command.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return null;
        // SQL collation may ignore case/trailing spaces; do not alias distinct resource identifiers.
        if (reader.GetString(0) != formKey || reader.GetString(1) != periodKey) return null;
        var stage = reader.GetString(3) switch
        {
            "First" => "first",
            "Second" => "second",
            _ => throw new InvalidOperationException("Unsupported legacy FORM section.")
        };
        var state = (reader.IsDBNull(4) ? null : reader.GetString(4)) switch
        {
            "Processing" => "OPEN",
            "Finished" => "CLOSED",
            _ => throw new InvalidOperationException("Unsupported legacy FORM status.")
        };
        return new(reader.GetString(0), reader.GetString(1), reader.GetString(2), stage, state,
            reader.GetInt32(5), (byte[])reader[6], reader.IsDBNull(7) ? null :
                new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(7), DateTimeKind.Utc)),
            reader.IsDBNull(8) ? null : reader.GetInt32(8),
            reader.IsDBNull(9) ? null : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(9), DateTimeKind.Utc)),
            reader.IsDBNull(10) ? null : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(10), DateTimeKind.Utc)));
    }
}
