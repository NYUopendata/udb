using System.Data;
using System.Globalization;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed record StatCurrentCommitResult(long BatchId, int Written);

/// <summary>
/// 統計處當期路徑寫入（契約 teacher-stat-current report_batch）：只寫入已遷移的原始表，
/// 每次為一個 Draft 批次的完整快照；不讀取、不比對、不更新既有列（D1）。鍵欄由 SEQ_RPT 配號，RPT_SEQ 由資料庫自增。
/// </summary>
public sealed class StatTeacherCurrentPersistence(IAccountingDbContextFactory factory, ISysSequenceService sequence,
    IReportBatchService batch, string manifestPath, Func<DateTime>? clock = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public StatCurrentCommitResult Commit(StatCurrentPlan plan)
    {
        if (plan.Issues.Count > 0 || plan.Rows.Count == 0 || plan.Year is null)
            throw new InvalidOperationException("計畫含問題列、沒有資料列或沒有年度，不得寫入。");
        using var context = factory.Create();
        var spec = plan.Spec;
        (int Year, int? Semester) period = (plan.Year.Value, null);
        if (plan.PeriodKey is not null)
        {
            period = batch.ResolveReportPeriod(context, plan.PeriodKey);
            if (period.Year != plan.Year.Value || period.Semester != 1)
                throw new AccountingImportException([new("BatchPeriodMismatch",
                    $"期別鍵 {plan.PeriodKey} 對應 {period.Year}/{period.Semester}，不是 {plan.Year}/1。", null, null)]);
        }
        var start = ReportBatchScope.Prepare(batch, context, spec.Table, plan.Rows.Count, [period],
            [StatTeacherCurrentContract.DataSource], manifestPath)
            ?? throw new AccountingImportException([new("BatchNotMigrated",
                $"{spec.Table} 尚未遷移（無 BATCH_ID 或未登記表冊對照）；當期路徑不做無批次寫入。", null, null)]);
        var keys = sequence.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        using var table = CreateDataTable(plan, keys, _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture));
        var handle = ReportBatchScope.Begin(batch, context, start, table)!;
        context.BulkInsert(table);
        ReportBatchScope.Complete(batch, context, handle, plan.Rows.Count);
        context.Commit();
        return new(handle.BatchId, plan.Rows.Count);
    }

    public static DataTable CreateDataTable(StatCurrentPlan plan, IReadOnlyList<string> keys, string trxDate)
    {
        if (trxDate.Length != 19) throw new InvalidDataException("交易日期長度不符 varchar(19)。");
        if (keys.Count != plan.Rows.Count) throw new InvalidDataException("SEQ_RPT 配號數與資料列數不同。");
        var spec = plan.Spec;
        var table = new DataTable("dbo." + spec.Table);
        table.Columns.Add(spec.KeyColumn, typeof(string));
        foreach (var column in spec.Columns) table.Columns.Add(column.Name, column.Type);
        table.Columns.Add("TRX_DATE", typeof(string));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        var activeIndex = spec.Columns.ToList().FindIndex(c => c.Name == "ACTIVE");
        var sourceIndex = spec.Columns.ToList().FindIndex(c => c.Name == "DATA_SOURCE");
        for (var i = 0; i < plan.Rows.Count; i++)
        {
            var row = plan.Rows[i];
            if (row.Values.Count != spec.Columns.Count || (string?)row.Values[activeIndex] != "N"
                || (string?)row.Values[sourceIndex] != StatTeacherCurrentContract.DataSource
                || string.IsNullOrWhiteSpace(keys[i]) || keys[i].Length > 12)
                throw new InvalidDataException("寫入模型違反正式欄位契約。");
            table.Rows.Add([keys[i], .. row.Values.Select(v => v ?? DBNull.Value), trxDate, "Robot", 1]);
        }
        return table;
    }
}
