using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlSirdInternationalUniversityCooperationPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : ISirdInternationalUniversityCooperationPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public SirdInternationalUniversityCooperationPersistenceResult Commit(
        SirdInternationalUniversityCooperationWritePlan writePlan,
        SirdInternationalUniversityCooperationImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rptSeqOffset = ReadNextRptSeq(context, writePlan.TableName);
        var rows = writePlan.Rows.Select((row, index) => new SirdInternationalUniversityCooperationDataModel(
            RPT_SEQ: checked(row.RptSeq + rptSeqOffset),
            COOPERATION_KEY: keys[index],
            COOPERATION_SERIAL_KEY: row.CooperationSerialKey,
            YEAR: row.Year,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            NATION_ID: row.NationId,
            COUNT: row.Count,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey,
            ITEM_TYPE: row.ItemType));

        context.BulkInsert(SirdInternationalUniversityCooperationDataTable.Create(rows));
        context.Commit();

        return new SirdInternationalUniversityCooperationPersistenceResult(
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
        command.CommandText = $"SELECT ISNULL(MAX([RPT_SEQ]), -1) + 1 FROM [dbo].[{tableName}]";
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
