using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlStatForeignStudentStatisticsPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IStatForeignStudentStatisticsPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public StatForeignStudentStatisticsPersistenceResult Commit(
        StatForeignStudentStatisticsWritePlan writePlan,
        StatForeignStudentStatisticsImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rows = writePlan.Rows.Select((row, index) => new StatForeignStudentStatisticsDataModel(
            RPT_SEQ: DeriveRptSeq(keys[index]),
            FOREIGN_STUDENT_KEY: keys[index],
            FOREIGN_STUDENT_SERIAL_KEY: row.ForeignStudentSerialKey,
            RPT_MST_KEY: row.ReportMasterKey,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            DEPARTMENT_ID: row.DepartmentId,
            DEPARTMENT_NAME: row.DepartmentName,
            LEVEL: row.Level,
            DNS: row.Dns,
            NATION: row.Nation,
            AREA_NAME: row.AreaName,
            IDENTITY_STATUS: row.IdentityStatus,
            ADMISSION: row.Admission,
            CLASS: row.Class,
            FOREIGN_PERCENT: row.ForeignPercent,
            GRADE: row.Grade,
            GENDER: row.Gender,
            COUNT: row.Count,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey,
            DATA_TYPE: row.DataType));

        context.BulkInsert(StatForeignStudentStatisticsDataTable.Create(rows));
        context.Commit();

        return new StatForeignStudentStatisticsPersistenceResult(
            Provider: "mssql",
            TableName: writePlan.TableName,
            PreparedRowCount: writePlan.Rows.Count,
            CommittedRowCount: writePlan.Rows.Count,
            ArtifactPath: null,
            HasDatabaseSideEffects: true);
    }

    private static int DeriveRptSeq(string allocatedKey)
    {
        var sequence = checked((int)(Convert.ToInt64(allocatedKey, 16) - 1L));
        if (sequence < 0) throw new InvalidOperationException("Allocated report sequence must be nonnegative.");
        return sequence;
    }
}
