using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public sealed class SqlStudbSuspensionPersistence(IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService, Func<DateTime>? clock = null) : IStudbSuspensionPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public StudbSuspensionPersistenceResult Commit(StudbSuspensionWritePlan plan, StudbSuspensionImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rows=plan.Rows.Select((row,index)=>new StudbSuspensionDataModel(
            RPT_SEQ: ReportSequence(keys[index]),
            YEAR: row.Year,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            EDU_SYSTEM_ID: row.EducationSystemId,
            TOTAL_SUSPENSION_BY_YEAR: row.TotalSuspensionByYear,
            STUDY_IN_ORIGINAL_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR: row.OriginalSchool,
            STUDY_IN_OTHER_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR: row.OtherSchool,
            NOT_STUDY_ON_FIRST_SEMISTER_OF_NEXT_YEAR: row.NotStudying,
            STUDY_IN_ORIGINAL_SAME_SYSTEM: row.OriginalSameDegree,
            STUDY_IN_ORIGINAL_DIFF_SYSTEM: row.OriginalDifferentDegree,
            STUDY_IN_OTHER_SAME_SYSTEM: row.OtherSameDegree,
            STUDY_IN_OTHER_DIFF_SYSTEM: row.OtherDifferentDegree,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey));
        context.BulkInsert(StudbSuspensionDataTable.Create(rows));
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
