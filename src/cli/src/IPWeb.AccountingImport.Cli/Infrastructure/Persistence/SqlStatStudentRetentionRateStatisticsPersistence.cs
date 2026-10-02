using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlStatStudentRetentionRateStatisticsPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IStatStudentRetentionRateStatisticsPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public StatStudentRetentionRateStatisticsPersistenceResult Commit(
        StatStudentRetentionRateStatisticsWritePlan writePlan,
        StatStudentRetentionRateStatisticsImportRequest request)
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
            return new StatStudentRetentionRateStatisticsDataModel(
            RPT_SEQ: rptSeq,
            STUDENT_RETENTION_RATE_KEY: keys[index],
            STUDENT_RETENTION_RATE_SERIAL_KEY: row.StudentRetentionRateSerialKey,
            RPT_MST_KEY: row.RptMstKey,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            DNS: row.Dns,
            LEVEL: row.Level,
            SYSTEM_ID: row.SystemId,
            EX_FRESHMAN: row.ExFreshman,
            CURRENT_SOPHOMORE: row.CurrentSophomore,
            EX_RETENTION_RATE: row.ExRetentionRate,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey);
        });

        context.BulkInsert(StatStudentRetentionRateStatisticsDataTable.Create(rows));
        context.Commit();

        return new StatStudentRetentionRateStatisticsPersistenceResult(
            Provider: "mssql",
            TableName: writePlan.TableName,
            PreparedRowCount: writePlan.Rows.Count,
            CommittedRowCount: writePlan.Rows.Count,
            ArtifactPath: null,
            HasDatabaseSideEffects: true);
    }
}
