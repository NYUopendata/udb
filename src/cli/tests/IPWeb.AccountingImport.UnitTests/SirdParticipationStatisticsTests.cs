using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdParticipationStatisticsTests
{
    /// <summary>
    /// 測試目標：header map 可接受統計處學校代碼、學制班別與 legacy typo 欄位別名。
    /// </summary>
    [Fact]
    public void Header_map_accepts_statistics_aliases_and_legacy_typo_headers()
    {
        string[] headers =
        [
            "學年度",
            "學校代碼(統計處)",
            "學校名稱",
            "學制班別",
            "學生在學情況",
            "參與競獲獎人次",
            "學生論文出版及展演活動篇數(場數)",
            "學生論文出版及展演活動人次",
            "在學學生出席國際會議人次",
        ];

        var map = SirdParticipationStatisticsHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[SirdParticipationStatisticsField.Year]);
        Assert.Equal(1, map[SirdParticipationStatisticsField.UniversityId]);
        Assert.Equal(3, map[SirdParticipationStatisticsField.EducationSystemName]);
        Assert.Equal(5, map[SirdParticipationStatisticsField.CompetitionCount]);
        Assert.Equal(8, map[SirdParticipationStatisticsField.InternationalConferenceCount]);
        Assert.False(map.ContainsKey(SirdParticipationStatisticsField.EducationSystemCode));
    }

    /// <summary>
    /// 測試目標：Rules正規化在學狀態與預設系所欄位，Shape展開四筆 participation 明細。
    /// </summary>
    [Fact]
    public void Apply_business_rules_canonicalizes_status_and_expands_four_detail_rows()
    {
        var source = new SirdParticipationStatisticsSourceWorkbook(
            "/mnt/openinfo/114/技專/學生類.xlsx",
            "學15",
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "學制班別",
                "學生在學情況",
                "參與競賽獲獎人次",
                "學生論文出版及展演活動-篇數(場數)",
                "學生論文出版及展演活動-人次",
                "在學學生出席國際會議人次",
            ],
            [
                new SirdParticipationStatisticsWorksheetRow(2,
                [
                    "113",
                    "0001",
                    "國立政治大學",
                    "博士班",
                    "當學年度畢業生",
                    "6",
                    "80",
                    "42",
                    "0",
                ]),
            ],
            "importexcel_flat_headers");

        var validated = new SirdParticipationStatisticsValidateStage().Execute(source);
        var business = new SirdParticipationStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubEduSystemResolver(),
            new StubRptMstResolver()).Execute(validated);

        Assert.Single(business.Rows);
        var shaped = new SirdParticipationStatisticsShapeTargetStage().Execute(business);
        Assert.Equal(
        [
            ("RPTMST1132", "TVEDB", "UNI-0001", "-", "-", "SYSDET-RD1", "GRADUATE", "Competition", "-", "-", 6),
            ("RPTMST1132", "TVEDB", "UNI-0001", "-", "-", "SYSDET-RD1", "GRADUATE", "Thesis", "-", "ARTICLES", 80),
            ("RPTMST1132", "TVEDB", "UNI-0001", "-", "-", "SYSDET-RD1", "GRADUATE", "Thesis", "-", "PUBLISHING", 42),
            ("RPTMST1132", "TVEDB", "UNI-0001", "-", "-", "SYSDET-RD1", "GRADUATE", "InternationalConference", "-", "-", 0),
        ],
        shaped.Rows.Select(static row => (
            row.ReportMasterKey,
            row.DataSource,
            row.UniversityKey,
            row.DepartmentId,
            row.DepartmentName,
            row.SystemId,
            row.InSchool,
            row.Item,
            row.Area,
            row.Articles,
            row.Count)).ToArray());
    }

    /// <summary>
    /// 測試目標：在學狀態 parser 將中文與英文代碼正規化為 legacy target code。
    /// </summary>
    [Theory]
    [InlineData("在學學生", "INSTUDY")]
    [InlineData("當學年度畢業生", "GRADUATE")]
    [InlineData("INSTUDY", "INSTUDY")]
    [InlineData("graduate", "GRADUATE")]
    public void Normalize_in_school_status_canonicalizes_supported_literals(string rawValue, string expected)
        => Assert.Equal(expected, ParsingRules(ParsingSource("/tmp/高教/input.xlsx", rawValue)).Rows[0].InSchool);

    /// <summary>
    /// 測試目標：data source inference 依完整路徑辨識高教/技專來源，並拒絕模糊檔名。
    /// </summary>
    [Fact]
    public void Infer_data_source_uses_full_path_tokens_and_rejects_ambiguous_filename()
    {
        Assert.Equal("HEDB", ParsingRules(ParsingSource("/mnt/openinfo/114/校庫/114【校庫】學生類.xlsx")).Rows[0].DataSource);
        Assert.Equal("TVEDB", ParsingRules(ParsingSource("/mnt/openinfo/114/技專/學生類.xlsx")).Rows[0].DataSource);

        var ex = Assert.Throws<SirdParticipationStatisticsImportException>(
            () => ParsingRules(ParsingSource("學生類.xlsx")).Rows[0].DataSource);
        Assert.Equal("UnsupportedDataSource", ex.Issues.Single().Code);
    }

    /// <summary>
    /// 測試目標：data model ctor 參數名稱與 target raw table 欄位一致。
    /// </summary>
    [Fact]
    public void Data_model_member_names_match_table_columns()
    {
        var parameters = typeof(SirdParticipationStatisticsDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "STUDENT_PARTICIPATE_KEY",
            "STUDENT_PARTICIPATE_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "ISCED_ID",
            "DEPARTMENT_NAME",
            "SYSTEM_ID",
            "IN_SCHOOL",
            "ITEM",
            "AREA",
            "ARTICLES",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    /// <summary>
    /// 測試目標：DataTable schema 對齊 SIRD_PARTICIPATION_STATISTICS 欄位型別與長度。
    /// </summary>
    [Fact]
    public void Data_table_uses_target_table_column_shape()
    {
        var table = SirdParticipationStatisticsDataTable.Create(
        [
            new SirdParticipationStatisticsDataModel(
                RPT_SEQ: 0,
                STUDENT_PARTICIPATE_KEY: "000000000001",
                STUDENT_PARTICIPATE_SERIAL_KEY: 1,
                RPT_MST_KEY: "RPTMST1132",
                DATA_SOURCE: "HEDB",
                UNIVERSITY_KEY: "UNI-0001",
                ISCED_ID: "-",
                DEPARTMENT_NAME: "-",
                SYSTEM_ID: "SYSDET-RD1",
                IN_SCHOOL: "INSTUDY",
                ITEM: "Competition",
                AREA: "-",
                ARTICLES: "-",
                COUNT: 6,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/05/27 10:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1),
        ]);

        Assert.Equal("dbo.SIRD_PARTICIPATION_STATISTICS", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "STUDENT_PARTICIPATE_KEY",
            "STUDENT_PARTICIPATE_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "ISCED_ID",
            "DEPARTMENT_NAME",
            "SYSTEM_ID",
            "IN_SCHOOL",
            "ITEM",
            "AREA",
            "ARTICLES",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal(12, table.Columns["STUDENT_PARTICIPATE_KEY"]!.MaxLength);
        Assert.Equal(100, table.Columns["DEPARTMENT_NAME"]!.MaxLength);
        Assert.Equal(30, table.Columns["ITEM"]!.MaxLength);
        Assert.True(table.Columns["ISCED_ID"]!.AllowDBNull);
        Assert.False(table.Columns["COUNT"]!.AllowDBNull);
    }

    /// <summary>
    /// 測試目標：JSON persistence 產出 artifact，且不產生資料庫 side effects。
    /// </summary>
    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"sird-participation-artifact-{Guid.NewGuid():N}.json");
        var persistence = new JsonSirdParticipationStatisticsPersistence();
        var plan = CreateWritePlan();
        var request = new SirdParticipationStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學19",
            DryRun: true,
            OutputFormat: "json",
            Target: SirdParticipationStatisticsPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.student.student-sird-participation-statistics.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("SIRD_PARTICIPATION_STATISTICS", root.GetProperty("writePlan").GetProperty("tableName").GetString());
            Assert.Equal("DRYRUN-SIRD-PARTICIPATION-000001", root.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("temporaryStudentParticipateKey").GetString());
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
    /// 測試目標：SQL persistence 以 SEQ_RPT 配 key、bulk insert 並成功 commit。
    /// </summary>
    [Fact]
    public void Sql_persistence_allocates_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlSirdParticipationStatisticsPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 5, 27, 10, 0, 0));
        var request = new SirdParticipationStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學19",
            DryRun: false,
            OutputFormat: "json",
            Target: SirdParticipationStatisticsPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Single(context.BulkTables);
        Assert.Equal("dbo.SIRD_PARTICIPATION_STATISTICS", context.BulkTables[0].TableName);
        Assert.Equal("000000000001", context.BulkTables[0].Rows[0]["STUDENT_PARTICIPATE_KEY"]);
        Assert.Equal("RPTMST1132", context.BulkTables[0].Rows[0]["RPT_MST_KEY"]);
        Assert.Equal("Competition", context.BulkTables[0].Rows[0]["ITEM"]);
        Assert.Equal("2026/05/27 10:00:00", context.BulkTables[0].Rows[0]["TRX_DATE"]);
    }

    /// <summary>
    /// 測試目標：SQL persistence 會以現有 MAX(RPT_SEQ)+1 作為 offset。
    /// </summary>
    [Fact]
    public void Sql_persistence_offsets_rpt_seq_when_target_table_already_has_rows()
    {
        var context = new RecordingDbContext { NextRptSeq = 370 };
        var persistence = new SqlSirdParticipationStatisticsPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 5, 27, 10, 0, 0));
        var request = new SirdParticipationStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學19",
            DryRun: false,
            OutputFormat: "json",
            Target: SirdParticipationStatisticsPersistenceTarget.Mssql);

        persistence.Commit(CreateWritePlan(), request);

        Assert.Equal(370, context.BulkTables[0].Rows[0]["RPT_SEQ"]);
    }

    private static SirdParticipationStatisticsWritePlan CreateWritePlan()
        => new(
            TableName: "SIRD_PARTICIPATION_STATISTICS",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            EducationSystemResolutionMode: "Dapper",
            ReportMasterResolutionMode: "Dapper",
            Rows:
            [
                new SirdParticipationStatisticsWritePlanRow(
                    RptSeq: 0,
                    TemporaryStudentParticipateKey: "DRYRUN-SIRD-PARTICIPATION-000001",
                    StudentParticipateSerialKey: 1,
                    ReportMasterKey: "RPTMST1132",
                    DataSource: "HEDB",
                    UniversityKey: "UNI-0001",
                    DepartmentId: "-",
                    DepartmentName: "-",
                    SystemId: "SYSDET-RD1",
                    InSchool: "INSTUDY",
                    Item: "Competition",
                    Area: "-",
                    Articles: "-",
                    Count: 6,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);

    private static SirdParticipationStatisticsSourceWorkbook ParsingSource(string path, string status="在學學生")=>new(path,"Sheet1",["學年度","學校代碼","學制名稱","學生在學情況","參與競賽獲獎人次","學生論文出版及展演活動-篇數(場數)","學生論文出版及展演活動-人次","在學學生出席國際會議人次"],[new(9,["113","0001","博士班",status,"0","17","42","99"])],"importexcel_flat_headers");
    private static SirdParticipationStatisticsBusinessRulesResult ParsingRules(SirdParticipationStatisticsSourceWorkbook s)=>new SirdParticipationStatisticsApplyBusinessRulesStage(new StubUniversityResolver(), new StubEduSystemResolver(), new StubRptMstResolver()).Execute(new SirdParticipationStatisticsValidateStage().Execute(s));
    private sealed class StubUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => $"UNI-{universityId}";
    }

    private sealed class StubEduSystemResolver : ISirdParticipationEduSystemResolver
    {
        public string Mode => "Dapper";

        public ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber)
        {
            Assert.True(string.IsNullOrWhiteSpace(educationSystemCode));
            Assert.Equal("博士班", educationSystemName);
            return new ResolvedEduSystem("SYSDET-RD1", "RD1", "博士班");
        }
    }

    private sealed class StubRptMstResolver : ISirdParticipationRptMstKeyResolver
    {
        public string Mode => "Dapper";

        public string Resolve(int year, int semester, int sourceRowNumber)
        {
            Assert.Equal(113, year);
            Assert.Equal(2, semester);
            return "RPTMST1132";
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

        public IDataParameterCollection Parameters { get; } = new RecordingDataParameterCollection();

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

        public object ExecuteScalar() => context.NextRptSeq;

        public void Prepare()
        {
        }
    }

    private sealed class RecordingDataParameterCollection : List<object>, IDataParameterCollection
    {
        public bool Contains(string parameterName) => false;

        public int IndexOf(string parameterName) => -1;

        public void RemoveAt(string parameterName)
        {
        }

        object? IDataParameterCollection.this[string parameterName]
        {
            get => null;
            set { }
        }
    }
}
