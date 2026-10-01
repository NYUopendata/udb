using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdStudySituationStatisticsTests
{
    /// <summary>
    /// 測試目標：TVEDB raw workbook 沒有 `學制代碼` 時仍可建立 header map。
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
            "單位代碼(統計處代碼)",
            "單位名稱",
            "學制班別",
            "性別",
            "校際選課人次",
            "輔系人次",
            "雙主修人次",
            "學分學程人次",
        ];

        var map = SirdStudySituationStatisticsHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[SirdStudySituationStatisticsField.Year]);
        Assert.Equal(1, map[SirdStudySituationStatisticsField.Semester]);
        Assert.Equal(2, map[SirdStudySituationStatisticsField.UniversityId]);
        Assert.Equal(4, map[SirdStudySituationStatisticsField.DepartmentId]);
        Assert.Equal(6, map[SirdStudySituationStatisticsField.EducationSystemName]);
        Assert.Equal(7, map[SirdStudySituationStatisticsField.Gender]);
        Assert.Equal(11, map[SirdStudySituationStatisticsField.CourseCount]);
        Assert.False(map.ContainsKey(SirdStudySituationStatisticsField.EducationSystemCode));
    }

    /// <summary>
    /// 測試目標：legacy equivalence 需保留 `DepartmentId blank => N/A`、`Count blank => 0` 與 gender canonicalization。
    /// </summary>
    [Fact]
    public void Apply_business_rules_normalizes_legacy_fallbacks()
    {
        var source = CreateTvedbSourceWorkbook();
        var validated = new SirdStudySituationStatisticsValidateStage().Execute(source);

        var result = new SirdStudySituationStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubEduSystemResolver(),
            new StubRptMstResolver()).Execute(validated);

        var row = Assert.Single(result.Rows);
        Assert.Equal(113, row.Year);
        Assert.Equal(1, row.Semester);
        Assert.Equal("RPTMST1131", row.ReportMasterKey);
        Assert.Equal("TVEDB", row.DataSource);
        Assert.Equal("UNI-0022", row.UniversityKey);
        Assert.Equal("N/A", row.DepartmentId);
        Assert.Equal("應用外語系", row.DepartmentName);
        Assert.Equal("SYSDET-T4DAY", row.EducationSystemId);
        Assert.Equal("Male", row.Gender);
        Assert.Equal(1, row.InterscholasticCount);
        Assert.Equal(2, row.MinorCount);
        Assert.Equal(3, row.DoubleMajorCount);
        Assert.Equal(0, row.CourseCount);
    }

    /// <summary>
    /// 測試目標：每筆 source row 必須固定展開成 4 筆 study kind target rows。
    /// </summary>
    [Fact]
    public void Shape_target_expands_single_source_row_into_four_study_kinds()
    {
        var batch = new SirdStudySituationStatisticsShapeTargetStage().Execute(
            new SirdStudySituationStatisticsBusinessRulesResult(
            [
                new SirdStudySituationStatisticsRow(
                    SourceRowNumber: 2,
                    Year: 113,
                    Semester: 1,
                    ReportMasterKey: "RPTMST1131",
                    DataSource: "TVEDB",
                    UniversityId: "0022",
                    UniversityKey: "UNI-0022",
                    DepartmentId: "N/A",
                    DepartmentName: "應用外語系",
                    EducationSystemId: "SYSDET-T4DAY",
                    Gender: "Male",
                    InterscholasticCount: 1,
                    MinorCount: 2,
                    DoubleMajorCount: 3,
                    CourseCount: 0),
            ],
            "Legacy",
            "Dapper",
            "Dapper"));

        Assert.Equal(4, batch.Rows.Count);
        Assert.Collection(
            batch.Rows,
            row =>
            {
                Assert.Equal("Interscholastic", row.StudyKind);
                Assert.Equal("Male", row.Gender);
                Assert.Equal(1, row.Count);
            },
            row =>
            {
                Assert.Equal("Minor", row.StudyKind);
                Assert.Equal(2, row.Count);
            },
            row =>
            {
                Assert.Equal("DoubleMajor", row.StudyKind);
                Assert.Equal(3, row.Count);
            },
            row =>
            {
                Assert.Equal("Coures", row.StudyKind);
                Assert.Equal(0, row.Count);
            });
    }

    /// <summary>
    /// 測試目標：write plan 必須固定 `STUDY_SITUATION_SERIAL_KEY = 1` 與 `EXTERNAL_DEPARTMENT_ID = "-"`。
    /// </summary>
    [Fact]
    public void Prepare_write_uses_fixed_serial_key_and_legacy_defaults()
    {
        var writePlan = new SirdStudySituationStatisticsPrepareWriteStage().Execute(
            new SirdStudySituationStatisticsPrepareWriteInput(CreateBatch(), DryRun: true));

        Assert.Equal("SIRD_STUDY_SITUATION_STATISTICS", writePlan.TableName);
        Assert.Equal(4, writePlan.Rows.Count);
        Assert.Collection(
            writePlan.Rows,
            row =>
            {
                Assert.Equal(0, row.RptSeq);
                Assert.Equal("DRYRUN-SIRD-STUDYSITUATION-000001", row.TemporaryStudySituationKey);
                Assert.Equal(1, row.StudySituationSerialKey);
                Assert.Equal("-", row.ExternalDepartmentId);
                Assert.Equal("Interscholastic", row.StudyKind);
            },
            row => Assert.Equal("Minor", row.StudyKind),
            row => Assert.Equal("DoubleMajor", row.StudyKind),
            row =>
            {
                Assert.Equal(3, row.RptSeq);
                Assert.Equal("Coures", row.StudyKind);
                Assert.Equal(1, row.StudySituationSerialKey);
                Assert.Equal("-", row.ExternalDepartmentId);
                Assert.Equal("Robot", row.TransactionUserKey);
                Assert.Equal("Y", row.HaveData);
                Assert.Equal("N", row.Active);
            });
    }

    /// <summary>
    /// 測試目標：JSON artifact 需輸出 study-situation schema 與新 write-plan 欄位名稱。
    /// </summary>
    [Fact]
    public void Json_persistence_writes_study_situation_artifact()
    {
        var artifactPath = Path.Combine(Path.GetTempPath(), $"student-study-situation-{Guid.NewGuid():N}.json");
        var persistence = new JsonSirdStudySituationStatisticsPersistence();
        var request = new SirdStudySituationStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學6、7、8",
            DryRun: true,
            OutputFormat: "json",
            Target: SirdStudySituationStatisticsPersistenceTarget.Json,
            OutputPath: artifactPath);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("json", result.Provider);
        Assert.False(result.HasDatabaseSideEffects);
        using var document = JsonDocument.Parse(File.ReadAllText(artifactPath));
        var root = document.RootElement;
        Assert.Equal(
            "ipweb.student.student-sird-study-situation-statistics.persistence-artifact.v1",
            root.GetProperty("schema").GetString());
        Assert.Equal(
            "DRYRUN-SIRD-STUDYSITUATION-000001",
            root.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("temporaryStudySituationKey").GetString());
        Assert.Equal(
            "Interscholastic",
            root.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("studyKind").GetString());
    }

    /// <summary>
    /// 測試目標：DataTable 欄位需對齊 target schema，並保留 `STUDEY_KIND` / `COUNT`。
    /// </summary>
    [Fact]
    public void Data_table_matches_target_schema()
    {
        var table = SirdStudySituationStatisticsDataTable.Create(
        [
            new SirdStudySituationStatisticsDataModel(
                RPT_SEQ: 18,
                STUDY_SITUATION_KEY: "000000000001",
                STUDY_SITUATION_SERIAL_KEY: 1,
                RPT_MST_KEY: "RPTMST1131",
                DATA_SOURCE: "TVEDB",
                UNIVERSITY_KEY: "UNI-0022",
                ISCED_ID: "N/A",
                EXTERNAL_DEPARTMENT_ID: "-",
                DEPARTMENT_ID: "N/A",
                DEPARTMENT_NAME: "應用外語系",
                SYSTEM_ID: "SYSDET-T4DAY",
                STUDEY_KIND: "Coures",
                GENDER: "Male",
                COUNT: 0,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/05/29 09:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1),
        ]);

        Assert.Equal(
        [
            "RPT_SEQ",
            "STUDY_SITUATION_KEY",
            "STUDY_SITUATION_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "ISCED_ID",
            "EXTERNAL_DEPARTMENT_ID",
            "DEPARTMENT_ID",
            "DEPARTMENT_NAME",
            "SYSTEM_ID",
            "STUDEY_KIND",
            "GENDER",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName).ToArray());
        Assert.Equal("Coures", table.Rows[0]["STUDEY_KIND"]);
        Assert.Equal(0, table.Rows[0]["COUNT"]);
    }

    /// <summary>
    /// 測試目標：MSSQL persistence 必須以展開後 row count 申請 `SEQ_RPT` keys。
    /// </summary>
    [Fact]
    public void Sql_persistence_uses_expanded_row_count_for_seq_rpt_allocation()
    {
        var context = new RecordingDbContext
        {
            NextRptSeq = 18,
        };
        var sequenceService = new RecordingSysSequenceService();
        var persistence = new SqlSirdStudySituationStatisticsPersistence(
            new RecordingDbContextFactory(context),
            sequenceService,
            () => new DateTime(2026, 5, 29, 9, 0, 0));
        var request = new SirdStudySituationStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學6、7、8",
            DryRun: false,
            OutputFormat: "json",
            Target: SirdStudySituationStatisticsPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.Equal(4, sequenceService.LastCount);
        Assert.True(context.Committed);
        Assert.Single(context.BulkTables);
        Assert.Equal(4, context.BulkTables[0].Rows.Count);
        Assert.Equal(18, context.BulkTables[0].Rows[0]["RPT_SEQ"]);
        Assert.Equal(21, context.BulkTables[0].Rows[3]["RPT_SEQ"]);
        Assert.Equal("Interscholastic", context.BulkTables[0].Rows[0]["STUDEY_KIND"]);
        Assert.Equal("Coures", context.BulkTables[0].Rows[3]["STUDEY_KIND"]);
        Assert.Equal(1, context.BulkTables[0].Rows[0]["STUDY_SITUATION_SERIAL_KEY"]);
        Assert.Equal("2026/05/29 09:00:00", context.BulkTables[0].Rows[0]["TRX_DATE"]);
        Assert.Contains(context.ExecutedCommandTexts, static text => text.Contains("MAX([RPT_SEQ])", StringComparison.Ordinal));
    }

    private static SirdStudySituationStatisticsSourceWorkbook CreateTvedbSourceWorkbook()
        => new(
            "/mnt/openinfo/114/技專/學生類.xlsx",
            "學6、7、8",
            [
                "學年度",
                "學期",
                "學校代碼(統計處)",
                "學校名稱",
                "單位代碼(統計處代碼)",
                "單位名稱",
                "學制班別",
                "性別",
                "校際選課人次",
                "輔系人次",
                "雙主修人次",
                "學分學程人次",
            ],
            [
                new SirdStudySituationStatisticsWorksheetRow(2,
                [
                    "113",
                    "上",
                    "0022",
                    "國立臺灣科技大學",
                    string.Empty,
                    "應用外語系",
                    "四技(日)",
                    "男",
                    "1",
                    "2",
                    "3",
                    string.Empty,
                ]),
            ],
            "scanned_flat_headers");

    private static SirdStudySituationStatisticsBatch CreateBatch()
        => new(
        [
            new SirdStudySituationStatisticsBatchRow("RPTMST1131", "TVEDB", "UNI-0022", "N/A", "N/A", "應用外語系", "SYSDET-T4DAY", "Interscholastic", "Male", 1) { ExternalDepartmentId = "-" },
            new SirdStudySituationStatisticsBatchRow("RPTMST1131", "TVEDB", "UNI-0022", "N/A", "N/A", "應用外語系", "SYSDET-T4DAY", "Minor", "Male", 2) { ExternalDepartmentId = "-" },
            new SirdStudySituationStatisticsBatchRow("RPTMST1131", "TVEDB", "UNI-0022", "N/A", "N/A", "應用外語系", "SYSDET-T4DAY", "DoubleMajor", "Male", 3) { ExternalDepartmentId = "-" },
            new SirdStudySituationStatisticsBatchRow("RPTMST1131", "TVEDB", "UNI-0022", "N/A", "N/A", "應用外語系", "SYSDET-T4DAY", "Coures", "Male", 0) { ExternalDepartmentId = "-" },
        ],
        "Legacy",
        "Dapper",
        "Dapper");

    private static SirdStudySituationStatisticsWritePlan CreateWritePlan()
        => new SirdStudySituationStatisticsPrepareWriteStage().Execute(
            new SirdStudySituationStatisticsPrepareWriteInput(CreateBatch(), DryRun: false));

    private sealed class StubUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber)
        {
            Assert.Equal("0022", universityId);
            return "UNI-0022";
        }
    }

    private sealed class StubEduSystemResolver : ISirdStudySituationStatisticsEduSystemResolver
    {
        public string Mode => "Dapper";

        public ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber)
        {
            Assert.True(string.IsNullOrWhiteSpace(educationSystemCode));
            Assert.Equal("四技(日)", educationSystemName);
            return new ResolvedEduSystem("SYSDET-T4DAY", "T4DAY", "四技(日)");
        }
    }

    private sealed class StubRptMstResolver : ISirdStudySituationStatisticsRptMstKeyResolver
    {
        public string Mode => "Dapper";

        public string Resolve(int year, int semester, int sourceRowNumber)
        {
            Assert.Equal(113, year);
            Assert.Equal(1, semester);
            return "RPTMST1131";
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
