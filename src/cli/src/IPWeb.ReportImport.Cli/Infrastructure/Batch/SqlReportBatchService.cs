using System.Text.Json;
using System.Text.RegularExpressions;
using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;

namespace IPWeb.ReportImport.Cli.Infrastructure.Batch;

/// <summary>核定的原始表 → 表冊對照（A3）。只有列在對照表內的原始表可以建立批次。</summary>
public sealed record ReportBatchCatalogReport(string ReportId, string ReportDisplayKey);

/// <param name="RowScope">選用：多來源共用的原始表，只有這些值（例如 STATUS）的寫入屬於本批次對照；其他值照舊寫入、混雜則拒絕。</param>
/// <param name="ReportScopes">選用：同一原始表依列值分流到不同表冊（例如助學 A 類→弱勢表冊、其他→自籌表冊）；Values 為 null 表示「其餘值」。</param>
public sealed record ReportBatchCatalogEntry(string RawReference, IReadOnlyList<ReportBatchCatalogReport> Reports, IReadOnlyList<string> OutputReferences,
    IReadOnlyList<string>? RowScope = null, IReadOnlyList<ReportBatchCatalogScope>? ReportScopes = null);

/// <summary>表冊分流：列值屬於 Values（null＝其餘）時，只登記 Reports 並記錄 OutputReferences。</summary>
public sealed record ReportBatchCatalogScope(IReadOnlyList<string>? Values, IReadOnlyList<string> Reports, IReadOnlyList<string> OutputReferences);

public sealed class ReportBatchCatalog(IReadOnlyDictionary<string, ReportBatchCatalogEntry> tables)
{
    public const string FileName = "report-batch-catalog.json";
    public const string Schema = "ipweb.report-batch-catalog.v1";

    public IReadOnlyDictionary<string, ReportBatchCatalogEntry> Tables { get; } = tables;

    public static ReportBatchCatalog LoadDefault() => Load(Path.Combine(AppContext.BaseDirectory, FileName));

    public static ReportBatchCatalog Load(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        var root = document.RootElement;
        if (!root.TryGetProperty("schema", out var schema) || schema.GetString() != Schema)
            throw new InvalidDataException($"{FileName} schema must be {Schema}.");
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var tables = root.GetProperty("tables").Deserialize<Dictionary<string, ReportBatchCatalogEntry>>(options)
            ?? throw new InvalidDataException($"{FileName} tables are required.");
        // 資料庫識別名稱不分大小寫；部分命令以全大寫表名呼叫。
        return new(new Dictionary<string, ReportBatchCatalogEntry>(tables, StringComparer.OrdinalIgnoreCase));
    }
}

/// <summary>
/// 以 SQL Server SEQUENCE 配全域唯一批號，並在呼叫端交易內建立批次列與事件。
/// 不使用 MAX+1，不沿用 DATA_BATCH_KEY；交易回滾時號碼不歸還（允許跳號）。
/// </summary>
public sealed class SqlReportBatchService(ReportBatchCatalog catalog, string? operatorKey = null, string? reportDisplayDatabase = null) : IReportBatchService
{
    /// <summary>
    /// 表冊顯示表（SBR_REPORT_DISPLAY）所在資料庫名稱，取自設定 AppSettings:ReportDisplayDatabase（審查 2026-11-24：不再寫死 IP_114_PRODUCTION；
    /// 年度改名只改設定）。未設定或名稱不合法時拒絕，不退回預設值。
    /// </summary>
    private string ReportDisplayDatabase()
    {
        var name = reportDisplayDatabase ?? IPWeb.ReportImport.Cli.Configuration.CliSettings.LoadDefault().GetAppSetting("ReportDisplayDatabase");
        if (string.IsNullOrWhiteSpace(name) || !Regex.IsMatch(name, "^[A-Za-z0-9_]+$"))
            throw Failure("ReportDisplayDatabaseMissing", "AppSettings:ReportDisplayDatabase 未設定或名稱不合法（只允許英數字與底線）。");
        return name;
    }

