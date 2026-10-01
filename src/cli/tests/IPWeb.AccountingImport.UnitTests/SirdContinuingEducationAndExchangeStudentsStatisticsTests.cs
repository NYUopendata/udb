using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsTests
{
    /// <summary>
    /// 測試目標：header map 可接受 TVEDB workbook aliases，且 `學制代碼` 為選填欄位。
    /// </summary>
    [Fact]
    public void Header_map_accepts_tvedb_aliases_and_optional_system_code()
    {
        string[] headers =
        [
            "學年度",
            "學期",
            "學校代碼(統計處)",
            "學校名稱",
            "學院",
            "單位代碼(統計處)",
            "單位名稱",
            "學制班別",
            "對方學校(機構)國別(地區)代碼",
            "對方學校(機構)國別(地區)",
            "對方學校(機構)名稱-中文名稱",
            "對方學校(機構)名稱-英文名稱",
            "出國進修、交流期間",
            "本國學生-男",
            "本國學生-女",
        ];

        var map = SirdContinuingEducationAndExchangeStudentsStatisticsHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[SirdContinuingEducationAndExchangeStudentsStatisticsField.Year]);
        Assert.Equal(1, map[SirdContinuingEducationAndExchangeStudentsStatisticsField.Semester]);
        Assert.Equal(2, map[SirdContinuingEducationAndExchangeStudentsStatisticsField.UniversityId]);
        Assert.Equal(5, map[SirdContinuingEducationAndExchangeStudentsStatisticsField.DepartmentId]);
        Assert.Equal(7, map[SirdContinuingEducationAndExchangeStudentsStatisticsField.EducationSystemName]);
        Assert.Equal(8, map[SirdContinuingEducationAndExchangeStudentsStatisticsField.NationId]);
        Assert.Equal(13, map[SirdContinuingEducationAndExchangeStudentsStatisticsField.MaleCount]);
        Assert.False(map.ContainsKey(SirdContinuingEducationAndExchangeStudentsStatisticsField.EducationSystemCode));
    }

    /// <summary>
    /// 測試目標：business rule 會把 TVEDB 名稱型 category 轉成 code，並在缺少華語中心欄位時補 `-`。
    /// </summary>
    [Fact]
    public void Apply_business_rules_normalizes_tvedb_date_type_and_default_learn_chinese()
    {
        var source = new SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook(
            "/mnt/openinfo/114/技專/學生類.xlsx",
            "學5",
            [
                "學年度",
                "學期",
                "學校代碼(統計處)",
                "學校名稱",
                "學院",
                "單位代碼(統計處)",
                "單位名稱",
                "學制班別",
                "對方學校(機構)國別(地區)代碼",
                "對方學校(機構)國別(地區)",
                "對方學校(機構)名稱-中文名稱",
                "對方學校(機構)名稱-英文名稱",
                "出國進修、交流期間",
                "本國學生-男",
                "本國學生-女",
            ],
            [
                new SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow(2,
                [
                    "113",
                    "上",
                    "0022",
                    "國立臺灣科技大學",
                    "人文社會學院",
                    "02311003",
                    "應用外語系",
                    "四技(日)",
                    "013",
                    "日本",
                    "九州大學",
                    "Kyushu University",
                    "就讀一學期(含)以上未滿一學年(修讀學分者)",
                    "0",
                    "1",
                ]),
            ],
            "importexcel_flat_headers");

        var validated = new SirdContinuingEducationAndExchangeStudentsStatisticsValidateStage().Execute(source);
        var business = new SirdContinuingEducationAndExchangeStudentsStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubEduSystemResolver(),
            new StubRptMstResolver()).Execute(validated);

        Assert.Single(business.Rows);
        Assert.Equal(
            (113, 1, "RPTMST1131", "TVEDB", "UNI-0022", "人文社會學院", "02311003", "應用外語系", "SYSDET-T4DAY", "013", "九州大學", "Kyushu University", "003", "-", 0, 1),
            business.Rows.Select(static row => (
                row.Year,
                row.Semester,
                row.ReportMasterKey,
                row.DataSource,
                row.UniversityKey,
                row.CollegeName,
                row.DepartmentId,
                row.DepartmentName,
                row.EducationSystemId,
                row.NationId,
                row.CooperationName,
                row.CooperationEnglishName,
                row.DateType,
                row.LearnChinese,
                row.MaleCount,
                row.FemaleCount)).Single());
    }

    /// <summary>
    /// 測試目標：date type 可接受 HEDB code 與 TVEDB 中文名稱兩種格式。
    /// </summary>
    [Theory]
    [InlineData("001", "001")]
    [InlineData("003", "003")]
    [InlineData("個人身份選讀生", "009")]
    [InlineData("就讀一學年(含)以上(修讀學分者)", "001")]
    public void Normalize_date_type_accepts_code_and_name_variants(string rawValue, string expected)
        => Assert.Equal(expected, Assert.Single(SirdContinuingEducationAndExchangeStudentsStatisticsRoleTests.RuleCell(SirdContinuingEducationAndExchangeStudentsStatisticsField.DateType, rawValue, 1).Rows).DateType);

    /// <summary>
    /// 測試目標：semester parser 可接受 `上/下/1/2`。
    /// </summary>
    [Theory]
    [InlineData("上", 1)]
    [InlineData("下", 2)]
    [InlineData("1", 1)]
    [InlineData("2", 2)]
    public void Parse_semester_accepts_legacy_and_numeric_tokens(string rawValue, int expected)
        => Assert.Equal(expected, Assert.Single(SirdContinuingEducationAndExchangeStudentsStatisticsRoleTests.RuleCell(SirdContinuingEducationAndExchangeStudentsStatisticsField.Semester, rawValue, 1).Rows).Semester);

    /// <summary>
    /// 測試目標：learn-Chinese flag 在缺值時補 `-`，並支援 legacy 是/否。
    /// </summary>
    [Theory]
    [InlineData("", "-")]
    [InlineData(" ", "-")]
    [InlineData("是", "Y")]
    [InlineData("否", "N")]
    [InlineData("-", "-")]
    public void Normalize_learn_chinese_defaults_or_maps_legacy_tokens(string rawValue, string expected)
        => Assert.Equal(expected, Assert.Single(SirdContinuingEducationAndExchangeStudentsStatisticsRoleTests.RuleCell(SirdContinuingEducationAndExchangeStudentsStatisticsField.LearnChinese, rawValue, 1).Rows).LearnChinese);

    /// <summary>
    /// 測試目標：data model ctor 參數名稱與 target raw table 欄位一致。
    /// </summary>
    [Fact]
    public void Data_model_member_names_match_table_columns()
    {
        var parameters = typeof(SirdContinuingEducationAndExchangeStudentsStatisticsDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "EXCHANGE_STUDENTS_KEY",
            "EXCHANGE_STUDENTS_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "COLLEGE_NAME",
            "ISCED_ID",
            "EXTERNAL_DEPARTMENT_ID",
            "DEPARTMENT_ID",
            "DEPARTMENT_NAME",
            "SYSTEM_ID",
            "NATION",
            "COOPERATION_NAME",
            "COOPERATION_E_NAME",
            "DATE_TYPE",
            "LEARN_CHINESE",
            "GENDER",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    /// <summary>
    /// 測試目標：DataTable schema 對齊 target table 欄位型別與長度。
    /// </summary>
    [Fact]
    public void Data_table_uses_target_table_column_shape()
    {
        var table = SirdContinuingEducationAndExchangeStudentsStatisticsDataTable.Create(
        [
            new SirdContinuingEducationAndExchangeStudentsStatisticsDataModel(
                RPT_SEQ: 0,
                EXCHANGE_STUDENTS_KEY: "000000000001",
                EXCHANGE_STUDENTS_SERIAL_KEY: 1,
                RPT_MST_KEY: "RPTMST1131",
                DATA_SOURCE: "HEDB",
                UNIVERSITY_KEY: "UNI-0001",
                COLLEGE_NAME: "文學院",
                ISCED_ID: "02322008",
                EXTERNAL_DEPARTMENT_ID: "",
                DEPARTMENT_ID: "02322008",
                DEPARTMENT_NAME: "中國文學系",
                SYSTEM_ID: "SYSDET-RB1",
                NATION: "425",
                COOPERATION_NAME: "加州州立大學溪口分校",
                COOPERATION_E_NAME: "CALIFORNIA STATE UNIVERSITY, CHICO",
                DATE_TYPE: "003",
                LEARN_CHINESE: "-",
                GENDER: "Male",
                COUNT: 1,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/05/28 10:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1),
        ]);

        Assert.Equal("dbo.SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "EXCHANGE_STUDENTS_KEY",
            "EXCHANGE_STUDENTS_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "COLLEGE_NAME",
            "ISCED_ID",
            "EXTERNAL_DEPARTMENT_ID",
            "DEPARTMENT_ID",
            "DEPARTMENT_NAME",
            "SYSTEM_ID",
            "NATION",
            "COOPERATION_NAME",
            "COOPERATION_E_NAME",
            "DATE_TYPE",
            "LEARN_CHINESE",
            "GENDER",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal(12, table.Columns["EXCHANGE_STUDENTS_KEY"]!.MaxLength);
        Assert.Equal(200, table.Columns["COOPERATION_NAME"]!.MaxLength);
        Assert.Equal(40, table.Columns["GENDER"]!.MaxLength);
        Assert.False(table.Columns["DEPARTMENT_ID"]!.AllowDBNull);
        Assert.True(table.Columns["COOPERATION_NAME"]!.AllowDBNull);
        Assert.False(table.Columns["COUNT"]!.AllowDBNull);
    }

    /// <summary>
    /// 測試目標：JSON persistence 產出 artifact，且不產生資料庫 side effects。
    /// </summary>
    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"sird-contedu-artifact-{Guid.NewGuid():N}.json");
        var persistence = new JsonSirdContinuingEducationAndExchangeStudentsStatisticsPersistence();
        var plan = CreateWritePlan();
        var request = new SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學8(上下)",
            DryRun: true,
            OutputFormat: "json",
            Target: SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.student.student-sird-continuing-education-and-exchange-students-statistics.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS", root.GetProperty("writePlan").GetProperty("tableName").GetString());
            Assert.Equal("DRYRUN-SIRD-CONTEDU-000001", root.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("temporaryExchangeStudentsKey").GetString());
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
    /// 測試目標：SQL persistence 會配置 SEQ_RPT key、套用 RPT_SEQ offset，並 bulk insert/commit。
    /// </summary>
    [Fact]
    public void Sql_persistence_allocates_keys_offsets_rpt_seq_and_commits()
    {
        var context = new RecordingDbContext { NextRptSeq = 18 };
        var persistence = new SqlSirdContinuingEducationAndExchangeStudentsStatisticsPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 5, 28, 10, 0, 0));
        var request = new SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學8(上下)",
            DryRun: false,
            OutputFormat: "json",
            Target: SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Single(context.BulkTables);
        Assert.Equal("dbo.SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS", context.BulkTables[0].TableName);
        Assert.Equal(18, context.BulkTables[0].Rows[0]["RPT_SEQ"]);
        Assert.Equal("000000000001", context.BulkTables[0].Rows[0]["EXCHANGE_STUDENTS_KEY"]);
        Assert.Equal("RPTMST1131", context.BulkTables[0].Rows[0]["RPT_MST_KEY"]);
        Assert.Equal("-", context.BulkTables[0].Rows[0]["LEARN_CHINESE"]);
        Assert.Equal("Male", context.BulkTables[0].Rows[0]["GENDER"]);
        Assert.Equal("2026/05/28 10:00:00", context.BulkTables[0].Rows[0]["TRX_DATE"]);
        Assert.Contains(context.ExecutedCommandTexts, static text => text.Contains("MAX([RPT_SEQ])", StringComparison.Ordinal));
    }

    private static SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan CreateWritePlan()
        => new(
            TableName: "SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            EducationSystemResolutionMode: "Dapper",
            ReportMasterResolutionMode: "Dapper",
            Rows:
            [
                new SirdContinuingEducationAndExchangeStudentsStatisticsWritePlanRow(
                    RptSeq: 0,
                    TemporaryExchangeStudentsKey: "DRYRUN-SIRD-CONTEDU-000001",
                    ExchangeStudentsSerialKey: 1,
                    ReportMasterKey: "RPTMST1131",
                    DataSource: "HEDB",
                    UniversityKey: "UNI-0001",
                    CollegeName: "文學院",
                    IscedId: "02322008",
                    ExternalDepartmentId: "",
                    DepartmentId: "02322008",
                    DepartmentName: "中國文學系",
                    SystemId: "SYSDET-RB1",
                    Nation: "425",
                    CooperationName: "加州州立大學溪口分校",
                    CooperationEnglishName: "CALIFORNIA STATE UNIVERSITY, CHICO",
                    DateType: "003",
                    LearnChinese: "-",
                    Gender: "Male",
                    Count: 1,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);

    private sealed class StubUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber)
        {
            Assert.Equal("0022", universityId);
            return "UNI-0022";
        }
    }

    private sealed class StubEduSystemResolver : ISirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver
    {
        public string Mode => "Dapper";

        public ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber)
        {
            Assert.True(string.IsNullOrWhiteSpace(educationSystemCode));
            Assert.Equal("四技(日)", educationSystemName);
            return new ResolvedEduSystem("SYSDET-T4DAY", "T4DAY", "四技(日)");
        }
    }

    private sealed class StubRptMstResolver : ISirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver
    {
        public string Mode => "Dapper";

        public string Resolve(int year, int semester, int sourceRowNumber)
        {
            Assert.Equal(113, year);
            Assert.Equal(1, semester);
            return "RPTMST1131";
        }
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
        private readonly RecordingDbConnection _connection;

        public RecordingDbContext()
        {
            _connection = new RecordingDbConnection(this);
        }

        public int NextRptSeq { get; set; }

        public IDbConnection Connection => _connection;

        public IDbTransaction? Transaction => null;

        public List<DataTable> BulkTables { get; } = [];

        public List<string> ExecutedCommandTexts { get; } = [];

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
            context.ExecutedCommandTexts.Add(CommandText);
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
