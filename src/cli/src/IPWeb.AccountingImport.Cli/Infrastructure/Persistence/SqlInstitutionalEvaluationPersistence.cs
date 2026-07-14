using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Evaluation;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlInstitutionalEvaluationPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IInstitutionalEvaluationPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public InstitutionalEvaluationPersistenceResult Commit(
        InstitutionalEvaluationWritePlan writePlan,
        InstitutionalEvaluationImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var firstRptSeq = context.Connection.ExecuteScalar<int>(
            "SELECT ISNULL(MAX(rpt_seq), -1) + 1 FROM dbo.sird_institutional_evaluation WITH (UPDLOCK, HOLDLOCK)",
            transaction: context.Transaction);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rows = writePlan.Rows.Select((row, index) => new InstitutionalEvaluationDataModel(
            firstRptSeq + index, keys[index], row.Version, row.CycleStart, row.CycleEnd, row.CycleSequence,
            row.DataSource, row.UniversityKey, row.Category, row.Value, row.HaveData, row.Active,
            trxDate, row.TransactionUserKey, row.TransactionUserSerialKey, row.Name));
        context.BulkInsert(InstitutionalEvaluationDataTable.Create(rows));
        context.Commit();
        return new InstitutionalEvaluationPersistenceResult("mssql", writePlan.TableName, writePlan.Rows.Count,
            writePlan.Rows.Count, null, true);
    }
}