    public const string SequenceName = "dbo.SEQ_REPORT_BATCH_ID";
    private static readonly Regex Identifier = new(@"\A[A-Za-z_][A-Za-z0-9_]*\z", RegexOptions.CultureInvariant);
    private readonly string _operator = operatorKey ?? $"ReportImport.Cli:{Environment.UserName}";

    public bool HasBatchColumn(IAccountingDbContext context, string rawTable) =>
        Identifier.IsMatch(rawTable) && catalog.Tables.ContainsKey(rawTable) &&
        context.Connection.ExecuteScalar<int?>("SELECT COL_LENGTH(@Table, 'BATCH_ID')", new { Table = "dbo." + rawTable }, context.Transaction) is not null;

    public IReadOnlyCollection<string>? RowScope(string rawTable) =>
        catalog.Tables.TryGetValue(rawTable, out var entry) ? entry.RowScope : null;

    public ReportBatchCatalogScope? SelectScope(string rawTable, IEnumerable<string?> values)
    {
        if (!catalog.Tables.TryGetValue(rawTable, out var entry) || entry.ReportScopes is not { Count: > 0 } scopes) return null;
        ReportBatchCatalogScope Of(string? v) =>
            scopes.FirstOrDefault(s => s.Values is not null && v is not null && s.Values.Contains(v, StringComparer.Ordinal))
            ?? scopes.FirstOrDefault(s => s.Values is null)
            ?? throw Failure("BatchScopeUnmapped", $"值 '{v}' 不屬於 {rawTable} 任何表冊分流。");
        var chosen = values.Distinct(StringComparer.Ordinal).Select(Of).Distinct().ToArray();
        if (chosen.Length != 1) throw Failure("BatchScopeMixed", $"同一次寫入跨越 {rawTable} 的多個表冊分流。");
        return chosen[0];
    }

    public bool HasChildBatchColumn(IAccountingDbContext context, string childTable) =>
        Identifier.IsMatch(childTable) &&
        context.Connection.ExecuteScalar<int?>("SELECT COL_LENGTH(@Table, 'BATCH_ID')", new { Table = "dbo." + childTable }, context.Transaction) is not null;

    public (int Year, int? Semester) ResolveReportPeriod(IAccountingDbContext context, string reportMasterKey)
    {
        var rows = context.Connection.Query<(int Year, int? Semester)>(
            "SELECT CAST([YEAR] AS int), CAST(SEMESTER AS int) FROM dbo.SYS_RPT_MST WHERE RPT_MST_KEY=@Key",
            new { Key = reportMasterKey }, context.Transaction).ToArray();
        if (rows.Length != 1) throw Failure("BatchPeriodUnresolved", $"期別鍵 {reportMasterKey} 在 SYS_RPT_MST 必須唯一，實得 {rows.Length}。");
        return rows[0];
    }

