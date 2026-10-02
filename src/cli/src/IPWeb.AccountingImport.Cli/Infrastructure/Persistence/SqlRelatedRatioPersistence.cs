using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlRelatedRatioPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IRelatedRatioPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public RelatedRatioPersistenceResult Commit(RelatedRatioWritePlan writePlan, ImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock();
        var rows = writePlan.Rows.Select((row, index) => new RelatedRatioDataModel(
            RPT_SEQ: ReportSequence(keys[index]),
            RELATED_RATIO_KEY: keys[index],
            RELATED_RATIO_SERIAL_KEY: row.RelatedRatioSerialKey,
            YEAR: row.Year,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            RATIO_TYPE: row.RatioType,
            ACCOUNTING_PERCENT: row.AccountingPercent,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate.ToString("yyyy/MM/dd HH:mm:ss"),
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey));

        var table = RelatedRatioDataTable.Create(rows);
        context.BulkInsert(table);
        context.Commit();

        return new RelatedRatioPersistenceResult("mssql", writePlan.TableName, writePlan.Rows.Count, writePlan.Rows.Count, null, true);
    }

    private static int ReportSequence(string allocatedKey)
    {
        var sequence = checked(Convert.ToInt64(allocatedKey, 16) - 1L);
        if (sequence < 0)
            throw new InvalidOperationException("Allocated report sequence must be nonnegative.");
        return checked((int)sequence);
    }
}
