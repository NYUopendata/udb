using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class MoePartTimeStudentAssistantAvgSalaryTests
{
    [Fact]
    public void Header_map_accepts_school_statistics_alias_and_flattened_headers()
    {
        string[] headers =
        [
            "學年度",
            "設立別",
            "學校類別",
            "學校統計處代碼",
            "學校名稱",
            "工作月數",
            "獎助生月支領金額人數月領3,000元以下",
            "獎助生月支領金額人數月領3,001~6,000元以下",
            "獎助生月支領金額人數月領6,001~9,000元以下",
            "獎助生月支領金額人數月領9,001~基本工資一半以下",
            "獎助生月支領金額人數月領基本工資一半以上~未達基本工資以下",
            "獎助生月支領金額人數月領基本工資以上",
            "勞僱型學生兼任助理月支領金額人數月領3,000元以下",
            "勞僱型學生兼任助理月支領金額人數月領3,001~6,000元以下",
            "勞僱型學生兼任助理月支領金額人數月領6,001~9,000元以下",
            "勞僱型學生兼任助理月支領金額人數月領9,001~基本工資一半以下",
            "勞僱型學生兼任助理月支領金額人數月領基本工資一半以上~未達基本工資以下",
            "勞僱型學生兼任助理月支領金額人數月領基本工資以上",
        ];

        var map = MoePartTimeStudentAssistantAvgSalaryHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[MoePartTimeStudentAssistantAvgSalaryField.Year]);
        Assert.Equal(3, map[MoePartTimeStudentAssistantAvgSalaryField.UniversityId]);
        Assert.Equal(5, map[MoePartTimeStudentAssistantAvgSalaryField.WorkingMonth]);
        Assert.Equal(6, map[MoePartTimeStudentAssistantAvgSalaryField.AwardBelow3000Count]);
        Assert.Equal(17, map[MoePartTimeStudentAssistantAvgSalaryField.LaborBaseAndAboveCount]);
    }

    [Fact]
    public void Apply_business_rules_coerces_null_to_zero_canonicalizes_month_and_expands_twelve_detail_rows()
    {
        var source = new MoePartTimeStudentAssistantAvgSalarySourceWorkbook(
            "/mnt/openinfo/114/高教司/(1階)【學18、學19】兼任助理-3.xlsx",
            "學19",
            MoePartTimeStudentAssistantAvgSalaryHeaderMapBuilder.LegacyHeaders,
            [
                new MoePartTimeStudentAssistantAvgSalaryWorksheetRow(5,
                [
                    "113",
                    "公立",
                    "一般大學",
                    "0001",
                    "國立政治大學",
                    "12 個月",
                    "NULL",
                    "1",
                    "2",
                    "3",
                    "4",
                    "5",
                    "",
                    "6",
                    "7",
                    "8",
                    "9",
                    "10",
                ]),
            ],
            "importexcel_flat_headers");

        var validated = new MoePartTimeStudentAssistantAvgSalaryValidateStage().Execute(source);
        var ruled = new MoePartTimeStudentAssistantAvgSalaryApplyBusinessRulesStage(new StubUniversityResolver()).Execute(validated);
        Assert.Single(ruled.Rows);
        var business = new MoePartTimeStudentAssistantAvgSalaryShapeTargetStage().Execute(ruled);

        Assert.Equal(12, business.Rows.Count);
        Assert.Equal(
        [
            ("獎助生", "3000", 0, "12個月內", "HEDB", "UNI-0001"),
            ("獎助生", "6000", 1, "12個月內", "HEDB", "UNI-0001"),
            ("獎助生", "9000", 2, "12個月內", "HEDB", "UNI-0001"),
            ("獎助生", "9000-half", 3, "12個月內", "HEDB", "UNI-0001"),
            ("獎助生", "half-base", 4, "12個月內", "HEDB", "UNI-0001"),
            ("獎助生", "base", 5, "12個月內", "HEDB", "UNI-0001"),
            ("勞僱型學生兼任助理", "3000", 0, "12個月內", "HEDB", "UNI-0001"),
            ("勞僱型學生兼任助理", "6000", 6, "12個月內", "HEDB", "UNI-0001"),
            ("勞僱型學生兼任助理", "9000", 7, "12個月內", "HEDB", "UNI-0001"),
            ("勞僱型學生兼任助理", "9000-half", 8, "12個月內", "HEDB", "UNI-0001"),
            ("勞僱型學生兼任助理", "half-base", 9, "12個月內", "HEDB", "UNI-0001"),
            ("勞僱型學生兼任助理", "base", 10, "12個月內", "HEDB", "UNI-0001"),
        ],
        business.Rows.Select(static row => (row.AssistantType, row.SalaryType, row.Count, row.WorkingMonth, row.DataSource, row.UniversityKey)).ToArray());
    }

    [Theory]
    [InlineData("1個月", "1個月")]
    [InlineData("1 個月", "1個月")]
    [InlineData("12個月", "12個月內")]
    [InlineData("12 個月", "12個月內")]
    [InlineData("12個月內", "12個月內")]
    public void Normalize_working_month_canonicalizes_raw_literals(string rawValue, string expected)
        => Assert.Equal(expected, NormalizeWorkingMonth(rawValue, 5));

    [Fact]
    public void Infer_data_source_uses_full_path_tokens_and_rejects_ambiguous_filename()
    {
        Assert.Equal("HEDB", InferDataSource("/mnt/openinfo/114/高教司/(1階)【學18、學19】兼任助理-3.xlsx"));
        Assert.Equal("TVEDB", InferDataSource("/mnt/openinfo/114/技職司/(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx"));

        var ex = Assert.Throws<MoePartTimeStudentAssistantAvgSalaryImportException>(
            () => InferDataSource("(1階)【學18、學19】兼任助理-3.xlsx"));
        Assert.Equal("UnsupportedDataSource", ex.Issues.Single().Code);
    }

    [Fact]
    public void Data_model_member_names_match_table_columns()
    {
        var parameters = typeof(MoePartTimeStudentAssistantAvgSalaryDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "ASSISTANT_IMPLEMENTATION_KEY",
            "ASSISTANT_IMPLEMENTATION_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "WORKING_MONTH",
            "ASSISTANT_TYPE",
            "SALARY_TYPE",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    [Fact]
    public void Data_table_uses_target_table_column_shape()
    {
        var table = MoePartTimeStudentAssistantAvgSalaryDataTable.Create(
        [
            new MoePartTimeStudentAssistantAvgSalaryDataModel(
                RPT_SEQ: 0,
                ASSISTANT_IMPLEMENTATION_KEY: "000000000001",
                ASSISTANT_IMPLEMENTATION_SERIAL_KEY: 1,
                YEAR: 113,
                DATA_SOURCE: "HEDB",
                UNIVERSITY_KEY: "UNI-0001",
                WORKING_MONTH: "12個月內",
                ASSISTANT_TYPE: "獎助生",
                SALARY_TYPE: "base",
                COUNT: 4227,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/05/27 10:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1),
        ]);

        Assert.Equal("dbo.MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "ASSISTANT_IMPLEMENTATION_KEY",
            "ASSISTANT_IMPLEMENTATION_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "WORKING_MONTH",
            "ASSISTANT_TYPE",
            "SALARY_TYPE",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal(12, table.Columns["ASSISTANT_IMPLEMENTATION_KEY"]!.MaxLength);
        Assert.Equal(20, table.Columns["WORKING_MONTH"]!.MaxLength);
        Assert.False(table.Columns["COUNT"]!.AllowDBNull);
    }

    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"moe-part-time-student-assistant-avg-salary-artifact-{Guid.NewGuid():N}.json");
        var persistence = new JsonMoePartTimeStudentAssistantAvgSalaryPersistence();
        var plan = CreateWritePlan();
        var request = new MoePartTimeStudentAssistantAvgSalaryImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學19",
            DryRun: true,
            OutputFormat: "json",
            Target: MoePartTimeStudentAssistantAvgSalaryPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.student.student-moe-part-time-student-assistant-avg-salary.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY", root.GetProperty("writePlan").GetProperty("tableName").GetString());
            Assert.Equal("DRYRUN-MOE-PART-TIME-STUDENT-ASSISTANT-AVG-SALARY-000001", root.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("temporaryAssistantImplementationKey").GetString());
        }
        finally
        {
            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }
        }
    }

    [Fact]
    public void Sql_persistence_allocates_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlMoePartTimeStudentAssistantAvgSalaryPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 5, 27, 10, 0, 0));
        var request = new MoePartTimeStudentAssistantAvgSalaryImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學19",
            DryRun: false,
            OutputFormat: "json",
            Target: MoePartTimeStudentAssistantAvgSalaryPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Single(context.BulkTables);
        Assert.Equal("dbo.MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY", context.BulkTables[0].TableName);
        Assert.Equal("000000000001", context.BulkTables[0].Rows[0]["ASSISTANT_IMPLEMENTATION_KEY"]);
        Assert.Equal("12個月內", context.BulkTables[0].Rows[0]["WORKING_MONTH"]);
        Assert.Equal("2026/05/27 10:00:00", context.BulkTables[0].Rows[0]["TRX_DATE"]);
    }

    [Fact]
    public void Sql_persistence_offsets_rpt_seq_when_target_table_already_has_rows()
    {
        var context = new RecordingDbContext { NextRptSeq = 370 };
        var persistence = new SqlMoePartTimeStudentAssistantAvgSalaryPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 5, 27, 10, 0, 0));
        var request = new MoePartTimeStudentAssistantAvgSalaryImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學19",
            DryRun: false,
            OutputFormat: "json",
            Target: MoePartTimeStudentAssistantAvgSalaryPersistenceTarget.Mssql);

        persistence.Commit(CreateWritePlan(), request);

        Assert.Equal(370, context.BulkTables[0].Rows[0]["RPT_SEQ"]);
    }

    [Fact]
    public void Late_RPT_SEQ_overflow_fails_before_any_Bulk_or_Commit()
    {
        var context = new RecordingDbContext { NextRptSeq = int.MaxValue };
        var persistence = new SqlMoePartTimeStudentAssistantAvgSalaryPersistence(new RecordingDbContextFactory(context), new StubSysSequenceService());
        var plan = CreateWritePlan();
        plan = plan with { Rows = [plan.Rows[0], plan.Rows[0] with { RptSeq = 1 }] };
        Assert.Throws<OverflowException>(() => persistence.Commit(plan, new("input.xlsx", null, false, "json", MoePartTimeStudentAssistantAvgSalaryPersistenceTarget.Mssql)));
        Assert.Empty(context.BulkTables);
        Assert.False(context.Committed);
    }

    [Fact]
    public void Legal_maximum_RPT_SEQ_remains_accepted()
    {
        var context = new RecordingDbContext { NextRptSeq = int.MaxValue };
        var persistence = new SqlMoePartTimeStudentAssistantAvgSalaryPersistence(new RecordingDbContextFactory(context), new StubSysSequenceService());
        persistence.Commit(CreateWritePlan(), new("input.xlsx", null, false, "json", MoePartTimeStudentAssistantAvgSalaryPersistenceTarget.Mssql));
        Assert.Equal(int.MaxValue, Assert.Single(context.BulkTables).Rows[0]["RPT_SEQ"]);
        Assert.True(context.Committed);
    }

    private static MoePartTimeStudentAssistantAvgSalaryWritePlan CreateWritePlan()
        => new(
            TableName: "MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            Rows:
            [
                new MoePartTimeStudentAssistantAvgSalaryWritePlanRow(
                    RptSeq: 0,
                    TemporaryAssistantImplementationKey: "DRYRUN-MOE-PART-TIME-STUDENT-ASSISTANT-AVG-SALARY-000001",
                    AssistantImplementationSerialKey: 1,
                    Year: 113,
                    DataSource: "HEDB",
                    UniversityKey: "UNI-0001",
                    WorkingMonth: "12個月內",
                    AssistantType: "獎助生",
                    SalaryType: "base",
                    Count: 4227,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);

    private static MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult ParseSource(string filePath, string? workingMonth = null)
    {
        string[] cells = ["113", "公立", "一般大學", "0001", "A", "12個月", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11"];
        if (workingMonth is not null) cells[5] = workingMonth;
        var source = new MoePartTimeStudentAssistantAvgSalarySourceWorkbook(filePath, "Sheet1", MoePartTimeStudentAssistantAvgSalaryHeaderMapBuilder.LegacyHeaders, [new(5, cells)], "importexcel_flat_headers");
        return new MoePartTimeStudentAssistantAvgSalaryApplyBusinessRulesStage(new StubUniversityResolver()).Execute(new MoePartTimeStudentAssistantAvgSalaryValidateStage().Execute(source));
    }

    private static string InferDataSource(string path) => ParseSource(path).Rows[0].DataSource;

    private static string NormalizeWorkingMonth(string raw, int row) => ParseSource("/tmp/高教司/input.xlsx", raw).Rows[0].WorkingMonth;

    private sealed class StubUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => $"UNI-{universityId}";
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
