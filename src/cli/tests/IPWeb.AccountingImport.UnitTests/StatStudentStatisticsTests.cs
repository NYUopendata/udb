using System.Data;
using System.Reflection;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatStudentStatisticsTests
{
    [Fact]
    public void Header_map_accepts_stat_p3_raw_aliases_with_unicode_separator()
    {
        var headers = new[]
        {
            "學年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "系所名稱",
            "日間∕進修別",
            "等級別",
            "計",
            "男",
            "女",
            "學校代號",
            "科系代號",
        };

        var map = StatStudentStatisticsHeaderMapBuilder.Build(headers, out var sliceMode);

        Assert.Equal(StatStudentStatisticsSliceMode.Normal, sliceMode);
        Assert.Equal(0, map[StatStudentStatisticsField.Year]);
        Assert.Equal(4, map[StatStudentStatisticsField.DepartmentName]);
        Assert.Equal(5, map[StatStudentStatisticsField.Dns]);
        Assert.Equal(10, map[StatStudentStatisticsField.UniversityId]);
        Assert.Equal(11, map[StatStudentStatisticsField.DepartmentId]);
    }

    [Fact]
    public void Header_map_accepts_graduate_aliases_and_selects_graduate_mode()
    {
        var headers = new[]
        {
            "學年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "系所名稱",
            "日間∕進修別",
            "等級別",
            "總畢業生計",
            "總畢業生男",
            "總畢業生女",
            "畢業生取得輔系資格人數計",
            "畢業生取得輔系資格人數男",
            "畢業生取得輔系資格人數女",
            "畢業生取得雙主修資格人數計",
            "畢業生取得雙主修資格人數男",
            "畢業生取得雙主修資格人數女",
            "學校代號",
            "科系代號",
        };

        var map = StatStudentStatisticsHeaderMapBuilder.Build(headers, out var sliceMode);

        Assert.Equal(StatStudentStatisticsSliceMode.Graduate, sliceMode);
        Assert.Equal(7, map[StatStudentStatisticsField.GraduateTotal]);
        Assert.Equal(8, map[StatStudentStatisticsField.GraduateMale]);
        Assert.Equal(9, map[StatStudentStatisticsField.GraduateFemale]);
        Assert.Equal(13, map[StatStudentStatisticsField.DoubleMajorGraduateTotal]);
        Assert.Equal(16, map[StatStudentStatisticsField.UniversityId]);
        Assert.Equal(17, map[StatStudentStatisticsField.DepartmentId]);
    }

    [Fact]
    public void Shape_defaults_stat_slice_values_and_expands_gender_rows()
    {
        var source = new StatStudentStatisticsSourceWorkbook(
            "TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx",
            "學1-1",
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校名稱",
                "系所名稱",
                "日間∕進修別",
                "等級別",
                "計",
                "男",
                "女",
                "學校代號",
                "科系代號",
            ],
            [
                new StatStudentStatisticsWorksheetRow(4, ["114", "公立", "一般", "國立政治大學", "教育學系", "D", "B", "216", "58", "158", "0001", "01111001"]),
            ],
            "stat_p3_student_count_header_block");
        var validated = new StatStudentStatisticsValidateStage().Execute(source);
        var business = new StatStudentStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubPeriodResolver()).Execute(validated);

        Assert.Single(business.Rows);
        var batch = new StatStudentStatisticsShapeTargetStage().Execute(business);

        Assert.Equal(2, batch.Rows.Count);
        Assert.All(batch.Rows, row =>
        {
            Assert.Equal("STAT", row.DataSource);
            Assert.Equal("Normal", row.Status);
            Assert.Equal("PERIOD-114-1", row.PeriodKey);
            Assert.Equal("UNI-0001", row.UniversityKey);
            Assert.Equal("D", row.Dns);
            Assert.Equal("B", row.Level);
            Assert.Equal(0, row.Grade);
            Assert.Equal("-", row.CountyId);
        });
        Assert.Equal("Male", batch.Rows[0].Gender);
        Assert.Equal(58, batch.Rows[0].Count);
        Assert.Equal("Female", batch.Rows[1].Gender);
        Assert.Equal(158, batch.Rows[1].Count);
    }

    [Fact]
    public void Shape_expands_ruled_graduate_sheet_with_rules_semester_2()
    {
        var source = new StatStudentStatisticsSourceWorkbook(
            "TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx",
            "學2-1",
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校名稱",
                "系所名稱",
                "日間∕進修別",
                "等級別",
                "畢業生數-小計",
                "畢業生數-男",
                "畢業生數-女",
                "畢業生取得輔系資格人數-小計",
                "畢業生取得輔系資格人數-男",
                "畢業生取得輔系資格人數-女",
                "畢業生取得雙主修資格人數-小計",
                "畢業生取得雙主修資格人數-男",
                "畢業生取得雙主修資格人數-女",
                "學校代號",
                "科系代號",
            ],
            [
                new StatStudentStatisticsWorksheetRow(5, ["114", "公立", "一般", "國立政治大學", "教育學系", "D", "B", "108", "48", "60", "12", "5", "7", "8", "3", "5", "0001", "01111001"]),
            ],
            "importexcel_flat_headers");
        var validated = new StatStudentStatisticsValidateStage().Execute(source);
        var business = new StatStudentStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubPeriodResolver()).Execute(validated);

        Assert.Single(business.Rows);
        var batch = new StatStudentStatisticsShapeTargetStage().Execute(business);

        Assert.Equal(6, batch.Rows.Count);
        Assert.All(batch.Rows, row =>
        {
            Assert.Equal("STAT", row.DataSource);
            Assert.Equal("PERIOD-114-2", row.PeriodKey);
            Assert.Equal("UNI-0001", row.UniversityKey);
            Assert.Equal("D", row.Dns);
            Assert.Equal("B", row.Level);
            Assert.Equal(0, row.Grade);
            Assert.Equal("-", row.CountyId);
        });
        Assert.Collection(
            batch.Rows,
            row =>
            {
                Assert.Equal("Graduate", row.Status);
                Assert.Equal("Male", row.Gender);
                Assert.Equal(48, row.Count);
            },
            row =>
            {
                Assert.Equal("Graduate", row.Status);
                Assert.Equal("Female", row.Gender);
                Assert.Equal(60, row.Count);
            },
            row =>
            {
                Assert.Equal("MinorGraduate", row.Status);
                Assert.Equal("Male", row.Gender);
                Assert.Equal(5, row.Count);
            },
            row =>
            {
                Assert.Equal("MinorGraduate", row.Status);
                Assert.Equal("Female", row.Gender);
                Assert.Equal(7, row.Count);
            },
            row =>
            {
                Assert.Equal("DoubleMajorGraduate", row.Status);
                Assert.Equal("Male", row.Gender);
                Assert.Equal(3, row.Count);
            },
            row =>
            {
                Assert.Equal("DoubleMajorGraduate", row.Status);
                Assert.Equal("Female", row.Gender);
                Assert.Equal(5, row.Count);
            });
    }

    [Fact]
    public void Apply_business_rules_skips_seven_year_integrated_graduate_rows()
    {
        var source = new StatStudentStatisticsSourceWorkbook(
            "source.xlsx",
            "學2-1",
            [
                "學年度",
                "系所名稱",
                "日間∕進修別",
                "等級別",
                "畢業生數-男",
                "畢業生數-女",
                "畢業生取得輔系資格人數-男",
                "畢業生取得輔系資格人數-女",
                "畢業生取得雙主修資格人數-男",
                "畢業生取得雙主修資格人數-女",
                "學校代號",
                "科系代號",
            ],
            [
                new StatStudentStatisticsWorksheetRow(5, ["114", "教育學系", "D", "7", "48", "60", "5", "7", "3", "5", "0001", "01111001"]),
            ],
            "importexcel_flat_headers");
        var validated = new StatStudentStatisticsValidateStage().Execute(source);

        var business = new StatStudentStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubPeriodResolver()).Execute(validated);

        Assert.Empty(business.Rows);
    }

    [Fact]
    public void Apply_business_rules_rejects_graduate_rows_when_total_does_not_match_gender_sum()
    {
        var source = new StatStudentStatisticsSourceWorkbook(
            "source.xlsx",
            "學2-1",
            [
                "學年度",
                "系所名稱",
                "日間∕進修別",
                "等級別",
                "畢業生數-小計",
                "畢業生數-男",
                "畢業生數-女",
                "畢業生取得輔系資格人數-男",
                "畢業生取得輔系資格人數-女",
                "畢業生取得雙主修資格人數-男",
                "畢業生取得雙主修資格人數-女",
                "學校代號",
                "科系代號",
            ],
            [
                new StatStudentStatisticsWorksheetRow(5, ["114", "教育學系", "D", "B", "109", "48", "60", "5", "7", "3", "5", "0001", "01111001"]),
            ],
            "importexcel_flat_headers");
        var validated = new StatStudentStatisticsValidateStage().Execute(source);

        var ex = Assert.Throws<StatStudentStatisticsImportException>(() => new StatStudentStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubPeriodResolver()).Execute(validated));

        Assert.Equal("TotalMismatch", ex.Issues.Single().Code);
        Assert.Equal(nameof(StatStudentStatisticsField.GraduateTotal), ex.Issues.Single().Field);
    }

    [Fact]
    public void Apply_business_rules_rejects_rows_when_total_does_not_match_gender_sum()
    {
        var source = new StatStudentStatisticsSourceWorkbook(
            "source.xlsx",
            "學1-1",
            ["學年度", "系所名稱", "日間∕進修別", "等級別", "計", "男", "女", "學校代號", "科系代號"],
            [
                new StatStudentStatisticsWorksheetRow(4, ["114", "教育學系", "D", "B", "217", "58", "158", "0001", "01111001"]),
            ],
            "stat_p3_student_count_header_block");
        var validated = new StatStudentStatisticsValidateStage().Execute(source);

        var ex = Assert.Throws<StatStudentStatisticsImportException>(() => new StatStudentStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubPeriodResolver()).Execute(validated));
        Assert.Equal("TotalMismatch", ex.Issues.Single().Code);
    }

    [Fact]
    public void Prepare_write_projects_stat_student_statistics_columns_and_legacy_audit_defaults()
    {
        var batch = new StatStudentStatisticsBatch(
        [
            new StatStudentStatisticsRow(
                SourceRowNumber: 4,
                Year: "114",
                Semester: "1",
                DataSource: "STAT",
                UniversityId: "0001",
                UniversityKey: "UNI-0001",
                PeriodKey: "PERIOD-114-1",
                DepartmentId: "01111001",
                DepartmentName: "教育學系",
                Level: "B",
                Dns: "D",
                Status: "Normal",
                Grade: 0,
                Gender: "Male",
                CountyId: "-",
                Count: 58,
                Class: null),
        ], "Legacy");

        var plan = new StatStudentStatisticsPrepareWriteStage().Execute(new StatStudentStatisticsPrepareWriteInput(batch, true));

        Assert.Equal("STAT_STUDENT_STATISTICS", plan.TableName);
        Assert.Single(plan.Rows);
        Assert.Equal(0, plan.Rows[0].RptSeq);
        Assert.Equal("DRYRUN-STAT-STUDENT-000001", plan.Rows[0].TemporaryStatStudentKey);
        Assert.Equal("Y", plan.Rows[0].HaveData);
        Assert.Equal("N", plan.Rows[0].Active);
        Assert.Equal("Robot", plan.Rows[0].TransactionUserKey);
    }

    [Theory]
    [InlineData("STATUS")]
    [InlineData("COUNT")]
    public void Persistence_model_nullability_matches_production_nullable_columns(string name)
    {
        var table = StatStudentStatisticsDataTable.Create([]);
        Assert.True(table.Columns[name]!.AllowDBNull);
        var property = typeof(StatStudentStatisticsDataModel).GetProperty(name)!;
        Assert.Equal(NullabilityState.Nullable, new NullabilityInfoContext().Create(property).ReadState);
    }

    [Fact]
    public void Stat_student_statistics_data_model_member_names_match_table_columns()
    {
        var parameters = typeof(StatStudentStatisticsDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "STAT_STUDENT_KEY",
            "STAT_STUDENT_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "DEPARTMENT_ID",
            "DEPARTMENT_NAME",
            "LEVEL",
            "DNS",
            "STATUS",
            "GRADE",
            "GENDER",
            "COUNTY_ID",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "CLASS",
        ], parameters);
    }

    [Fact]
    public void Nullable_persistence_values_materialize_as_DBNull_without_changing_columns()
    {
        var model = new StatStudentStatisticsDataModel(
            0, "000000000001", 1, "PERIOD-114-1", "STAT", "UNI-0001", "01111001", "教育學系",
            "B", "D", null, 0, "Male", "-", null, "Y", "N", "2026/10/01 12:00:00", "Robot", 1, null);
        var row = StatStudentStatisticsDataTable.Create([model]).Rows[0];
        Assert.Equal(DBNull.Value, row["STATUS"]);
        Assert.Equal(DBNull.Value, row["COUNT"]);
        Assert.Equal(DBNull.Value, row["CLASS"]);
    }

    [Fact]
    public void Stat_student_statistics_data_table_uses_target_table_column_shape()
    {
        var table = StatStudentStatisticsDataTable.Create(
        [
            new StatStudentStatisticsDataModel(
                RPT_SEQ: 0,
                STAT_STUDENT_KEY: "000000000001",
                STAT_STUDENT_SERIAL_KEY: 1,
                RPT_MST_KEY: "PERIOD-114-1",
                DATA_SOURCE: "STAT",
                UNIVERSITY_KEY: "UNI-0001",
                DEPARTMENT_ID: "01111001",
                DEPARTMENT_NAME: "教育學系",
                LEVEL: "B",
                DNS: "D",
                STATUS: "Normal",
                GRADE: 0,
                GENDER: "Male",
                COUNTY_ID: "-",
                COUNT: 58,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/05/22 12:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1,
                CLASS: null),
        ]);

        Assert.Equal("dbo.STAT_STUDENT_STATISTICS", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "STAT_STUDENT_KEY",
            "STAT_STUDENT_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "DEPARTMENT_ID",
            "DEPARTMENT_NAME",
            "LEVEL",
            "DNS",
            "STATUS",
            "GRADE",
            "GENDER",
            "COUNTY_ID",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "CLASS",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.False(table.Columns["STAT_STUDENT_KEY"]!.AllowDBNull);
        Assert.Equal(12, table.Columns["STAT_STUDENT_KEY"]!.MaxLength);
        Assert.True(table.Columns["CLASS"]!.AllowDBNull);
        Assert.Equal(DBNull.Value, table.Rows[0]["CLASS"]);
    }

    [Fact]
    public void Json_persistence_writes_stat_student_statistics_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"stat-student-statistics-artifact-{Guid.NewGuid():N}.json");
        var persistence = new JsonStatStudentStatisticsPersistence();
        var plan = CreateWritePlan();
        var request = new StatStudentStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學1-1",
            DryRun: true,
            OutputFormat: "json",
            Target: StatStudentStatisticsPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.student.stat-student-statistics.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("STAT_STUDENT_STATISTICS", root.GetProperty("writePlan").GetProperty("tableName").GetString());
            Assert.Equal("DRYRUN-STAT-STUDENT-000001", root.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("temporaryStatStudentKey").GetString());
        }
        finally
        {
            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }
        }
    }

    [Theory]
    [InlineData("000000000000", typeof(InvalidOperationException))]
    [InlineData("000080000000", typeof(OverflowException))]
    [InlineData("000080000001", typeof(OverflowException))]
    public void Invalid_allocated_RptSeq_is_rejected_before_bulk_and_commit(string key, Type errorType)
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatStudentStatisticsPersistence(
            new RecordingDbContextFactory(context), new FixedSysSequenceService(key));
        var error = Record.Exception(() => persistence.Commit(CreateWritePlan(),
            new("input.xlsx", "學1-1", false, "json", StatStudentStatisticsPersistenceTarget.Mssql)));
        Assert.NotNull(error);
        Assert.Equal(errorType, error.GetType());
        Assert.Empty(context.BulkTables);
        Assert.False(context.Committed);
    }

    [Fact]
    public void Highest_valid_allocated_key_is_preserved_without_integer_wrap()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatStudentStatisticsPersistence(
            new RecordingDbContextFactory(context), new FixedSysSequenceService("00007FFFFFFF"));
        persistence.Commit(CreateWritePlan(), new("input.xlsx", "學1-1", false, "json", StatStudentStatisticsPersistenceTarget.Mssql));
        Assert.Equal(int.MaxValue - 1, Assert.Single(context.BulkTables).Rows[0]["RPT_SEQ"]);
    }

    [Fact]
    public void Sql_persistence_uses_allocated_sequence_for_RptSeq_across_batches()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatStudentStatisticsPersistence(
            new RecordingDbContextFactory(context), new StubSysSequenceService(100));
        persistence.Commit(CreateWritePlan(), new("input.xlsx", "學1-1", false, "json", StatStudentStatisticsPersistenceTarget.Mssql));
        var row = Assert.Single(context.BulkTables).Rows[0];
        Assert.Equal(100, row["RPT_SEQ"]);
        Assert.Equal("000000000065", row["STAT_STUDENT_KEY"]);
    }

    [Fact]
    public void Sql_persistence_allocates_stat_student_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatStudentStatisticsPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 5, 22, 12, 0, 0));
        var request = new StatStudentStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學1-1",
            DryRun: false,
            OutputFormat: "json",
            Target: StatStudentStatisticsPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Single(context.BulkTables);
        Assert.Equal("dbo.STAT_STUDENT_STATISTICS", context.BulkTables[0].TableName);
        Assert.Equal("000000000001", context.BulkTables[0].Rows[0]["STAT_STUDENT_KEY"]);
        Assert.Equal("2026/05/22 12:00:00", context.BulkTables[0].Rows[0]["TRX_DATE"]);
    }

    private static StatStudentStatisticsWritePlan CreateWritePlan()
        => new(
            TableName: "STAT_STUDENT_STATISTICS",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            Rows:
            [
                new StatStudentStatisticsWritePlanRow(
                    RptSeq: 0,
                    TemporaryStatStudentKey: "DRYRUN-STAT-STUDENT-000001",
                    StatStudentSerialKey: 1,
                    RptMstKey: "PERIOD-114-1",
                    DataSource: "STAT",
                    UniversityKey: "UNI-0001",
                    DepartmentId: "01111001",
                    DepartmentName: "教育學系",
                    Level: "B",
                    Dns: "D",
                    Status: "Normal",
                    Grade: 0,
                    Gender: "Male",
                    CountyId: "-",
                    Count: 58,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1,
                    Class: null),
            ]);

    private sealed class StubUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => $"UNI-{universityId}";
    }

    private sealed class StubPeriodResolver : IStatStudentStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber) => $"PERIOD-{year}-{semester}";
    }

    private sealed class FixedSysSequenceService(string key) : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
            => Enumerable.Repeat(key, count).ToArray();
    }

    private sealed class StubSysSequenceService(int start = 0) : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
            => Enumerable.Range(start + 1, count).Select(LegacySysSequenceKey.Format).ToArray();
    }

    private sealed class RecordingDbContextFactory(RecordingDbContext context) : IAccountingDbContextFactory
    {
        public IAccountingDbContext Create() => context;
    }

    private sealed class RecordingDbContext : IAccountingDbContext
    {
        public IDbConnection Connection => throw new NotSupportedException();

        public IDbTransaction Transaction => throw new NotSupportedException();

        public List<DataTable> BulkTables { get; } = [];

        public bool Committed { get; private set; }

        public void BulkInsert(DataTable table) => BulkTables.Add(table);

        public void Commit() => Committed = true;

        public void Dispose()
        {
        }
    }
}
