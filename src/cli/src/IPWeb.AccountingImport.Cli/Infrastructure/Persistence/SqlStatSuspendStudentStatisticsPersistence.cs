using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlStatSuspendStudentStatisticsPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IStatSuspendStudentStatisticsPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public StatSuspendStudentStatisticsPersistenceResult Commit(
        StatSuspendStudentStatisticsWritePlan writePlan,
        StatSuspendStudentStatisticsImportRequest request)
    {
        using var context = contextFactory.Create();
        var detailKeys = writePlan.DetailRows.Count == 0
            ? []
            : sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.DetailRows.Count);
        var universityKeys = writePlan.UniversityRows.Count == 0
            ? []
            : sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.UniversityRows.Count);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");

        var detailRows = writePlan.DetailRows.Select((row, index) =>
        {
            var rptSeq = checked((int)Convert.ToInt64(detailKeys[index], 16) - 1);
            if (rptSeq < 0)
                throw new InvalidOperationException("Allocated sequence must produce a nonnegative RPT_SEQ.");
            return new StatSuspendStudentStatisticsDataModel(
            RPT_SEQ: rptSeq,
            SUSPEND_KEY: detailKeys[index],
            SUSPEND_SERIAL_KEY: row.SuspendSerialKey,
            DATA_SOURCE: row.DataSource,
            RPT_MST_KEY: row.RptMstKey,
            UNIVERSITY_KEY: row.UniversityKey,
            DEPARTMENT_ID: row.DepartmentId,
            DEPARTMENT_NAME: row.DepartmentName,
            LEVEL: row.Level,
            DNS: row.Dns,
            TERM: row.Term,
            FACTOR: row.Factor,
            GENDER: row.Gender,
            COUNT: row.Count,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey,
            CLASS: row.Class,
            IDENTITY_STATUS: row.IdentityStatus,
            SUSPEND_STATUS: row.SuspendStatus);
        });

        var universityRows = writePlan.UniversityRows.Select((row, index) =>
        {
            var rptSeq = checked((int)Convert.ToInt64(universityKeys[index], 16) - 1);
            if (rptSeq < 0)
                throw new InvalidOperationException("Allocated sequence must produce a nonnegative RPT_SEQ.");
            return new StatUniversitySuspendStudentStatisticsDataModel(
            RPT_SEQ: rptSeq,
            SUSPEND_KEY: universityKeys[index],
            SUSPEND_SERIAL_KEY: row.SuspendSerialKey,
            DATA_SOURCE: row.DataSource,
            RPT_MST_KEY: row.RptMstKey,
            UNIVERSITY_KEY: row.UniversityKey,
            LEVEL: row.Level,
            DNS: row.Dns,
            TERM: row.Term,
            FACTOR: row.Factor,
            IDENTITY_STATUS: row.IdentityStatus,
            GENDER: row.Gender,
            COUNT: row.Count,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey,
            SUSPEND_STATUS: row.SuspendStatus);
        });

        var detailTable = StatSuspendStudentStatisticsDataTables.CreateDetail(detailRows);
        var universityTable = StatSuspendStudentStatisticsDataTables.CreateUniversity(universityRows);
        context.BulkInsert(detailTable);
        context.BulkInsert(universityTable);
        context.Commit();

        var preparedRowCount = writePlan.DetailRows.Count + writePlan.UniversityRows.Count;
        return new StatSuspendStudentStatisticsPersistenceResult(
            Provider: "mssql",
            DetailTableName: writePlan.DetailTableName,
            UniversityTableName: writePlan.UniversityTableName,
            PreparedRowCount: preparedRowCount,
            CommittedRowCount: preparedRowCount,
            ArtifactPath: null,
            HasDatabaseSideEffects: true);
    }
}
