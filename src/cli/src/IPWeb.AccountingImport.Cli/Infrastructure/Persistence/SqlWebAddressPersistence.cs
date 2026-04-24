using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlWebAddressPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IWebAddressPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public WebAddressPersistenceResult Commit(WebAddressWritePlan writePlan, ImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock();
        var rows = writePlan.Rows.Select((row, index) => new WebAddressDataModel(
            RPT_SEQ: row.RptSeq,
            WEB_ADDRESS_KEY: keys[index],
            WEB_ADDRESS_SERIAL_KEY: row.WebAddressSerialKey,
            YEAR: row.Year,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            WEB_ADDRESS: row.WebAddress,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate.ToString("yyyy/MM/dd HH:mm:ss"),
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey));

        var table = WebAddressDataTable.Create(rows);
        context.BulkInsert(table);
        context.Commit();

        return new WebAddressPersistenceResult("mssql", writePlan.TableName, writePlan.Rows.Count, writePlan.Rows.Count, null, true);
    }
}
