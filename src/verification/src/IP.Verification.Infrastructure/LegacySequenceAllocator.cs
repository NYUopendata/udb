using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Sequence selection is server-owned. FORM creation uses the legacy SEQ_RPT row.
internal sealed class LegacySequenceAllocator
{
    public async Task<string> AllocateAsync(SqlConnection connection, SqlTransaction transaction,
        string sequenceId, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(sequenceId) || sequenceId.Length > 20)
            throw new ArgumentException("An exact legacy sequence ID is required.");
        using var command = new SqlCommand("""
            UPDATE dbo.SYS_SEQ SET NOW_VALUE=NOW_VALUE+1 OUTPUT INSERTED.NOW_VALUE
            WHERE ID=@sequence AND CONVERT(varbinary(20),ID)=CONVERT(varbinary(20),@sequence)
                AND NOW_VALUE IS NOT NULL AND NOW_VALUE>=0 AND NOW_VALUE<2147483647
                AND (MAX_VAL IS NULL OR NOW_VALUE<MAX_VAL)
                AND (ID_LEN IS NULL OR ID_LEN=12)
            """, connection, transaction);
        command.Parameters.Add("@sequence", SqlDbType.VarChar, 20).Value = sequenceId;
        var value = await command.ExecuteScalarAsync(token);
        if (value is not long number)
            throw new InvalidOperationException("Legacy sequence is missing, incompatible or exhausted.");
        return number.ToString("X12", CultureInfo.InvariantCulture);
    }
}
