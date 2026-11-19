using System.Data;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

internal sealed class LegacyAuditUserReader
{
    public async Task<int> ReadAsync(SqlConnection connection, SqlTransaction transaction, string key, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(key) || key.Length > 12) throw new ArgumentException("Legacy actor key required.");
        using var query = new SqlCommand("SELECT USER_KEY,USER_SERIAL_KEY FROM dbo.SYS_B_USER WHERE USER_KEY=@key AND ACTIVE='Y'", connection, transaction);
        query.Parameters.Add("@key", SqlDbType.VarChar, 12).Value = key;
        await using var reader = await query.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token) || reader.GetString(0) != key || reader.GetInt32(1) < 1)
            throw new InvalidOperationException("Active legacy audit actor is unavailable.");
        var serial = reader.GetInt32(1);
        if (await reader.ReadAsync(token)) throw new InvalidOperationException("Legacy audit actor is ambiguous.");
        return serial;
    }
}
