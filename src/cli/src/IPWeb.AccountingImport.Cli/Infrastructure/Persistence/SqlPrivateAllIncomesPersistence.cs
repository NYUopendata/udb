using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlPrivateAllIncomesPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IPrivateAllIncomesPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public PrivateAllIncomesPersistenceResult Commit(PrivateAllIncomesWritePlan writePlan, ImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock();
        var rows = writePlan.Rows.Select((row, index) => new PrivateAllIncomesDataModel(
            RPT_SEQ: ReportSequence(keys[index]),
            PRIVATE_ALL_INCOMES_KEY: keys[index],
            PRIVATE_ALL_INCOMES_SERIAL_KEY: row.PrivateAllIncomesSerialKey,
            YEAR: row.Year,
            YEAR_TYPE: row.YearType,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            INCOMES_TYPE: row.IncomesType,
            NT: row.Nt,
            INCOMES_PERCENT: row.IncomesPercent,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate.ToString("yyyy/MM/dd HH:mm:ss"),
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey));

        var table = PrivateAllIncomesDataTable.Create(rows);
        context.BulkInsert(table);
        context.Commit();

        return new PrivateAllIncomesPersistenceResult("mssql", writePlan.TableName, writePlan.Rows.Count, writePlan.Rows.Count, null, true);
    }

    private static int ReportSequence(string allocatedKey)
    {
        var sequence = checked(Convert.ToInt64(allocatedKey, 16) - 1L);
        if (sequence < 0)
            throw new InvalidOperationException("Allocated report sequence must be nonnegative.");
        return checked((int)sequence);
    }
}
