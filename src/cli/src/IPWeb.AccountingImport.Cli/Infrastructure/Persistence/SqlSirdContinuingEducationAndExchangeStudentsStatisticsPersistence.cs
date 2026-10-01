using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlSirdContinuingEducationAndExchangeStudentsStatisticsPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null) : ISirdContinuingEducationAndExchangeStudentsStatisticsPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceResult Commit(
        SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan writePlan,
        SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rptSeqOffset = ReadNextRptSeq(context, writePlan.TableName);
        var rows = writePlan.Rows.Select((row, index) => new SirdContinuingEducationAndExchangeStudentsStatisticsDataModel(
            RPT_SEQ: checked(row.RptSeq + rptSeqOffset),
            EXCHANGE_STUDENTS_KEY: keys[index],
            EXCHANGE_STUDENTS_SERIAL_KEY: row.ExchangeStudentsSerialKey,
            RPT_MST_KEY: row.ReportMasterKey,
            DATA_SOURCE: row.DataSource,
            UNIVERSITY_KEY: row.UniversityKey,
            COLLEGE_NAME: row.CollegeName,
            ISCED_ID: row.IscedId,
            EXTERNAL_DEPARTMENT_ID: row.ExternalDepartmentId,
            DEPARTMENT_ID: row.DepartmentId,
            DEPARTMENT_NAME: row.DepartmentName,
            SYSTEM_ID: row.SystemId,
            NATION: row.Nation,
            COOPERATION_NAME: row.CooperationName,
            COOPERATION_E_NAME: row.CooperationEnglishName,
            DATE_TYPE: row.DateType,
            LEARN_CHINESE: row.LearnChinese,
            GENDER: row.Gender,
            COUNT: row.Count,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey));

        context.BulkInsert(SirdContinuingEducationAndExchangeStudentsStatisticsDataTable.Create(rows));
        context.Commit();

        return new SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceResult(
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
