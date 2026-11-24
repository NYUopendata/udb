using Dapper;
using IPWeb.ReportImport.Cli.Infrastructure.Database;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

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
    /// <summary>SYS_SEQ 所在資料庫名稱的設定鍵（AppSettings:ReportSequenceDatabase）；2026-11-24 起不再寫死 IP_114_PRODUCTION，年度改名只改設定。</summary>
    public const string ReportSequenceDatabaseSetting = "ReportSequenceDatabase";

    public string QualifiedTableName { get; }

    /// <summary>CLI 呼叫端：資料庫名稱取自設定；未設定或名稱不合法時拒絕，不退回預設值。</summary>
    public DapperSysSequenceService() : this(ConfiguredDatabase()) { }

    // Explicit null is reserved for isolated tests using their own transaction database.
    public DapperSysSequenceService(string? database)
    {
        if (database is not null && !System.Text.RegularExpressions.Regex.IsMatch(database, @"\A[A-Za-z0-9_]+\z"))
            throw new ArgumentException("Sequence database must be a simple SQL identifier.", nameof(database));
        QualifiedTableName = database is null ? "dbo.SYS_SEQ" : $"[{database}].dbo.SYS_SEQ";
    }

    private static string ConfiguredDatabase()
        => IPWeb.ReportImport.Cli.Configuration.CliSettings.LoadDefault().GetAppSetting(ReportSequenceDatabaseSetting)
            ?? throw new InvalidOperationException($"AppSettings:{ReportSequenceDatabaseSetting} 未設定（SYS_SEQ 所在資料庫）。");

    public static DapperSysSequenceService FromSameServerConnections(string targetConnection, string sequenceConnection)
    {
        var target = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(targetConnection);
        var source = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(sequenceConnection);
        if (!string.Equals(target.DataSource, source.DataSource, StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(source.InitialCatalog))
            throw new InvalidOperationException("Sequence and target databases must be on the same SQL Server for one transaction.");
        return new(source.InitialCatalog);
    }

    public static string TableFor(ISysSequenceService service)
        => service is DapperSysSequenceService sql ? sql.QualifiedTableName : "dbo.SYS_SEQ";

    public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        var nowValue = context.Connection.ExecuteScalar<int?>(
            $"""
            SELECT CAST(NOW_VALUE AS int)
            FROM {QualifiedTableName} WITH (UPDLOCK, ROWLOCK)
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
            $"""
            UPDATE {QualifiedTableName}
            SET NOW_VALUE = @NowValue
            WHERE ID = @SeqId
            """,
            new { SeqId = seqId, NowValue = endValue },
            context.Transaction);

        return keys;
    }
}
