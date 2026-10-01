using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;
using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlMoePartTimeStudentAssistantPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : IMoePartTimeStudentAssistantPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public MoePartTimeStudentAssistantPersistenceResult Commit(
        MoePartTimeStudentAssistantWritePlan writePlan,
        MoePartTimeStudentAssistantImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rptSeqOffset = ReadNextRptSeq(context, writePlan.TableName);
        var rows = writePlan.Rows.Select((row, index) => new MoePartTimeStudentAssistantDataModel(
            RPT_SEQ: checked(row.RptSeq + rptSeqOffset),
            STUDENT_ASSISTANT_KEY: keys[index],
            STUDENT_ASSISTANT_SERIAL_KEY: row.StudentAssistantSerialKey,
            YEAR: row.Year,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            ASSISTANT_TYPE: row.AssistantType,
            COUNT: row.Count,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey));

        context.BulkInsert(MoePartTimeStudentAssistantDataTable.Create(rows));
        context.Commit();

        return new MoePartTimeStudentAssistantPersistenceResult(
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
