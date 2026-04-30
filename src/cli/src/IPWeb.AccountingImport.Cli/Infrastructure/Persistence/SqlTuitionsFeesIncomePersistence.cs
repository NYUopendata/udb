using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlTuitionsFeesIncomePersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : ITuitionsFeesIncomePersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TuitionsFeesIncomePersistenceResult Commit(TuitionsFeesIncomeWritePlan writePlan, ImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock();
        var rows = writePlan.Rows.Select((row, index) => new TuitionsFeesIncomeDataModel(
            RPT_SEQ: row.RptSeq,
            INCOME_KEY: keys[index],
            INCOME_SERIAL_KEY: row.IncomeSerialKey,
            YEAR: row.Year,
            YEAR_TYPE: row.YearType,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            TUITION_INCOME: row.TuitionIncome,
            TOTAL_INCOME: row.TotalIncome,
            INCOME_PERCENT: row.IncomePercent,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate.ToString("yyyy/MM/dd HH:mm:ss"),
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey));

        var table = TuitionsFeesIncomeDataTable.Create(rows);
        context.BulkInsert(table);
        context.Commit();

        return new TuitionsFeesIncomePersistenceResult(
            Provider: "mssql",
            TableName: writePlan.TableName,
            PreparedRowCount: writePlan.Rows.Count,
            CommittedRowCount: writePlan.Rows.Count,
            ArtifactPath: null,
            HasDatabaseSideEffects: true);
    }
}
