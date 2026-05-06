using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlCashFlowsPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : ICashFlowsPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public CashFlowsPersistenceResult Commit(CashFlowsWritePlan writePlan, ImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock();
        var rows = writePlan.Rows.Select((row, index) => new CashFlowsStatementDataModel(
            RPT_SEQ: row.RptSeq,
            CASH_FLOWS_KEY: keys[index],
            CASH_FLOWS_SERIAL_KEY: row.CashFlowsSerialKey,
            YEAR: row.Year,
            YEAR_TYPE: row.YearType,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            AVAILABLE_FUNDS: row.AvailableFunds,
            BUSINESS: row.Business,
            INVESTMENT: row.Investment,
            FINANCING: row.Financing,
            REMITTANCE_SPREAD: row.RemittanceSpread,
            TOTAL: row.Total,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate.ToString("yyyy/MM/dd HH:mm:ss"),
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey));

        var table = CashFlowsStatementDataTable.Create(rows);
        context.BulkInsert(table);
        context.Commit();

        return new CashFlowsPersistenceResult(
            Provider: "mssql",
            TableName: writePlan.TableName,
            PreparedRowCount: writePlan.Rows.Count,
            CommittedRowCount: writePlan.Rows.Count,
            ArtifactPath: null,
            HasDatabaseSideEffects: true);
    }
}
