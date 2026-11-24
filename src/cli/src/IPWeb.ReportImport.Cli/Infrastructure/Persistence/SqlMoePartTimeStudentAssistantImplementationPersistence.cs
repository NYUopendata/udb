using System.Data;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlMoePartTimeStudentAssistantImplementationPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null,
    IReportBatchService? batch = null) : IMoePartTimeStudentAssistantImplementationPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public MoePartTimeStudentAssistantImplementationPersistenceResult Commit(
        MoePartTimeStudentAssistantImplementationWritePlan writePlan,
        MoePartTimeStudentAssistantImplementationImportRequest request)
    {
        using var context = contextFactory.Create();
        // 表冊批次：已遷移時，配號前確認單一學年（年度型，學期 NULL）與單一來源。
        var batchStart = ReportBatchScope.Prepare(batch, context, writePlan.TableName, writePlan.Rows.Count,
            writePlan.Rows.Select(r => (r.Year, (int?)null)),
            writePlan.Rows.Select(r => r.DataSource), request.SourceManifestPath);
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rptSeqOffset = ReadNextRptSeq(context, writePlan.TableName);
        var rows = writePlan.Rows.Select((row, index) => new MoePartTimeStudentAssistantImplementationDataModel(
            RPT_SEQ: checked(row.RptSeq + rptSeqOffset),
            ASSISTANT_IMPLEMENTATION_KEY: keys[index],
            ASSISTANT_IMPLEMENTATION_SERIAL_KEY: row.AssistantImplementationSerialKey,
            YEAR: row.Year,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            CATEGORY: row.Category,
            TYPE: row.Type,
            COUNT: row.Count,
            NT: row.NT,
            HOUR: row.Hour,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey));

        using var table = MoePartTimeStudentAssistantImplementationDataTable.Create(rows);
        var handle = ReportBatchScope.Begin(batch, context, batchStart, table);
        context.BulkInsert(table);
        ReportBatchScope.Complete(batch, context, handle, writePlan.Rows.Count);
        context.Commit();

        return new MoePartTimeStudentAssistantImplementationPersistenceResult(
            Provider: "mssql",
            TableName: writePlan.TableName,
            PreparedRowCount: writePlan.Rows.Count,
            CommittedRowCount: writePlan.Rows.Count,
            ArtifactPath: null,
            HasDatabaseSideEffects: true);
    }

    private static int ReadNextRptSeq(IAccountingDbContext context, string tableName)
    {
        if (string.IsNullOrWhiteSpace(tableName) || tableName.Any(static ch => !(char.IsLetterOrDigit(ch) || ch == '_')))
        {
            throw new InvalidOperationException($"Unsupported table name '{tableName}'.");
        }

        using var command = context.Connection.CreateCommand();
        command.Transaction = context.Transaction;
        command.CommandText = $"SELECT ISNULL(MAX([rpt_seq]), -1) + 1 FROM [dbo].[{tableName}]";
        var scalar = command.ExecuteScalar();
        return scalar switch
        {
            null or DBNull => 0,
            int value => value,
            long value => checked((int)value),
            short value => value,
            byte value => value,
            _ => Convert.ToInt32(scalar, System.Globalization.CultureInfo.InvariantCulture),
        };
    }
}
