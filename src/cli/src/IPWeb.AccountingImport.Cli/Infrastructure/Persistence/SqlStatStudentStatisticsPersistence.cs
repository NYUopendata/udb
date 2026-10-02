using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlStatStudentStatisticsPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IStatStudentStatisticsPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public StatStudentStatisticsPersistenceResult Commit(
        StatStudentStatisticsWritePlan writePlan,
        StatStudentStatisticsImportRequest request)
    {
        using var context = contextFactory.Create();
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

        context.BulkInsert(StatStudentStatisticsDataTable.Create(rows));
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
