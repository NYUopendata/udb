using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Catalog;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class LegacyPeriodCatalog(LegacyConsolidatedSqlDatabase database) : IPeriodCatalog
{
    public async Task<PeriodCatalogEntry?> FindAsync(string periodName, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenAsync(cancellationToken);
        return await ReadAsync(connection, null, periodName, cancellationToken);
    }

    internal async Task<PeriodCatalogEntry?> ReadAsync(SqlConnection connection, SqlTransaction? transaction,
        string periodName, CancellationToken token)
    {
        var parts = periodName.Split('/');
        if (parts is not { Length: 2 } || parts[0] != "verificationPeriods" ||
            !new LegacyResourceIdentifier().TryDecode(parts[1], out var key)) return null;
        using var command = new SqlCommand("SELECT PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE FROM dbo.SYS_B_PERIOD WHERE PERIOD_KEY=@key", connection, transaction);
        command.Parameters.Add("@key", SqlDbType.VarChar, 12).Value = key;
        await using var reader = await command.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token) || reader.GetString(0) != key) return null;
        var revision = Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
        { Key = key, Serial = reader.GetInt32(1), Year = reader.GetInt32(2), Semester = reader.GetInt32(3), Active = reader.GetString(4) })));
        var result = new PeriodCatalogEntry(periodName, revision, reader.GetString(4) == "Y");
        if (await reader.ReadAsync(token)) throw new CatalogUnavailableException();
        return result;
    }
}
