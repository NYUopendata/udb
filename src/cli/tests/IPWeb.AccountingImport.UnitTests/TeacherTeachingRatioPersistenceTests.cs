using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherTeachingRatioPersistenceTests
{
    [Fact]
    public void Teacher_teaching_ratio_data_model_member_names_match_primary_table_columns()
    {
        var parameters = typeof(TeacherTeachingRatioDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "rpt_seq",
            "serial_number",
            "id",
            "data_source",
            "period_key",
            "university_key",
            "full_time_teacher_teaching_ratio",
            "part_time_teacher_teaching_ratio",
            "active",
            "trx_date",
            "trx_user",
            "trx_user_serial_key",
        ], parameters);
    }

    [Fact]
    public void Course_teaching_allocation_data_model_member_names_match_detail_table_columns()
    {
        var parameters = typeof(CourseTeachingAllocationDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "rpt_seq",
            "serial_number",
            "teacher_course_id",
            "teacher_type",
            "course_type",
            "allocation",
            "active",
            "trx_date",
            "trx_user",
            "trx_user_serial_key",
        ], parameters);
    }

    [Fact]
    public void Teacher_teaching_ratio_data_table_uses_primary_table_column_shape()
    {
        var row = new TeacherTeachingRatioDataModel(
            rpt_seq: 0,
            serial_number: 1,
            id: "113-S20-1043-2",
            data_source: "MOE",
            period_key: "PERIOD-113-2",
            university_key: "UNI-1043",
            full_time_teacher_teaching_ratio: 85.18m,
            part_time_teacher_teaching_ratio: 14.82m,
            active: "N",
            trx_date: "2026/05/20 12:00:00",
            trx_user: "Robot",
            trx_user_serial_key: 1);

        var table = TeacherTeachingRatioDataTables.CreateRatio([row]);

        Assert.Equal("dbo.SIRD_REGULAR_ADJUNCT_TEACHER_RATIO", table.TableName);
        Assert.Equal(
        [
            "rpt_seq",
            "serial_number",
            "id",
            "data_source",
            "period_key",
            "university_key",
            "full_time_teacher_teaching_ratio",
            "part_time_teacher_teaching_ratio",
            "active",
            "trx_date",
            "trx_user",
            "trx_user_serial_key",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.False(table.Columns["id"]!.AllowDBNull);
        Assert.Equal(50, table.Columns["id"]!.MaxLength);
        Assert.False(table.Columns["trx_date"]!.AllowDBNull);
        Assert.Equal(19, table.Columns["trx_date"]!.MaxLength);
        Assert.Equal("Robot", table.Rows[0]["trx_user"]);
    }

    [Fact]
    public void Course_teaching_allocation_data_table_uses_detail_table_column_shape()
    {
        var row = new CourseTeachingAllocationDataModel(
            rpt_seq: 0,
            serial_number: 1,
            teacher_course_id: "113-S20-1043-2-1",
            teacher_type: "Full",
            course_type: "Required",
            allocation: 481,
            active: "N",
            trx_date: "2026/05/20 12:00:00",
            trx_user: "Robot",
            trx_user_serial_key: 1);

        var table = TeacherTeachingRatioDataTables.CreateAllocation([row]);

        Assert.Equal("dbo.SIRD_REGULAR_COURSE_TEACHING_ALLOCATION", table.TableName);
        Assert.Equal(
        [
            "rpt_seq",
            "serial_number",
            "teacher_course_id",
            "teacher_type",
            "course_type",
            "allocation",
            "active",
            "trx_date",
            "trx_user",
            "trx_user_serial_key",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.False(table.Columns["teacher_course_id"]!.AllowDBNull);
        Assert.Equal(50, table.Columns["teacher_course_id"]!.MaxLength);
        Assert.False(table.Columns["trx_user"]!.AllowDBNull);
        Assert.Equal(12, table.Columns["trx_user"]!.MaxLength);
        Assert.Equal(481, table.Rows[0]["allocation"]);
    }

    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"teacher-teaching-ratio-artifact-{Guid.NewGuid():N}.json");
        var persistence = new JsonTeacherTeachingRatioPersistence();
        var plan = CreateWritePlan();
        var request = new TeacherTeachingRatioImportRequest(
            FilePath: "input.xlsx",
            SheetName: "校17",
            DryRun: true,
            OutputFormat: "json",
            Target: TeacherTeachingRatioPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.Equal(3, result.PreparedRowCount);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.school.teacher-teaching-ratio.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("SIRD_REGULAR_ADJUNCT_TEACHER_RATIO", root.GetProperty("writePlan").GetProperty("primaryTableName").GetString());
            Assert.Equal("SIRD_REGULAR_COURSE_TEACHING_ALLOCATION", root.GetProperty("writePlan").GetProperty("detailTableName").GetString());
            Assert.Equal("113-S20-1043-2", root.GetProperty("writePlan").GetProperty("ratioRows")[0].GetProperty("id").GetString());
        }
        finally
        {
            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }
        }
    }

    [Fact]
    public void Sql_persistence_commits_ratio_and_allocation_tables()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlTeacherTeachingRatioPersistence(
            new RecordingDbContextFactory(context),
            () => new DateTime(2026, 5, 20, 12, 0, 0));
        var request = new TeacherTeachingRatioImportRequest(
            FilePath: "input.xlsx",
            SheetName: "校17",
            DryRun: false,
            OutputFormat: "json",
            Target: TeacherTeachingRatioPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Equal(2, context.BulkTables.Count);
        Assert.Equal("dbo.SIRD_REGULAR_ADJUNCT_TEACHER_RATIO", context.BulkTables[0].TableName);
        Assert.Equal("dbo.SIRD_REGULAR_COURSE_TEACHING_ALLOCATION", context.BulkTables[1].TableName);
        Assert.Equal("2026/05/20 12:00:00", context.BulkTables[0].Rows[0]["trx_date"]);
        Assert.Equal("Robot", context.BulkTables[0].Rows[0]["trx_user"]);
        Assert.Equal("113-S20-1043-2-1", context.BulkTables[1].Rows[0]["teacher_course_id"]);
    }

    [Fact]
    public void Sql_persistence_does_not_commit_when_detail_bulk_insert_fails()
    {
        var context = new RecordingDbContext { ThrowOnBulkInsertCall = 2 };
        var persistence = new SqlTeacherTeachingRatioPersistence(
            new RecordingDbContextFactory(context),
            () => new DateTime(2026, 5, 20, 12, 0, 0));
        var request = new TeacherTeachingRatioImportRequest(
            FilePath: "input.xlsx",
            SheetName: "校17",
            DryRun: false,
            OutputFormat: "json",
            Target: TeacherTeachingRatioPersistenceTarget.Mssql);

        Assert.Throws<InvalidOperationException>(() => persistence.Commit(CreateWritePlan(), request));
        Assert.False(context.Committed);
        Assert.Single(context.BulkTables);
        Assert.True(context.Disposed);
    }

    private static TeacherTeachingRatioWritePlan CreateWritePlan()
        => new(
            PrimaryTableName: "SIRD_REGULAR_ADJUNCT_TEACHER_RATIO",
            DetailTableName: "SIRD_REGULAR_COURSE_TEACHING_ALLOCATION",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            RatioRows:
            [
                new TeacherTeachingRatioWritePlanRatioRow(
                    RptSeq: 0,
                    SerialNumber: 1,
                    Id: "113-S20-1043-2",
                    DataSource: "MOE",
                    PeriodKey: "PERIOD-113-2",
                    UniversityKey: "UNI-1043",
                    FullTimeTeacherTeachingRatio: 85.18m,
                    PartTimeTeacherTeachingRatio: 14.82m,
                    Active: "N",
                    TransactionUser: "Robot",
                    TransactionUserSerialKey: 1),
            ],
            AllocationRows:
            [
                new TeacherTeachingRatioWritePlanAllocationRow(
                    RptSeq: 0,
                    SerialNumber: 1,
                    TeacherCourseId: "113-S20-1043-2-1",
                    TeacherType: "Full",
                    CourseType: "Required",
                    Allocation: 481,
                    Active: "N",
                    TransactionUser: "Robot",
                    TransactionUserSerialKey: 1),
                new TeacherTeachingRatioWritePlanAllocationRow(
                    RptSeq: 1,
                    SerialNumber: 1,
                    TeacherCourseId: "113-S20-1043-2-2",
                    TeacherType: "Part",
                    CourseType: "Elective",
                    Allocation: 63,
                    Active: "N",
                    TransactionUser: "Robot",
                    TransactionUserSerialKey: 1),
            ]);

    private sealed class RecordingDbContextFactory(RecordingDbContext context) : IAccountingDbContextFactory
    {
        public IAccountingDbContext Create() => context;
    }

    private sealed class RecordingDbContext : IAccountingDbContext
    {
        private int _bulkInsertCalls;

        private readonly TeacherTeachingRatioGuardTests.Fixture _metadata = new();

        public IDbConnection Connection => _metadata.Context.Connection;

        public IDbTransaction Transaction => _metadata.Context.Transaction;

        public List<DataTable> BulkTables { get; } = [];

        public int? ThrowOnBulkInsertCall { get; init; }

        public bool Committed { get; private set; }

        public bool Disposed { get; private set; }

        public void BulkInsert(DataTable table)
        {
            _bulkInsertCalls++;
            if (ThrowOnBulkInsertCall == _bulkInsertCalls)
            {
                throw new InvalidOperationException("Simulated bulk insert failure.");
            }

            BulkTables.Add(table);
        }

        public void Commit()
        {
            Committed = true;
        }

        public void Dispose()
        {
            Disposed = true;
        }
    }
}
