using System.Data;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoTests
{
    /// <summary>
    /// 測試目標：header map 可接受統計處欄位名稱與學位欄位的 workbook 變體。
    /// </summary>
    [Fact]
    public void Header_map_accepts_statistics_aliases_and_degree_header_variants()
    {
        string[] headers =
        [
            "學年度",
            "學校代碼(統計處)",
            "學校名稱",
            "學院",
            "單位代碼(統計處)",
            "單位名稱",
            "學制班別",
            "學籍分組",
            "畢業授予學位-中文名稱",
            "畢業授予學位-英文名稱-全稱",
            "畢業授予學位-英文名稱-簡稱",
            "畢業生數-小計",
            "畢業生數-男",
            "畢業生數-女",
        ];

        var map = SirdCollegeGrandPeopleStatisticsAndDegreeInfoHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.Year]);
        Assert.Equal(1, map[SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.UniversityId]);
        Assert.Equal(4, map[SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentId]);
        Assert.Equal(6, map[SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.EducationSystemName]);
        Assert.Equal(8, map[SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DegreeChineseName]);
        Assert.Equal(12, map[SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.MaleCount]);
        Assert.False(map.ContainsKey(SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.EducationSystemCode));
    }

    /// <summary>
    /// 測試目標：business rule 會補空白學籍分組為 `-`、英文簡稱去空白，並保留系所/學位欄位。
    /// </summary>
    [Fact]
    public void Apply_business_rules_canonicalizes_blank_group_and_short_name_spacing()
    {
        var source = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook(
            "/mnt/openinfo/114/技專/學生類.xlsx",
            "學2-3(大漢也要匯)",
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "學院",
                "單位代碼(統計處)",
                "單位名稱",
                "學制班別",
                "學籍分組",
                "畢業授予學位-中文名稱",
                "畢業授予學位-英文名稱-全稱",
                "畢業授予學位-英文名稱-簡稱",
                "畢業生數-男",
                "畢業生數-女",
            ],
            [
                new SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow(2,
                [
                    "113",
                    "0022",
                    "國立臺灣科技大學",
                    "人文社會學院",
                    "01116002",
                    "數位學習與教育研究所",
                    "博士班",
                    "",
                    "理學博士學位",
                    "Doctor of Philosophy",
                    "Ph. D.",
                    "2",
                    "1",
                ]),
            ],
            "importexcel_flat_headers");

        var validated = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidateStage().Execute(source);
        var business = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubEduSystemResolver()).Execute(validated);

        Assert.Single(business.Rows);
        Assert.Equal(
            (113, "TVEDB", "UNI-0022", "人文社會學院", "01116002", "數位學習與教育研究所", "SYSDET-RD1", "-", "理學博士學位", "Doctor of Philosophy", "Ph.D.", 2, 1),
            business.Rows.Select(static row => (
                row.Year,
                row.DataSource,
                row.UniversityKey,
                row.CollegeName,
                row.DepartmentId,
                row.DepartmentName,
                row.EducationSystemId,
                row.DepartmentGroup,
                row.DegreeChineseName,
                row.DegreeEnglishName,
                row.DegreeEnglishShortName,
                row.MaleCount,
                row.FemaleCount)).Single());
    }

    /// <summary>
    /// 測試目標：data source inference 依完整路徑辨識高教/技專來源，並拒絕模糊檔名。
    /// </summary>
    [Fact]
    public void Duplicate_eight_part_key_keeps_first_row_and_reports_excluded_row()
    {
        // Legacy IsExist parity: same school/college/ISCED/name/system/group/Chinese+English degree; counts and short name may differ.
        var first = new[] { "114", "1286", "護理學院", "09131003", "護理科", "博士班", "護理學副學士", "Associate of Nursing", "(A.N.)", "22", "163", "" };
        var second = (string[])first.Clone(); second[8] = "A.N."; second[9] = "34"; second[10] = "330";
        var other = (string[])first.Clone(); other[7] = "Associate of Science";
        var source = ParsingSource("/mnt/技專/學生類.xlsx") with { Rows = [new(3331, first), new(3332, second), new(3333, other)] };
        var result = ParsingRules(source);
        Assert.Equal(new[] { 3331, 3333 }, result.Rows.Select(r => r.SourceRowNumber));
        var d = Assert.Single(result.Diagnostics ?? []);
        Assert.Equal(("DuplicateRowExcluded", 3332), (d.Code, d.SourceRowNumber));
        Assert.Contains("保留第3331列", d.Message);
    }

    [Fact]
    public void Duplicate_diagnostics_flow_to_batch_and_write_plan()
    {
        var row = new[] { "114", "0001", "學院", "ISCED", "系所", "博士班", "學位", "degree", "D", "1", "2", "" };
        var result = ParsingRules(ParsingSource("/mnt/技專/學生類.xlsx") with { Rows = [new(2, row), new(3, row)] });
        var batch = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoShapeTargetStage().Execute(result);
        var plan = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteStage().Execute(new(batch, true));
        Assert.Single(plan.Rows);
        Assert.Equal(result.Diagnostics, plan.Diagnostics);
    }

    [Fact]
    public void Infer_data_source_uses_full_path_tokens_and_rejects_ambiguous_filename()
    {
        Assert.Equal("HEDB", ParsingRules(ParsingSource("/mnt/openinfo/114/校庫/114【校庫】學生類.xlsx")).Rows[0].DataSource);
        Assert.Equal("TVEDB", ParsingRules(ParsingSource("/mnt/openinfo/114/技專/學生類.xlsx")).Rows[0].DataSource);

        var ex = Assert.Throws<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException>(
            () => ParsingRules(ParsingSource("學生類.xlsx")).Rows[0].DataSource);
        Assert.Equal("UnsupportedDataSource", ex.Issues.Single().Code);
    }

    /// <summary>
    /// 測試目標：data model ctor 參數名稱與 target raw table 欄位一致。
    /// </summary>
    [Fact]
    public void Data_model_member_names_match_table_columns()
    {
        var parameters = typeof(SirdCollegeGrandPeopleStatisticsAndDegreeInfoDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "ACADEMIC_YEAR",
            "UNIVERSITY_KEY",
            "COLLEGE_NAME",
            "ISCED_ID",
            "DEPARTMENT_NAME",
            "EDU_SYSTEM_ID",
            "DEPARTMENT_GROUP",
            "DEGREE_CHINESE_NAME",
            "DEGREE_ENGLISH_NAME",
            "DEGREE_ENGLISH_SHORT_NAME",
            "GRADUATION_MALE_COUNT",
            "GRADUATION_FEMALE_COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "DATA_SOURCE",
        ], parameters);
    }

    /// <summary>
    /// 測試目標：DataTable schema 對齊 SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO 欄位型別與長度。
    /// </summary>
    [Fact]
    public void Data_table_uses_target_table_column_shape()
    {
        var table = SirdCollegeGrandPeopleStatisticsAndDegreeInfoDataTable.Create(
        [
            new SirdCollegeGrandPeopleStatisticsAndDegreeInfoDataModel(
                RPT_SEQ: 0,
                ACADEMIC_YEAR: 113,
                UNIVERSITY_KEY: "UNI-0001",
                COLLEGE_NAME: "文學院",
                ISCED_ID: "02322008",
                DEPARTMENT_NAME: "中國文學系",
                EDU_SYSTEM_ID: "SYSDET-RB1",
                DEPARTMENT_GROUP: "-",
                DEGREE_CHINESE_NAME: "文學學士",
                DEGREE_ENGLISH_NAME: "Bachelor of Arts",
                DEGREE_ENGLISH_SHORT_NAME: "B.A.",
                GRADUATION_MALE_COUNT: 20,
                GRADUATION_FEMALE_COUNT: 48,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/05/27 10:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1,
                DATA_SOURCE: "HEDB"),
        ]);

        Assert.Equal("dbo.SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "ACADEMIC_YEAR",
            "UNIVERSITY_KEY",
            "COLLEGE_NAME",
            "ISCED_ID",
            "DEPARTMENT_NAME",
            "EDU_SYSTEM_ID",
            "DEPARTMENT_GROUP",
            "DEGREE_CHINESE_NAME",
            "DEGREE_ENGLISH_NAME",
            "DEGREE_ENGLISH_SHORT_NAME",
            "GRADUATION_MALE_COUNT",
            "GRADUATION_FEMALE_COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "DATA_SOURCE",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal(150, table.Columns["DEPARTMENT_NAME"]!.MaxLength);
        Assert.Equal(75, table.Columns["DEPARTMENT_GROUP"]!.MaxLength);
        Assert.Equal(800, table.Columns["DEGREE_ENGLISH_SHORT_NAME"]!.MaxLength);
        Assert.False(table.Columns["ISCED_ID"]!.AllowDBNull);
        Assert.True(table.Columns["DEGREE_CHINESE_NAME"]!.AllowDBNull);
        Assert.False(table.Columns["GRADUATION_MALE_COUNT"]!.AllowDBNull);
    }

    /// <summary>
    /// 測試目標：JSON persistence 產出 artifact，且不產生資料庫 side effects。
    /// </summary>
    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"sird-college-grand-artifact-{Guid.NewGuid():N}.json");
        var persistence = new JsonSirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence();
        var plan = CreateWritePlan();
        var request = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學2-3(大漢也要匯)",
            DryRun: true,
            OutputFormat: "json",
            Target: SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.student.student-sird-college-grand-people-statistics-and-degree-info.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO", root.GetProperty("writePlan").GetProperty("tableName").GetString());
            Assert.Equal("UNI-0001", root.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("universityKey").GetString());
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
    /// 測試目標：SQL persistence 會 bulk insert 並成功 commit，且 `RPT_SEQ` 會依現有 offset 遞增。
    /// </summary>
    [Fact]
    public void Sql_persistence_commits_rows_and_offsets_rpt_seq()
    {
        var context = new RecordingDbContext { NextRptSeq = 370 };
        var persistence = new SqlSirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence(
            new RecordingDbContextFactory(context),
            () => new DateTime(2026, 5, 27, 10, 0, 0));
        var request = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學2-3(大漢也要匯)",
            DryRun: false,
            OutputFormat: "json",
            Target: SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Single(context.BulkTables);
        Assert.Equal("dbo.SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO", context.BulkTables[0].TableName);
        Assert.Equal(370, context.BulkTables[0].Rows[0]["RPT_SEQ"]);
        Assert.Equal("UNI-0001", context.BulkTables[0].Rows[0]["UNIVERSITY_KEY"]);
        Assert.Equal("B.A.", context.BulkTables[0].Rows[0]["DEGREE_ENGLISH_SHORT_NAME"]);
        Assert.Equal("2026/05/27 10:00:00", context.BulkTables[0].Rows[0]["TRX_DATE"]);
    }

    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan CreateWritePlan()
        => new(
            TableName: "SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            EducationSystemResolutionMode: "Dapper",
            Rows:
            [
                new SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlanRow(
                    RptSeq: 0,
                    Year: 113,
                    DataSource: "HEDB",
                    UniversityKey: "UNI-0001",
                    CollegeName: "文學院",
                    DepartmentId: "02322008",
                    DepartmentName: "中國文學系",
                    EducationSystemId: "SYSDET-RB1",
                    DepartmentGroup: "-",
                    DegreeChineseName: "文學學士",
                    DegreeEnglishName: "Bachelor of Arts",
                    DegreeEnglishShortName: "B.A.",
                    GraduationMaleCount: 20,
                    GraduationFemaleCount: 48,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);

    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook ParsingSource(string path, string status="在學學生")=>new(path,"Sheet1",["學年度","學校代碼","學院","單位代碼","單位名稱","學制名稱","畢業授予學位中文名稱","畢業授予學位英文名稱全稱","畢業授予學位英文名稱簡稱","畢業總人數男","畢業總人數女","學籍分組"],[new(9,["113","0001","學院","ISCED","系所","博士班","學位","degree","P h.\tD.","0","17",""])],"importexcel_flat_headers");
    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult ParsingRules(SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook s)=>new SirdCollegeGrandPeopleStatisticsAndDegreeInfoApplyBusinessRulesStage(new StubUniversityResolver(), new StubEduSystemResolver()).Execute(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidateStage().Execute(s));
    private sealed class StubUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => $"UNI-{universityId}";
    }

    private sealed class StubEduSystemResolver : ISirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver
    {
        public string Mode => "Dapper";

        public ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber)
        {
            Assert.True(string.IsNullOrWhiteSpace(educationSystemCode));
            Assert.Equal("博士班", educationSystemName);
            return new ResolvedEduSystem("SYSDET-RD1", "RD1", "博士班");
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
