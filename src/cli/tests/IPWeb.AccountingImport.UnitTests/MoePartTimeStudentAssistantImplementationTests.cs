using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class MoePartTimeStudentAssistantImplementationTests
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
            "工讀助學金純助學型人數",
            "工讀助學金純助學型金額",
            "工讀助學金純助學型時數",
            "工讀助學金勞僱型人數",
            "工讀助學金勞僱型金額",
            "工讀助學金勞僱型時數",
            "工讀助學金附服務負擔型人數",
            "工讀助學金附服務負擔型金額",
            "工讀助學金附服務負擔型時數",
            "生活助學金純助學型人數",
            "生活助學金純助學型金額",
            "生活助學金純助學型時數",
            "生活助學金附服務負擔型人數",
            "生活助學金附服務負擔型金額",
            "生活助學金附服務負擔型時數",
        ];

        var map = MoePartTimeStudentAssistantImplementationHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[MoePartTimeStudentAssistantImplementationField.Year]);
        Assert.Equal(3, map[MoePartTimeStudentAssistantImplementationField.UniversityId]);
        Assert.Equal(5, map[MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceCount]);
        Assert.Equal(19, map[MoePartTimeStudentAssistantImplementationField.LivingServiceObligationHour]);
    }

    [Fact]
    public void Apply_business_rules_coerces_null_to_zero_and_expands_five_detail_rows()
    {
        var source = new MoePartTimeStudentAssistantImplementationSourceWorkbook(
            "/mnt/openinfo/114/高教司/(1階)【學18、學19】兼任助理-3.xlsx",
            "學18",
            MoePartTimeStudentAssistantImplementationHeaderMapBuilder.LegacyHeaders,
            [
                new MoePartTimeStudentAssistantImplementationWorksheetRow(5,
                [
                    "113",
                    "公立",
                    "一般大學",
                    "0001",
                    "國立政治大學",
                    "NULL",
                    "NULL",
                    "NULL",
                    "4227",
                    "9592",
                    "42",
                    "4272",
                    "11673",
                    "51",
                    "",
                    "",
                    "",
                    "341",
                    "7613",
                    "18",
                ]),
            ],
            "importexcel_flat_headers");

        var validated = new MoePartTimeStudentAssistantImplementationValidateStage().Execute(source);
        var ruled = new MoePartTimeStudentAssistantImplementationApplyBusinessRulesStage(new StubUniversityResolver()).Execute(validated);
        Assert.Single(ruled.Rows);
        var business = new MoePartTimeStudentAssistantImplementationShapeTargetStage().Execute(ruled);

        Assert.Equal(5, business.Rows.Count);
        Assert.Equal(
        [
            ("工讀助學金", "純助學型", 0, 0m, 0m, "HEDB", "UNI-0001"),
            ("工讀助學金", "勞僱型", 4227, 9592m, 42m, "HEDB", "UNI-0001"),
            ("工讀助學金", "附服務負擔型", 4272, 11673m, 51m, "HEDB", "UNI-0001"),
            ("生活助學金", "純助學型", 0, 0m, 0m, "HEDB", "UNI-0001"),
            ("生活助學金", "附服務負擔型", 341, 7613m, 18m, "HEDB", "UNI-0001"),
        ],
        business.Rows.Select(static row => (row.Category, row.Type, row.Count, row.NT, row.Hour, row.DataSource, row.UniversityKey)).ToArray());
    }

    [Fact]
    public void Infer_data_source_uses_full_path_tokens_and_rejects_ambiguous_filename()
    {
        Assert.Equal("HEDB", InferDataSource("/mnt/openinfo/114/高教司/(1階)【學18、學19】兼任助理-3.xlsx"));
        Assert.Equal("TVEDB", InferDataSource("/mnt/openinfo/114/技職司/(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx"));

        var ex = Assert.Throws<MoePartTimeStudentAssistantImplementationImportException>(
            () => InferDataSource("(1階)【學18、學19】兼任助理-3.xlsx"));
        Assert.Equal("UnsupportedDataSource", ex.Issues.Single().Code);
    }

    [Fact]
    public void Data_model_member_names_match_table_columns()
    {
        var parameters = typeof(MoePartTimeStudentAssistantImplementationDataModel)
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
            "CATEGORY",
            "TYPE",
            "COUNT",
            "NT",
            "HOUR",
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
        var table = MoePartTimeStudentAssistantImplementationDataTable.Create(
        [
            new MoePartTimeStudentAssistantImplementationDataModel(
                RPT_SEQ: 0,
                ASSISTANT_IMPLEMENTATION_KEY: "000000000001",
                ASSISTANT_IMPLEMENTATION_SERIAL_KEY: 1,
                YEAR: 113,
                DATA_SOURCE: "HEDB",
                UNIVERSITY_KEY: "UNI-0001",
                CATEGORY: "工讀助學金",
                TYPE: "勞僱型",
                COUNT: 4227,
                NT: 9592m,
                HOUR: 42m,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/05/27 10:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1),
        ]);

        Assert.Equal("dbo.MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "ASSISTANT_IMPLEMENTATION_KEY",
            "ASSISTANT_IMPLEMENTATION_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "CATEGORY",
            "TYPE",
            "COUNT",
            "NT",
            "HOUR",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal(12, table.Columns["ASSISTANT_IMPLEMENTATION_KEY"]!.MaxLength);
        Assert.False(table.Columns["COUNT"]!.AllowDBNull);
        Assert.False(table.Columns["NT"]!.AllowDBNull);
        Assert.False(table.Columns["HOUR"]!.AllowDBNull);
    }

    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"moe-part-time-student-assistant-implementation-artifact-{Guid.NewGuid():N}.json");
        var persistence = new JsonMoePartTimeStudentAssistantImplementationPersistence();
        var plan = CreateWritePlan();
        var request = new MoePartTimeStudentAssistantImplementationImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學18",
            DryRun: true,
            OutputFormat: "json",
            Target: MoePartTimeStudentAssistantImplementationPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.student.student-moe-part-time-student-assistant-implementation.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION", root.GetProperty("writePlan").GetProperty("tableName").GetString());
            Assert.Equal("DRYRUN-MOE-PART-TIME-STUDENT-ASSISTANT-IMPLEMENTATION-000001", root.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("temporaryAssistantImplementationKey").GetString());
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
        var persistence = new SqlMoePartTimeStudentAssistantImplementationPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 5, 27, 10, 0, 0));
        var request = new MoePartTimeStudentAssistantImplementationImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學18",
            DryRun: false,
            OutputFormat: "json",
            Target: MoePartTimeStudentAssistantImplementationPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Single(context.BulkTables);
        Assert.Equal("dbo.MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION", context.BulkTables[0].TableName);
        Assert.Equal("000000000001", context.BulkTables[0].Rows[0]["ASSISTANT_IMPLEMENTATION_KEY"]);
        Assert.Equal("2026/05/27 10:00:00", context.BulkTables[0].Rows[0]["TRX_DATE"]);
    }

    [Fact]
    public void Sql_persistence_offsets_rpt_seq_when_target_table_already_has_rows()
    {
        var context = new RecordingDbContext { NextRptSeq = 370 };
        var persistence = new SqlMoePartTimeStudentAssistantImplementationPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 5, 27, 10, 0, 0));
        var request = new MoePartTimeStudentAssistantImplementationImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學18",
            DryRun: false,
            OutputFormat: "json",
            Target: MoePartTimeStudentAssistantImplementationPersistenceTarget.Mssql);

        persistence.Commit(CreateWritePlan(), request);

        Assert.Equal(370, context.BulkTables[0].Rows[0]["RPT_SEQ"]);
    }

    [Fact]
    public void Late_RPT_SEQ_overflow_fails_before_any_Bulk_or_Commit()
    {
        var context = new RecordingDbContext { NextRptSeq = int.MaxValue };
        var persistence = new SqlMoePartTimeStudentAssistantImplementationPersistence(new RecordingDbContextFactory(context), new StubSysSequenceService());
        var plan = CreateWritePlan();
        plan = plan with { Rows = [plan.Rows[0], plan.Rows[0] with { RptSeq = 1 }] };
        Assert.Throws<OverflowException>(() => persistence.Commit(plan, new("input.xlsx", null, false, "json", MoePartTimeStudentAssistantImplementationPersistenceTarget.Mssql)));
        Assert.Empty(context.BulkTables);
        Assert.False(context.Committed);
    }

    [Fact]
    public void Legal_maximum_RPT_SEQ_remains_accepted()
    {
        var context = new RecordingDbContext { NextRptSeq = int.MaxValue };
        var persistence = new SqlMoePartTimeStudentAssistantImplementationPersistence(new RecordingDbContextFactory(context), new StubSysSequenceService());
        persistence.Commit(CreateWritePlan(), new("input.xlsx", null, false, "json", MoePartTimeStudentAssistantImplementationPersistenceTarget.Mssql));
        Assert.Equal(int.MaxValue, Assert.Single(context.BulkTables).Rows[0]["RPT_SEQ"]);
        Assert.True(context.Committed);
    }

    private static MoePartTimeStudentAssistantImplementationWritePlan CreateWritePlan()
        => new(
            TableName: "MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            Rows:
            [
                new MoePartTimeStudentAssistantImplementationWritePlanRow(
                    RptSeq: 0,
                    TemporaryAssistantImplementationKey: "DRYRUN-MOE-PART-TIME-STUDENT-ASSISTANT-IMPLEMENTATION-000001",
                    AssistantImplementationSerialKey: 1,
                    Year: 113,
                    DataSource: "HEDB",
                    UniversityKey: "UNI-0001",
                    Category: "工讀助學金",
                    Type: "勞僱型",
                    Count: 4227,
                    NT: 9592m,
                    Hour: 42m,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);

    private static MoePartTimeStudentAssistantImplementationBusinessRulesResult ParseSource(string filePath, string? workingMonth = null)
    {
        string[] cells = ["113", "公立", "一般大學", "0001", "A", "0", "12.5", "1.235", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13"];
        var source = new MoePartTimeStudentAssistantImplementationSourceWorkbook(filePath, "Sheet1", MoePartTimeStudentAssistantImplementationHeaderMapBuilder.LegacyHeaders, [new(5, cells)], "importexcel_flat_headers");
        return new MoePartTimeStudentAssistantImplementationApplyBusinessRulesStage(new StubUniversityResolver()).Execute(new MoePartTimeStudentAssistantImplementationValidateStage().Execute(source));
    }

    private static string InferDataSource(string path) => ParseSource(path).Rows[0].DataSource;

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

        public IDataParameterCollection Parameters { get; } = new FakeParameterCollection();

        public IDbTransaction? Transaction { get; set; }

        public UpdateRowSource UpdatedRowSource { get; set; }

        public void Cancel()
        {
        }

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

    private sealed class FakeParameterCollection : List<object>, IDataParameterCollection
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
