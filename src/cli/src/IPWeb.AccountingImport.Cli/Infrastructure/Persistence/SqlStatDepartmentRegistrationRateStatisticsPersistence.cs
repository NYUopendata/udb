using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlStatDepartmentRegistrationRateStatisticsPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IStatDepartmentRegistrationRateStatisticsPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public StatDepartmentRegistrationRateStatisticsPersistenceResult Commit(
        StatDepartmentRegistrationRateStatisticsWritePlan writePlan,
        StatDepartmentRegistrationRateStatisticsImportRequest request)
    {
        using var context = contextFactory.Create();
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

        context.BulkInsert(StatDepartmentRegistrationRateStatisticsDataTable.Create(rows));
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
