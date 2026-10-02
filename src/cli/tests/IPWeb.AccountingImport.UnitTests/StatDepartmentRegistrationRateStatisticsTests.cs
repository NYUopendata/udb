using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatDepartmentRegistrationRateStatisticsTests
{
    /// <summary>
    /// 測試目標：raw `學12-1` headers 應可對應 legacy 欄位別名與換行百分比欄。
    /// </summary>
    [Fact]
    public void Header_map_accepts_registration_rate_raw_aliases()
    {
        string[] headers =
        [
            "學年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "日間/進修",
            "學制",
            "系所名稱",
            "新生註冊率\n(含境外生)",
            "系所招生特色說明",
            "招生特色說明資訊網",
            "備註",
            "學校代號",
            "科系代號",
            "核定總量招生名額",
            "新生保留入學資格人數",
            "實際註冊人數",
            "是否公布註冊率(1:公布2:不公布)",
            "境外新生實際註冊人數",
            "核定擴充新生招生名額",
        ];

        var map = StatDepartmentRegistrationRateStatisticsHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[StatDepartmentRegistrationRateStatisticsField.Year]);
        Assert.Equal(4, map[StatDepartmentRegistrationRateStatisticsField.Dns]);
        Assert.Equal(5, map[StatDepartmentRegistrationRateStatisticsField.Level]);
        Assert.Equal(6, map[StatDepartmentRegistrationRateStatisticsField.DepartmentName]);
        Assert.Equal(7, map[StatDepartmentRegistrationRateStatisticsField.RegisterPercent]);
        Assert.Equal(11, map[StatDepartmentRegistrationRateStatisticsField.UniversityId]);
        Assert.Equal(12, map[StatDepartmentRegistrationRateStatisticsField.DepartmentId]);
        Assert.Equal(16, map[StatDepartmentRegistrationRateStatisticsField.Published]);
        Assert.Equal(17, map[StatDepartmentRegistrationRateStatisticsField.ForeignRegisterCount]);
    }

    /// <summary>
    /// 測試目標：公布列會保留並套用 legacy 百分比 rounding / FEATURES quote escaping；未公布列會在 parse 前跳過。
    /// </summary>
    [Fact]
    public void Apply_business_rules_filters_unpublished_rows_rounds_percent_and_preserves_named_entities()
    {
        var source = new StatDepartmentRegistrationRateStatisticsSourceWorkbook(
            "TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx",
            "學12-1",
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校名稱",
                "日間/進修",
                "學制",
                "系所名稱",
                "新生註冊率(含境外生)",
                "系所招生特色說明",
                "招生特色說明資訊網",
                "備註",
                "學校代號",
                "科系代號",
                "核定總量招生名額",
                "新生保留入學資格人數",
                "實際註冊人數",
                "是否公布註冊率(1:公布2:不公布)",
                "境外新生實際註冊人數",
                "核定擴充新生招生名額",
            ],
            [
                new StatDepartmentRegistrationRateStatisticsWorksheetRow(4, ["114", "公立", "一般大學", "國立政治大學", "D", "B", "教育學系", "83.333333333333", "CFP&reg; O'Brien", "https://example.test/one", "", "0001", "01111001", "24", "0", "20", "1", "1", "0"]),
                new StatDepartmentRegistrationRateStatisticsWorksheetRow(5, ["114", "公立", "一般大學", "國立政治大學", "D", "B", "教育學系", "not-a-number", "skip", "https://example.test/two", "", "0001", "01111001", "0", "0", "0", "2", "", "0"]),
            ],
            "stat_p3_department_registration_rate_header_block");
        var validated = new StatDepartmentRegistrationRateStatisticsValidateStage().Execute(source);
        var business = new StatDepartmentRegistrationRateStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubPeriodResolver()).Execute(validated);

        var row = Assert.Single(business.Rows);
        Assert.Equal("STAT", row.DataSource);
        Assert.Equal("UNI-0001", row.UniversityKey);
        Assert.Equal("PERIOD-114-1", row.PeriodKey);
        Assert.Equal("D", row.Dns);
        Assert.Equal("B", row.Level);
        Assert.Equal("CFP&reg; O''Brien", row.Features);
        Assert.Equal("https://example.test/one", row.Website);
        Assert.Equal(24, row.NewStudentAllowedCount);
        Assert.Equal(20, row.RegisterCount);
        Assert.Equal(1, row.ForeignRegisterCount);
        Assert.Equal(83.33m, row.RegisterPercent);
    }

    /// <summary>
    /// 測試目標：PrepareWrite 應投影出 target table 欄位與 legacy audit defaults。
    /// </summary>
    [Fact]
    public void Prepare_write_projects_department_registration_columns_and_defaults()
    {
        var batch = new StatDepartmentRegistrationRateStatisticsBatch(
        [
            new StatDepartmentRegistrationRateStatisticsRow(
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
                Features: "CFP&reg; O''Brien",
                Website: "https://example.test/one",
                NewStudentAllowedCount: 24,
                KeepQualificationCount: 0,
                RegisterCount: 20,
                RegisterPercent: 83.33m,
                ForeignRegisterCount: 1),
        ], "Legacy");

        var plan = new StatDepartmentRegistrationRateStatisticsPrepareWriteStage()
            .Execute(new StatDepartmentRegistrationRateStatisticsPrepareWriteInput(batch, true));

        Assert.Equal("STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS", plan.TableName);
        Assert.Single(plan.Rows);
        Assert.Equal(0, plan.Rows[0].RptSeq);
        Assert.Equal("DRYRUN-STAT-DEPARTMENT-REGISTRATION-000001", plan.Rows[0].TemporaryDepartmentRegistrationKey);
        Assert.Equal(1, plan.Rows[0].DepartmentRegistrationSerialKey);
        Assert.Equal("Y", plan.Rows[0].HaveData);
        Assert.Equal("N", plan.Rows[0].Active);
        Assert.Equal("Robot", plan.Rows[0].TransactionUserKey);
        Assert.Equal(83.33m, plan.Rows[0].RegisterPercent);
    }

    /// <summary>
    /// 測試目標：Persistence data model constructor 參數名稱需對齊 target table 欄位。
    /// </summary>
    [Fact]
    public void Data_model_member_names_match_table_columns()
    {
        var parameters = typeof(StatDepartmentRegistrationRateStatisticsDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "DEPARTMENT_REGISTRATION_KEY",
            "DEPARTMENT_REGISTRATION_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "DEPARTMENT_ID",
            "DEPARTMENT_NAME",
            "LEVEL",
            "DNS",
            "FEATURES",
            "WEB_SITE",
            "NEW_STUDENT_ALLOWED_COUNT",
            "KEEP_QUALIFICATION_COUNT",
            "REGISTER_COUNT",
            "REGISTER_PERCENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "FOREIGN_REGISTER_COUNT",
        ], parameters);
    }

    /// <summary>
    /// 測試目標：DataTable schema 應符合 target DDL，並保留 nullable FEATURES / WEB_SITE / FOREIGN_REGISTER_COUNT。
    /// </summary>
    [Fact]
    public void Data_table_uses_target_table_column_shape()
    {
        var table = StatDepartmentRegistrationRateStatisticsDataTable.Create(
        [
            new StatDepartmentRegistrationRateStatisticsDataModel(
                RPT_SEQ: 0,
                DEPARTMENT_REGISTRATION_KEY: "000000000001",
                DEPARTMENT_REGISTRATION_SERIAL_KEY: 1,
                RPT_MST_KEY: "PERIOD-114-1",
                DATA_SOURCE: "STAT",
                UNIVERSITY_KEY: "UNI-0001",
                DEPARTMENT_ID: "01111001",
                DEPARTMENT_NAME: "教育學系",
                LEVEL: "B",
                DNS: "D",
                FEATURES: "CFP&reg; O''Brien",
                WEB_SITE: null,
                NEW_STUDENT_ALLOWED_COUNT: 24,
                KEEP_QUALIFICATION_COUNT: 0,
                REGISTER_COUNT: 20,
                REGISTER_PERCENT: 83.33m,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/06/02 12:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1,
                FOREIGN_REGISTER_COUNT: 1),
        ]);

        Assert.Equal("dbo.STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "DEPARTMENT_REGISTRATION_KEY",
            "DEPARTMENT_REGISTRATION_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "DEPARTMENT_ID",
            "DEPARTMENT_NAME",
            "LEVEL",
            "DNS",
            "FEATURES",
            "WEB_SITE",
            "NEW_STUDENT_ALLOWED_COUNT",
            "KEEP_QUALIFICATION_COUNT",
            "REGISTER_COUNT",
            "REGISTER_PERCENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "FOREIGN_REGISTER_COUNT",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.True(table.Columns["FEATURES"]!.AllowDBNull);
        Assert.Equal(800, table.Columns["FEATURES"]!.MaxLength);
        Assert.True(table.Columns["WEB_SITE"]!.AllowDBNull);
        Assert.Equal(800, table.Columns["WEB_SITE"]!.MaxLength);
        Assert.True(table.Columns["FOREIGN_REGISTER_COUNT"]!.AllowDBNull);
        Assert.Equal(DBNull.Value, table.Rows[0]["WEB_SITE"]);
        Assert.Equal(1, table.Rows[0]["FOREIGN_REGISTER_COUNT"]);
    }

    /// <summary>
    /// 測試目標：JSON persistence 應輸出 artifact 而不產生資料庫 side effects。
    /// </summary>
    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"stat-department-registration-rate-{Guid.NewGuid():N}.json");
        var persistence = new JsonStatDepartmentRegistrationRateStatisticsPersistence();
        var plan = CreateWritePlan();
        var request = new StatDepartmentRegistrationRateStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學12-1",
            DryRun: true,
            OutputFormat: "json",
            Target: StatDepartmentRegistrationRateStatisticsPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.student.stat-department-registration-rate-statistics.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS", root.GetProperty("writePlan").GetProperty("tableName").GetString());
            Assert.Equal("DRYRUN-STAT-DEPARTMENT-REGISTRATION-000001", root.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("temporaryDepartmentRegistrationKey").GetString());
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
        var persistence = new SqlStatDepartmentRegistrationRateStatisticsPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 6, 2, 12, 0, 0));
        var request = new StatDepartmentRegistrationRateStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學12-1",
            DryRun: false,
            OutputFormat: "json",
            Target: StatDepartmentRegistrationRateStatisticsPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Single(context.BulkTables);
        Assert.Equal("dbo.STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS", context.BulkTables[0].TableName);
        Assert.Equal("000000000001", context.BulkTables[0].Rows[0]["DEPARTMENT_REGISTRATION_KEY"]);
        Assert.Equal("2026/06/02 12:00:00", context.BulkTables[0].Rows[0]["TRX_DATE"]);
    }

    private static StatDepartmentRegistrationRateStatisticsWritePlan CreateWritePlan()
        => new(
            TableName: "STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            Rows:
            [
                new StatDepartmentRegistrationRateStatisticsWritePlanRow(
                    RptSeq: 0,
                    TemporaryDepartmentRegistrationKey: "DRYRUN-STAT-DEPARTMENT-REGISTRATION-000001",
                    DepartmentRegistrationSerialKey: 1,
                    RptMstKey: "PERIOD-114-1",
                    DataSource: "STAT",
                    UniversityKey: "UNI-0001",
                    DepartmentId: "01111001",
                    DepartmentName: "教育學系",
                    Level: "B",
                    Dns: "D",
                    Features: "CFP&reg; O''Brien",
                    Website: "https://example.test/one",
                    NewStudentAllowedCount: 24,
                    KeepQualificationCount: 0,
                    RegisterCount: 20,
                    RegisterPercent: 83.33m,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1,
                    ForeignRegisterCount: 1),
            ]);

    private sealed class StubUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => $"UNI-{universityId}";
    }

    private sealed class StubPeriodResolver : IStatDepartmentRegistrationRateStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber) => $"PERIOD-{year}-{semester}";
    }

    private sealed class StubSysSequenceService : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
            => Enumerable.Range(1, count).Select(LegacySysSequenceKey.Format).ToArray();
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
