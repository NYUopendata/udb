using System.Data;
using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;

namespace IPWeb.ReportImport.Cli.Infrastructure.Batch;

/// <summary>各寫入類別共用的批次步驟：判斷是否走批次、檢查單一期別與來源、蓋批號、收尾。</summary>
public static class ReportBatchScope
{
    /// <summary>表已遷移時回傳批次範圍；否則回傳 null（照舊寫入）。期別與來源必須各只有一個。</summary>
    public static ReportBatchStart? Prepare(IReportBatchService? batch, IAccountingDbContext context, string rawTable, int rowCount,
        IEnumerable<(int Year, int? Semester)> periods, IEnumerable<string> sources, string? manifestPath, bool allowCrossYear = false,
        ReportBatchCatalogScope? scope = null)
    {
        if (batch is null || rowCount == 0) return null;
        if (!batch.HasBatchColumn(context, rawTable))
        {
            // 審查 2026-11-24：表上已有 BATCH_ID 卻不在表冊對照內，不得靜默照舊寫入（批號會是 NULL、也不會建 Draft）。
            if (batch.HasChildBatchColumn(context, rawTable))
                throw new AccountingImportException([new("BatchCatalogMissing", $"{rawTable} 已有 BATCH_ID 欄，但不在 report-batch-catalog.json；請先登記表冊對照。", null, null)]);
            return null;
        }
        var p = periods.Distinct().ToArray();
        var s = sources.Distinct(StringComparer.Ordinal).ToArray();
        // D8：同一學年的多個學期（例如上下學期合併工作表）視為一個年度批次，學期記 NULL；跨學年仍拒絕。
        var years = p.Select(x => x.Year).Distinct().ToArray();
        // D9：教職類「下上」工作表跨兩個學年仍算一批，年度記較晚學年、學期 NULL。
        if (allowCrossYear && years.Length == 2 && years.Max() - years.Min() == 1)
        {
            if (s.Length != 1) throw new AccountingImportException([new("BatchScopeMixed", "一批只能有單一資料來源。", null, null)]);
            var (crossName, crossSha) = ReportBatchSourceManifest.Read(manifestPath);
            return new(rawTable, years.Max(), null, s[0], crossName, crossSha, scope);
        }
        if (years.Length != 1 || s.Length != 1)
            throw new AccountingImportException([new("BatchScopeMixed", "一批只能有單一學年與單一資料來源。", null, null)]);
        var (fileName, sha) = ReportBatchSourceManifest.Read(manifestPath);
        return new(rawTable, years[0], p.Length == 1 ? p[0].Semester : null, s[0], fileName, sha, scope);
    }

    /// <summary>共用原始表的列範圍判定：全部在範圍內才走批次；全部不在範圍內照舊寫入；混雜則拒絕。</summary>
    public static bool InRowScope(IReportBatchService? batch, string rawTable, IEnumerable<string?> values)
    {
        var scope = batch?.RowScope(rawTable);
        if (scope is null) return true;
        var distinct = values.Distinct(StringComparer.Ordinal).ToArray();
        var inside = distinct.Count(v => v is not null && scope.Contains(v));
        if (inside == 0) return false;
        if (inside != distinct.Length)
            throw new AccountingImportException([new("BatchScopeMixed", $"同一次寫入混有批次範圍內外的列（範圍：{string.Join(",", scope)}）。", null, null)]);
        return true;
    }

    /// <summary>D10：主表已遷移時，子表必須都有 BATCH_ID；缺欄直接失敗（不退回舊寫法），在配號與寫入前檢查。</summary>
    public static void RequireChildBatchColumns(IReportBatchService? batch, IAccountingDbContext context, ReportBatchStart? start, params string[] childTables)
    {
        if (start is null) return;
        var missing = childTables.Where(t => !batch!.HasChildBatchColumn(context, t)).ToArray();
        if (missing.Length > 0)
            throw new AccountingImportException([new("BatchChildColumnMissing", $"主表已遷移，但子表缺 BATCH_ID：{string.Join(",", missing)}。", null, null)]);
    }

    /// <summary>D10：子表 DataTable 加上與主表相同的批號。</summary>
    public static void StampChild(ReportBatchHandle? handle, DataTable table)
    {
        if (handle is null) return;
        var column = table.Columns.Add("BATCH_ID", typeof(long));
        foreach (DataRow row in table.Rows) row[column] = handle.BatchId;
    }

    /// <summary>配號並在 DataTable 加上 BATCH_ID 欄，每列填同一批號。</summary>
    public static ReportBatchHandle? Begin(IReportBatchService? batch, IAccountingDbContext context, ReportBatchStart? start, DataTable table)
    {
        if (start is null) return null;
        var handle = batch!.Begin(context, start);
        var column = table.Columns.Add("BATCH_ID", typeof(long));
        foreach (DataRow row in table.Rows) row[column] = handle.BatchId;
        return handle;
    }

    /// <summary>寫入後以業務鍵補蓋批號（用於由閘道自行建表寫入、無法在 DataTable 加欄的類別）；同一交易內。</summary>
    public static ReportBatchHandle? BeginAndStampByKeys(IReportBatchService? batch, IAccountingDbContext context, ReportBatchStart? start,
        string rawTable, string keyColumn, IReadOnlyList<string> keys)
    {
        if (start is null) return null;
        var handle = batch!.Begin(context, start);
        foreach (var chunk in keys.Chunk(1000))
        {
            var updated = context.Connection.Execute($"UPDATE dbo.[{rawTable}] SET BATCH_ID=@BatchId WHERE [{keyColumn}] IN @Keys AND BATCH_ID IS NULL",
                new { handle.BatchId, Keys = chunk }, context.Transaction);
            if (updated != chunk.Length)
                throw new AccountingImportException([new("BatchStampMismatch", $"批號回填 {updated} 列，預期 {chunk.Length} 列。", null, null)]);
        }
        return handle;
    }

    /// <summary>寫入後以條件（期別、來源、寫入時間、尚無批號）補蓋批號，筆數必須等於本次寫入數；同一交易內。</summary>
    public static ReportBatchHandle? BeginAndStampByFilter(IReportBatchService? batch, IAccountingDbContext context, ReportBatchStart? start,
        string rawTable, string whereSql, object parameters, int expectedRows)
    {
        if (start is null) return null;
        var handle = batch!.Begin(context, start);
        var args = new DynamicParameters(parameters); args.Add("BatchId", handle.BatchId);
        var updated = context.Connection.Execute($"UPDATE dbo.[{rawTable}] SET BATCH_ID=@BatchId WHERE BATCH_ID IS NULL AND {whereSql}", args, context.Transaction);
        if (updated != expectedRows)
            throw new AccountingImportException([new("BatchStampMismatch", $"批號回填 {updated} 列，預期 {expectedRows} 列。", null, null)]);
        return handle;
    }

    public static void Complete(IReportBatchService? batch, IAccountingDbContext context, ReportBatchHandle? handle, long expectedRows)
    {
        if (handle is not null) batch!.Complete(context, handle, expectedRows);
    }
}
