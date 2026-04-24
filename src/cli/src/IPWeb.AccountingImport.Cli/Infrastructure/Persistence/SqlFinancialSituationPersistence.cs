using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlFinancialSituationPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IFinancialSituationPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public FinancialSituationPersistenceResult Commit(FinancialSituationWritePlan writePlan, ImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock();
        var rows = writePlan.Rows.Select((row, index) => new FinancialSituationDataModel(
            RPT_SEQ: row.RptSeq,
            FINANCIAL_SITUATION_KEY: keys[index],
            FINANCIAL_SITUATION_SERIAL_KEY: row.FinancialSituationSerialKey,
            YEAR: row.Year,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            AUDIT_RANGE: row.AuditRange,
            SITUATION: row.Situation,
            FACTOR: row.Factor,
            COUNT: row.Count,
            RESULT: row.Result,
            COMMENT: row.Comment,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate.ToString("yyyy/MM/dd HH:mm:ss"),
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey));

        var table = FinancialSituationDataTable.Create(rows);
        context.BulkInsert(table);
        context.Commit();

        return new FinancialSituationPersistenceResult("mssql", writePlan.TableName, writePlan.Rows.Count, writePlan.Rows.Count, null, true);
    }
}
