using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public sealed class SqlSirdAssistancesForStudentPersistence(IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService, Func<DateTime>? clock = null) : ISirdAssistancesForStudentPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public SirdAssistancesForStudentPersistenceResult Commit(SirdAssistancesForStudentWritePlan plan, SirdAssistancesForStudentImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rows = plan.Rows.Select((row, index) =>
        {
            var rptSeq = checked((int)(Convert.ToInt64(keys[index], 16) - 1));
            if (rptSeq < 0) throw new InvalidOperationException("Allocated report sequence must be nonnegative.");
            return new SirdAssistancesForStudentDataModel(
            RPT_SEQ: rptSeq,
            ASSISTANCES_KEY: keys[index],
            ASSISTANCES_SERIAL_KEY: row.SerialKey,
            DATA_SOURCE: row.DataSource,
            RPT_MST_KEY: row.ReportMasterKey,
            UNIVERSITY_KEY: row.UniversityKey,
            MEASURES_KIND: row.MeasuresKind,
            GENDER: row.Gender,
            COUNT: row.Count,
            MOE_DOLLAR: row.MoeDollar,
            SCHOOL_DOLLAR: row.SchoolDollar,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey);
        });
        context.BulkInsert(SirdAssistancesForStudentDataTable.Create(rows));
        context.Commit();
        return new("mssql", plan.Rows.Count, plan.Rows.Count, true);
    }
}
