using System.Data;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlStudentInternshipInstitutionPersistence(
    IAccountingDbContextFactory contextFactory,
    Func<DateTime>? clock = null,
    IReportBatchService? batch = null) : IStudentInternshipInstitutionPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public StudentInternshipInstitutionPersistenceResult Commit(
        StudentInternshipInstitutionWritePlan writePlan,
        StudentInternshipInstitutionImportRequest request)
    {
        using var context = contextFactory.Create();
        // 表冊批次：主表與子表都蓋同一批號（D10：主表 id 為固定字串，跨批相同，子表不能只靠 id 承接）。
        var batchStart = ReportBatchScope.Prepare(batch, context, writePlan.PrimaryTableName, writePlan.InstitutionRows.Count,
            writePlan.InstitutionRows.Select(r => (int.Parse(r.Year, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture), (int?)null)),
            writePlan.InstitutionRows.Select(r => r.DataSource), request.SourceManifestPath);
        ReportBatchScope.RequireChildBatchColumns(batch, context, batchStart, writePlan.DetailTableName);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var institutionRptSeqOffset = ReadNextRptSeq(context, writePlan.PrimaryTableName);
        var equityRptSeqOffset = ReadNextRptSeq(context, writePlan.DetailTableName);
        var institutionRows = writePlan.InstitutionRows.Select(row => new StudentInternshipInstitutionDataModel(
            rpt_seq: checked(row.RptSeq + institutionRptSeqOffset),
            serial_number: row.SerialNumber,
            id: row.Id,
            year: int.Parse(row.Year),
            data_source: row.DataSource,
            university_key: row.UniversityKey,
            isced_id: row.DepartmentId,
            department_name: row.DepartmentName,
            school_system_id: row.SchoolSystemId,
            industry: row.Industry,
            count: row.Count,
            active: row.Active,
            trx_date: trxDate,
            trx_user: row.TransactionUser,
            trx_user_serial_key: row.TransactionUserSerialKey));
        var equityRows = writePlan.EquityRows.Select(row => new StudentInternshipInstitutionEquityDataModel(
            rpt_seq: checked(row.RptSeq + equityRptSeqOffset),
            serial_number: row.SerialNumber,
            internship_id: row.InternshipId,
            equity: row.Equity,
            item: row.Item,
            count: row.Count,
            active: row.Active,
            trx_date: trxDate,
            trx_user: row.TransactionUser,
            trx_user_serial_key: row.TransactionUserSerialKey));

        var institutionRowsTable = StudentInternshipInstitutionDataTables.CreateInstitution(institutionRows);
        var equityRowsTable = StudentInternshipInstitutionDataTables.CreateEquity(equityRows);

        var batchHandle = ReportBatchScope.Begin(batch, context, batchStart, institutionRowsTable);
        ReportBatchScope.StampChild(batchHandle, equityRowsTable);
        context.BulkInsert(institutionRowsTable);
        context.BulkInsert(equityRowsTable);
        ReportBatchScope.Complete(batch, context, batchHandle, writePlan.InstitutionRows.Count);
        context.Commit();

        var preparedRowCount = writePlan.InstitutionRows.Count + writePlan.EquityRows.Count;
        return new StudentInternshipInstitutionPersistenceResult(
            Provider: "mssql",
            PrimaryTableName: writePlan.PrimaryTableName,
            DetailTableName: writePlan.DetailTableName,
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
