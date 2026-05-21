using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlTeacherTeachingRatioPersistence(
    IAccountingDbContextFactory contextFactory,
    Func<DateTime>? clock = null) : ITeacherTeachingRatioPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TeacherTeachingRatioPersistenceResult Commit(
        TeacherTeachingRatioWritePlan writePlan,
        TeacherTeachingRatioImportRequest request)
    {
        using var context = contextFactory.Create();
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var ratioRows = writePlan.RatioRows.Select(row => new TeacherTeachingRatioDataModel(
            rpt_seq: row.RptSeq,
            serial_number: row.SerialNumber,
            id: row.Id,
            data_source: row.DataSource,
            period_key: row.PeriodKey,
            university_key: row.UniversityKey,
            full_time_teacher_teaching_ratio: row.FullTimeTeacherTeachingRatio,
            part_time_teacher_teaching_ratio: row.PartTimeTeacherTeachingRatio,
            active: row.Active,
            trx_date: trxDate,
            trx_user: row.TransactionUser,
            trx_user_serial_key: row.TransactionUserSerialKey));
        var allocationRows = writePlan.AllocationRows.Select(row => new CourseTeachingAllocationDataModel(
            rpt_seq: row.RptSeq,
            serial_number: row.SerialNumber,
            teacher_course_id: row.TeacherCourseId,
            teacher_type: row.TeacherType,
            course_type: row.CourseType,
            allocation: row.Allocation,
            active: row.Active,
            trx_date: trxDate,
            trx_user: row.TransactionUser,
            trx_user_serial_key: row.TransactionUserSerialKey));

        context.BulkInsert(TeacherTeachingRatioDataTables.CreateRatio(ratioRows));
        context.BulkInsert(TeacherTeachingRatioDataTables.CreateAllocation(allocationRows));
        context.Commit();

        var preparedRowCount = writePlan.RatioRows.Count + writePlan.AllocationRows.Count;
        return new TeacherTeachingRatioPersistenceResult(
            Provider: "mssql",
            PrimaryTableName: writePlan.PrimaryTableName,
            DetailTableName: writePlan.DetailTableName,
            PreparedRowCount: preparedRowCount,
            CommittedRowCount: preparedRowCount,
            ArtifactPath: null,
            HasDatabaseSideEffects: true);
    }
}