    public ReportBatchHandle Begin(IAccountingDbContext context, ReportBatchStart start)
    {
        var entry = Entry(start.RawTable);
        // 表冊分流：只登記該分流的表冊，輸出 view 也只記該分流的。
        var reports = start.Scope is null ? entry.Reports
            : start.Scope.Reports.Select(k => entry.Reports.SingleOrDefault(r => r.ReportDisplayKey == k)
                ?? throw Failure("ReportResolutionFailed", $"分流表冊 {k} 不在 {start.RawTable} 對照內。")).ToArray();
        var displayDatabase = ReportDisplayDatabase();
        foreach (var report in reports)
        {
            var matches = context.Connection.ExecuteScalar<int>(
                $"SELECT COUNT(*) FROM [{displayDatabase}].dbo.SBR_REPORT_DISPLAY WHERE REPORT_DISPLAY_KEY=@Key AND REPORT_ID=@Id AND ACTIVE='Y'",
                new { Key = report.ReportDisplayKey, Id = report.ReportId }, context.Transaction);
            if (matches != 1)
                throw Failure("ReportResolutionFailed", $"表冊 {report.ReportId}/{report.ReportDisplayKey} 在 SBR_REPORT_DISPLAY 必須唯一匹配，實得 {matches}。");
        }

        var batchId = context.Connection.ExecuteScalar<long>($"SELECT NEXT VALUE FOR {SequenceName}", transaction: context.Transaction);
        var outputs = JsonSerializer.Serialize(start.Scope?.OutputReferences ?? entry.OutputReferences);
        foreach (var report in reports)
        {
            context.Connection.Execute("""
                INSERT dbo.REPORT_DATA_BATCH (BATCH_ID, REPORT_DISPLAY_KEY, [YEAR], SEMESTER, LIFECYCLE_STATUS, RAW_REFERENCE, OUTPUT_REFERENCES,
                  SOURCE_FILE_NAME, SOURCE_FILE_HASH, CREATED_AT, CREATED_BY, UPDATED_AT, UPDATED_BY)
                VALUES (@BatchId, @Key, @Year, @Semester, 'Draft', @Raw, @Outputs, @FileName, @FileHash, SYSUTCDATETIME(), @Operator, SYSUTCDATETIME(), @Operator)
                """,
                new { BatchId = batchId, Key = report.ReportDisplayKey, start.Year, start.Semester, Raw = entry.RawReference, Outputs = outputs,
                      FileName = start.SourceFileName, FileHash = start.SourceFileSha256, Operator = _operator }, context.Transaction);
        }

        Event(context, batchId, "Create",
            $"CLI 匯入建立 Draft：{start.RawTable}，YEAR={start.Year}，SEMESTER={(start.Semester?.ToString() ?? "NULL")}，DATA_SOURCE={start.DataSource}，來源={start.SourceFileName}");
        return new(batchId, start.RawTable, reports.Select(r => r.ReportDisplayKey).ToArray());
    }

    public void Complete(IAccountingDbContext context, ReportBatchHandle handle, long expectedRows)
    {
        Entry(handle.RawTable);
        var rows = context.Connection.ExecuteScalar<long>($"SELECT COUNT_BIG(*) FROM dbo.[{handle.RawTable}] WHERE BATCH_ID=@BatchId",
            new { handle.BatchId }, context.Transaction);
        if (rows != expectedRows)
            throw Failure("BatchRowCountMismatch", $"批次 {handle.BatchId} 寫入 {rows} 列，預期 {expectedRows} 列。");
        var batchRows = context.Connection.ExecuteScalar<int>("SELECT COUNT(*) FROM dbo.REPORT_DATA_BATCH WHERE BATCH_ID=@BatchId AND LIFECYCLE_STATUS='Draft'",
            new { handle.BatchId }, context.Transaction);
        if (batchRows != handle.ReportDisplayKeys.Count)
            throw Failure("BatchRowCountMismatch", $"批次 {handle.BatchId} 的表冊列數 {batchRows} 與預期 {handle.ReportDisplayKeys.Count} 不符。");
        Event(context, handle.BatchId, "ImportCompleted", $"寫入 {rows} 列，ACTIVE 維持原值");
    }

    private ReportBatchCatalogEntry Entry(string rawTable)
    {
        if (!Identifier.IsMatch(rawTable) || !catalog.Tables.TryGetValue(rawTable, out var entry) || entry.Reports.Count == 0)
            throw Failure("ReportResolutionFailed", $"原始表 {rawTable} 不在核定的批次對照表內。");
        return entry;
    }

    private void Event(IAccountingDbContext context, long batchId, string type, string reason) =>
        context.Connection.Execute("""
            INSERT dbo.REPORT_DATA_BATCH_EVENT (BATCH_ID, EVENT_TYPE, RELATED_BATCH_ID, CHANGE_REASON, OCCURRED_AT, OPERATOR_KEY)
            VALUES (@BatchId, @Type, NULL, @Reason, SYSUTCDATETIME(), @Operator)
            """, new { BatchId = batchId, Type = type, Reason = reason, Operator = _operator }, context.Transaction);

    private static AccountingImportException Failure(string code, string message) => new([new(code, message, null, null)]);
}
