using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatSuspendStudentStatisticsTests
{
    /// <summary>
    /// 測試目標：學13 grouped-header canonical aliases 應可對應 detail importer 所需欄位。
    /// </summary>
    [Fact]
    public void Header_map_accepts_suspend_statistics_grouped_header_aliases()
    {
        string[] headers =
        [
            "學年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "科系名稱",
            "日間/進修",
            "等級別",
            "性別",
            "學生總人數",
            "於學期底處於休學狀態之人數總計",
            "學生自請休學原因傷病",
            "學生自請休學原因經濟困難",
            "學生自請休學原因就讀學校、科系不符期待",
            "學生自請休學原因學業成績不佳",
            "學生自請休學原因工作",
            "學生自請休學原因懷孕",
            "學生自請休學原因育嬰",
            "學生自請休學原因兵役",
            "學生自請休學原因出國",
            "學生自請休學原因論文撰寫",
            "學生自請休學原因就學環境",
            "學生自請休學原因家務或家人照顧",
            "學生自請休學原因考試訓練",
            "學生自請休學原因其他",
            "學校勒令休學原因違反校規",
            "學校勒令休學原因其他",
            "學校代號",
            "科系代碼(113版)",
        ];

        var map = StatSuspendStudentStatisticsHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[StatSuspendStudentStatisticsField.Year]);
        Assert.Equal(4, map[StatSuspendStudentStatisticsField.DepartmentName]);
        Assert.Equal(5, map[StatSuspendStudentStatisticsField.Dns]);
        Assert.Equal(8, map[StatSuspendStudentStatisticsField.StudentTotal]);
        Assert.Equal(9, map[StatSuspendStudentStatisticsField.SuspendTotal]);
        Assert.Equal(24, map[StatSuspendStudentStatisticsField.OrderedViolate]);
        Assert.Equal(25, map[StatSuspendStudentStatisticsField.OrderedOther]);
        Assert.Equal(26, map[StatSuspendStudentStatisticsField.UniversityId]);
        Assert.Equal(27, map[StatSuspendStudentStatisticsField.DepartmentId]);
    }

    /// <summary>
    /// 測試目標：學13 不應接受舊版 `學期內新辦理` 平面欄位形狀。
    /// </summary>
    [Fact]
    public void Header_map_rejects_legacy_new_term_shape()
    {
        string[] headers =
        [
            "學年度",
            "學期",
            "學校代碼",
            "科系代碼",
            "科系名稱",
            "日夜別",
            "等級別",
            "性別",
            "學生總人數",
            "因傷病學期內新辦理休學人數",
        ];

        var exception = Assert.Throws<StatSuspendStudentStatisticsImportException>(
            () => StatSuspendStudentStatisticsHeaderMapBuilder.Build(headers));

        Assert.Contains(exception.Issues, issue => issue.Code == "UnexpectedHeader");
    }

    /// <summary>
    /// 測試目標：學13 的學校代碼應沿用共用 `UniversityCode` 規則，保留 alphanumeric 宗教學院代碼。
    /// </summary>
    [Fact]
    public void Normalize_university_id_preserves_alphanumeric_school_codes()
    {
        Assert.Equal("0007", Assert.Single(UniversityRules("7").Rows).UniversityId);
        Assert.Equal("1R04", Assert.Single(UniversityRules("1R04").Rows).UniversityId);
    }

    /// <summary>
    /// 測試目標：學13 應展成 detail rows、固定 semester=2，並以 suspend total 驗證 reason subtotal。
    /// </summary>
    [Fact]
    public void Shape_target_expands_detail_rows_and_uses_semester_two()
    {
        var source = new StatSuspendStudentStatisticsSourceWorkbook(
            "TO平台PART2_114學年公開指標資料_(休退學).xlsx",
            "學13",
            SuspendCanonicalHeaders(),
            [
                new StatSuspendStudentStatisticsWorksheetRow(6,
                [
                    "114", "公立", "一般大學", "國立政治大學", "統計與數據科學研究所", "D", "D", "女",
                    "49", "8",
                    "0", "0", "0", "0", "6", "0", "1", "0", "0", "0", "0", "0", "0", "0",
                    "1", "0", "0001", "01111001",
                ]),
            ],
            "stat_p2_suspend_student_grouped_header_block");
        var validated = new StatSuspendStudentStatisticsValidateStage().Execute(source);
        var business = new StatSuspendStudentStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubPeriodResolver()).Execute(validated);

        Assert.Single(business.Rows);
        var shaped = new StatSuspendStudentStatisticsShapeTargetStage().Execute(business);
        Assert.Equal(17, shaped.Rows.Count);

        var studentTotal = shaped.Rows.Single(row => row.IdentityStatus == "Normal");
        Assert.Equal("2", studentTotal.Semester);
        Assert.Equal("PERIOD-114-2", studentTotal.PeriodKey);
        Assert.Equal("-", studentTotal.Term);
        Assert.Equal("-", studentTotal.Factor);
        Assert.Equal("-", studentTotal.SuspendStatus);
        Assert.Equal(49, studentTotal.Count);
        Assert.Equal("統計與數據科學研究所", studentTotal.DepartmentName);

        var work = shaped.Rows.Single(row => row.SuspendStatus == "StudentInitiatedSuspend" && row.Factor == "N005");
        Assert.Equal("TOTAL", work.Term);
        Assert.Equal(6, work.Count);

        var violate = shaped.Rows.Single(row => row.SuspendStatus == "UniversityOrderedSuspend" && row.Factor == "N015");
        Assert.Equal(1, violate.Count);
    }

    /// <summary>
    /// 測試目標：若 suspend total 與 16 個原因加總不一致，應在 business rules 階段 fail-stop。
    /// </summary>
    [Fact]
    public void Apply_business_rules_rejects_suspend_total_mismatch()
    {
        var source = new StatSuspendStudentStatisticsSourceWorkbook(
            "TO平台PART2_114學年公開指標資料_(休退學).xlsx",
            "學13",
            SuspendCanonicalHeaders(),
            [
                new StatSuspendStudentStatisticsWorksheetRow(6,
                [
                    "114", "公立", "一般大學", "國立政治大學", "教育學系", "D", "D", "女",
                    "49", "9",
                    "0", "0", "0", "0", "6", "0", "1", "0", "0", "0", "0", "0", "0", "0",
                    "1", "0", "0001", "01111001",
                ]),
            ],
            "stat_p2_suspend_student_grouped_header_block");
        var validated = new StatSuspendStudentStatisticsValidateStage().Execute(source);

        var exception = Assert.Throws<StatSuspendStudentStatisticsImportException>(
            () => new StatSuspendStudentStatisticsApplyBusinessRulesStage(
                new StubUniversityResolver(),
                new StubPeriodResolver()).Execute(validated));

        Assert.Contains(exception.Issues, issue => issue.Code == "SuspendTotalMismatch");
    }

    /// <summary>
    /// 測試目標：PrepareWrite 應投影 Shape 已備妥的兩集合，不重新計算校級彙總。
    /// </summary>
    [Fact]
    public void Prepare_write_projects_detail_and_university_summary_rows()
    {
        var batch = new StatSuspendStudentStatisticsBatch(
        [
            new StatSuspendStudentStatisticsRow(6, "114", "2", "STAT", "0001", "UNI-0001", "01111001", "教育學系", "D", "D", "Female", null, "PERIOD-114-2", "TOTAL", "N005", "Suspend", "StudentInitiatedSuspend", 6),
            new StatSuspendStudentStatisticsRow(7, "114", "2", "STAT", "0001", "UNI-0001", "01111002", "外文學系", "D", "D", "Female", null, "PERIOD-114-2", "TOTAL", "N005", "Suspend", "StudentInitiatedSuspend", 4),
            new StatSuspendStudentStatisticsRow(6, "114", "2", "STAT", "0001", "UNI-0001", "01111001", "教育學系", "D", "D", "Female", null, "PERIOD-114-2", "-", "-", "Normal", "-", 49),
        ],
        [
            new StatSuspendStudentStatisticsUniversityRow("PERIOD-114-2", "STAT", "UNI-0001", "D", "D", "TOTAL", "N005", "Suspend", "Female", "StudentInitiatedSuspend", 123),
            new StatSuspendStudentStatisticsUniversityRow("PERIOD-114-2", "STAT", "UNI-0001", "D", "D", "-", "-", "Normal", "Female", "-", 49),
        ], "Legacy");

        var plan = new StatSuspendStudentStatisticsPrepareWriteStage()
            .Execute(new StatSuspendStudentStatisticsPrepareWriteInput(batch, true));

        Assert.Equal("STAT_SUSPEND_STUDENT_STATISTICS", plan.DetailTableName);
        Assert.Equal("STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS", plan.UniversityTableName);
        Assert.Equal(3, plan.DetailRows.Count);
        Assert.Equal(2, plan.UniversityRows.Count);
        Assert.Equal("DRYRUN-STAT-SUSPEND-DETAIL-000001", plan.DetailRows[0].TemporarySuspendKey);

        var workSummary = plan.UniversityRows.Single(row => row.Factor == "N005");
        Assert.Equal(123, workSummary.Count);
        Assert.Equal("StudentInitiatedSuspend", workSummary.SuspendStatus);

        var normalSummary = plan.UniversityRows.Single(row => row.IdentityStatus == "Normal");
        Assert.Equal(49, normalSummary.Count);
        Assert.Equal("-", normalSummary.Term);
    }

    /// <summary>
    /// 測試目標：Persistence data model constructor 參數名稱需對齊 detail / summary target table 欄位。
    /// </summary>
    [Fact]
    public void Data_model_member_names_match_detail_and_university_columns()
    {
        var detailParameters = typeof(StatSuspendStudentStatisticsDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "SUSPEND_KEY",
            "SUSPEND_SERIAL_KEY",
            "DATA_SOURCE",
            "RPT_MST_KEY",
            "UNIVERSITY_KEY",
            "DEPARTMENT_ID",
            "DEPARTMENT_NAME",
            "LEVEL",
            "DNS",
            "TERM",
            "FACTOR",
            "GENDER",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "CLASS",
            "IDENTITY_STATUS",
            "SUSPEND_STATUS",
        ], detailParameters);

        var universityParameters = typeof(StatUniversitySuspendStudentStatisticsDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "SUSPEND_KEY",
            "SUSPEND_SERIAL_KEY",
            "DATA_SOURCE",
            "RPT_MST_KEY",
            "UNIVERSITY_KEY",
            "LEVEL",
            "DNS",
            "TERM",
            "FACTOR",
            "IDENTITY_STATUS",
            "GENDER",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "SUSPEND_STATUS",
        ], universityParameters);
    }

    /// <summary>
    /// 測試目標：DataTable schema 應符合 detail / summary DDL，並保留 nullable department/class。
    /// </summary>
    [Fact]
    public void Data_tables_use_target_table_shapes()
    {
        var detailTable = StatSuspendStudentStatisticsDataTables.CreateDetail(
        [
            new StatSuspendStudentStatisticsDataModel(
                RPT_SEQ: 0,
                SUSPEND_KEY: "000000000001",
                SUSPEND_SERIAL_KEY: 1,
                DATA_SOURCE: "STAT",
                RPT_MST_KEY: "PERIOD-114-2",
                UNIVERSITY_KEY: "UNI-0001",
                DEPARTMENT_ID: "",
                DEPARTMENT_NAME: "教育學系",
                LEVEL: "D",
                DNS: "D",
                TERM: "-",
                FACTOR: "-",
                GENDER: "Female",
                COUNT: null,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/06/03 12:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1,
                CLASS: null,
                IDENTITY_STATUS: null,
                SUSPEND_STATUS: "-"),
        ]);
        var universityTable = StatSuspendStudentStatisticsDataTables.CreateUniversity(
        [
            new StatUniversitySuspendStudentStatisticsDataModel(
                RPT_SEQ: 0,
                SUSPEND_KEY: "000000000002",
                SUSPEND_SERIAL_KEY: 1,
                DATA_SOURCE: "STAT",
                RPT_MST_KEY: "PERIOD-114-2",
                UNIVERSITY_KEY: "UNI-0001",
                LEVEL: "D",
                DNS: "D",
                TERM: "TOTAL",
                FACTOR: "N005",
                IDENTITY_STATUS: "Suspend",
                GENDER: "Female",
                COUNT: null,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/06/03 12:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1,
                SUSPEND_STATUS: "StudentInitiatedSuspend"),
        ]);

        Assert.Equal("dbo.STAT_SUSPEND_STUDENT_STATISTICS", detailTable.TableName);
        Assert.True(detailTable.Columns["DEPARTMENT_ID"]!.AllowDBNull);
        Assert.True(detailTable.Columns["CLASS"]!.AllowDBNull);
        Assert.Equal(DBNull.Value, detailTable.Rows[0]["DEPARTMENT_ID"]);
        Assert.Equal(DBNull.Value, detailTable.Rows[0]["CLASS"]);
        Assert.Equal(DBNull.Value, detailTable.Rows[0]["COUNT"]);
        Assert.Equal(DBNull.Value, detailTable.Rows[0]["IDENTITY_STATUS"]);
        Assert.Equal(DBNull.Value, universityTable.Rows[0]["COUNT"]);

        Assert.Equal("dbo.STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS", universityTable.TableName);
        Assert.Contains("SUSPEND_STATUS", universityTable.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal("StudentInitiatedSuspend", universityTable.Rows[0]["SUSPEND_STATUS"]);
    }

    /// <summary>
    /// 測試目標：JSON persistence 應輸出 detail + university artifact 而不產生資料庫 side effects。
    /// </summary>
    [Fact]
    public void Json_persistence_writes_dual_table_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"stat-suspend-student-{Guid.NewGuid():N}.json");
        var persistence = new JsonStatSuspendStudentStatisticsPersistence();
        var plan = CreateWritePlan();
        var request = new StatSuspendStudentStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學13",
            DryRun: true,
            OutputFormat: "json",
            Target: StatSuspendStudentStatisticsPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.Equal(4, result.PreparedRowCount);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.student.stat-suspend-student-statistics.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("STAT_SUSPEND_STUDENT_STATISTICS", root.GetProperty("writePlan").GetProperty("detailTableName").GetString());
            Assert.Equal("STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS", root.GetProperty("writePlan").GetProperty("universityTableName").GetString());
            Assert.Equal("DRYRUN-STAT-SUSPEND-DETAIL-000001", root.GetProperty("writePlan").GetProperty("detailRows")[0].GetProperty("temporarySuspendKey").GetString());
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
    /// 測試目標：MSSQL persistence 應分別配置兩批 `SEQ_RPT` keys，並提交 detail / university 兩張表。
    /// </summary>
    [Fact]
    public void Sql_persistence_commits_detail_and_university_tables()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatSuspendStudentStatisticsPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 6, 3, 12, 0, 0));
        var request = new StatSuspendStudentStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學13",
            DryRun: false,
            OutputFormat: "json",
            Target: StatSuspendStudentStatisticsPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Equal(2, context.BulkTables.Count);
        Assert.Equal("dbo.STAT_SUSPEND_STUDENT_STATISTICS", context.BulkTables[0].TableName);
        Assert.Equal("dbo.STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS", context.BulkTables[1].TableName);
        Assert.Equal("000000000001", context.BulkTables[0].Rows[0]["SUSPEND_KEY"]);
        Assert.Equal("000000000003", context.BulkTables[1].Rows[0]["SUSPEND_KEY"]);
        Assert.Equal("2026/06/03 12:00:00", context.BulkTables[0].Rows[0]["TRX_DATE"]);
    }

    [Fact]
    public void Both_tables_use_their_allocated_sequence_keys_for_RptSeq()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatSuspendStudentStatisticsPersistence(new RecordingDbContextFactory(context), new StubSysSequenceService(100));
        persistence.Commit(CreateWritePlan(), new("input.xlsx", "學13", false, "json", StatSuspendStudentStatisticsPersistenceTarget.Mssql));
        Assert.Equal(new[] { 100, 101 }, context.BulkTables[0].Rows.Cast<DataRow>().Select(r => (int)r["RPT_SEQ"]));
        Assert.Equal(new[] { 102, 103 }, context.BulkTables[1].Rows.Cast<DataRow>().Select(r => (int)r["RPT_SEQ"]));
    }

    [Theory]
    [InlineData("000000000000", typeof(InvalidOperationException))]
    [InlineData("000080000000", typeof(OverflowException))]
    [InlineData("000080000001", typeof(OverflowException))]
    public void Late_university_invalid_key_is_rejected_before_any_Bulk(string key, Type errorType)
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatSuspendStudentStatisticsPersistence(new RecordingDbContextFactory(context), new LateUniversityKey(key));
        var error = Record.Exception(() => persistence.Commit(CreateWritePlan(),
            new("input.xlsx", "學13", false, "json", StatSuspendStudentStatisticsPersistenceTarget.Mssql)));
        Assert.NotNull(error);
        Assert.Equal(errorType, error.GetType());
        Assert.Empty(context.BulkTables);
        Assert.False(context.Committed);
    }

    private sealed class LateUniversityKey(string key) : ISysSequenceService
    {
        private int _calls;
        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
            => ++_calls == 1 ? ["000000000065", "000000000066"] : ["000000000067", key];
    }

    private static StatSuspendStudentStatisticsBusinessRulesResult UniversityRules(string id)
    {
        var headers = SuspendCanonicalHeaders();
        var map = StatSuspendStudentStatisticsHeaderMapBuilder.Build(headers);
        var cells = Enumerable.Repeat("0", headers.Length).ToArray();
        cells[map[StatSuspendStudentStatisticsField.Year]] = "113";
        if (map.TryGetValue(StatSuspendStudentStatisticsField.Semester, out var sem)) cells[sem] = "2";
        cells[map[StatSuspendStudentStatisticsField.UniversityId]] = id;
        cells[map[StatSuspendStudentStatisticsField.DepartmentId]] = "01111001";
        cells[map[StatSuspendStudentStatisticsField.DepartmentName]] = "教育學系";
        cells[map[StatSuspendStudentStatisticsField.Dns]] = "D";
        cells[map[StatSuspendStudentStatisticsField.Level]] = "B";
        cells[map[StatSuspendStudentStatisticsField.Gender]] = "女";
        var source = new StatSuspendStudentStatisticsSourceWorkbook("source.xlsx", "學13", headers, [new(6, cells)], "importexcel_flat_headers");
        return new StatSuspendStudentStatisticsApplyBusinessRulesStage(new StubUniversityResolver(), new StubPeriodResolver()).Execute(new StatSuspendStudentStatisticsValidateStage().Execute(source));
    }

    private static string[] SuspendCanonicalHeaders()
        =>
        [
            "學年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "科系名稱",
            "日間/進修",
            "等級別",
            "性別",
            "學生總人數",
            "於學期底處於休學狀態之人數總計",
            "學生自請休學原因傷病",
            "學生自請休學原因經濟困難",
            "學生自請休學原因就讀學校、科系不符期待",
            "學生自請休學原因學業成績不佳",
            "學生自請休學原因工作",
            "學生自請休學原因懷孕",
            "學生自請休學原因育嬰",
            "學生自請休學原因兵役",
            "學生自請休學原因出國",
            "學生自請休學原因論文撰寫",
            "學生自請休學原因就學環境",
            "學生自請休學原因家務或家人照顧",
            "學生自請休學原因考試訓練",
            "學生自請休學原因其他",
            "學校勒令休學原因違反校規",
            "學校勒令休學原因其他",
            "學校代碼",
            "科系代碼",
        ];

    private static StatSuspendStudentStatisticsWritePlan CreateWritePlan()
        => new(
            DetailTableName: "STAT_SUSPEND_STUDENT_STATISTICS",
            UniversityTableName: "STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            DetailRows:
            [
                new StatSuspendStudentStatisticsWritePlanDetailRow(
                    RptSeq: 0,
                    TemporarySuspendKey: "DRYRUN-STAT-SUSPEND-DETAIL-000001",
                    SuspendSerialKey: 1,
                    RptMstKey: "PERIOD-114-2",
                    DataSource: "STAT",
                    UniversityKey: "UNI-0001",
                    DepartmentId: "01111001",
                    DepartmentName: "教育學系",
                    Level: "D",
                    Dns: "D",
                    Term: "-",
                    Factor: "-",
                    Gender: "Female",
                    Count: 49,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1,
                    Class: null,
                    IdentityStatus: "Normal",
                    SuspendStatus: "-"),
                new StatSuspendStudentStatisticsWritePlanDetailRow(
                    RptSeq: 1,
                    TemporarySuspendKey: "DRYRUN-STAT-SUSPEND-DETAIL-000002",
                    SuspendSerialKey: 1,
                    RptMstKey: "PERIOD-114-2",
                    DataSource: "STAT",
                    UniversityKey: "UNI-0001",
                    DepartmentId: "01111001",
                    DepartmentName: "教育學系",
                    Level: "D",
                    Dns: "D",
                    Term: "TOTAL",
                    Factor: "N005",
                    Gender: "Female",
                    Count: 6,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1,
                    Class: null,
                    IdentityStatus: "Suspend",
                    SuspendStatus: "StudentInitiatedSuspend"),
            ],
            UniversityRows:
            [
                new StatSuspendStudentStatisticsWritePlanUniversityRow(
                    RptSeq: 0,
                    TemporarySuspendKey: "DRYRUN-STAT-SUSPEND-UNIVERSITY-000001",
                    SuspendSerialKey: 1,
                    RptMstKey: "PERIOD-114-2",
                    DataSource: "STAT",
                    UniversityKey: "UNI-0001",
                    Level: "D",
                    Dns: "D",
                    Term: "-",
                    Factor: "-",
                    IdentityStatus: "Normal",
                    Gender: "Female",
                    Count: 49,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1,
                    SuspendStatus: "-"),
                new StatSuspendStudentStatisticsWritePlanUniversityRow(
                    RptSeq: 1,
                    TemporarySuspendKey: "DRYRUN-STAT-SUSPEND-UNIVERSITY-000002",
                    SuspendSerialKey: 1,
                    RptMstKey: "PERIOD-114-2",
                    DataSource: "STAT",
                    UniversityKey: "UNI-0001",
                    Level: "D",
                    Dns: "D",
                    Term: "TOTAL",
                    Factor: "N005",
                    IdentityStatus: "Suspend",
                    Gender: "Female",
                    Count: 6,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1,
                    SuspendStatus: "StudentInitiatedSuspend"),
            ]);

    private sealed class StubUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => $"UNI-{universityId}";
    }

    private sealed class StubPeriodResolver : IStatSuspendStudentStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber) => $"PERIOD-{year}-{semester}";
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

    private sealed class StubSysSequenceService(int start = 0) : ISysSequenceService
    {
        private int _current = start;

        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
        {
            var values = new string[count];
            for (var index = 0; index < count; index++)
            {
                _current++;
                values[index] = _current.ToString("X").PadLeft(12, '0');
            }

            return values;
        }
    }
}
