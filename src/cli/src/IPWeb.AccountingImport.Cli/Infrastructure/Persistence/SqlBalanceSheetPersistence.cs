using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlBalanceSheetPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IBalanceSheetPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public BalanceSheetPersistenceResult Commit(BalanceSheetWritePlan writePlan, ImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock();
        var rows = writePlan.Rows.Select((row, index) => new BalanceSheetDataModel(
            RPT_SEQ: row.RptSeq,
            BALANCE_SHEET_KEY: keys[index],
            BALANCE_SHEET_SERIAL_KEY: row.BalanceSheetSerialKey,
            YEAR: row.Year,
            YEAR_TYPE: row.YearType,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            LIABILITIES: row.Liabilities,
            ASSETS: row.Assets,
            BALANCE_PERCENT: row.BalancePercent,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate.ToString("yyyy/MM/dd HH:mm:ss"),
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey));

        var table = BalanceSheetDataTable.Create(rows);
        context.BulkInsert(table);
        context.Commit();

        return new BalanceSheetPersistenceResult("mssql", writePlan.TableName, writePlan.Rows.Count, writePlan.Rows.Count, null, true);
    }
}
