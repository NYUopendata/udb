using System.Data;
using System.Globalization;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed record PersonnelCurrentCommitResult(long BatchId, int Written);

/// <summary>
/// 人事處當期路徑寫入（契約 teacher-personnel-current-moe report_batch）：只寫入已遷移的原始表，
/// 每次為一個 Draft 批次的完整快照；不讀取、不比對、不更新既有列（D1）。
/// 共用原始表（教9）須在 catalog rowScope 內；需業務鍵者（教9）以 SEQ_RPT 同交易配號。
/// </summary>
public sealed class PersonnelTeacherCurrentPersistence(IAccountingDbContextFactory factory, IReportBatchService batch,
    string manifestPath, Func<DateTime>? clock = null, ISysSequenceService? sequence = null)
{
    private static readonly string[] DefaultTrxColumns = ["trx_date", "trx_user", "trx_user_serial_key"];
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public PersonnelCurrentCommitResult Commit(PersonnelCurrentPlan plan)
    {
        if (plan.Issues.Count > 0 || plan.Rows.Count == 0)
            throw new InvalidOperationException("計畫含問題列或沒有資料列，不得寫入。");
        var spec = plan.Spec;
        if (spec.SequenceKeyColumn is not null && sequence is null)
            throw new InvalidOperationException($"{spec.Table} 需要 SEQ_RPT 配號服務。");
        using var context = factory.Create();
        if (spec.RowScopeColumn is not null)
        {
            var index = ColumnIndex(spec, spec.RowScopeColumn);
            bool inScope;
            try { inScope = ReportBatchScope.InRowScope(batch, spec.Table, plan.Rows.Select(r => (string?)r.Values[index])); }
            catch (AccountingImportException) { inScope = false; }
            if (!inScope || batch.RowScope(spec.Table) is null)
                throw new AccountingImportException([new("BatchNotMigrated",
                    $"{spec.Table} 的 {spec.RowScopeColumn} 值不在表冊對照 rowScope 內；當期路徑不做無批次寫入。", null, null)]);
        }
        IEnumerable<(int Year, int? Semester)> periods = spec.CrossYear
            ? plan.PeriodKeys.Select(key => batch.ResolveReportPeriod(context, key)).ToArray()
            : [(plan.Year!.Value, null)];
        var start = ReportBatchScope.Prepare(batch, context, spec.Table, plan.Rows.Count, periods,
            [PersonnelTeacherCurrentContract.DataSource], manifestPath, allowCrossYear: spec.CrossYear)
            ?? throw new AccountingImportException([new("BatchNotMigrated",
                $"{spec.Table} 尚未遷移（無 BATCH_ID 或未登記表冊對照）；當期路徑不做無批次寫入。", null, null)]);
        string[]? keys = null;
        if (spec.SequenceKeyColumn is not null)
        {
            keys = sequence!.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
            if (keys.Length != plan.Rows.Count || keys.Any(k => k is not { Length: 12 }))
                throw new InvalidOperationException($"{spec.Table} SEQ_RPT 配號數 {keys.Length} 不等於寫入列數 {plan.Rows.Count}。");
        }
        using var table = CreateDataTable(plan, _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture), keys);
        var handle = ReportBatchScope.Begin(batch, context, start, table)!;
        context.BulkInsert(table);
        ReportBatchScope.Complete(batch, context, handle, plan.Rows.Count);
        context.Commit();
        return new(handle.BatchId, plan.Rows.Count);
    }

    public static DataTable CreateDataTable(PersonnelCurrentPlan plan, string trxDate, IReadOnlyList<string>? keys = null)
    {
        if (trxDate.Length != 19) throw new InvalidDataException("交易日期長度不符 varchar(19)。");
        var spec = plan.Spec;
        var table = new DataTable("dbo." + spec.Table);
        foreach (var column in spec.Columns) table.Columns.Add(column.Name, column.Type);
        var trx = spec.TrxColumns ?? DefaultTrxColumns;
        table.Columns.Add(trx[0], typeof(string));
        table.Columns.Add(trx[1], typeof(string));
        table.Columns.Add(trx[2], typeof(int));
        var dataSource = ColumnIndex(spec, "data_source");
        var active = ColumnIndex(spec, "active");
        var keyIndex = spec.SequenceKeyColumn is null ? -1 : ColumnIndex(spec, spec.SequenceKeyColumn);
        if (keyIndex >= 0 && (keys is null || keys.Count != plan.Rows.Count))
            throw new InvalidDataException("業務鍵配號數不符寫入列數。");
        for (var i = 0; i < plan.Rows.Count; i++)
        {
            var row = plan.Rows[i];
            if (row.Values.Count != spec.Columns.Count || (string)row.Values[active] != "N"
                || (string)row.Values[dataSource] != PersonnelTeacherCurrentContract.DataSource)
                throw new InvalidDataException("寫入模型違反正式欄位契約。");
            var values = row.Values.ToArray();
            if (keyIndex >= 0) values[keyIndex] = keys![i];
            table.Rows.Add([.. values, trxDate, "Robot", 1]);
        }
        return table;
    }

    private static int ColumnIndex(PersonnelCurrentSpec spec, string name)
    {
        var index = spec.Columns.ToList().FindIndex(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));
        return index >= 0 ? index : throw new InvalidDataException($"{spec.Table} 缺少欄位 {name}。");
    }
}
