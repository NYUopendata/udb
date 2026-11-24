using IPWeb.ReportImport.Cli.Infrastructure.Database;

namespace IPWeb.ReportImport.Cli.Infrastructure.Batch;

/// <summary>一次匯入的批次範圍：原始表、資料年度／學期、資料來源與來源檔追溯。</summary>
public sealed record ReportBatchStart(
    string RawTable,
    int Year,
    int? Semester,
    string DataSource,
    string? SourceFileName,
    string? SourceFileSha256,
    ReportBatchCatalogScope? Scope = null);

/// <summary>已配發的全域業務批號與其對應表冊。</summary>
public sealed record ReportBatchHandle(long BatchId, string RawTable, IReadOnlyList<string> ReportDisplayKeys);

/// <summary>
/// 表冊批次服務：每次匯入配一個全域唯一的 BATCH_ID，建立 Draft 批次列與事件。
/// 所有操作使用呼叫端的交易，失敗時與資料寫入一起回滾。
/// </summary>
public interface IReportBatchService
{
    /// <summary>原始表在核定對照表內，且已有 BATCH_ID 欄（已遷移）時回傳 true。</summary>
    bool HasBatchColumn(IAccountingDbContext context, string rawTable);
    /// <summary>資料表實體上是否已有 BATCH_ID 欄（不查表冊目錄）；用於子表（D10）與「有欄但未登記目錄」的防呆。</summary>
    bool HasChildBatchColumn(IAccountingDbContext context, string childTable);
    /// <summary>原始表的批次列範圍（例如 STATUS 值）；null 表示整張表都屬於對照的表冊。</summary>
    IReadOnlyCollection<string>? RowScope(string rawTable);
    /// <summary>依列值（例如 MEASURES_KIND）選出表冊分流；目錄無 reportScopes 時回傳 null；跨分流則拒絕（BatchScopeMixed）。</summary>
    ReportBatchCatalogScope? SelectScope(string rawTable, IEnumerable<string?> values);

    /// <summary>以 SYS_RPT_MST 的期別鍵取得資料年度與學期（期別型原始表用）。</summary>
    (int Year, int? Semester) ResolveReportPeriod(IAccountingDbContext context, string reportMasterKey);

    /// <summary>配號、解析表冊、建立 Draft 批次列並記錄一筆 Create 事件。</summary>
    ReportBatchHandle Begin(IAccountingDbContext context, ReportBatchStart start);

    /// <summary>核對原始表該批列數後記錄一筆 ImportCompleted 事件。</summary>
    void Complete(IAccountingDbContext context, ReportBatchHandle handle, long expectedRows);
}
