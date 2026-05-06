using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlBalanceOfPaymentsPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IBalanceOfPaymentsPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public BalanceOfPaymentsPersistenceResult Commit(BalanceOfPaymentsWritePlan writePlan, ImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock();
        var rows = writePlan.Rows.Select((row, index) => new BalanceOfPaymentsDataModel(
            RPT_SEQ: row.RptSeq,
            BALANCE_PAYMENTS_KEY: keys[index],
            BALANCE_PAYMENTS_SERIAL_KEY: row.BalancePaymentsSerialKey,
            YEAR: row.Year,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            INCOME: row.Income,
            EXPENDITURE: row.Expenditure,
            SURPLUS_OR_DEFICIT: row.SurplusOrDeficit,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate.ToString("yyyy/MM/dd HH:mm:ss"),
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey,
            ACCUMULATED_PROFIT_AND_LOSS: row.AccumulatedProfitAndLoss));

        var table = BalanceOfPaymentsDataTable.Create(rows);
        context.BulkInsert(table);
        context.Commit();

        return new BalanceOfPaymentsPersistenceResult("mssql", writePlan.TableName, writePlan.Rows.Count, writePlan.Rows.Count, null, true);
    }
}
