using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatUniversityRegistrationRateStatisticsTests
{
    /// <summary>
    /// 測試目標：raw `學12-3` headers 應可對應校層級註冊率欄位別名與換行百分比欄。
    /// </summary>
    [Fact]
    public void Header_map_accepts_university_registration_rate_raw_aliases()
    {
        string[] headers =
        [
            "學年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "新生註冊率\n(含境外生)",
            "各學制招生特色說明",
            "學校代號",
            "核定總量招生名額",
            "新生保留入學資格人數",
            "實際註冊人數",
            "境外新生實際註冊人數",
            "核定擴充新生招生名額",
        ];

        var map = StatUniversityRegistrationRateStatisticsHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[StatUniversityRegistrationRateStatisticsField.Year]);
        Assert.Equal(4, map[StatUniversityRegistrationRateStatisticsField.RegisterPercent]);
        Assert.Equal(5, map[StatUniversityRegistrationRateStatisticsField.Features]);
        Assert.Equal(6, map[StatUniversityRegistrationRateStatisticsField.UniversityId]);
        Assert.Equal(7, map[StatUniversityRegistrationRateStatisticsField.AllowedStudent]);
        Assert.Equal(10, map[StatUniversityRegistrationRateStatisticsField.ForeignRegisterCount]);
    }

    /// <summary>
    /// 測試目標：12-3 不應誤接受 12-2 的校學制欄位集合。
    /// </summary>
    [Fact]
    public void Header_map_rejects_system_registration_shape()
    {
        string[] headers =
        [
            "學年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "日間/進修",
            "學制",
            "新生註冊率(含境外生)",
            "各學制招生特色說明",
            "學校代號",
            "核定總量招生名額",
            "新生保留入學資格人數",
            "實際註冊人數",
            "境外新生實際註冊人數",
            "核定擴充新生招生名額",
        ];

        var exception = Assert.Throws<StatUniversityRegistrationRateStatisticsImportException>(
            () => StatUniversityRegistrationRateStatisticsHeaderMapBuilder.Build(headers));

        Assert.Contains(exception.Issues, issue => issue.Code == "UnexpectedHeader");
    }

    /// <summary>
    /// 測試目標：12-3 應保留所有資料列、百分比 round 到 4 位，並允許 nullable features / foreign count。
    /// </summary>
    [Fact]
    public void Apply_business_rules_keeps_all_rows_rounds_to_4_decimals_and_allows_nullable_fields()
    {
        var source = new StatUniversityRegistrationRateStatisticsSourceWorkbook(
            "TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx",
            "學12-3",
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校名稱",
                "新生註冊率(含境外生)",
                "各校招生特色說明",
                "學校代碼",
                "核定總量招生名額",
                "新生保留入學資格人數",
                "實際註冊人數",
                "境外新生實際註冊人數",
                "核定擴充新生招生名額",
            ],
            [
                new StatUniversityRegistrationRateStatisticsWorksheetRow(4, ["114", "公立", "一般大學", "國立政治大學", "83.333333333333", "CFP O&#39;Brien", "0001", "24", "0", "20", "1", "0"]),
                new StatUniversityRegistrationRateStatisticsWorksheetRow(5, ["114", "公立", "一般大學", "國立政治大學", "96.812080536912", "", "0001", "48", "0", "46", "", "1"]),
            ],
            "stat_p3_university_registration_rate_header_block");
        var validated = new StatUniversityRegistrationRateStatisticsValidateStage().Execute(source);
        var business = new StatUniversityRegistrationRateStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubPeriodResolver()).Execute(validated);

        Assert.Equal(2, business.Rows.Count);

        var first = business.Rows[0];
        Assert.Equal("STAT", first.DataSource);
        Assert.Equal("UNI-0001", first.UniversityKey);
        Assert.Equal("PERIOD-114-1", first.PeriodKey);
        Assert.Equal("CFP O''Brien", first.Features);
        Assert.Equal(24, first.NewStudentAllowedCount);
        Assert.Equal(20, first.RegisterCount);
        Assert.Equal(1, first.ForeignRegisterCount);
        Assert.Equal(83.3333m, first.RegisterPercent);

        var second = business.Rows[1];
        Assert.Null(second.Features);
        Assert.Null(second.ForeignRegisterCount);
        Assert.Equal(96.8121m, second.RegisterPercent);
    }

    /// <summary>
    /// 測試目標：PrepareWrite 應投影出 university-level target columns 與 legacy audit defaults。
    /// </summary>
    [Fact]
    public void Prepare_write_projects_university_registration_columns_and_defaults()
    {
        var batch = new StatUniversityRegistrationRateStatisticsBatch(
        [
            new StatUniversityRegistrationRateStatisticsRow(
                SourceRowNumber: 4,
                Year: "114",
                Semester: "1",
                DataSource: "STAT",
                UniversityId: "0001",
                UniversityKey: "UNI-0001",
                PeriodKey: "PERIOD-114-1",
                Features: "CFP O''Brien",
                NewStudentAllowedCount: 24,
                KeepQualificationCount: 0,
                RegisterCount: 20,
                RegisterPercent: 83.3333m,
                ForeignRegisterCount: null),
        ], "Legacy");

        var plan = new StatUniversityRegistrationRateStatisticsPrepareWriteStage()
            .Execute(new StatUniversityRegistrationRateStatisticsPrepareWriteInput(batch, true));

        Assert.Equal("STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS", plan.TableName);
        Assert.Single(plan.Rows);
        Assert.Equal(0, plan.Rows[0].RptSeq);
        Assert.Equal("DRYRUN-STAT-UNIVERSITY-REGISTRATION-000001", plan.Rows[0].TemporaryUniversityRegistrationKey);
        Assert.Equal(1, plan.Rows[0].UniversityRegistrationSerialKey);
        Assert.Equal("Y", plan.Rows[0].HaveData);
        Assert.Equal("N", plan.Rows[0].Active);
        Assert.Equal("Robot", plan.Rows[0].TransactionUserKey);
        Assert.Equal("CFP O''Brien", plan.Rows[0].Features);
        Assert.Null(plan.Rows[0].ForeignRegisterCount);
        Assert.Equal(83.3333m, plan.Rows[0].RegisterPercent);
    }

    /// <summary>
    /// 測試目標：Persistence data model constructor 參數名稱需對齊 target table 欄位。
    /// </summary>
    [Fact]
    public void Data_model_member_names_match_target_columns()
    {
        var parameters = typeof(StatUniversityRegistrationRateStatisticsDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "UNIVERSITY_REGISTRATION_KEY",
            "UNIVERSITY_REGISTRATION_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "FEATURES",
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
    /// 測試目標：DataTable schema 應符合 target DDL，並保留 nullable FEATURES / FOREIGN_REGISTER_COUNT。
    /// </summary>
    [Fact]
    public void Data_table_uses_target_table_column_shape()
    {
        var table = StatUniversityRegistrationRateStatisticsDataTable.Create(
        [
            new StatUniversityRegistrationRateStatisticsDataModel(
                RPT_SEQ: 0,
                UNIVERSITY_REGISTRATION_KEY: "000000000001",
                UNIVERSITY_REGISTRATION_SERIAL_KEY: 1,
                RPT_MST_KEY: "PERIOD-114-1",
                DATA_SOURCE: "STAT",
                UNIVERSITY_KEY: "UNI-0001",
                FEATURES: null,
                NEW_STUDENT_ALLOWED_COUNT: 24,
                KEEP_QUALIFICATION_COUNT: 0,
                REGISTER_COUNT: 20,
                REGISTER_PERCENT: 83.3333m,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/06/02 12:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1,
                FOREIGN_REGISTER_COUNT: null),
        ]);

        Assert.Equal("dbo.STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "UNIVERSITY_REGISTRATION_KEY",
            "UNIVERSITY_REGISTRATION_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "FEATURES",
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
        Assert.True(table.Columns["FOREIGN_REGISTER_COUNT"]!.AllowDBNull);
        Assert.Equal(DBNull.Value, table.Rows[0]["FEATURES"]);
        Assert.Equal(DBNull.Value, table.Rows[0]["FOREIGN_REGISTER_COUNT"]);
    }

    /// <summary>
    /// 測試目標：JSON persistence 應輸出 artifact 而不產生資料庫 side effects。
    /// </summary>
    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"stat-university-registration-rate-{Guid.NewGuid():N}.json");
        var persistence = new JsonStatUniversityRegistrationRateStatisticsPersistence();
        var plan = CreateWritePlan();
        var request = new StatUniversityRegistrationRateStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學12-3",
            DryRun: true,
            OutputFormat: "json",
            Target: StatUniversityRegistrationRateStatisticsPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.student.stat-university-registration-rate-statistics.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS", root.GetProperty("writePlan").GetProperty("tableName").GetString());
            Assert.Equal("DRYRUN-STAT-UNIVERSITY-REGISTRATION-000001", root.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("temporaryUniversityRegistrationKey").GetString());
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
        var persistence = new SqlStatUniversityRegistrationRateStatisticsPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 6, 2, 12, 0, 0));
        var request = new StatUniversityRegistrationRateStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學12-3",
            DryRun: false,
            OutputFormat: "json",
            Target: StatUniversityRegistrationRateStatisticsPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Single(context.BulkTables);
        Assert.Equal("dbo.STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS", context.BulkTables[0].TableName);
        Assert.Equal("000000000001", context.BulkTables[0].Rows[0]["UNIVERSITY_REGISTRATION_KEY"]);
        Assert.Equal("2026/06/02 12:00:00", context.BulkTables[0].Rows[0]["TRX_DATE"]);
    }

    private static StatUniversityRegistrationRateStatisticsWritePlan CreateWritePlan()
        => new(
            TableName: "STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            Rows:
            [
                new StatUniversityRegistrationRateStatisticsWritePlanRow(
                    RptSeq: 0,
                    TemporaryUniversityRegistrationKey: "DRYRUN-STAT-UNIVERSITY-REGISTRATION-000001",
                    UniversityRegistrationSerialKey: 1,
                    RptMstKey: "PERIOD-114-1",
                    DataSource: "STAT",
                    UniversityKey: "UNI-0001",
                    Features: "CFP O''Brien",
                    NewStudentAllowedCount: 24,
                    KeepQualificationCount: 0,
                    RegisterCount: 20,
                    RegisterPercent: 83.3333m,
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

    private sealed class StubPeriodResolver : IStatUniversityRegistrationRateStatisticsPeriodKeyResolver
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
