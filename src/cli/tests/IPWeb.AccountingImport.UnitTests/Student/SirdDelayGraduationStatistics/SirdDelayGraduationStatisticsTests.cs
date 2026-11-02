using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdDelayGraduationStatisticsTests
{
    /// <summary>
    /// 測試目標：TVEDB raw workbook (學4) 沒有 `學制代碼` 和 `單位類別` 時仍可建立 header map。
    /// </summary>
    [Fact]
    public void Header_map_accepts_tvedb_raw_headers_without_optional_fields()
    {
        string[] headers =
        [
            "學年度", "學期", "學校統計處代碼", "學校名稱", "學院",
            "單位代碼(統計處代碼)", "單位名稱", "學制班別", "性別", "身份類別",
            "延長修業學期數", "小計",
            "因畢業學分未修滿因素", "因未通過畢業門檻(修件)因素", "因修讀雙主修因素",
            "因修讀輔系因素", "因修讀跨校學位因素", "因出國學習因素",
            "因修讀教育學程(學分學程)因素", "因病因素", "因個人因素", "其他因素",
        ];

        var map = SirdDelayGraduationStatisticsHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[SirdDelayGraduationStatisticsField.Year]);
        Assert.Equal(1, map[SirdDelayGraduationStatisticsField.Semester]);
        Assert.Equal(2, map[SirdDelayGraduationStatisticsField.UniversityId]);
        Assert.Equal(4, map[SirdDelayGraduationStatisticsField.CollegeName]);
        Assert.Equal(7, map[SirdDelayGraduationStatisticsField.EducationSystemName]);
        Assert.Equal(8, map[SirdDelayGraduationStatisticsField.Gender]);
        Assert.Equal(9, map[SirdDelayGraduationStatisticsField.Status]);
        Assert.Equal(10, map[SirdDelayGraduationStatisticsField.DelayTime]);
        Assert.Equal(11, map[SirdDelayGraduationStatisticsField.SubTotal]);
        Assert.Equal(12, map[SirdDelayGraduationStatisticsField.NotEnough]);
        Assert.Equal(13, map[SirdDelayGraduationStatisticsField.DoNotPass]);
        Assert.Equal(21, map[SirdDelayGraduationStatisticsField.Other]);
        Assert.False(map.ContainsKey(SirdDelayGraduationStatisticsField.EducationSystemCode));
        Assert.False(map.ContainsKey(SirdDelayGraduationStatisticsField.UnitCategory));
    }

    /// <summary>
    /// 測試目標：HEDB (學26) 的 `因未通過畢業門檻(條件)因素` 別名能被識別。
    /// </summary>
    [Fact]
    public void Header_map_accepts_hedb_donotpass_tiaojian_alias()
    {
        string[] headers =
        [
            "學年度", "學期", "學校代碼", "學校名稱", "學院",
            "單位代碼", "單位名稱", "學制代碼", "學制名稱", "性別", "身份類別",
            "延長修業學期數", "小計",
            "因畢業學分未修滿因素", "因未通過畢業門檻(條件)因素", "因修讀雙主修因素",
            "因修讀輔系因素", "因修讀跨校學位因素", "因出國學習因素",
            "因修讀教育學程(學分學程)因素", "因病因素", "因個人因素", "其他因素", "單位類別",
        ];

        var map = SirdDelayGraduationStatisticsHeaderMapBuilder.Build(headers);

        Assert.Equal(14, map[SirdDelayGraduationStatisticsField.DoNotPass]);
        Assert.Equal(7, map[SirdDelayGraduationStatisticsField.EducationSystemCode]);
        Assert.Equal(23, map[SirdDelayGraduationStatisticsField.UnitCategory]);
    }

    /// <summary>
    /// 測試目標：ParseStatus 正確將中文身份類別轉為 Y/N，並 passthrough HEDB Y/N。
    /// </summary>
    [Theory]
    [InlineData("原住民族學生", "Y")]
    [InlineData("非原住民族學生", "N")]
    [InlineData("Y", "Y")]
    [InlineData("N", "N")]
    public void ParseStatus_converts_identity_to_yn(string input, string expected)
    {
        var result = Assert.Single(SirdDelayGraduationStatisticsRoleTests.RuleCell(SirdDelayGraduationStatisticsField.Status, input, 2).Rows).Status;
        Assert.Equal(expected, result);
    }

    /// <summary>
    /// 測試目標：ParseStatus 空值應拋出 MissingCellValue 錯誤。
    /// </summary>
    [Fact]
    public void ParseStatus_throws_on_blank()
    {
        var ex = Assert.Throws<SirdDelayGraduationStatisticsImportException>(
            () => Assert.Single(SirdDelayGraduationStatisticsRoleTests.RuleCell(SirdDelayGraduationStatisticsField.Status, string.Empty, 3).Rows).Status);
        Assert.Equal("MissingCellValue", ex.Issues[0].Code);
    }

    /// <summary>
    /// 測試目標：ParseDelayTime 空值應拋出錯誤，不能 fallback 為 0。
    /// </summary>
    [Fact]
    public void ParseDelayTime_throws_on_blank_not_zero_fallback()
    {
        var ex = Assert.Throws<SirdDelayGraduationStatisticsImportException>(
            () => Assert.Single(SirdDelayGraduationStatisticsRoleTests.RuleCell(SirdDelayGraduationStatisticsField.DelayTime, string.Empty, 4).Rows).DelayTime);
        Assert.Equal("MissingCellValue", ex.Issues[0].Code);
        Assert.Equal("DelayTime", ex.Issues[0].Field);
    }

    /// <summary>
    /// 測試目標：ParseDelayTime 正常整數值解析正確。
    /// </summary>
    [Fact]
    public void ParseDelayTime_parses_valid_integer()
    {
        Assert.Equal(3, Assert.Single(SirdDelayGraduationStatisticsRoleTests.RuleCell(SirdDelayGraduationStatisticsField.DelayTime, "3", 5).Rows).DelayTime);
    }

    /// <summary>
    /// 測試目標：ApplyBusinessRules 正確解析一筆 TVEDB 資料列，包含 STATUS/DELAY_TIME/gender。
    /// </summary>
    [Fact]
    public void Apply_business_rules_normalizes_tvedb_row()
    {
        var source = CreateTvedbSourceWorkbook();
        var validated = new SirdDelayGraduationStatisticsValidateStage().Execute(source);

        var result = new SirdDelayGraduationStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubEduSystemResolver(),
            new StubRptMstResolver()).Execute(validated);

        var row = Assert.Single(result.Rows);
        Assert.Equal(114, row.Year);
        Assert.Equal(1, row.Semester);
        Assert.Equal("RPTMST1141", row.ReportMasterKey);
        Assert.Equal("TVEDB", row.DataSource);
        Assert.Equal("UNI-0022", row.UniversityKey);
        Assert.Equal("人文社會學院", row.CollegeName);
        Assert.Equal("N/A", row.DepartmentId);
        Assert.Equal("應用外語系", row.DepartmentName);
        Assert.Equal("Female", row.Gender);
        Assert.Equal("N", row.Status);
        Assert.Equal(1, row.DelayTime);
        Assert.Equal(1, row.NotEnough);
        Assert.Equal(0, row.DoNotPass);
        Assert.Equal(0, row.DoubleMajor);
        Assert.Equal(0, row.Minor);
        Assert.Equal(0, row.CrossSchool);
        Assert.Equal(1, row.StudyAbroad);
        Assert.Equal(0, row.TeacherEducationProgram);
        Assert.Equal(0, row.Sick);
        Assert.Equal(0, row.Personal);
        Assert.Equal(0, row.Other);
    }

    /// <summary>
    /// 測試目標：每筆 source row 必須固定展開成 10 筆 factor rows。
    /// </summary>
    [Fact]
    public void Shape_target_expands_single_source_row_into_ten_factors()
    {
        var batch = new SirdDelayGraduationStatisticsShapeTargetStage().Execute(
            new SirdDelayGraduationStatisticsBusinessRulesResult(
            [
                new SirdDelayGraduationStatisticsRow(
                    SourceRowNumber: 2,
                    Year: 114,
                    Semester: 1,
                    ReportMasterKey: "RPTMST1141",
                    DataSource: "TVEDB",
                    UniversityId: "0022",
                    UniversityKey: "UNI-0022",
                    CollegeName: "人文社會學院",
                    DepartmentId: "N/A",
                    DepartmentName: "應用外語系",
                    EducationSystemId: "SYSDET-T4DAY",
                    Gender: "Female",
                    Status: "N",
                    DelayTime: 1,
                    NotEnough: 1,
                    DoNotPass: 0,
                    DoubleMajor: 0,
                    Minor: 0,
                    CrossSchool: 0,
                    StudyAbroad: 1,
                    TeacherEducationProgram: 0,
                    Sick: 0,
                    Personal: 0,
                    Other: 0),
            ],
            "Legacy",
            "Dapper",
            "Dapper"));

        Assert.Equal(10, batch.Rows.Count);
        Assert.Collection(
            batch.Rows,
            row => { Assert.Equal("1", row.Factor); Assert.Equal(1, row.Count); Assert.Equal("N", row.Status); Assert.Equal(1, row.DelayTime); },
            row => { Assert.Equal("2", row.Factor); Assert.Equal(0, row.Count); },
            row => { Assert.Equal("3", row.Factor); Assert.Equal(0, row.Count); },
            row => { Assert.Equal("4", row.Factor); Assert.Equal(0, row.Count); },
            row => { Assert.Equal("5", row.Factor); Assert.Equal(0, row.Count); },
            row => { Assert.Equal("6", row.Factor); Assert.Equal(1, row.Count); },
            row => { Assert.Equal("7", row.Factor); Assert.Equal(0, row.Count); },
            row => { Assert.Equal("8", row.Factor); Assert.Equal(0, row.Count); },
            row => { Assert.Equal("9", row.Factor); Assert.Equal(0, row.Count); },
            row => { Assert.Equal("10", row.Factor); Assert.Equal(0, row.Count); });
    }

    /// <summary>
    /// 測試目標：write plan 必須固定 `DELAY_GRADUATION_SERIAL_KEY = 1`、`HAVE_DATA = Y`、`ACTIVE = N`、`TRX_USER_KEY = Robot`。
    /// </summary>
    [Fact]
    public void Prepare_write_uses_fixed_serial_key_and_defaults()
    {
        var writePlan = new SirdDelayGraduationStatisticsPrepareWriteStage().Execute(
            new SirdDelayGraduationStatisticsPrepareWriteInput(CreateBatch(), DryRun: true));

        Assert.Equal("SIRD_DELAY_GRADUATION_STATISTICS", writePlan.TableName);
        Assert.Equal(10, writePlan.Rows.Count);
        var first = writePlan.Rows[0];
        Assert.Equal(0, first.RptSeq);
        Assert.StartsWith("DRYRUN-SIRD-DELAYGRADUATION-", first.TemporaryDelayGraduationKey);
        Assert.Equal(1, first.DelayGraduationSerialKey);
        Assert.Equal("Y", first.HaveData);
        Assert.Equal("N", first.Active);
        Assert.Equal("Robot", first.TransactionUserKey);
        Assert.Equal(1, first.TransactionUserSerialKey);
        Assert.Equal("COLLEGE_TEST", first.CollegeName);
    }

    /// <summary>
    /// 測試目標：DataTable 欄位名稱必須是 COLLEGE_NAME (非 COLLAGE_NAME)。
    /// </summary>
    [Fact]
    public void DataTable_has_correct_college_name_column()
    {
        var table = SirdDelayGraduationStatisticsDataTable.Create([]);
        var columnNames = table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
        Assert.Contains("COLLEGE_NAME", columnNames);
        Assert.DoesNotContain("COLLAGE_NAME", columnNames);
    }

    /// <summary>
    /// 測試目標：SQL persistence 正確呼叫 SysSequenceService 並 BulkInsert 正確筆數。
    /// </summary>
    [Fact]
    public void Sql_persistence_allocates_sequence_keys_for_all_rows()
    {
        var sequenceService = new RecordingSysSequenceService();
        var dbContext = new RecordingDbContext();
        var persistence = new SqlSirdDelayGraduationStatisticsPersistence(
            new RecordingDbContextFactory(dbContext),
            sequenceService,
            clock: () => new DateTime(2025, 1, 15, 10, 30, 0));

        var writePlan = CreateWritePlan();
        var result = persistence.Commit(
            writePlan,
            new SirdDelayGraduationStatisticsImportRequest(
                FilePath: "技專-學生類.xlsx",
                SheetName: "學4",
                DryRun: false,
                OutputFormat: "json",
                Target: SirdDelayGraduationStatisticsPersistenceTarget.Mssql));

        Assert.Equal(10, sequenceService.LastCount);
        Assert.Single(dbContext.BulkTables);
        Assert.True(dbContext.Committed);
        Assert.Equal(10, result.CommittedRowCount);
        Assert.Equal("mssql", result.Provider);
    }

    private static SirdDelayGraduationStatisticsSourceWorkbook CreateTvedbSourceWorkbook()
        => new(
            "技專-學生類.xlsx",
            "學4",
            [
                "學年度", "學期", "學校統計處代碼", "學校名稱", "學院",
                "單位代碼(統計處代碼)", "單位名稱", "學制班別", "性別", "身份類別",
                "延長修業學期數", "小計",
                "因畢業學分未修滿因素", "因未通過畢業門檻(修件)因素", "因修讀雙主修因素",
                "因修讀輔系因素", "因修讀跨校學位因素", "因出國學習因素",
                "因修讀教育學程(學分學程)因素", "因病因素", "因個人因素", "其他因素",
            ],
            [
                new SirdDelayGraduationStatisticsWorksheetRow(2,
                [
                    "114", "上", "0022", "國立臺灣科技大學", "人文社會學院",
                    string.Empty, "應用外語系", "二技(日)", "女", "非原住民族學生",
                    "1", "1", "1", "0", "0", "0", "0", "1", "0", "0", "0", "0",
                ]),
            ],
            "scanned_flat_headers");

    private static SirdDelayGraduationStatisticsBatch CreateBatch()
        => new(
        [
            new SirdDelayGraduationStatisticsBatchRow("RPTMST1141", "TVEDB", "UNI-0022", "COLLEGE_TEST", "N/A", "N/A", "應用外語系", "SYSDET-T2DAY", "Female", "N", 1, "1", 1),
            new SirdDelayGraduationStatisticsBatchRow("RPTMST1141", "TVEDB", "UNI-0022", "COLLEGE_TEST", "N/A", "N/A", "應用外語系", "SYSDET-T2DAY", "Female", "N", 1, "2", 0),
            new SirdDelayGraduationStatisticsBatchRow("RPTMST1141", "TVEDB", "UNI-0022", "COLLEGE_TEST", "N/A", "N/A", "應用外語系", "SYSDET-T2DAY", "Female", "N", 1, "3", 0),
            new SirdDelayGraduationStatisticsBatchRow("RPTMST1141", "TVEDB", "UNI-0022", "COLLEGE_TEST", "N/A", "N/A", "應用外語系", "SYSDET-T2DAY", "Female", "N", 1, "4", 0),
            new SirdDelayGraduationStatisticsBatchRow("RPTMST1141", "TVEDB", "UNI-0022", "COLLEGE_TEST", "N/A", "N/A", "應用外語系", "SYSDET-T2DAY", "Female", "N", 1, "5", 0),
            new SirdDelayGraduationStatisticsBatchRow("RPTMST1141", "TVEDB", "UNI-0022", "COLLEGE_TEST", "N/A", "N/A", "應用外語系", "SYSDET-T2DAY", "Female", "N", 1, "6", 1),
            new SirdDelayGraduationStatisticsBatchRow("RPTMST1141", "TVEDB", "UNI-0022", "COLLEGE_TEST", "N/A", "N/A", "應用外語系", "SYSDET-T2DAY", "Female", "N", 1, "7", 0),
            new SirdDelayGraduationStatisticsBatchRow("RPTMST1141", "TVEDB", "UNI-0022", "COLLEGE_TEST", "N/A", "N/A", "應用外語系", "SYSDET-T2DAY", "Female", "N", 1, "8", 0),
            new SirdDelayGraduationStatisticsBatchRow("RPTMST1141", "TVEDB", "UNI-0022", "COLLEGE_TEST", "N/A", "N/A", "應用外語系", "SYSDET-T2DAY", "Female", "N", 1, "9", 0),
            new SirdDelayGraduationStatisticsBatchRow("RPTMST1141", "TVEDB", "UNI-0022", "COLLEGE_TEST", "N/A", "N/A", "應用外語系", "SYSDET-T2DAY", "Female", "N", 1, "10", 0),
        ],
        "Legacy",
        "Dapper",
        "Dapper");

    private static SirdDelayGraduationStatisticsWritePlan CreateWritePlan()
        => new SirdDelayGraduationStatisticsPrepareWriteStage().Execute(
            new SirdDelayGraduationStatisticsPrepareWriteInput(CreateBatch(), DryRun: false));

    private sealed class StubUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber)
        {
            Assert.Equal("0022", universityId);
            return "UNI-0022";
        }
    }

    private sealed class StubEduSystemResolver : ISirdDelayGraduationStatisticsEduSystemResolver
    {
        public string Mode => "Dapper";

        public ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber)
        {
            Assert.True(string.IsNullOrWhiteSpace(educationSystemCode));
            Assert.Equal("二技(日)", educationSystemName);
            return new ResolvedEduSystem("SYSDET-T2DAY", "T2DAY", "二技(日)");
        }
    }

    private sealed class StubRptMstResolver : ISirdDelayGraduationStatisticsRptMstKeyResolver
    {
        public string Mode => "Dapper";

        public string Resolve(int year, int semester, int sourceRowNumber)
        {
            Assert.Equal(114, year);
            Assert.Equal(1, semester);
            return "RPTMST1141";
        }
    }

    private sealed class RecordingSysSequenceService : ISysSequenceService
    {
        public int LastCount { get; private set; }

        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
        {
            LastCount = count;
            return Enumerable.Range(1, count).Select(LegacySysSequenceKey.Format).ToArray();
        }
    }

    private sealed class RecordingDbContextFactory(RecordingDbContext context) : IAccountingDbContextFactory
    {
        public IAccountingDbContext Create() => context;
    }

    private sealed class RecordingDbContext : IAccountingDbContext
    {
        private readonly RecordingDbConnection _connection;

        public RecordingDbContext()
        {
            _connection = new RecordingDbConnection(this);
        }

        public int NextRptSeq { get; set; }

        public IDbConnection Connection => _connection;

        public IDbTransaction? Transaction => null;

        public List<DataTable> BulkTables { get; } = [];

        public bool Committed { get; private set; }

        public void BulkInsert(DataTable table) => BulkTables.Add(table);

        public void Commit() => Committed = true;

        public void Dispose()
        {
        }
    }

    private sealed class RecordingDbConnection(RecordingDbContext context) : IDbConnection
    {
        public string ConnectionString { get; set; } = string.Empty;

        public int ConnectionTimeout => 0;

        public string Database => "test";

        public ConnectionState State => ConnectionState.Open;

        public IDbTransaction BeginTransaction() => throw new NotSupportedException();

        public IDbTransaction BeginTransaction(IsolationLevel il) => throw new NotSupportedException();

        public void ChangeDatabase(string databaseName) => throw new NotSupportedException();

        public void Close()
        {
        }

        public IDbCommand CreateCommand() => new RecordingDbCommand(context);

        public void Open()
        {
        }

        public void Dispose()
        {
        }
    }

    private sealed class RecordingDbCommand(RecordingDbContext context) : IDbCommand
    {
        public string CommandText { get; set; } = string.Empty;

        public int CommandTimeout { get; set; }

        public CommandType CommandType { get; set; } = CommandType.Text;

        public IDbConnection? Connection { get; set; }

        public IDataParameterCollection Parameters { get; } = new RecordingDbParameterCollection();

        public IDbTransaction? Transaction { get; set; }

        public UpdateRowSource UpdatedRowSource { get; set; }

        public void Cancel() => throw new NotSupportedException();

        public IDbDataParameter CreateParameter() => throw new NotSupportedException();

        public void Dispose()
        {
        }

        public int ExecuteNonQuery() => throw new NotSupportedException();

        public IDataReader ExecuteReader() => throw new NotSupportedException();

        public IDataReader ExecuteReader(CommandBehavior behavior) => throw new NotSupportedException();

        public object? ExecuteScalar()
        {
            return context.NextRptSeq;
        }

        public void Prepare() => throw new NotSupportedException();
    }

    private sealed class RecordingDbParameterCollection : List<object>, IDataParameterCollection
    {
        public object this[string parameterName]
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public bool Contains(string parameterName) => false;

        public int IndexOf(string parameterName) => -1;

        public void RemoveAt(string parameterName) => throw new NotSupportedException();
    }
}
