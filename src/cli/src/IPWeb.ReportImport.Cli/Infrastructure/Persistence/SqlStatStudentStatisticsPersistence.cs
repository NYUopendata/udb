using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlStatStudentStatisticsPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null,
    IReportBatchService? batch = null) : IStatStudentStatisticsPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public StatStudentStatisticsPersistenceResult Commit(
        StatStudentStatisticsWritePlan writePlan,
        StatStudentStatisticsImportRequest request)
    {
        using var context = contextFactory.Create();
        // 表冊批次：已遷移時，配號前確認單一學年（D8）與單一來源；期別由 RPT_MST_KEY 解析。
        // 共用原始表：只有目錄 rowScope 內的 STATUS（畢業生三類）走批次；在學 Normal 等照舊寫入。
        var migrated = batch is not null && batch.HasBatchColumn(context, writePlan.TableName);
        var batchStart = !migrated || !ReportBatchScope.InRowScope(batch, writePlan.TableName, writePlan.Rows.Select(r => r.Status)) ? null
            : ReportBatchScope.Prepare(batch, context, writePlan.TableName, writePlan.Rows.Count,
            writePlan.Rows.Select(r => r.RptMstKey).Distinct(StringComparer.Ordinal).Select(k => batch!.ResolveReportPeriod(context, k)),
            writePlan.Rows.Select(r => r.DataSource), request.SourceManifestPath);
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rows = writePlan.Rows.Select((row, index) =>
        {
            var rptSeq = checked((int)Convert.ToInt64(keys[index], 16) - 1);
            if (rptSeq < 0)
            {
                throw new InvalidOperationException("Allocated sequence must produce a nonnegative RPT_SEQ.");
            }
            return new StatStudentStatisticsDataModel(
            RPT_SEQ: rptSeq,
            STAT_STUDENT_KEY: keys[index],
            STAT_STUDENT_SERIAL_KEY: row.StatStudentSerialKey,
            RPT_MST_KEY: row.RptMstKey,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            DEPARTMENT_ID: row.DepartmentId,
            DEPARTMENT_NAME: row.DepartmentName,
            LEVEL: row.Level,
            DNS: row.Dns,
            STATUS: row.Status,
            GRADE: row.Grade,
            GENDER: row.Gender,
            COUNTY_ID: row.CountyId,
            COUNT: row.Count,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey,
            CLASS: row.Class);
        });

        using var table = StatStudentStatisticsDataTable.Create(rows);
        var handle = ReportBatchScope.Begin(batch, context, batchStart, table);
        context.BulkInsert(table);
        ReportBatchScope.Complete(batch, context, handle, writePlan.Rows.Count);
        context.Commit();

        return new StatStudentStatisticsPersistenceResult(
            Provider: "mssql",
            TableName: writePlan.TableName,
            PreparedRowCount: writePlan.Rows.Count,
            CommittedRowCount: writePlan.Rows.Count,
            ArtifactPath: null,
            HasDatabaseSideEffects: true);
    }
}
