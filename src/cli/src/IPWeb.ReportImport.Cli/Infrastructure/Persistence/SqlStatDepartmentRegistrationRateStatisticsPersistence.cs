using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlStatDepartmentRegistrationRateStatisticsPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null,
    IReportBatchService? batch = null) : IStatDepartmentRegistrationRateStatisticsPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public StatDepartmentRegistrationRateStatisticsPersistenceResult Commit(
        StatDepartmentRegistrationRateStatisticsWritePlan writePlan,
        StatDepartmentRegistrationRateStatisticsImportRequest request)
    {
        using var context = contextFactory.Create();
        // 表冊批次（契約 report_batch，2026-12-01）：已遷移時配號前確認單一學年與單一來源，期別由 RPT_MST_KEY 經 SYS_RPT_MST 解析；
        // 帶 --manifest 卻未遷移即拒絕，不退回無批次寫入；已遷移未帶 manifest 由 Prepare 拒絕（不寫入 BATCH_ID NULL）。
        var batchStart = ReportBatchScope.Prepare(batch, context, writePlan.TableName, writePlan.Rows.Count,
            writePlan.Rows.Select(r => r.RptMstKey).Distinct(StringComparer.Ordinal).Select(k => batch!.ResolveReportPeriod(context, k)),
            writePlan.Rows.Select(r => r.DataSource), request.SourceManifestPath);
        if (batchStart is null && batch is not null && request.SourceManifestPath is not null && writePlan.Rows.Count > 0)
            throw new AccountingImportException([new("BatchNotMigrated",
                $"{writePlan.TableName} 尚未遷移（無 BATCH_ID 或未登記表冊對照）；帶 --manifest 時不做無批次寫入。", null, null)]);
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rows = writePlan.Rows.Select((row, index) =>
        {
            var rptSeq = checked((int)(Convert.ToInt64(keys[index], 16) - 1));
            if (rptSeq < 0)
            {
                throw new InvalidOperationException("Allocated sequence must produce a nonnegative RPT_SEQ.");
            }
            return new StatDepartmentRegistrationRateStatisticsDataModel(
            RPT_SEQ: rptSeq,
            DEPARTMENT_REGISTRATION_KEY: keys[index],
            DEPARTMENT_REGISTRATION_SERIAL_KEY: row.DepartmentRegistrationSerialKey,
            RPT_MST_KEY: row.RptMstKey,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            DEPARTMENT_ID: row.DepartmentId,
            DEPARTMENT_NAME: row.DepartmentName,
            LEVEL: row.Level,
            DNS: row.Dns,
            FEATURES: row.Features,
            WEB_SITE: row.Website,
            NEW_STUDENT_ALLOWED_COUNT: row.NewStudentAllowedCount,
            KEEP_QUALIFICATION_COUNT: row.KeepQualificationCount,
            REGISTER_COUNT: row.RegisterCount,
            REGISTER_PERCENT: row.RegisterPercent,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey,
            FOREIGN_REGISTER_COUNT: row.ForeignRegisterCount);
        });

        using var table = StatDepartmentRegistrationRateStatisticsDataTable.Create(rows);
        var handle = ReportBatchScope.Begin(batch, context, batchStart, table);
        context.BulkInsert(table);
        ReportBatchScope.Complete(batch, context, handle, writePlan.Rows.Count);
        context.Commit();

        return new StatDepartmentRegistrationRateStatisticsPersistenceResult(
            Provider: "mssql",
            TableName: writePlan.TableName,
            PreparedRowCount: writePlan.Rows.Count,
            CommittedRowCount: writePlan.Rows.Count,
            ArtifactPath: null,
            HasDatabaseSideEffects: true);
    }
}
