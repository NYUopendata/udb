using System.Data;
using IPWeb.ReportImport.Cli.Accounting;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdGraudatedMasterAndDoctorateThesisTests
{
    /// <summary>
    /// 測試目標：header map 可接受 TVEDB flat workbook 的完整欄名，且學制代碼欄位為 optional。
    /// </summary>
    [Fact]
    public void Header_map_accepts_tvedb_flat_headers_and_optional_code_column()
    {
        string[] headers =
        [
            "學年度",
            "學校代碼(統計處)",
            "學校名稱",
            "學院名稱",
            "單位代碼(統計處代碼)",
            "單位名稱",
            "學制班別",
            "學籍分組",
            "畢業總人數(A)",
            "畢業生修讀學術倫理教育課程人數及比率-課程必修或畢業條件(A1)",
            "畢業生修讀學術倫理教育課程人數及比率-自主修讀(A2)",
            "畢業生修讀學術倫理教育課程人數及比率-無修讀(A3)",
            "畢業生修讀學術倫理教育課程人數及比率-修習比率(%)",
            "學位論文-公開件數(C1)",
            "學位論文-延後公開件數(C2)",
            "學位論文-不公開件數(C3)",
            "學位論文-延後及不公開比率(%)",
            "學位論文考試委員人次-符合各學位考試委員職級之教師或院士(E)",
            "學位論文考試委員人次-有博士學位且學術有成就(F)",
            "學位論文考試委員人次-屬稀少或特殊性考試委員(G)",
            "學位論文考試委員人次-遴聘稀少或特殊條件之考試委員人次比率(%)",
        ];

        var map = SirdGraudatedMasterAndDoctorateThesisHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[SirdGraudatedMasterAndDoctorateThesisField.Year]);
        Assert.Equal(1, map[SirdGraudatedMasterAndDoctorateThesisField.UniversityId]);
        Assert.Equal(4, map[SirdGraudatedMasterAndDoctorateThesisField.DepartmentId]);
        Assert.Equal(6, map[SirdGraudatedMasterAndDoctorateThesisField.EducationSystemName]);
        Assert.Equal(7, map[SirdGraudatedMasterAndDoctorateThesisField.Grouping]);
        Assert.Equal(12, map[SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationB]);
        Assert.Equal(20, map[SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeH]);
        Assert.False(map.ContainsKey(SirdGraudatedMasterAndDoctorateThesisField.EducationSystemCode));
    }

    /// <summary>
    /// 測試目標：detail builder 會保留 13 筆固定展開，並把 decimal ratio / percent text 都轉成百分比值。
    /// </summary>
    [Fact]
    public void Build_details_expands_thirteen_metrics_and_normalizes_percent_formats()
    {
        var raw = new SirdGraudatedMasterAndDoctorateThesisRawRow(
            SourceRowNumber: 5,
            Year: "113",
            UniversityId: "0001",
            CollegeName: "文學院",
            DepartmentId: "02322008",
            DepartmentName: "中國文學系",
            EducationSystemCode: "RD1",
            EducationSystemName: "博士班",
            Grouping: "",
            GraudatedCount: "9",
            AcademicResearchEthicsEducationA1: "6",
            AcademicResearchEthicsEducationA2: "0",
            AcademicResearchEthicsEducationA3: "3",
            AcademicResearchEthicsEducationB: "0.6667",
            ThesisC1: "9",
            ThesisC2: "0",
            ThesisC3: "0",
            ThesisD: "33.33%",
            ExaminationCommitteeE: "45",
            ExaminationCommitteeF: "0",
            ExaminationCommitteeG: "0",
            ExaminationCommitteeH: "");

        var details = new SirdGraudatedMasterAndDoctorateThesisShapeTargetStage().Execute(RunRules(raw, "/tmp/高教/input.xlsx")).DetailRows;

        Assert.Equal(13, details.Count);
        Assert.Equal(9m, details.Single(static detail => detail.DataItem == "A").Value);
        Assert.Equal(66.67m, details.Single(static detail => detail.DataItem == "B").Value);
        Assert.Equal(33.33m, details.Single(static detail => detail.DataItem == "D").Value);
        Assert.Equal(0m, details.Single(static detail => detail.DataItem == "H").Value);
        Assert.Equal("AcademicResearchEthicsEducation", details.Single(static detail => detail.DataItem == "A2").DataType);
    }

    /// <summary>
    /// 測試目標：HEDB normalized workbook 可能輸出 scientific notation fraction，parser 仍要按百分比欄規則換算。
    /// </summary>
    [Fact]
    public void Parse_metric_accepts_scientific_notation_for_fractional_percentage_cells()
    {
        Assert.Equal(
            3.85m,
            ParsePercentageThroughRules("3.85E-2"));
        Assert.Equal(
            8.99m,
            ParsePercentageThroughRules("8.9899999999999994E-2"));
    }

    /// <summary>
    /// 測試目標：data source inference 依完整路徑辨識校庫/技專來源，並拒絕模糊檔名。
    /// </summary>
    [Fact]
    public void Infer_data_source_uses_full_path_tokens_and_rejects_ambiguous_filename()
    {
        Assert.Equal("HEDB", InferDataSourceThroughRules("/mnt/openinfo/114/校庫/114【校庫】學生類.xlsx"));
        Assert.Equal("TVEDB", InferDataSourceThroughRules("/mnt/openinfo/114/技專/學生類.xlsx"));

        var ex = Assert.Throws<SirdGraudatedMasterAndDoctorateThesisImportException>(
            () => InferDataSourceThroughRules("學生類.xlsx"));
        Assert.Equal("UnsupportedDataSource", ex.Issues.Single().Code);
    }

    /// <summary>
    /// 測試目標：master/detail data model ctor 參數名稱與 target raw tables 欄位一致。
    /// </summary>
    [Fact]
    public void Data_model_member_names_match_table_columns()
    {
        var masterParameters = typeof(SirdGraudatedMasterAndDoctorateThesisMasterDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();
        var detailParameters = typeof(SirdGraudatedMasterAndDoctorateThesisDetailDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RptSeq",
            "GraudatedThesisMasterKey",
            "GraudatedThesisMasterSerialKey",
            "Year",
            "DataSource",
            "UniversityKey",
            "CollegeName",
            "DepartmentId",
            "DepartmentName",
            "EduSystemId",
            "Grouping",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], masterParameters);
        Assert.Equal(
        [
            "RptSeq",
            "GraudatedThesisDetailKey",
            "GraudatedThesisDetailSerialKey",
            "GraudatedThesisMasterKey",
            "DataType",
            "DataItem",
            "Value",
        ], detailParameters);
    }

    /// <summary>
    /// 測試目標：master/detail DataTable schema 對齊 target DDL 欄位型別與長度。
    /// </summary>
    [Fact]
    public void Data_tables_use_target_table_column_shape()
    {
        var masterTable = SirdGraudatedMasterAndDoctorateThesisDataTables.CreateMaster(
        [
            new SirdGraudatedMasterAndDoctorateThesisMasterDataModel(
                RptSeq: 0,
                GraudatedThesisMasterKey: "000000000001",
                GraudatedThesisMasterSerialKey: 1,
                Year: "113",
                DataSource: "HEDB",
                UniversityKey: "UNI-0001",
                CollegeName: "文學院",
                DepartmentId: "02322008",
                DepartmentName: "中國文學系",
                EduSystemId: "SYSDET-RD1",
                Grouping: "-",
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/05/27 10:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1),
        ]);
        var detailTable = SirdGraudatedMasterAndDoctorateThesisDataTables.CreateDetail(
        [
            new SirdGraudatedMasterAndDoctorateThesisDetailDataModel(
                RptSeq: 0,
                GraudatedThesisDetailKey: "000000000002",
                GraudatedThesisDetailSerialKey: 1,
                GraudatedThesisMasterKey: "000000000001",
                DataType: "AcademicResearchEthicsEducation",
                DataItem: "B",
                Value: 66.67m),
        ]);

        Assert.Equal("dbo.GRAUDATEDMASTERANDDOCTORATETHESISMASTER", masterTable.TableName);
        Assert.Equal("dbo.GRAUDATEDMASTERANDDOCTORATETHESISDETAIL", detailTable.TableName);
        Assert.Equal(50, masterTable.Columns["Grouping"]!.MaxLength);
        Assert.Equal(12, masterTable.Columns["GraudatedThesisMasterKey"]!.MaxLength);
        Assert.Equal(80, detailTable.Columns["DataType"]!.MaxLength);
        Assert.Equal(50, detailTable.Columns["DataItem"]!.MaxLength);
        Assert.False(masterTable.Columns["DepartmentName"]!.AllowDBNull);
        Assert.False(detailTable.Columns["Value"]!.AllowDBNull);
        Assert.Equal(typeof(decimal), detailTable.Columns["Value"]!.DataType);
    }

    /// <summary>
    /// 測試目標：JSON persistence 產出 artifact，且 prepared row count = master + detail。
    /// </summary>
    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"sird-thesis-artifact-{Guid.NewGuid():N}.json");
        var persistence = new JsonSirdGraudatedMasterAndDoctorateThesisPersistence();
        var plan = CreateWritePlan();
        var request = new SirdGraudatedMasterAndDoctorateThesisImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學2-4",
            DryRun: true,
            OutputFormat: "json",
            Target: SirdGraudatedMasterAndDoctorateThesisPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.Equal(14, result.PreparedRowCount);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.student.student-sird-graudated-master-and-doctorate-thesis.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("GRAUDATEDMASTERANDDOCTORATETHESISMASTER", root.GetProperty("writePlan").GetProperty("primaryTableName").GetString());
            Assert.Equal("DRYRUN-SIRD-THESIS-M-000001", root.GetProperty("writePlan").GetProperty("masterRows")[0].GetProperty("temporaryMasterKey").GetString());
            Assert.Equal(13, root.GetProperty("writePlan").GetProperty("detailRows").GetArrayLength());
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
    /// 測試目標：SQL persistence 會對 master/detail 各自以 MAX(RptSeq)+1 作 offset，且 query column 名必須是 RptSeq。
    /// </summary>
    [Fact]
    public void Sql_persistence_offsets_master_and_detail_rpt_seq_with_rptseq_column_name()
    {
        var context = new RecordingSqlDbContext(370, 880);
        var persistence = new SqlSirdGraudatedMasterAndDoctorateThesisPersistence(
            new RecordingSqlDbContextFactory(context),
            new StubSqlSysSequenceService(),
            () => new DateTime(2026, 5, 27, 10, 0, 0));
        var request = new SirdGraudatedMasterAndDoctorateThesisImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學2-4",
            DryRun: false,
            OutputFormat: "json",
            Target: SirdGraudatedMasterAndDoctorateThesisPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.True(context.Committed);
        Assert.Equal(14, result.PreparedRowCount);
        Assert.Equal(2, context.BulkTables.Count);
        Assert.Equal(370, context.BulkTables[0].Rows[0]["RptSeq"]);
        Assert.Equal(880, context.BulkTables[1].Rows[0]["RptSeq"]);
        Assert.All(
            context.ExecutedCommandTexts,
            static text => Assert.Contains("MAX([RptSeq])", text, StringComparison.Ordinal));
    }

    private static SirdGraudatedMasterAndDoctorateThesisWritePlan CreateWritePlan()
    {
        SirdGraudatedMasterAndDoctorateThesisWritePlanMasterRow[] masterRows =
        [
            new SirdGraudatedMasterAndDoctorateThesisWritePlanMasterRow(
                RptSeq: 0,
                TemporaryMasterKey: "DRYRUN-SIRD-THESIS-M-000001",
                GraudatedThesisMasterSerialKey: 1,
                Year: "113",
                DataSource: "HEDB",
                UniversityKey: "UNI-0001",
                CollegeName: "文學院",
                DepartmentId: "02322008",
                DepartmentName: "中國文學系",
                EducationSystemId: "SYSDET-RD1",
                Grouping: "-",
                HaveData: "Y",
                Active: "N",
                TransactionUserKey: "Robot",
                TransactionUserSerialKey: 1),
        ];
        var detailRows = Enumerable.Range(0, 13)
            .Select(index => new SirdGraudatedMasterAndDoctorateThesisWritePlanDetailRow(
                RptSeq: index,
                TemporaryDetailKey: $"DRYRUN-SIRD-THESIS-D-{index + 1:000000}",
                GraudatedThesisDetailSerialKey: 1,
                TemporaryMasterKey: "DRYRUN-SIRD-THESIS-M-000001",
                DataType: index == 0 ? "GraudatedCount" : "AcademicResearchEthicsEducation",
                DataItem: index == 0 ? "A" : $"X{index}",
                Value: index == 0 ? 9m : 0m))
            .ToArray();

        return new SirdGraudatedMasterAndDoctorateThesisWritePlan(
            PrimaryTableName: "GRAUDATEDMASTERANDDOCTORATETHESISMASTER",
            DetailTableName: "GRAUDATEDMASTERANDDOCTORATETHESISDETAIL",
            DryRun: true,
            UniversityResolutionMode: "Legacy",
            EducationSystemResolutionMode: "Dapper",
            MasterRows: masterRows,
            DetailRows: detailRows);
    }

    [Theory]
    [InlineData("10", "4", "3", "3", "5", "5", "0", new string[0])]
    [InlineData("10", "4", "3", "2", "5", "5", "0", new[] { "ASeriesSumMismatch" })]
    [InlineData("10", "4", "3", "3", "5", "4", "0", new[] { "CSeriesSumMismatch" })]
    [InlineData("10", "1", "0", "0", "1", "0", "0", new[] { "ASeriesSumMismatch", "CSeriesSumMismatch" })]
    public void Legacy_series_sum_mismatch_is_nonblocking_warning(string a, string a1, string a2, string a3, string c1, string c2, string c3, string[] expected)
    {
        var raw = BasicRaw() with { GraudatedCount = a, AcademicResearchEthicsEducationA1 = a1, AcademicResearchEthicsEducationA2 = a2, AcademicResearchEthicsEducationA3 = a3, ThesisC1 = c1, ThesisC2 = c2, ThesisC3 = c3 };
        var result = RunRules(raw, "/tmp/高教/input.xlsx");
        Assert.Single(result.Rows);
        Assert.Equal(expected, (result.Diagnostics ?? []).Select(d => d.Code).ToArray());
        var batch = new SirdGraudatedMasterAndDoctorateThesisShapeTargetStage().Execute(result);
        Assert.Equal(result.Diagnostics, batch.Diagnostics);
    }

    private static SirdGraudatedMasterAndDoctorateThesisRawRow BasicRaw(string percentage = "0")
        => new(1,"113","0001","院","D1","系","RD1","博士班","","0","0","0","0","0","0","0","0",percentage,"0","0","0","0");
    private static decimal ParsePercentageThroughRules(string raw)
        => new SirdGraudatedMasterAndDoctorateThesisShapeTargetStage().Execute(RunRules(BasicRaw(raw),"/tmp/高教/input.xlsx")).DetailRows.Single(d=>d.DataItem=="D").Value;
    private static string InferDataSourceThroughRules(string path) => RunRules(BasicRaw(),path).Rows[0].DataSource;
    private static SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult RunRules(SirdGraudatedMasterAndDoctorateThesisRawRow raw,string path)
    {
        var fields=Enum.GetValues<SirdGraudatedMasterAndDoctorateThesisField>();
        var cells=fields.Select(f=>(string)raw.GetType().GetProperty(f.ToString())!.GetValue(raw)!).ToArray();
        var workbook=new SirdGraudatedMasterAndDoctorateThesisSourceWorkbook(path,"test",fields.Select(f=>f.ToString()).ToArray(),[new(raw.SourceRowNumber,cells)],"flat");
        return new SirdGraudatedMasterAndDoctorateThesisApplyBusinessRulesStage(new Schools(),new Systems()).Execute(new(workbook,fields.Select((f,i)=>(f,i)).ToDictionary(x=>x.f,x=>x.i)));
    }
    private sealed class Schools:IUniversityKeyResolver {public string Mode=>"Legacy";public string Resolve(string id,int row)=>"UNI-"+id;}
    private sealed class Systems:ISirdGraudatedMasterAndDoctorateThesisEduSystemResolver {public string Mode=>"Dapper";public ResolvedEduSystem Resolve(string? code,string name,int row)=>new("SYSDET240001","RD1","博士班");}

    private sealed class StubSqlSysSequenceService : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
            => Enumerable.Range(1, count).Select(LegacySysSequenceKey.Format).ToArray();
    }

    private sealed class RecordingSqlDbContextFactory(RecordingSqlDbContext context) : IAccountingDbContextFactory
    {
        public IAccountingDbContext Create() => context;
    }

    private sealed class RecordingSqlDbContext : IAccountingDbContext
    {
        private readonly Queue<int> _nextRptSeqValues;
        private readonly RecordingSqlDbConnection _connection;

        public RecordingSqlDbContext(params int[] nextRptSeqValues)
        {
            _nextRptSeqValues = new Queue<int>(nextRptSeqValues);
            _connection = new RecordingSqlDbConnection(this);
        }

        public IDbConnection Connection => _connection;

        public IDbTransaction? Transaction => null;

        public List<DataTable> BulkTables { get; } = [];

        public List<string> ExecutedCommandTexts { get; } = [];

        public bool Committed { get; private set; }

        public void BulkInsert(DataTable table) => BulkTables.Add(table);

        public void Commit() => Committed = true;

        public int DequeueNextRptSeq()
            => _nextRptSeqValues.Count > 0 ? _nextRptSeqValues.Dequeue() : 0;

        public void Dispose()
        {
        }
    }

    private sealed class RecordingSqlDbConnection(RecordingSqlDbContext context) : IDbConnection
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

        public IDbCommand CreateCommand() => new RecordingSqlDbCommand(context);

        public void Open()
        {
        }

        public void Dispose()
        {
        }
    }

    private sealed class RecordingSqlDbCommand(RecordingSqlDbContext context) : IDbCommand
    {
        public string CommandText { get; set; } = string.Empty;

        public int CommandTimeout { get; set; }

        public CommandType CommandType { get; set; } = CommandType.Text;

        public IDbConnection? Connection { get; set; }

        public IDataParameterCollection Parameters { get; } = new RecordingSqlDataParameterCollection();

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

        public object ExecuteScalar()
        {
            context.ExecutedCommandTexts.Add(CommandText);
            return context.DequeueNextRptSeq();
        }

        public void Prepare()
        {
        }
    }

    private sealed class RecordingSqlDataParameterCollection : List<object>, IDataParameterCollection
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
