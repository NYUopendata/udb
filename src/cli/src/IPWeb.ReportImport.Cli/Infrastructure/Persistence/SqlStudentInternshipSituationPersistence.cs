using System.Data;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlStudentInternshipSituationPersistence(
    IAccountingDbContextFactory contextFactory,
    Func<DateTime>? clock = null,
    IReportBatchService? batch = null) : IStudentInternshipSituationPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public StudentInternshipSituationPersistenceResult Commit(
        StudentInternshipSituationWritePlan writePlan,
        StudentInternshipSituationImportRequest request)
    {
        using var context = contextFactory.Create();
        // 表冊批次：主表與子表都蓋同一批號（D10：主表 id 為固定字串，跨批相同，子表不能只靠 id 承接）。
        var batchStart = ReportBatchScope.Prepare(batch, context, writePlan.PrimaryTableName, writePlan.SituationRows.Count,
            writePlan.SituationRows.Select(r => (int.Parse(r.Year, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture), (int?)null)),
            writePlan.SituationRows.Select(r => r.DataSource), request.SourceManifestPath);
        ReportBatchScope.RequireChildBatchColumns(batch, context, batchStart, writePlan.StatsTableName, writePlan.HoursTableName);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var situationRptSeqOffset = ReadNextRptSeq(context, writePlan.PrimaryTableName);
        var statsRptSeqOffset = ReadNextRptSeq(context, writePlan.StatsTableName);
        var hoursRptSeqOffset = ReadNextRptSeq(context, writePlan.HoursTableName);

        var situationRows = writePlan.SituationRows.Select(row => new StudentInternshipSituationDataModel(
            rpt_seq: checked(row.RptSeq + situationRptSeqOffset),
            serial_number: row.SerialNumber,
            id: row.Id,
            year: int.Parse(row.Year),
            data_source: row.DataSource,
            university_key: row.UniversityKey,
            isced_id: row.DepartmentId,
            department_name: row.DepartmentName,
            school_system_id: row.SchoolSystemId,
            active: row.Active,
            trx_date: trxDate,
            trx_user: row.TransactionUser,
            trx_user_serial_key: row.TransactionUserSerialKey));
        var statRows = writePlan.StatRows.Select(row => new StudentInternshipSituationStatDataModel(
            rpt_seq: checked(row.RptSeq + statsRptSeqOffset),
            serial_number: row.SerialNumber,
            situation_id: row.SituationId,
            internship: row.Internship,
            gender: row.Gender,
            count: row.Count,
            active: row.Active,
            trx_date: trxDate,
            trx_user: row.TransactionUser,
            trx_user_serial_key: row.TransactionUserSerialKey));
        var hourRows = writePlan.HourRows.Select(row => new StudentInternshipSituationHourDataModel(
            rpt_seq: checked(row.RptSeq + hoursRptSeqOffset),
            serial_number: row.SerialNumber,
            situation_id: row.SituationId,
            internship: row.Internship,
            total_hour: row.TotalHour,
            active: row.Active,
            trx_date: trxDate,
            trx_user: row.TransactionUser,
            trx_user_serial_key: row.TransactionUserSerialKey));

        var situationRowsTable = StudentInternshipSituationDataTables.CreateSituation(situationRows);
        var statRowsTable = StudentInternshipSituationDataTables.CreateStats(statRows);
        var hourRowsTable = StudentInternshipSituationDataTables.CreateHours(hourRows);

        var batchHandle = ReportBatchScope.Begin(batch, context, batchStart, situationRowsTable);
        ReportBatchScope.StampChild(batchHandle, statRowsTable);
        ReportBatchScope.StampChild(batchHandle, hourRowsTable);
        context.BulkInsert(situationRowsTable);
        context.BulkInsert(statRowsTable);
        context.BulkInsert(hourRowsTable);
        ReportBatchScope.Complete(batch, context, batchHandle, writePlan.SituationRows.Count);
        context.Commit();

        var preparedRowCount = writePlan.SituationRows.Count + writePlan.StatRows.Count + writePlan.HourRows.Count;
        return new StudentInternshipSituationPersistenceResult(
            Provider: "mssql",
            PrimaryTableName: writePlan.PrimaryTableName,
            StatsTableName: writePlan.StatsTableName,
            HoursTableName: writePlan.HoursTableName,
            PreparedRowCount: preparedRowCount,
            CommittedRowCount: preparedRowCount,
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

