using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatDropOutStudentStatisticsTests
{
    /// <summary>
    /// 測試目標：學14 grouped-header canonical aliases 應可對應 detail importer 所需欄位。
    /// </summary>
    [Fact]
    public void Header_map_accepts_drop_out_statistics_grouped_header_aliases()
    {
        string[] headers =
        [
            "學年度",
            "學期",
            "設立別",
            "學校類別",
            "學校名稱",
            "科系名稱",
            "班次",
            "日夜別",
            "等級別",
            "性別",
            "學生總人數",
            "學期間退學人數總計",
            "學生自請退學小計",
            "學生自請退學原因就讀學校、科系不符期待",
            "學生自請退學原因懷孕",
            "學生自請退學原因育嬰",
            "學生自請退學原因傷病",
            "學生自請退學原因經濟困難",
            "學生自請退學原因工作",
            "學生自請退學原因其他(不含死亡)",
            "學校勒令退學小計",
            "學校勒令退學原因成績不佳或曠課時數過多",
            "學校勒令退學原因操行成績低於標準",
            "學校勒令退學原因逾期未註冊",
            "學校勒令退學原因休學逾期未復學",
            "學校勒令退學原因其他(不含開除學籍及死亡)",
            "學校代號",
            "科系代碼(113版)",
        ];

        var map = StatDropOutStudentStatisticsHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[StatDropOutStudentStatisticsField.Year]);
        Assert.Equal(1, map[StatDropOutStudentStatisticsField.Semester]);
        Assert.Equal(5, map[StatDropOutStudentStatisticsField.DepartmentName]);
        Assert.Equal(6, map[StatDropOutStudentStatisticsField.Class]);
        Assert.Equal(7, map[StatDropOutStudentStatisticsField.Dns]);
        Assert.Equal(8, map[StatDropOutStudentStatisticsField.Level]);
        Assert.Equal(10, map[StatDropOutStudentStatisticsField.StudentTotal]);
        Assert.Equal(11, map[StatDropOutStudentStatisticsField.DropOutTotal]);
        Assert.Equal(12, map[StatDropOutStudentStatisticsField.StudentInitiatedSubtotal]);
        Assert.Equal(21, map[StatDropOutStudentStatisticsField.OrderedStudies]);
        Assert.Equal(25, map[StatDropOutStudentStatisticsField.OrderedOther]);
        Assert.Equal(26, map[StatDropOutStudentStatisticsField.UniversityId]);
        Assert.Equal(27, map[StatDropOutStudentStatisticsField.DepartmentId]);
    }

    /// <summary>
    /// 測試目標：學14 的學校代碼應沿用共用 `UniversityCode` 規則，保留 alphanumeric 宗教學院代碼。
    /// </summary>
    [Fact]
    public void Normalize_university_id_preserves_alphanumeric_school_codes()
    {
        Assert.Equal("0007", Assert.Single(UniversityRules("7").Rows).UniversityId);
        Assert.Equal("1R04", Assert.Single(UniversityRules("1R04").Rows).UniversityId);
    }

    /// <summary>
    /// 測試目標：學14 應展成 13 筆 detail rows，保留 source semester/class，並沿用 legacy dropout status token。
    /// </summary>
    [Fact]
    public void Shape_target_expands_detail_rows_and_uses_legacy_dropout_status_tokens()
    {
        var source = new StatDropOutStudentStatisticsSourceWorkbook(
            "TO平台PART2_114學年公開指標資料_(休退學).xlsx",
            "學14",
            DropOutCanonicalHeaders(),
            [
                new StatDropOutStudentStatisticsWorksheetRow(6,
                [
                    "113", "2", "公立", "一般大學", "國立政治大學", "統計與數據科學研究所", "學士班", "D", "B", "女",
                    "49", "8", "7",
                    "0", "0", "1", "0", "0", "6", "0",
                    "1", "1", "0", "0", "0", "0",
                    "0001", "01111001",
                ]),
            ],
            "stat_p2_drop_out_student_grouped_header_block");
        var validated = new StatDropOutStudentStatisticsValidateStage().Execute(source);
        var business = new StatDropOutStudentStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubPeriodResolver()).Execute(validated);

        Assert.Single(business.Rows);
        var shaped = new StatDropOutStudentStatisticsShapeTargetStage().Execute(business);
        Assert.Equal(13, shaped.Rows.Count);

        var studentTotal = shaped.Rows.Single(row => row.IdentityStatus == "Normal");
        Assert.Equal("2", studentTotal.Semester);
        Assert.Equal("PERIOD-113-2", studentTotal.PeriodKey);
        Assert.Equal("-", studentTotal.Factor);
        Assert.Equal("-", studentTotal.DropoutStatus);
        Assert.Equal(49, studentTotal.Count);
        Assert.Equal("統計與數據科學研究所", studentTotal.DepartmentName);
        Assert.Equal("學士班", studentTotal.Class);

        var work = shaped.Rows.Single(row => row.DropoutStatus == "StudentInitiatedSuspend" && row.Factor == "L006");
        Assert.Equal(6, work.Count);

        var studies = shaped.Rows.Single(row => row.DropoutStatus == "UniversityOrderedSuspend" && row.Factor == "L008");
        Assert.Equal(1, studies.Count);
    }

    /// <summary>
    /// 測試目標：若學生自請退學小計與 7 個原因合計不一致，應在 business rules 階段 fail-stop。
    /// </summary>
    [Fact]
    public void Apply_business_rules_rejects_student_initiated_subtotal_mismatch()
    {
        var source = new StatDropOutStudentStatisticsSourceWorkbook(
            "TO平台PART2_114學年公開指標資料_(休退學).xlsx",
            "學14",
            DropOutCanonicalHeaders(),
            [
                new StatDropOutStudentStatisticsWorksheetRow(6,
                [
                    "113", "2", "公立", "一般大學", "國立政治大學", "教育學系", "學士班", "D", "B", "女",
                    "49", "7", "6",
                    "0", "0", "1", "0", "0", "6", "0",
                    "1", "1", "0", "0", "0", "0",
                    "0001", "01111001",
                ]),
            ],
            "stat_p2_drop_out_student_grouped_header_block");
        var validated = new StatDropOutStudentStatisticsValidateStage().Execute(source);

        var exception = Assert.Throws<StatDropOutStudentStatisticsImportException>(
            () => new StatDropOutStudentStatisticsApplyBusinessRulesStage(
                new StubUniversityResolver(),
                new StubPeriodResolver()).Execute(validated));

        Assert.Contains(exception.Issues, issue => issue.Code == "StudentInitiatedSubtotalMismatch");
    }

    /// <summary>
    /// 測試目標：PrepareWrite 應投影 Shape 已備妥的兩集合，不重新計算校級彙總。
    /// </summary>
    [Fact]
    public void Prepare_write_projects_detail_and_university_summary_rows()
    {
        var batch = new StatDropOutStudentStatisticsBatch(
        [
            new StatDropOutStudentStatisticsRow(6, "113", "2", "STAT", "0001", "UNI-0001", "01111001", "教育學系", "B", "D", "Female", "學士班", "PERIOD-113-2", "L006", "DropOut", "StudentInitiatedSuspend", 6),
            new StatDropOutStudentStatisticsRow(7, "113", "2", "STAT", "0001", "UNI-0001", "01111002", "外文學系", "B", "D", "Female", "學士班", "PERIOD-113-2", "L006", "DropOut", "StudentInitiatedSuspend", 4),
            new StatDropOutStudentStatisticsRow(6, "113", "2", "STAT", "0001", "UNI-0001", "01111001", "教育學系", "B", "D", "Female", "學士班", "PERIOD-113-2", "-", "Normal", "-", 49),
        ],
        [
            new StatDropOutStudentStatisticsUniversityRow("PERIOD-113-2", "STAT", "UNI-0001", "B", "D", "L006", "DropOut", "Female", "StudentInitiatedSuspend", 123),
            new StatDropOutStudentStatisticsUniversityRow("PERIOD-113-2", "STAT", "UNI-0001", "B", "D", "-", "Normal", "Female", "-", 49),
        ], "Legacy");

        var plan = new StatDropOutStudentStatisticsPrepareWriteStage()
            .Execute(new StatDropOutStudentStatisticsPrepareWriteInput(batch, true));

        Assert.Equal("STAT_DROP_OUT_STUDENT_STATISTICS", plan.DetailTableName);
        Assert.Equal("STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS", plan.UniversityTableName);
        Assert.Equal(3, plan.DetailRows.Count);
        Assert.Equal(2, plan.UniversityRows.Count);
        Assert.Equal("DRYRUN-STAT-DROPOUT-DETAIL-000001", plan.DetailRows[0].TemporaryDropOutKey);

        var workSummary = plan.UniversityRows.Single(row => row.Factor == "L006");
        Assert.Equal(123, workSummary.Count);
        Assert.Equal("StudentInitiatedSuspend", workSummary.DropoutStatus);

        var normalSummary = plan.UniversityRows.Single(row => row.IdentityStatus == "Normal");
        Assert.Equal(49, normalSummary.Count);
        Assert.Equal("-", normalSummary.Factor);
    }

    /// <summary>
    /// 測試目標：Persistence data model constructor 參數名稱需對齊 detail / summary target table 欄位。
    /// </summary>
    [Fact]
    public void Data_model_member_names_match_detail_and_university_columns()
    {
        var detailParameters = typeof(StatDropOutStudentStatisticsDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "DROP_OUT_KEY",
            "DROP_OUT_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "DEPARTMENT_ID",
            "DEPARTMENT_NAME",
            "LEVEL",
            "DNS",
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
            "DROPOUT_STATUS",
        ], detailParameters);

        var universityParameters = typeof(StatUniversityDropOutStudentStatisticsDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "DROP_OUT_KEY",
            "DROP_OUT_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "LEVEL",
            "DNS",
            "FACTOR",
            "IDENTITY_STATUS",
            "GENDER",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "DROPOUT_STATUS",
        ], universityParameters);
    }

    /// <summary>
    /// 測試目標：DataTable schema 應符合 detail / summary DDL，並保留 nullable department/class。
    /// </summary>
    [Fact]
    public void Data_tables_use_target_table_shapes()
    {
        var detailTable = StatDropOutStudentStatisticsDataTables.CreateDetail(
        [
            new StatDropOutStudentStatisticsDataModel(
                RPT_SEQ: 0,
                DROP_OUT_KEY: "000000000001",
                DROP_OUT_SERIAL_KEY: 1,
                RPT_MST_KEY: "PERIOD-113-2",
                DATA_SOURCE: "STAT",
                UNIVERSITY_KEY: "UNI-0001",
                DEPARTMENT_ID: "",
                DEPARTMENT_NAME: "教育學系",
                LEVEL: "B",
                DNS: "D",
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
                DROPOUT_STATUS: "-"),
        ]);
        var universityTable = StatDropOutStudentStatisticsDataTables.CreateUniversity(
        [
            new StatUniversityDropOutStudentStatisticsDataModel(
                RPT_SEQ: 0,
                DROP_OUT_KEY: "000000000002",
                DROP_OUT_SERIAL_KEY: 1,
                RPT_MST_KEY: "PERIOD-113-2",
                DATA_SOURCE: "STAT",
                UNIVERSITY_KEY: "UNI-0001",
                LEVEL: "B",
                DNS: "D",
                FACTOR: "L006",
                IDENTITY_STATUS: "DropOut",
                GENDER: "Female",
                COUNT: null,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/06/03 12:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1,
                DROPOUT_STATUS: "StudentInitiatedSuspend"),
        ]);

        Assert.Equal("dbo.STAT_DROP_OUT_STUDENT_STATISTICS", detailTable.TableName);
        Assert.True(detailTable.Columns["DEPARTMENT_ID"]!.AllowDBNull);
        Assert.True(detailTable.Columns["CLASS"]!.AllowDBNull);
        Assert.Equal(DBNull.Value, detailTable.Rows[0]["DEPARTMENT_ID"]);
        Assert.Equal(DBNull.Value, detailTable.Rows[0]["CLASS"]);
        Assert.Equal(DBNull.Value, detailTable.Rows[0]["COUNT"]);
        Assert.Equal(DBNull.Value, detailTable.Rows[0]["IDENTITY_STATUS"]);
        Assert.Equal(DBNull.Value, universityTable.Rows[0]["COUNT"]);

        Assert.Equal("dbo.STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS", universityTable.TableName);
        Assert.Contains("DROPOUT_STATUS", universityTable.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal("StudentInitiatedSuspend", universityTable.Rows[0]["DROPOUT_STATUS"]);
    }

    /// <summary>
    /// 測試目標：JSON persistence 應輸出 detail + university artifact 而不產生資料庫 side effects。
    /// </summary>
    [Fact]
    public void Json_persistence_writes_dual_table_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"stat-drop-out-student-{Guid.NewGuid():N}.json");
        var persistence = new JsonStatDropOutStudentStatisticsPersistence();
        var plan = CreateWritePlan();
        var request = new StatDropOutStudentStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學14",
            DryRun: true,
            OutputFormat: "json",
            Target: StatDropOutStudentStatisticsPersistenceTarget.Json,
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
            Assert.Equal("ipweb.student.stat-drop-out-student-statistics.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("STAT_DROP_OUT_STUDENT_STATISTICS", root.GetProperty("writePlan").GetProperty("detailTableName").GetString());
            Assert.Equal("STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS", root.GetProperty("writePlan").GetProperty("universityTableName").GetString());
            Assert.Equal("DRYRUN-STAT-DROPOUT-DETAIL-000001", root.GetProperty("writePlan").GetProperty("detailRows")[0].GetProperty("temporaryDropOutKey").GetString());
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
        var persistence = new SqlStatDropOutStudentStatisticsPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 6, 3, 12, 0, 0));
        var request = new StatDropOutStudentStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學14",
            DryRun: false,
            OutputFormat: "json",
            Target: StatDropOutStudentStatisticsPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Equal(2, context.BulkTables.Count);
        Assert.Equal("dbo.STAT_DROP_OUT_STUDENT_STATISTICS", context.BulkTables[0].TableName);
        Assert.Equal("dbo.STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS", context.BulkTables[1].TableName);
        Assert.Equal("000000000001", context.BulkTables[0].Rows[0]["DROP_OUT_KEY"]);
        Assert.Equal("000000000003", context.BulkTables[1].Rows[0]["DROP_OUT_KEY"]);
        Assert.Equal("2026/06/03 12:00:00", context.BulkTables[0].Rows[0]["TRX_DATE"]);
    }

    [Fact]
    public void Both_tables_use_their_allocated_sequence_keys_for_RptSeq()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatDropOutStudentStatisticsPersistence(new RecordingDbContextFactory(context), new StubSysSequenceService(100));
        persistence.Commit(CreateWritePlan(), new("input.xlsx", "學14", false, "json", StatDropOutStudentStatisticsPersistenceTarget.Mssql));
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
        var persistence = new SqlStatDropOutStudentStatisticsPersistence(new RecordingDbContextFactory(context), new LateUniversityKey(key));
        var error = Record.Exception(() => persistence.Commit(CreateWritePlan(),
            new("input.xlsx", "學14", false, "json", StatDropOutStudentStatisticsPersistenceTarget.Mssql)));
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

    private static StatDropOutStudentStatisticsBusinessRulesResult UniversityRules(string id)
    {
        var headers = DropOutCanonicalHeaders();
        var map = StatDropOutStudentStatisticsHeaderMapBuilder.Build(headers);
        var cells = Enumerable.Repeat("0", headers.Length).ToArray();
        cells[map[StatDropOutStudentStatisticsField.Year]] = "113";
        if (map.TryGetValue(StatDropOutStudentStatisticsField.Semester, out var sem)) cells[sem] = "2";
        cells[map[StatDropOutStudentStatisticsField.UniversityId]] = id;
        cells[map[StatDropOutStudentStatisticsField.DepartmentId]] = "01111001";
        cells[map[StatDropOutStudentStatisticsField.DepartmentName]] = "教育學系";
        cells[map[StatDropOutStudentStatisticsField.Dns]] = "D";
        cells[map[StatDropOutStudentStatisticsField.Level]] = "B";
        cells[map[StatDropOutStudentStatisticsField.Gender]] = "女";
        var source = new StatDropOutStudentStatisticsSourceWorkbook("source.xlsx", "學14", headers, [new(6, cells)], "importexcel_flat_headers");
        return new StatDropOutStudentStatisticsApplyBusinessRulesStage(new StubUniversityResolver(), new StubPeriodResolver()).Execute(new StatDropOutStudentStatisticsValidateStage().Execute(source));
    }

    private static string[] DropOutCanonicalHeaders()
        =>
        [
            "學年度",
            "學期",
            "設立別",
            "學校類別",
            "學校名稱",
            "科系名稱",
            "班次",
            "日間/進修",
            "等級別",
            "性別",
            "學生總人數",
            "學期間退學人數總計",
            "學生自請退學小計",
            "學生自請退學原因就讀學校、科系不符期待",
            "學生自請退學原因懷孕",
            "學生自請退學原因育嬰",
            "學生自請退學原因傷病",
            "學生自請退學原因經濟困難",
            "學生自請退學原因工作",
            "學生自請退學原因其他(不含死亡)",
            "學校勒令退學小計",
            "學校勒令退學原因成績不佳或曠課時數過多",
            "學校勒令退學原因操行成績低於標準",
            "學校勒令退學原因逾期未註冊",
            "學校勒令退學原因休學逾期未復學",
            "學校勒令退學原因其他(不含開除學籍及死亡)",
            "學校代碼",
            "科系代碼",
        ];

    private static StatDropOutStudentStatisticsWritePlan CreateWritePlan()
        => new(
            DetailTableName: "STAT_DROP_OUT_STUDENT_STATISTICS",
            UniversityTableName: "STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            DetailRows:
            [
                new StatDropOutStudentStatisticsWritePlanDetailRow(
                    RptSeq: 0,
                    TemporaryDropOutKey: "DRYRUN-STAT-DROPOUT-DETAIL-000001",
                    DropOutSerialKey: 1,
                    RptMstKey: "PERIOD-113-2",
                    DataSource: "STAT",
                    UniversityKey: "UNI-0001",
                    DepartmentId: "01111001",
                    DepartmentName: "教育學系",
                    Level: "B",
                    Dns: "D",
                    Factor: "-",
                    Gender: "Female",
                    Count: 49,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1,
                    Class: "學士班",
                    IdentityStatus: "Normal",
                    DropoutStatus: "-"),
                new StatDropOutStudentStatisticsWritePlanDetailRow(
                    RptSeq: 1,
                    TemporaryDropOutKey: "DRYRUN-STAT-DROPOUT-DETAIL-000002",
                    DropOutSerialKey: 1,
                    RptMstKey: "PERIOD-113-2",
                    DataSource: "STAT",
                    UniversityKey: "UNI-0001",
                    DepartmentId: "01111001",
                    DepartmentName: "教育學系",
                    Level: "B",
                    Dns: "D",
                    Factor: "L006",
                    Gender: "Female",
                    Count: 6,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1,
                    Class: "學士班",
                    IdentityStatus: "DropOut",
                    DropoutStatus: "StudentInitiatedSuspend"),
            ],
            UniversityRows:
            [
                new StatDropOutStudentStatisticsWritePlanUniversityRow(
                    RptSeq: 0,
                    TemporaryDropOutKey: "DRYRUN-STAT-DROPOUT-UNIVERSITY-000001",
                    DropOutSerialKey: 1,
                    RptMstKey: "PERIOD-113-2",
                    DataSource: "STAT",
                    UniversityKey: "UNI-0001",
                    Level: "B",
                    Dns: "D",
                    Factor: "-",
                    IdentityStatus: "Normal",
                    Gender: "Female",
                    Count: 49,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1,
                    DropoutStatus: "-"),
                new StatDropOutStudentStatisticsWritePlanUniversityRow(
                    RptSeq: 1,
                    TemporaryDropOutKey: "DRYRUN-STAT-DROPOUT-UNIVERSITY-000002",
                    DropOutSerialKey: 1,
                    RptMstKey: "PERIOD-113-2",
                    DataSource: "STAT",
                    UniversityKey: "UNI-0001",
                    Level: "B",
                    Dns: "D",
                    Factor: "L006",
                    IdentityStatus: "DropOut",
                    Gender: "Female",
                    Count: 6,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1,
                    DropoutStatus: "StudentInitiatedSuspend"),
            ]);

    private sealed class StubUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => $"UNI-{universityId}";
    }

    private sealed class StubPeriodResolver : IStatDropOutStudentStatisticsPeriodKeyResolver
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
