using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public interface ISysSequenceService
{
    string[] GetsysKey(IAccountingDbContext context, string seqId, int count);
}

public static class LegacySysSequenceKey
{
    public static string Format(int value)
        => value.ToString("X").PadLeft(12, '0');
}

public sealed class DapperSysSequenceService : ISysSequenceService
{
    public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        var nowValue = context.Connection.ExecuteScalar<int?>(
            """
            SELECT CAST(NOW_VALUE AS int)
            FROM dbo.SYS_SEQ WITH (UPDLOCK, ROWLOCK)
            WHERE ID = @SeqId
            """,
            new { SeqId = seqId },
            context.Transaction);

        if (nowValue is null)
        {
            throw new InvalidOperationException($"SYS_SEQ '{seqId}' was not found.");
        }

        if (nowValue.Value < 0)
        {
            throw new InvalidOperationException($"SYS_SEQ '{seqId}' has a negative current value.");
        }

        // Validate the entire range before allocating keys or issuing any UPDATE.
        var endValue = checked(nowValue.Value + count);
        if (count == 0) return [];

        var keys = new string[count];
        var current = nowValue.Value;
        for (var index = 0; index < count; index++)
        {
            current++;
            keys[index] = LegacySysSequenceKey.Format(current);
        }

        context.Connection.Execute(
            """
            UPDATE dbo.SYS_SEQ
            SET NOW_VALUE = @NowValue
            WHERE ID = @SeqId
            """,
            new { SeqId = seqId, NowValue = endValue },
            context.Transaction);

        return keys;
    }
}
