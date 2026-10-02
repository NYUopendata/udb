using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlStatDropOutStudentStatisticsPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IStatDropOutStudentStatisticsPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public StatDropOutStudentStatisticsPersistenceResult Commit(
        StatDropOutStudentStatisticsWritePlan writePlan,
        StatDropOutStudentStatisticsImportRequest request)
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
            return new StatDropOutStudentStatisticsDataModel(
            RPT_SEQ: rptSeq,
            DROP_OUT_KEY: detailKeys[index],
            DROP_OUT_SERIAL_KEY: row.DropOutSerialKey,
            RPT_MST_KEY: row.RptMstKey,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            DEPARTMENT_ID: row.DepartmentId,
            DEPARTMENT_NAME: row.DepartmentName,
            LEVEL: row.Level,
            DNS: row.Dns,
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
            DROPOUT_STATUS: row.DropoutStatus);
        });

        var universityRows = writePlan.UniversityRows.Select((row, index) =>
        {
            var rptSeq = checked((int)Convert.ToInt64(universityKeys[index], 16) - 1);
            if (rptSeq < 0)
                throw new InvalidOperationException("Allocated sequence must produce a nonnegative RPT_SEQ.");
            return new StatUniversityDropOutStudentStatisticsDataModel(
            RPT_SEQ: rptSeq,
            DROP_OUT_KEY: universityKeys[index],
            DROP_OUT_SERIAL_KEY: row.DropOutSerialKey,
            RPT_MST_KEY: row.RptMstKey,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            LEVEL: row.Level,
            DNS: row.Dns,
            FACTOR: row.Factor,
            IDENTITY_STATUS: row.IdentityStatus,
            GENDER: row.Gender,
            COUNT: row.Count,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey,
            DROPOUT_STATUS: row.DropoutStatus);
        });

        var detailTable = StatDropOutStudentStatisticsDataTables.CreateDetail(detailRows);
        var universityTable = StatDropOutStudentStatisticsDataTables.CreateUniversity(universityRows);
        context.BulkInsert(detailTable);
        context.BulkInsert(universityTable);
        context.Commit();

        var preparedRowCount = writePlan.DetailRows.Count + writePlan.UniversityRows.Count;
        return new StatDropOutStudentStatisticsPersistenceResult(
            Provider: "mssql",
            DetailTableName: writePlan.DetailTableName,
            UniversityTableName: writePlan.UniversityTableName,
            PreparedRowCount: preparedRowCount,
            CommittedRowCount: preparedRowCount,
            ArtifactPath: null,
            HasDatabaseSideEffects: true);
    }
}
