using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Teacher;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public interface ITeacherClassHourTableGateway
{
    bool BatchExists(IAccountingDbContext context, string year, string semester, string dataSource);
    void Insert(IAccountingDbContext context, IReadOnlyList<TeacherClassHourTargetRow> rows, string[] keys, string trxDate);
}

public sealed class SqlTeacherClassHourPersistence(
    IAccountingDbContextFactory factory,
    ISysSequenceService sequence,
    ITeacherClassHourTableGateway table,
    Func<DateTime>? clock = null,
    IPWeb.ReportImport.Cli.Infrastructure.Batch.IReportBatchService? batch = null,
    string? sourceManifestPath = null) : ITeacherClassHourPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public int Commit(TeacherClassHourWritePlan plan)
    {
        if (plan.TableName != "SIRD_TEACHER_STATISTICS" || plan.Rows.Count == 0)
            throw new InvalidDataException("Invalid class hour write plan.");
        var reportKey = plan.Rows[0].RptMstKey;
        if (string.IsNullOrWhiteSpace(reportKey)
            || plan.Rows.Any(r => r.RptMstKey != reportKey || r.DataSource != plan.DataSource
                || r.Year != plan.Year || r.Semester != plan.Semester || r.Columns?.Count != 45))
            throw new InvalidDataException("Class hour write plan contains incomplete or mixed target rows.");
        using var context = factory.Create();
        // 表冊批次：已遷移時允許同期同來源多批並存（D1），不再以「已存在」拒絕。
        var batchStart = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Prepare(batch, context, "SIRD_TEACHER_STATISTICS",
            plan.Rows.Count, [(int.Parse(plan.Year, System.Globalization.CultureInfo.InvariantCulture), (int?)int.Parse(plan.Semester, System.Globalization.CultureInfo.InvariantCulture))],
            [plan.DataSource], sourceManifestPath);
        if (batchStart is null && table.BatchExists(context, plan.Year, plan.Semester, plan.DataSource))
            throw new InvalidDataException("This class hour year, semester and source batch already exists.");
        var keys = sequence.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        if (keys.Length != plan.Rows.Count) throw new InvalidOperationException("SEQ_RPT returned an unexpected key count.");
        var date = _clock().ToString("yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        table.Insert(context, plan.Rows, keys, date);
        var handle = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.BeginAndStampByKeys(batch, context, batchStart,
            "SIRD_TEACHER_STATISTICS", "TEACHER_KEY", keys);
        IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Complete(batch, context, handle, plan.Rows.Count);
        context.Commit();
        return plan.Rows.Count;
    }
}
