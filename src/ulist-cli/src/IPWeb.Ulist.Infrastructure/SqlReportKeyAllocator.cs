using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.Infrastructure;

/// <summary>以呼叫端交易配置SEQ_RPT業務鍵；格式與舊版12碼大寫十六進位一致。</summary>
public sealed class SqlReportKeyAllocator
{
    public async Task<IReadOnlyList<string>> ReserveAsync(SqlConnection connection, SqlTransaction transaction,
        int count, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        if (connection.State != ConnectionState.Open || !ReferenceEquals(transaction.Connection, connection))
            throw new ArgumentException("ActiveCallerTransactionRequired", nameof(transaction));
        cancellationToken.ThrowIfCancellationRequested();
        if (count == 0) return Array.Empty<string>();

        // Legacy IPEntities.GetsysKey converts NOW_VALUE to Int32, increments,
        // and formats uppercase hexadecimal padded to 12 characters. Preserve
        // that capacity and format; the caller now owns commit/rollback. The
        // update lock is held until that transaction ends, preventing overlap.
        const string sql = """
            DECLARE @Start bigint;
            SELECT @Start=NOW_VALUE FROM dbo.SYS_SEQ WITH (UPDLOCK,HOLDLOCK) WHERE ID=@Id;
            IF @Start IS NULL THROW 51001, 'ReportSequenceMissingOrNull', 1;
            IF @Start < 0 OR @Start > CONVERT(bigint,2147483647)-@Count
                THROW 51002, 'ReportSequenceCapacityExceeded', 1;
            UPDATE dbo.SYS_SEQ SET NOW_VALUE=@Start+@Count WHERE ID=@Id;
            SELECT @Start;
            """;
        await using var command = new SqlCommand(sql, connection, transaction) { CommandTimeout = 30 };
        command.Parameters.Add("@Id", SqlDbType.VarChar, 20).Value = "SEQ_RPT";
        command.Parameters.Add("@Count", SqlDbType.Int).Value = count;
        var start = (long)(await command.ExecuteScalarAsync(cancellationToken))!;
        var keys = new string[count];
        for (var i = 0; i < count; i++)
            keys[i] = (start + i + 1).ToString("X12", CultureInfo.InvariantCulture);
        return Array.AsReadOnly(keys);
    }
}
