using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlPrivateCapitalExpenditurePersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IPrivateCapitalExpenditurePersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public PrivateCapitalExpenditurePersistenceResult Commit(PrivateCapitalExpenditureWritePlan writePlan, ImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock();
        var rows = writePlan.Rows.Select((row, index) => new PrivateCapitalExpenditureDataModel(
            RPT_SEQ: ReportSequence(keys[index]),
            CAPITAL_EXPENDITURE_KEY: keys[index],
            CAPITAL_EXPENDITURE_SERIAL_KEY: row.CapitalExpenditureSerialKey,
            YEAR: row.Year,
            YEAR_TYPE: row.YearType,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            CAPITAL_EXPENDITURE_TYPE: row.CapitalExpenditureType,
            NT: row.Nt,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate.ToString("yyyy/MM/dd HH:mm:ss"),
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey));

        var table = PrivateCapitalExpenditureDataTable.Create(rows);
        context.BulkInsert(table);
        context.Commit();

        return new PrivateCapitalExpenditurePersistenceResult("mssql", writePlan.TableName, writePlan.Rows.Count, writePlan.Rows.Count, null, true);
    }

    private static int ReportSequence(string allocatedKey)
    {
        var sequence = checked(Convert.ToInt64(allocatedKey, 16) - 1L);
        if (sequence < 0)
            throw new InvalidOperationException("Allocated report sequence must be nonnegative.");
        return checked((int)sequence);
    }
}
