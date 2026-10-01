using System.Collections;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StudentInternshipInstitutionPersistenceTests
{
    [Fact]
    public void Student_internship_institution_data_model_member_names_match_primary_table_columns()
    {
        var parameters = typeof(StudentInternshipInstitutionDataModel)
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
            "industry",
            "count",
            "active",
            "trx_date",
            "trx_user",
            "trx_user_serial_key",
        ], parameters);
    }

    [Fact]
    public void Student_internship_equity_data_model_member_names_match_detail_table_columns()
    {
        var parameters = typeof(StudentInternshipInstitutionEquityDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "rpt_seq",
            "serial_number",
            "internship_id",
            "equity",
            "item",
            "count",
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
        var first = IdentityPlan("113", "0001", "02222031", "民族學系", "學士班", "教育業").Id;
        var second = IdentityPlan("113", "0001", "02222031", "民族學系", "學士班", "教育業").Id;

        Assert.Equal(first, second);
        Assert.StartsWith("113-S21-0001-02222031-", first);
        Assert.DoesNotContain("-學士班-", first);
        Assert.True(first.Length <= 70);
    }

    [Fact]
    public void Student_internship_institution_data_table_uses_primary_table_column_shape()
    {
        var row = new StudentInternshipInstitutionDataModel(
            rpt_seq: 0,
            serial_number: 1,
            id: "113-S21-0001-02222031-AAAAAAAAAAAA-UG-BBBBBBBBBBBB",
            year: 113,
            data_source: "HEDB",
            university_key: "UNI-0001",
            isced_id: "02222031",
            department_name: "民族學系",
            school_system_id: "SYS-UG",
            industry: "教育業",
            count: 4,
            active: "N",
            trx_date: "2026/05/26 12:00:00",
            trx_user: "Robot",
            trx_user_serial_key: 1);

        var table = StudentInternshipInstitutionDataTables.CreateInstitution([row]);

        Assert.Equal("dbo.SIRD_STUDENT_INTERNSHIP_INSTITUTION", table.TableName);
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
            "industry",
            "count",
            "active",
            "trx_date",
            "trx_user",
            "trx_user_serial_key",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal(70, table.Columns["id"]!.MaxLength);
        Assert.Equal(100, table.Columns["industry"]!.MaxLength);
        Assert.Equal("Robot", table.Rows[0]["trx_user"]);
    }

    [Fact]
    public void Student_internship_equity_data_table_uses_detail_table_column_shape()
    {
        var row = new StudentInternshipInstitutionEquityDataModel(
            rpt_seq: 0,
            serial_number: 1,
            internship_id: "113-S21-0001-02222031-AAAAAAAAAAAA-UG-BBBBBBBBBBBB",
            equity: "insurance",
            item: "i2",
            count: 4,
            active: "N",
            trx_date: "2026/05/26 12:00:00",
            trx_user: "Robot",
            trx_user_serial_key: 1);

        var table = StudentInternshipInstitutionDataTables.CreateEquity([row]);

        Assert.Equal("dbo.SIRD_STUDENT_INTERNSHIP_EQUITY", table.TableName);
        Assert.Equal(
        [
            "rpt_seq",
            "serial_number",
            "internship_id",
            "equity",
            "item",
            "count",
            "active",
            "trx_date",
            "trx_user",
            "trx_user_serial_key",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal(70, table.Columns["internship_id"]!.MaxLength);
        Assert.Equal(15, table.Columns["equity"]!.MaxLength);
        Assert.Equal(4, table.Rows[0]["count"]);
    }

    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"student-internship-institution-artifact-{Guid.NewGuid():N}.json");
        var persistence = new JsonStudentInternshipInstitutionPersistence();
        var plan = CreateWritePlan();
        var request = new StudentInternshipInstitutionImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學21",
            DryRun: true,
            OutputFormat: "json",
            Target: StudentInternshipInstitutionPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.Equal(3, result.PreparedRowCount);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.student.student-internship-institution.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("SIRD_STUDENT_INTERNSHIP_INSTITUTION", root.GetProperty("writePlan").GetProperty("primaryTableName").GetString());
            Assert.Equal("SIRD_STUDENT_INTERNSHIP_EQUITY", root.GetProperty("writePlan").GetProperty("detailTableName").GetString());
            Assert.Equal("UNI-0001", root.GetProperty("writePlan").GetProperty("institutionRows")[0].GetProperty("universityKey").GetString());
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
    public void Sql_persistence_commits_institution_and_equity_tables()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStudentInternshipInstitutionPersistence(
            new RecordingDbContextFactory(context),
            () => new DateTime(2026, 5, 26, 12, 0, 0));
        var request = new StudentInternshipInstitutionImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學21",
            DryRun: false,
            OutputFormat: "json",
            Target: StudentInternshipInstitutionPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Equal(2, context.BulkTables.Count);
        Assert.Equal("dbo.SIRD_STUDENT_INTERNSHIP_INSTITUTION", context.BulkTables[0].TableName);
        Assert.Equal("dbo.SIRD_STUDENT_INTERNSHIP_EQUITY", context.BulkTables[1].TableName);
        Assert.Equal("2026/05/26 12:00:00", context.BulkTables[0].Rows[0]["trx_date"]);
        Assert.Equal("Robot", context.BulkTables[0].Rows[0]["trx_user"]);
        Assert.Equal("insurance", context.BulkTables[1].Rows[0]["equity"]);
        Assert.Equal(0, context.BulkTables[0].Rows[0]["rpt_seq"]);
        Assert.Equal(0, context.BulkTables[1].Rows[0]["rpt_seq"]);
        Assert.Equal(1, context.BulkTables[1].Rows[1]["rpt_seq"]);
    }

    [Fact]
    public void Sql_persistence_offsets_rpt_seq_from_existing_rows()
    {
        var context = new RecordingDbContext();
        context.NextRptSeqByTable["SIRD_STUDENT_INTERNSHIP_INSTITUTION"] = 10;
        context.NextRptSeqByTable["SIRD_STUDENT_INTERNSHIP_EQUITY"] = 20;
        var persistence = new SqlStudentInternshipInstitutionPersistence(
            new RecordingDbContextFactory(context),
            () => new DateTime(2026, 5, 26, 12, 0, 0));
        var request = new StudentInternshipInstitutionImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學21",
            DryRun: false,
            OutputFormat: "json",
            Target: StudentInternshipInstitutionPersistenceTarget.Mssql);

        persistence.Commit(CreateWritePlan(), request);

        Assert.Equal(10, context.BulkTables[0].Rows[0]["rpt_seq"]);
        Assert.Equal(20, context.BulkTables[1].Rows[0]["rpt_seq"]);
        Assert.Equal(21, context.BulkTables[1].Rows[1]["rpt_seq"]);
    }

    [Fact]
    public void Sql_persistence_does_not_commit_when_detail_bulk_insert_fails()
    {
        var context = new RecordingDbContext { ThrowOnBulkInsertCall = 2 };
        var persistence = new SqlStudentInternshipInstitutionPersistence(
            new RecordingDbContextFactory(context),
            () => new DateTime(2026, 5, 26, 12, 0, 0));
        var request = new StudentInternshipInstitutionImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學21",
            DryRun: false,
            OutputFormat: "json",
            Target: StudentInternshipInstitutionPersistenceTarget.Mssql);

        Assert.Throws<InvalidOperationException>(() => persistence.Commit(CreateWritePlan(), request));
        Assert.False(context.Committed);
        Assert.Single(context.BulkTables);
        Assert.True(context.Disposed);
    }

    private static StudentInternshipInstitutionWritePlan CreateWritePlan()
        => new(
            PrimaryTableName: "SIRD_STUDENT_INTERNSHIP_INSTITUTION",
            DetailTableName: "SIRD_STUDENT_INTERNSHIP_EQUITY",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            InstitutionRows:
            [
                new StudentInternshipInstitutionWritePlanInstitutionRow(
                    RptSeq: 0,
                    SerialNumber: 1,
                    Id: "113-S21-0001-02222031-AAAAAAAAAAAA-UG-BBBBBBBBBBBB",
                    Year: "113",
                    DataSource: "HEDB",
                    UniversityKey: "UNI-0001",
                    DepartmentId: "02222031",
                    DepartmentName: "民族學系",
                    SchoolSystemId: "SYS-UG",
                    Industry: "教育業",
                    Count: 4,
                    Active: "N",
                    TransactionUser: "Robot",
                    TransactionUserSerialKey: 1),
            ],
            EquityRows:
            [
                new StudentInternshipInstitutionWritePlanEquityRow(
                    RptSeq: 0,
                    SerialNumber: 1,
                    InternshipId: "113-S21-0001-02222031-AAAAAAAAAAAA-UG-BBBBBBBBBBBB",
                    Equity: "insurance",
                    Item: "i2",
                    Count: 4,
                    Active: "N",
                    TransactionUser: "Robot",
                    TransactionUserSerialKey: 1),
                new StudentInternshipInstitutionWritePlanEquityRow(
                    RptSeq: 1,
                    SerialNumber: 1,
                    InternshipId: "113-S21-0001-02222031-AAAAAAAAAAAA-UG-BBBBBBBBBBBB",
                    Equity: "salary",
                    Item: "s4",
                    Count: 4,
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

    private static StudentInternshipInstitutionRow IdentityPlan(string year="113",string university="0001",string department="02222031",string name="民族學系",string system="學士班",string industry="教育業", string path="高教.xlsx") {
        var fields=Enum.GetValues<StudentInternshipInstitutionField>();var cells=fields.Select(_=>"0").ToArray();void Set(StudentInternshipInstitutionField f,string v)=>cells[Array.IndexOf(fields,f)]=v;
        Set(StudentInternshipInstitutionField.Year,year);Set(StudentInternshipInstitutionField.UniversityId,university);Set(StudentInternshipInstitutionField.DepartmentId,department);Set(StudentInternshipInstitutionField.DepartmentName,name);Set(StudentInternshipInstitutionField.EducationSystemName,system);Set(StudentInternshipInstitutionField.Industry,industry);
        var source=new StudentInternshipInstitutionValidatedSourceWorkbook(new(path,"sheet",fields.Select(f=>f.ToString()).ToArray(),[new(4,cells)],"flat"),fields.Select((f,i)=>(f,i)).ToDictionary(x=>x.f,x=>x.i));
        return new StudentInternshipInstitutionShapeTargetStage().Execute(new StudentInternshipInstitutionApplyBusinessRulesStage(new IdentitySchools(),new IdentitySystems()).Execute(source)).Rows[0];
    }
    private sealed class IdentitySchools:IPWeb.AccountingImport.Cli.Accounting.IUniversityKeyResolver {public string Mode=>"Dapper";public string Resolve(string id,int row)=>"UNI-"+id;}
    private sealed class IdentitySystems:IEduSystemResolver {public ResolvedEduSystem Resolve(string name,int row)=>new("KEY","ID",name);}
}
