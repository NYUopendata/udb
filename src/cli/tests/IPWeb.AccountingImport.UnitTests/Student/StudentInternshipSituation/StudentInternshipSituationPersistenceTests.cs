using System.Collections;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.RegularExpressions;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class StudentInternshipSituationPersistenceTests
{
    [Fact]
    public void Student_internship_situation_data_model_member_names_match_primary_table_columns()
    {
        var parameters = typeof(StudentInternshipSituationDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "rpt_seq",
            "serial_number",
            "id",
            "year",
            "data_source",
            "university_key",
            "isced_id",
            "department_name",
            "school_system_id",
            "active",
            "trx_date",
            "trx_user",
            "trx_user_serial_key",
        ], parameters);
    }

    [Fact]
    public void Student_internship_period_stats_data_model_member_names_match_detail_table_columns()
    {
        var parameters = typeof(StudentInternshipSituationStatDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "rpt_seq",
            "serial_number",
            "situation_id",
            "internship",
            "gender",
            "count",
            "active",
            "trx_date",
            "trx_user",
            "trx_user_serial_key",
        ], parameters);
    }

    [Fact]
    public void Student_internship_period_hours_data_model_member_names_match_detail_table_columns()
    {
        var parameters = typeof(StudentInternshipSituationHourDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "rpt_seq",
            "serial_number",
            "situation_id",
            "internship",
            "total_hour",
            "active",
            "trx_date",
            "trx_user",
            "trx_user_serial_key",
        ], parameters);
    }

    [Fact]
    public void Data_source_inference_supports_tech_vocational_paths()
    {
        Assert.Equal("HEDB", IdentityPlan(path:"/tmp/(1階)學20、學21.學生實習(高教)(1141215).xlsx").DataSource);
        Assert.Equal("TVEDB", IdentityPlan(path:"/tmp/(1階)學20、學21.學生實習(技職冠華)-回填.xlsx").DataSource);
    }

    [Fact]
    public void Deterministic_identifier_is_stable_and_within_ddl_limit()
    {
        var first = IdentityPlan("113", "0001", "02222031", "民族學系", "學士班").Id;
        var second = IdentityPlan("113", "0001", "02222031", "民族學系", "學士班").Id;

        Assert.Equal(first, second);
        Assert.StartsWith("113-S20-0001-02222031-", first);
        Assert.DoesNotContain("-學士班-", first);
        Assert.True(first.Length <= 50);
    }

    [Fact]
    public void Deterministic_identifier_throws_when_exceeding_ddl_limit()
    {
        var ex = Assert.Throws<StudentInternshipSituationImportException>(() =>
            IdentityPlan("113", "ABCDE1", "ABCDEFGHIJKL", "民族學系", "學士班").Id);

        Assert.Contains(ex.Issues, issue => issue.Code == "IdentifierTooLong");
    }

    [Fact]
    public void Student_internship_situation_data_table_uses_primary_table_column_shape()
    {
        var row = new StudentInternshipSituationDataModel(
            rpt_seq: 0,
            serial_number: 1,
            id: "113-S20-0001-02222031-AAAAAAAAAAAA-BBBBBBBBBBBB",
            year: 113,
            data_source: "HEDB",
            university_key: "UNI-0001",
            isced_id: "02222031",
            department_name: "民族學系",
            school_system_id: "SYS-UG",
            active: "N",
            trx_date: "2026/05/26 12:00:00",
            trx_user: "Robot",
            trx_user_serial_key: 1);

        var table = StudentInternshipSituationDataTables.CreateSituation([row]);

        Assert.Equal("dbo.SIRD_STUDENT_INTERNSHIP_SITUATION", table.TableName);
        Assert.Equal(
        [
            "rpt_seq",
            "serial_number",
            "id",
            "year",
            "data_source",
            "university_key",
            "isced_id",
            "department_name",
            "school_system_id",
            "active",
            "trx_date",
            "trx_user",
            "trx_user_serial_key",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal(50, table.Columns["id"]!.MaxLength);
        Assert.Equal(150, table.Columns["department_name"]!.MaxLength);
        Assert.Equal("Robot", table.Rows[0]["trx_user"]);
    }

    [Fact]
    public void Student_internship_period_stats_data_table_uses_detail_table_column_shape()
    {
        var row = new StudentInternshipSituationStatDataModel(
            rpt_seq: 0,
            serial_number: 1,
            situation_id: "113-S20-0001-02222031-AAAAAAAAAAAA-BBBBBBBBBBBB",
            internship: "summer",
            gender: "Female",
            count: 2,
            active: "N",
            trx_date: "2026/05/26 12:00:00",
            trx_user: "Robot",
            trx_user_serial_key: 1);

        var table = StudentInternshipSituationDataTables.CreateStats([row]);

        Assert.Equal("dbo.SIRD_STUDENT_INTERNSHIP_PERIOD_STATS", table.TableName);
        Assert.Equal(50, table.Columns["situation_id"]!.MaxLength);
        Assert.Equal(20, table.Columns["internship"]!.MaxLength);
        Assert.Equal(15, table.Columns["gender"]!.MaxLength);
        Assert.Equal(2, table.Rows[0]["count"]);
    }

    [Fact]
    public void Student_internship_period_hours_data_table_uses_detail_table_column_shape()
    {
        var row = new StudentInternshipSituationHourDataModel(
            rpt_seq: 0,
            serial_number: 1,
            situation_id: "113-S20-0001-02222031-AAAAAAAAAAAA-BBBBBBBBBBBB",
            internship: "summer",
            total_hour: 1600.25m,
            active: "N",
            trx_date: "2026/05/26 12:00:00",
            trx_user: "Robot",
            trx_user_serial_key: 1);

        var table = StudentInternshipSituationDataTables.CreateHours([row]);

        Assert.Equal("dbo.SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS", table.TableName);
        Assert.Equal(50, table.Columns["situation_id"]!.MaxLength);
        Assert.Equal(15, table.Columns["internship"]!.MaxLength);
        Assert.Equal(1600.25m, table.Rows[0]["total_hour"]);
    }

    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"student-internship-situation-artifact-{Guid.NewGuid():N}.json");
        var persistence = new JsonStudentInternshipSituationPersistence();
        var plan = CreateWritePlan();
        var request = new StudentInternshipSituationImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學20",
            DryRun: true,
            OutputFormat: "json",
            Target: StudentInternshipSituationPersistenceTarget.Json,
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
            Assert.Equal("ipweb.student.student-internship-situation.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("SIRD_STUDENT_INTERNSHIP_SITUATION", root.GetProperty("writePlan").GetProperty("primaryTableName").GetString());
            Assert.Equal("SIRD_STUDENT_INTERNSHIP_PERIOD_STATS", root.GetProperty("writePlan").GetProperty("statsTableName").GetString());
            Assert.Equal("SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS", root.GetProperty("writePlan").GetProperty("hoursTableName").GetString());
            Assert.Equal("UNI-0001", root.GetProperty("writePlan").GetProperty("situationRows")[0].GetProperty("universityKey").GetString());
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
    public void Sql_persistence_commits_situation_stats_and_hours_tables()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStudentInternshipSituationPersistence(
            new RecordingDbContextFactory(context),
            () => new DateTime(2026, 5, 26, 12, 0, 0));
        var request = new StudentInternshipSituationImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學20",
            DryRun: false,
            OutputFormat: "json",
            Target: StudentInternshipSituationPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Equal(3, context.BulkTables.Count);
        Assert.Equal("dbo.SIRD_STUDENT_INTERNSHIP_SITUATION", context.BulkTables[0].TableName);
        Assert.Equal("dbo.SIRD_STUDENT_INTERNSHIP_PERIOD_STATS", context.BulkTables[1].TableName);
        Assert.Equal("dbo.SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS", context.BulkTables[2].TableName);
        Assert.Equal("2026/05/26 12:00:00", context.BulkTables[0].Rows[0]["trx_date"]);
        Assert.Equal("Robot", context.BulkTables[0].Rows[0]["trx_user"]);
        Assert.Equal("Female", context.BulkTables[1].Rows[1]["gender"]);
        Assert.Equal("summer", context.BulkTables[2].Rows[0]["internship"]);
        Assert.Equal(0, context.BulkTables[0].Rows[0]["rpt_seq"]);
        Assert.Equal(0, context.BulkTables[1].Rows[0]["rpt_seq"]);
        Assert.Equal(0, context.BulkTables[2].Rows[0]["rpt_seq"]);
    }

    [Fact]
    public void Sql_persistence_offsets_rpt_seq_from_existing_rows()
    {
        var context = new RecordingDbContext();
        context.NextRptSeqByTable["SIRD_STUDENT_INTERNSHIP_SITUATION"] = 10;
        context.NextRptSeqByTable["SIRD_STUDENT_INTERNSHIP_PERIOD_STATS"] = 20;
        context.NextRptSeqByTable["SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS"] = 30;
        var persistence = new SqlStudentInternshipSituationPersistence(
            new RecordingDbContextFactory(context),
            () => new DateTime(2026, 5, 26, 12, 0, 0));
        var request = new StudentInternshipSituationImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學20",
            DryRun: false,
            OutputFormat: "json",
            Target: StudentInternshipSituationPersistenceTarget.Mssql);

        persistence.Commit(CreateWritePlan(), request);

        Assert.Equal(10, context.BulkTables[0].Rows[0]["rpt_seq"]);
        Assert.Equal(20, context.BulkTables[1].Rows[0]["rpt_seq"]);
        Assert.Equal(21, context.BulkTables[1].Rows[1]["rpt_seq"]);
        Assert.Equal(30, context.BulkTables[2].Rows[0]["rpt_seq"]);
    }

    /// <summary>D10 目標：主表已遷移時，主表與兩張子表都帶同一批號。</summary>
    [Fact]
    public void Batch_migrated_stamps_master_and_child_tables_with_same_batch_id()
    {
        var (persistence, context, batch, manifest) = CreateBatchPersistence(childHasColumn: true);
        try
        {
            persistence.Commit(CreateWritePlan(), BatchRequest(manifest));
            Assert.Equal(3, context.BulkTables.Count);
            Assert.All(context.BulkTables, table => Assert.All(table.Rows.Cast<DataRow>(), row => Assert.Equal(1201L, row["BATCH_ID"])));
            batch.Received(1).Complete(context, Arg.Any<IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchHandle>(), 1);
        }
        finally { File.Delete(manifest); }
    }

    /// <summary>D10 目標：主表已遷移但子表缺 BATCH_ID 時，在配號與寫入前失敗，不退回舊寫法。</summary>
    [Fact]
    public void Batch_migrated_master_with_child_missing_column_fails_before_write()
    {
        var (persistence, context, batch, manifest) = CreateBatchPersistence(childHasColumn: false);
        try
        {
            var ex = Assert.Throws<IPWeb.ReportImport.Cli.Accounting.AccountingImportException>(() => persistence.Commit(CreateWritePlan(), BatchRequest(manifest)));
            Assert.Contains(ex.Issues, i => i.Code == "BatchChildColumnMissing");
            Assert.Empty(context.BulkTables);
            Assert.False(context.Committed);
            batch.DidNotReceiveWithAnyArgs().Begin(default!, default!);
        }
        finally { File.Delete(manifest); }
    }

    /// <summary>目標：未遷移時照舊寫入，三張表都不帶 BATCH_ID。</summary>
    [Fact]
    public void Batch_unmigrated_keeps_legacy_write_without_batch_columns()
    {
        var context = new RecordingDbContext();
        var batch = Substitute.For<IPWeb.ReportImport.Cli.Infrastructure.Batch.IReportBatchService>();
        new SqlStudentInternshipSituationPersistence(new RecordingDbContextFactory(context), () => new DateTime(2026, 11, 24), batch)
            .Commit(CreateWritePlan(), BatchRequest(null));
        Assert.All(context.BulkTables, table => Assert.False(table.Columns.Contains("BATCH_ID")));
    }

    private static StudentInternshipSituationImportRequest BatchRequest(string? manifest) => new(
        FilePath: "input.xlsx", SheetName: "學10", DryRun: false, OutputFormat: "json",
        Target: StudentInternshipSituationPersistenceTarget.Mssql, SourceManifestPath: manifest);

    private static (SqlStudentInternshipSituationPersistence, RecordingDbContext, IPWeb.ReportImport.Cli.Infrastructure.Batch.IReportBatchService, string) CreateBatchPersistence(bool childHasColumn)
    {
        var manifest = Path.Combine(Path.GetTempPath(), $"internship-{Guid.NewGuid():N}.manifest.json");
        File.WriteAllText(manifest, """{"sourcePath":"/x/115【校庫】學生類2.xlsx","sourceSha256":"bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb"}""");
        var context = new RecordingDbContext();
        var batch = Substitute.For<IPWeb.ReportImport.Cli.Infrastructure.Batch.IReportBatchService>();
        batch.HasBatchColumn(context, "SIRD_STUDENT_INTERNSHIP_SITUATION").Returns(true);
        batch.HasChildBatchColumn(context, Arg.Any<string>()).Returns(childHasColumn);
        batch.Begin(Arg.Any<IAccountingDbContext>(), Arg.Any<IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchStart>())
            .Returns(c => new IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchHandle(1201, c.Arg<IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchStart>().RawTable, ["KEY"]));
        return (new SqlStudentInternshipSituationPersistence(new RecordingDbContextFactory(context), () => new DateTime(2026, 11, 24), batch), context, batch, manifest);
    }

    private static StudentInternshipSituationWritePlan CreateWritePlan()
        => new(
            PrimaryTableName: "SIRD_STUDENT_INTERNSHIP_SITUATION",
            StatsTableName: "SIRD_STUDENT_INTERNSHIP_PERIOD_STATS",
            HoursTableName: "SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            SituationRows:
            [
                new StudentInternshipSituationWritePlanSituationRow(
                    RptSeq: 0,
                    SerialNumber: 1,
                    Id: "113-S20-0001-02222031-AAAAAAAAAAAA-BBBBBBBBBBBB",
                    Year: "113",
                    DataSource: "HEDB",
                    UniversityKey: "UNI-0001",
                    DepartmentId: "02222031",
                    DepartmentName: "民族學系",
                    SchoolSystemId: "SYS-UG",
                    Active: "N",
                    TransactionUser: "Robot",
                    TransactionUserSerialKey: 1),
            ],
            StatRows:
            [
                new StudentInternshipSituationWritePlanStatRow(
                    RptSeq: 0,
                    SerialNumber: 1,
                    SituationId: "113-S20-0001-02222031-AAAAAAAAAAAA-BBBBBBBBBBBB",
                    Internship: "summer",
                    Gender: "Male",
                    Count: 3,
                    Active: "N",
                    TransactionUser: "Robot",
                    TransactionUserSerialKey: 1),
                new StudentInternshipSituationWritePlanStatRow(
                    RptSeq: 1,
                    SerialNumber: 1,
                    SituationId: "113-S20-0001-02222031-AAAAAAAAAAAA-BBBBBBBBBBBB",
                    Internship: "summer",
                    Gender: "Female",
                    Count: 2,
                    Active: "N",
                    TransactionUser: "Robot",
                    TransactionUserSerialKey: 1),
            ],
            HourRows:
            [
                new StudentInternshipSituationWritePlanHourRow(
                    RptSeq: 0,
                    SerialNumber: 1,
                    SituationId: "113-S20-0001-02222031-AAAAAAAAAAAA-BBBBBBBBBBBB",
                    Internship: "summer",
                    TotalHour: 1600m,
                    Active: "N",
                    TransactionUser: "Robot",
                    TransactionUserSerialKey: 1),
            ]);

    private sealed class RecordingDbContextFactory(RecordingDbContext context) : IAccountingDbContextFactory
    {
        public IAccountingDbContext Create() => context;
    }

    private sealed class RecordingDbContext : IAccountingDbContext
    {
        private int _bulkInsertCalls;

        public Dictionary<string, int> NextRptSeqByTable { get; } = new(StringComparer.OrdinalIgnoreCase);

        public IDbConnection Connection => new RecordingDbConnection(NextRptSeqByTable);

        public IDbTransaction Transaction { get; } = new RecordingDbTransaction();

        public List<DataTable> BulkTables { get; } = [];

        public int? ThrowOnBulkInsertCall { get; init; }

        public bool Committed { get; private set; }

        public bool Disposed { get; private set; }

        public void BulkInsert(DataTable table)
        {
            _bulkInsertCalls++;
            if (ThrowOnBulkInsertCall == _bulkInsertCalls)
            {
                throw new InvalidOperationException("Simulated bulk insert failure.");
            }

            BulkTables.Add(table);
        }

        public void Commit()
        {
            Committed = true;
        }

        public void Dispose()
        {
            Disposed = true;
        }
    }

    private sealed class RecordingDbConnection(Dictionary<string, int> nextRptSeqByTable) : IDbConnection
    {
        [AllowNull]
        public string ConnectionString { get; set; } = string.Empty;

        public int ConnectionTimeout => 0;

        public string Database => "Test";

        public ConnectionState State => ConnectionState.Open;

        public IDbTransaction BeginTransaction() => throw new NotSupportedException();

        public IDbTransaction BeginTransaction(IsolationLevel il) => throw new NotSupportedException();

        public void ChangeDatabase(string databaseName) => throw new NotSupportedException();

        public void Close() { }

        public IDbCommand CreateCommand() => new RecordingDbCommand(nextRptSeqByTable);

        public void Open() { }

        public void Dispose() { }
    }

    private sealed class RecordingDbCommand(Dictionary<string, int> nextRptSeqByTable) : IDbCommand
    {
        private static readonly Regex TablePattern = new(@"\[dbo\]\.\[(?<table>[^\]]+)\]", RegexOptions.Compiled);

        [AllowNull]
        public string CommandText { get; set; } = string.Empty;

        public int CommandTimeout { get; set; }

        public CommandType CommandType { get; set; }

        public IDbConnection? Connection { get; set; }

        public IDataParameterCollection Parameters { get; } = new RecordingParameterCollection();

        public IDbTransaction? Transaction { get; set; }

        public UpdateRowSource UpdatedRowSource { get; set; }

        public void Cancel() => throw new NotSupportedException();

        public IDbDataParameter CreateParameter() => throw new NotSupportedException();

        public void Dispose() { }

        public int ExecuteNonQuery() => throw new NotSupportedException();

        public IDataReader ExecuteReader() => throw new NotSupportedException();

        public IDataReader ExecuteReader(CommandBehavior behavior) => throw new NotSupportedException();

        public object ExecuteScalar()
        {
            var match = TablePattern.Match(CommandText ?? string.Empty);
            if (!match.Success)
            {
                throw new InvalidOperationException($"Cannot infer table from SQL: {CommandText}");
            }

            var table = match.Groups["table"].Value;
            return nextRptSeqByTable.TryGetValue(table, out var value) ? value : 0;
        }

        public void Prepare() => throw new NotSupportedException();
    }

    private sealed class RecordingDbTransaction : IDbTransaction
    {
        public IDbConnection Connection => throw new NotSupportedException();

        public IsolationLevel IsolationLevel => IsolationLevel.ReadCommitted;

        public void Commit() => throw new NotSupportedException();

        public void Dispose() { }

        public void Rollback() => throw new NotSupportedException();
    }

    private sealed class RecordingParameterCollection : IDataParameterCollection
    {
        private readonly List<object?> _items = [];

        public object this[string parameterName]
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        [AllowNull]
        public object this[int index]
        {
            get => _items[index]!;
            set => _items[index] = value;
        }

        public bool IsFixedSize => false;

        public bool IsReadOnly => false;

        public int Count => _items.Count;

        public bool IsSynchronized => false;

        public object SyncRoot => this;

        public int Add(object? value)
        {
            _items.Add(value);
            return _items.Count - 1;
        }

        public void Clear() => _items.Clear();

        public bool Contains(string parameterName) => false;

        public bool Contains(object? value) => _items.Contains(value);

        public void CopyTo(Array array, int index) => _items.ToArray().CopyTo(array, index);

        public IEnumerator GetEnumerator() => _items.GetEnumerator();

        public int IndexOf(string parameterName) => -1;

        public int IndexOf(object? value) => _items.IndexOf(value);

        public void Insert(int index, object? value) => _items.Insert(index, value);

        public void Remove(object? value) => _items.Remove(value);

        public void RemoveAt(string parameterName) => throw new NotSupportedException();

        public void RemoveAt(int index) => _items.RemoveAt(index);
    }

    private static StudentInternshipSituationRow IdentityPlan(string year="113",string university="0001",string department="02222031",string name="民族學系",string system="學士班", string path="高教.xlsx") {
        var fields=Enum.GetValues<StudentInternshipSituationField>();var cells=fields.Select(_=>"0").ToArray();void Set(StudentInternshipSituationField f,string v)=>cells[Array.IndexOf(fields,f)]=v;
        Set(StudentInternshipSituationField.Year,year);Set(StudentInternshipSituationField.UniversityId,university);Set(StudentInternshipSituationField.DepartmentId,department);Set(StudentInternshipSituationField.DepartmentName,name);Set(StudentInternshipSituationField.EducationSystemName,system);
        var source=new StudentInternshipSituationValidatedSourceWorkbook(new(path,"sheet",fields.Select(f=>f.ToString()).ToArray(),[new(4,cells)],"flat"),fields.Select((f,i)=>(f,i)).ToDictionary(x=>x.f,x=>x.i));
        return new StudentInternshipSituationShapeTargetStage().Execute(new StudentInternshipSituationApplyBusinessRulesStage(new IdentitySchools(),new IdentitySystems()).Execute(source)).Rows[0];
    }
    private sealed class IdentitySchools:IPWeb.ReportImport.Cli.Accounting.IUniversityKeyResolver {public string Mode=>"Dapper";public string Resolve(string id,int row)=>"UNI-"+id;}
    private sealed class IdentitySystems:IEduSystemResolver {public ResolvedEduSystem Resolve(string name,int row)=>new("KEY","ID",name);}
}
