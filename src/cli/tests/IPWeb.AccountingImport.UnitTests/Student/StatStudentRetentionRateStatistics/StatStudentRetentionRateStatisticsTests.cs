using System.Data;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatStudentRetentionRateStatisticsTests
{
    /// <summary>
    /// 測試目標：學16 normalized flat headers 應可對應就學穩定率與年級人數欄位別名。
    /// </summary>
    [Fact]
    public void Header_map_accepts_student_retention_rate_headers()
    {
        string[] headers =
        [
            "學年度",
            "學校代碼",
            "學校名稱",
            "前一學年度就學穩定率學士班(日間)",
            "前一學年度就學穩定率學士班(進修)",
            "前一學年度就學穩定率二專(日間)",
            "前一學年度就學穩定率二專(進修)",
            "前一學年度就學穩定率五專(含7)",
            "前一學年度1年級學生人數學士班(日間)",
            "前一學年度1年級學生人數學士班(進修)",
            "前一學年度1年級學生人數二專(日間)",
            "前一學年度1年級學生人數二專(進修)",
            "前一學年度1年級學生人數五專(含7)",
            "當學年度2年級學生人數學士班(日間)",
            "當學年度2年級學生人數學士班(進修)",
            "當學年度2年級學生人數二專(日間)",
            "當學年度2年級學生人數二專(進修)",
            "當學年度2年級學生人數五專(含7)",
        ];

        var map = StatStudentRetentionRateStatisticsHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[StatStudentRetentionRateStatisticsField.Year]);
        Assert.Equal(1, map[StatStudentRetentionRateStatisticsField.UniversityId]);
        Assert.Equal(3, map[StatStudentRetentionRateStatisticsField.RetentionRateBachelorDay]);
        Assert.Equal(10, map[StatStudentRetentionRateStatisticsField.ExFreshmanAssociateDay]);
        Assert.Equal(17, map[StatStudentRetentionRateStatisticsField.CurrentSophomoreFiveYear]);
    }

    /// <summary>
    /// 測試目標：fraction-scale retention rate 需還原成 legacy 百分比並採 AwayFromZero 二位小數。
    /// </summary>
    [Fact]
    public void Value_parser_scales_fractional_retention_rate_to_legacy_percent_rounding()
    {
        var source = new StatStudentRetentionRateStatisticsSourceWorkbook("input.xlsx", "學16.學士班以下就學穩定率", CreateHeaders(),
            [new(2, ["114", "1R04", "學校", "0.87555", "", "", "", "", "16", "", "", "", "", "14", "", "", "", ""])],
            "importexcel_flat_headers");
        var rules = new StatStudentRetentionRateStatisticsApplyBusinessRulesStage(new StubUniversityResolver(), new StubPeriodResolver())
            .Execute(new StatStudentRetentionRateStatisticsValidateStage().Execute(source));
        var value = Assert.Single(rules.Rows).Systems.Single(s => s.Kind == StatStudentRetentionSystemKind.BachelorDay).RetentionPercent;

        Assert.Equal(87.56m, value);
    }

    /// <summary>
    /// 測試目標：ShapeTarget 僅展開有 retention rate 的系統列，並保留英數學校代碼。
    /// </summary>
    [Fact]
    public void Shape_expands_all_five_systems_with_blank_as_zero_and_preserves_alphanumeric_university_id()
    {
        var source = new StatStudentRetentionRateStatisticsSourceWorkbook(
            "統計處學生類學16.normalized.xlsx",
            "學16.學士班以下就學穩定率",
            CreateHeaders(),
            [
                new StatStudentRetentionRateStatisticsWorksheetRow(
                    2,
                    [
                        "114",
                        "1R04",
                        "一貫道天皇學院",
                        "0.87555",
                        "",
                        "63.454",
                        "",
                        "",
                        "16",
                        "",
                        "8",
                        "",
                        "",
                        "14",
                        "",
                        "5",
                        "",
                        "",
                    ]),
            ],
            "importexcel_flat_headers");
        var validated = new StatStudentRetentionRateStatisticsValidateStage().Execute(source);
        var business = new StatStudentRetentionRateStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubPeriodResolver()).Execute(validated);

        Assert.Single(business.Rows);
        var target = new StatStudentRetentionRateStatisticsShapeTargetStage().Execute(business);
        // Legacy parity: all five systems per school; blank systems are stored as zero rows.
        Assert.Equal(new[] { "4R", "4T", "2R", "2T", "5" }, target.Rows.Select(r => r.SystemId));
        Assert.All(new[] { target.Rows[1], target.Rows[3], target.Rows[4] }, r => Assert.Equal((0, 0, 0m), (r.ExFreshman, r.CurrentSophomore, r.ExRetentionRate)));

        var first = target.Rows[0];
        Assert.Equal("STUDB", first.DataSource);
        Assert.Equal("1R04", first.UniversityId);
        Assert.Equal("UNI-1R04", first.UniversityKey);
        Assert.Equal("PERIOD-114-1", first.PeriodKey);
        Assert.Equal("D", first.Dns);
        Assert.Equal("B", first.Level);
        Assert.Equal("4R", first.SystemId);
        Assert.Equal(16, first.ExFreshman);
        Assert.Equal(14, first.CurrentSophomore);
        Assert.Equal(87.56m, first.ExRetentionRate);

        var second = target.Rows[2];
        Assert.Equal("D", second.Dns);
        Assert.Equal("2", second.Level);
        Assert.Equal("2R", second.SystemId);
        Assert.Equal(8, second.ExFreshman);
        Assert.Equal(5, second.CurrentSophomore);
        Assert.Equal(63.45m, second.ExRetentionRate);
    }

    /// <summary>
    /// 測試目標：PrepareWrite 應投影學16 target 欄位與 legacy audit defaults。
    /// </summary>
    [Fact]
    public void Prepare_write_projects_retention_columns_and_defaults()
    {
        var batch = new StatStudentRetentionRateStatisticsBatch(
        [
            new StatStudentRetentionRateStatisticsRow(
                SourceRowNumber: 2,
                Year: "114",
                Semester: "1",
                DataSource: "STUDB",
                UniversityId: "1R04",
                UniversityKey: "UNI-1R04",
                PeriodKey: "PERIOD-114-1",
                Dns: "D",
                Level: "B",
                SystemId: "4R",
                ExFreshman: 16,
                CurrentSophomore: 14,
                ExRetentionRate: 87.56m),
        ], "Legacy");

        var plan = new StatStudentRetentionRateStatisticsPrepareWriteStage()
            .Execute(new StatStudentRetentionRateStatisticsPrepareWriteInput(batch, true));

        Assert.Equal("STAT_STUDENT_RETENTION_RATE_STATISTICS", plan.TableName);
        Assert.Single(plan.Rows);
        Assert.Equal(0, plan.Rows[0].RptSeq);
        Assert.Equal("DRYRUN-STAT-STUDENT-RETENTION-000001", plan.Rows[0].TemporaryStudentRetentionRateKey);
        Assert.Equal(1, plan.Rows[0].StudentRetentionRateSerialKey);
        Assert.Equal("STUDB", plan.Rows[0].DataSource);
        Assert.Equal("4R", plan.Rows[0].SystemId);
        Assert.Equal("Y", plan.Rows[0].HaveData);
        Assert.Equal("N", plan.Rows[0].Active);
        Assert.Equal("Robot", plan.Rows[0].TransactionUserKey);
        Assert.Equal(87.56m, plan.Rows[0].ExRetentionRate);
    }

    /// <summary>
    /// 測試目標：Persistence data model constructor 參數名稱需對齊 target table 欄位。
    /// </summary>
    [Fact]
    public void Data_model_member_names_match_target_columns()
    {
        var parameters = typeof(StatStudentRetentionRateStatisticsDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "STUDENT_RETENTION_RATE_KEY",
            "STUDENT_RETENTION_RATE_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "DNS",
            "LEVEL",
            "SYSTEM_ID",
            "EX_FRESHMAN",
            "CURRENT_SOPHOMORE",
            "EX_RETENTION_RATE",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    /// <summary>
    /// 測試目標：DataTable schema 應符合學16 target DDL。
    /// </summary>
    [Fact]
    public void Data_table_uses_target_table_column_shape()
    {
        var table = StatStudentRetentionRateStatisticsDataTable.Create(
        [
            new StatStudentRetentionRateStatisticsDataModel(
                RPT_SEQ: 0,
                STUDENT_RETENTION_RATE_KEY: "000000000001",
                STUDENT_RETENTION_RATE_SERIAL_KEY: 1,
                RPT_MST_KEY: "PERIOD-114-1",
                DATA_SOURCE: "STUDB",
                UNIVERSITY_KEY: "UNI-1R04",
                DNS: "D",
                LEVEL: "B",
                SYSTEM_ID: "4R",
                EX_FRESHMAN: 16,
                CURRENT_SOPHOMORE: 14,
                EX_RETENTION_RATE: 87.56m,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/06/05 12:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1),
        ]);

        Assert.Equal("dbo.STAT_STUDENT_RETENTION_RATE_STATISTICS", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "STUDENT_RETENTION_RATE_KEY",
            "STUDENT_RETENTION_RATE_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "DNS",
            "LEVEL",
            "SYSTEM_ID",
            "EX_FRESHMAN",
            "CURRENT_SOPHOMORE",
            "EX_RETENTION_RATE",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.False(table.Columns["SYSTEM_ID"]!.AllowDBNull);
        Assert.Equal(12, table.Columns["SYSTEM_ID"]!.MaxLength);
        Assert.False(table.Columns["TRX_DATE"]!.AllowDBNull);
        Assert.Equal("4R", table.Rows[0]["SYSTEM_ID"]);
        Assert.Equal(87.56m, table.Rows[0]["EX_RETENTION_RATE"]);
    }

    /// <summary>
    /// 測試目標：JSON persistence 應輸出 artifact 而不產生資料庫 side effects。
    /// </summary>
    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"stat-student-retention-rate-{Guid.NewGuid():N}.json");
        var persistence = new JsonStatStudentRetentionRateStatisticsPersistence();
        var plan = CreateWritePlan();
        var request = new StatStudentRetentionRateStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學16.學士班以下就學穩定率",
            DryRun: true,
            OutputFormat: "json",
            Target: StatStudentRetentionRateStatisticsPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.student.stat-student-retention-rate-statistics.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("STAT_STUDENT_RETENTION_RATE_STATISTICS", root.GetProperty("writePlan").GetProperty("tableName").GetString());
            Assert.Equal("DRYRUN-STAT-STUDENT-RETENTION-000001", root.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("temporaryStudentRetentionRateKey").GetString());
        }
        finally
        {
            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }
        }
    }

    /// <summary>
    /// 測試目標：MSSQL persistence 應配置 `SEQ_RPT` keys、bulk insert 並提交交易。
    /// </summary>
    [Fact]
    public void Sql_persistence_allocates_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatStudentRetentionRateStatisticsPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 6, 5, 12, 0, 0));
        var request = new StatStudentRetentionRateStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學16.學士班以下就學穩定率",
            DryRun: false,
            OutputFormat: "json",
            Target: StatStudentRetentionRateStatisticsPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Single(context.BulkTables);
        Assert.Equal("dbo.STAT_STUDENT_RETENTION_RATE_STATISTICS", context.BulkTables[0].TableName);
        Assert.Equal("000000000001", context.BulkTables[0].Rows[0]["STUDENT_RETENTION_RATE_KEY"]);
        Assert.Equal("2026/06/05 12:00:00", context.BulkTables[0].Rows[0]["TRX_DATE"]);
    }

    [Theory]
    [InlineData("000000000000", typeof(InvalidOperationException))]
    [InlineData("000080000000", typeof(OverflowException))]
    [InlineData("000080000001", typeof(OverflowException))]
    public void Invalid_allocated_RptSeq_is_rejected_before_bulk_and_commit(string key, Type errorType)
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatStudentRetentionRateStatisticsPersistence(
            new RecordingDbContextFactory(context), new FixedSysSequenceService(key));
        var error = Record.Exception(() => persistence.Commit(CreateWritePlan(),
            new("input.xlsx", "學16.學士班以下就學穩定率", false, "json", StatStudentRetentionRateStatisticsPersistenceTarget.Mssql)));
        Assert.NotNull(error);
        Assert.Equal(errorType, error.GetType());
        Assert.Empty(context.BulkTables);
        Assert.False(context.Committed);
    }

    [Fact]
    public void Highest_valid_allocated_key_is_preserved_without_integer_wrap()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatStudentRetentionRateStatisticsPersistence(
            new RecordingDbContextFactory(context), new FixedSysSequenceService("00007FFFFFFF"));
        persistence.Commit(CreateWritePlan(), new("input.xlsx", "學16.學士班以下就學穩定率", false, "json", StatStudentRetentionRateStatisticsPersistenceTarget.Mssql));
        Assert.Equal(int.MaxValue - 1, Assert.Single(context.BulkTables).Rows[0]["RPT_SEQ"]);
    }

    [Fact]
    public void Sql_persistence_uses_allocated_sequence_for_RptSeq_across_batches()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatStudentRetentionRateStatisticsPersistence(
            new RecordingDbContextFactory(context), new StubSysSequenceService(100));
        persistence.Commit(CreateWritePlan(), new("input.xlsx", "學16.學士班以下就學穩定率", false, "json", StatStudentRetentionRateStatisticsPersistenceTarget.Mssql));
        var row = Assert.Single(context.BulkTables).Rows[0];
        Assert.Equal(100, row["RPT_SEQ"]);
        Assert.Equal("000000000065", row["STUDENT_RETENTION_RATE_KEY"]);
    }

    private static IReadOnlyList<string> CreateHeaders()
        =>
        [
            "學年度",
            "學校代碼",
            "學校名稱",
            "前一學年度就學穩定率學士班(日間)",
            "前一學年度就學穩定率學士班(進修)",
            "前一學年度就學穩定率二專(日間)",
            "前一學年度就學穩定率二專(進修)",
            "前一學年度就學穩定率五專(含7)",
            "前一學年度1年級學生人數學士班(日間)",
            "前一學年度1年級學生人數學士班(進修)",
            "前一學年度1年級學生人數二專(日間)",
            "前一學年度1年級學生人數二專(進修)",
            "前一學年度1年級學生人數五專(含7)",
            "當學年度2年級學生人數學士班(日間)",
            "當學年度2年級學生人數學士班(進修)",
            "當學年度2年級學生人數二專(日間)",
            "當學年度2年級學生人數二專(進修)",
            "當學年度2年級學生人數五專(含7)",
        ];

    private static StatStudentRetentionRateStatisticsWritePlan CreateWritePlan()
        => new(
            TableName: "STAT_STUDENT_RETENTION_RATE_STATISTICS",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            Rows:
            [
                new StatStudentRetentionRateStatisticsWritePlanRow(
                    RptSeq: 0,
                    TemporaryStudentRetentionRateKey: "DRYRUN-STAT-STUDENT-RETENTION-000001",
                    StudentRetentionRateSerialKey: 1,
                    RptMstKey: "PERIOD-114-1",
                    DataSource: "STUDB",
                    UniversityKey: "UNI-1R04",
                    Dns: "D",
                    Level: "B",
                    SystemId: "4R",
                    ExFreshman: 16,
                    CurrentSophomore: 14,
                    ExRetentionRate: 87.56m,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);

    private sealed class StubUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => $"UNI-{universityId}";
    }

    private sealed class StubPeriodResolver : IStatStudentRetentionRateStatisticsPeriodKeyResolver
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
