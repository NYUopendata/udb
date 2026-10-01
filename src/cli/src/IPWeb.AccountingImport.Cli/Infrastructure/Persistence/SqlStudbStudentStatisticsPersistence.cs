using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public sealed class SqlStudbStudentStatisticsPersistence(IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService, Func<DateTime>? clock = null) : IStudbStudentStatisticsPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public StudbStudentStatisticsPersistenceResult Commit(StudbStudentStatisticsWritePlan plan, StudbStudentStatisticsImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rows=plan.Rows.Select((row,index)=>new StudbStudentStatisticsDataModel(
            ReportSequence(keys[index]), keys[index], row.StudentSerialKey, row.Year,
            row.DataSource, row.UniversityKey, row.EducationSystemId, row.Count, row.HaveData,
            row.Active, trxDate, row.TransactionUserKey, row.TransactionUserSerialKey));
        context.BulkInsert(StudbStudentStatisticsDataTable.Create(rows));
        context.Commit();
        return new("mssql", plan.Rows.Count, plan.Rows.Count, true);
    }
    private static int ReportSequence(string allocatedKey)
    {
        var sequence = checked(Convert.ToInt64(allocatedKey, 16) - 1L);
        if (sequence < 0) throw new InvalidOperationException("Allocated report sequence must be nonnegative.");
        return checked((int)sequence);
    }

}
