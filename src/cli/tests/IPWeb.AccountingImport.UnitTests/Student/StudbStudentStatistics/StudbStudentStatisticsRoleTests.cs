using System.Data;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class StudbStudentStatisticsRoleTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Year_invariant_belongs_to_Rules_before_lookup(int year)
    {
        StudbStudentStatisticsValidatedSource? validated = null;
        Assert.Null(Record.Exception(() => validated = new StudbStudentStatisticsValidateStage().Execute(Source(year))));
        var university = new University();
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => new StudbStudentStatisticsApplyBusinessRulesStage(university).Execute(validated!)).Issues);
        Assert.Equal(("InvalidYear", "Year"), (issue.Code, issue.Field));
        Assert.Equal("Academic year must be positive.", issue.Message);
        Assert.Null(issue.SourceRowNumber);
        Assert.Equal(0, university.Calls);
    }
    [Fact]
    public void Structural_error_precedes_typed_year_without_aggregate_engine()
    {
        var source = Source(0); source = source with { Source = source.Source with { Headers = Headers.Skip(1).ToArray() } };
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => new StudbStudentStatisticsValidateStage().Execute(source)).Issues);
        Assert.Equal(("MissingRequiredHeader", "學校代碼"), (issue.Code, issue.Field));
    }
    [Fact]
    public void Rules_program_payload_preserves_source_headers_instead_of_target_codes()
    {
        var row = Assert.Single(new StudbStudentStatisticsApplyBusinessRulesStage(new University()).Execute(new StudbStudentStatisticsValidateStage().Execute(Source())));
        var property = typeof(StudbStudentStatisticsProgramCount).GetProperty("SourceHeader");
        Assert.NotNull(property);
        Assert.Null(typeof(StudbStudentStatisticsProgramCount).GetProperty("EducationSystemId"));
        Assert.Equal(Headers.Skip(1), row.Programs.Select(p => (string)property.GetValue(p)!));
        Assert.Equal(new[] { 12, 0, 2, 3, 4, 5, 6, 7 }, row.Programs.Select(p => p.Count));
    }
    [Theory]
    [InlineData("博士班", "D")]
    [InlineData("碩士班(日間)", "MR")]
    [InlineData("碩士在職專班", "MT")]
    [InlineData("學士班(日間)", "4R")]
    [InlineData("學士班(進修)", "4T")]
    [InlineData("二專(日間)", "2R")]
    [InlineData("二專(進修)", "2T")]
    [InlineData("五專", "5")]
    public void Shape_maps_source_program_name_to_original_target_code(string header, string code)
    {
        var row = Assert.Single(new StudbStudentStatisticsShapeTargetStage().Execute([new(7, 114, "STUDB", "UNI-0001", [new(header, 0)])]));
        Assert.Equal(code, row.EducationSystemId);
        Assert.Equal(0, row.Count);
        Assert.Equal(7, row.SourceRowNumber);
    }
    [Theory]
    [InlineData("DataSource")]
    [InlineData("UniversityKey")]
    public void Shape_owns_target_capacity(string field)
    {
        var row = Ruled(); row = field == "DataSource" ? row with { DataSource = new string('X', 13) } : row with { UniversityKey = new string('X', 13) };
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => new StudbStudentStatisticsShapeTargetStage().Execute([row])).Issues);
        Assert.Equal(("FieldTooLong", field, 7), (issue.Code, issue.Field, issue.SourceRowNumber));
    }
    [Fact]
    public void Legal_twelve_keys_and_signed_count_remain_unmodified()
    {
        var ruled = Ruled() with { DataSource = new string('X', 12), UniversityKey = new string('Y', 12), Programs = [new("博士班", int.MinValue)] };
        var row = Assert.Single(new StudbStudentStatisticsShapeTargetStage().Execute([ruled]));
        Assert.Equal((ruled.DataSource, ruled.UniversityKey, "D", int.MinValue), (row.DataSource, row.UniversityKey, row.EducationSystemId, row.Count));
    }
    [Fact]
    public void Optional_count_columns_still_default_zero_and_expand_all_eight()
    {
        var source = Source(); source = source with { Source = source.Source with { Headers = ["學校代碼"], Rows = [new(7, ["0001"])] } };
        var ruled = new StudbStudentStatisticsApplyBusinessRulesStage(new University()).Execute(new StudbStudentStatisticsValidateStage().Execute(source));
        var plan = new StudbStudentStatisticsPrepareWriteStage().Execute(new StudbStudentStatisticsShapeTargetStage().Execute(ruled));
        Assert.Equal(8, plan.Rows.Count); Assert.All(plan.Rows, r => Assert.Equal(0, r.Count));
        Assert.Equal(new[] { "D", "MR", "MT", "4R", "4T", "2R", "2T", "5" }, plan.Rows.Select(r => r.EducationSystemId));
    }
    [Theory]
    [InlineData(0L)]
    [InlineData(2147483649L)]
    [InlineData(4294967295L)]
    public void Invalid_allocated_key_stops_before_Bulk(long key)
    {
        var context = new Context();
        Action commit = () => new SqlStudbStudentStatisticsPersistence(new Factory(context), new Sequence(key)).Commit(Plan(), Request());
        if (key == 0) Assert.Throws<InvalidOperationException>(commit);
        else Assert.Throws<OverflowException>(commit);
        Assert.Empty(context.Tables);
        Assert.False(context.Committed);
    }
    [Theory]
    [InlineData(1L, 0)]
    [InlineData(101L, 100)]
    [InlineData(2147483648L, int.MaxValue)]
    public void Valid_global_key_minus_one_is_preserved(long key, int expected)
    {
        var context = new Context();
        Assert.Null(Record.Exception(() => new SqlStudbStudentStatisticsPersistence(new Factory(context), new Sequence(key)).Commit(Plan(), Request())));
        Assert.Equal(expected, Assert.Single(context.Tables).Rows[0]["RPT_SEQ"]);
        Assert.True(context.Committed);
    }
    [Fact]
    public void Late_sequence_overflow_materializes_before_first_Bulk()
    {
        var context = new Context();
        var plan = Plan() with { Rows = [Plan().Rows[0], Plan().Rows[0] with { RptSeq = 1 }] };
        Assert.Throws<OverflowException>(() => new SqlStudbStudentStatisticsPersistence(new Factory(context), new Sequence(2147483648L)).Commit(plan, Request()));
        Assert.Empty(context.Tables);
        Assert.False(context.Committed);
    }
    [Fact]
    public void Late_DataTable_capacity_failure_also_precedes_first_Bulk()
    {
        var context = new Context();
        var plan = Plan() with { Rows = [Plan().Rows[0], Plan().Rows[0] with { RptSeq = 1, UniversityKey = new string('X', 13) }] };
        Assert.Throws<ArgumentException>(() => new SqlStudbStudentStatisticsPersistence(new Factory(context), new Sequence(1)).Commit(plan, Request()));
        Assert.Empty(context.Tables);
        Assert.False(context.Committed);
    }
    [Fact]
    public void Missing_university_precedes_bad_count_as_original_lookup_first_policy()
    {
        var source = Source();
        var cells = source.Source.Rows[0].Cells.ToArray(); cells[1] = "bad";
        source = source with { Source = source.Source with { Rows = [new(7, cells)] } };
        var university = new University("");
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => new StudbStudentStatisticsApplyBusinessRulesStage(university).Execute(new StudbStudentStatisticsValidateStage().Execute(source))).Issues);
        Assert.Equal(("UniversityKeyNotFound", "UniversityId", 7), (issue.Code, issue.Field, issue.SourceRowNumber));
        Assert.Equal(1, university.Calls);
    }
    private static readonly string[] Headers = ["學校代碼", "博士班", "碩士班(日間)", "碩士在職專班", "學士班(日間)", "學士班(進修)", "二專(日間)", "二專(進修)", "五專"];
    private static StudbStudentStatisticsSourceWorkbook Source(int year = 114) => new(new("in.xlsx", "114在學生", Headers, [new(7, ["0001", "12", "0", "2", "3", "4", "5", "6", "7"])], null), year);
    private static StudbStudentStatisticsRuledRow Ruled() => new(7, 114, "STUDB", "UNI-0001", [new("博士班", 12)]);
    private static StudbStudentStatisticsWritePlan Plan() => new("STUDB_STUDENT_STATISTICS", false, [new(0, "000000000001", 1, 114, "STUDB", "UNI-0001", "D", 12, "Y", "N", "Robot", 1)]);
    private static StudbStudentStatisticsImportRequest Request() => new("in.xlsx", null, 114, ReportPersistenceTarget.Mssql);
    private sealed class University(string key = "UNI-0001") : IUniversityKeyResolver
    {
        public int Calls { get; private set; }
        public string Mode => "Test";
        public string Resolve(string id, int row) { Calls++; return key; }
    }
    private sealed class Sequence(long start) : ISysSequenceService { public string[] GetsysKey(IAccountingDbContext c, string id, int count) => Enumerable.Range(0, count).Select(i => (start + i).ToString("X12")).ToArray(); }
    private sealed class Factory(Context context) : IAccountingDbContextFactory { public IAccountingDbContext Create() => context; }
    private sealed class Context : IAccountingDbContext
    {
        public IDbConnection Connection => throw new NotSupportedException();
        public IDbTransaction Transaction => throw new NotSupportedException();
        public List<DataTable> Tables { get; } = [];
        public bool Committed { get; private set; }
        public void BulkInsert(DataTable table) => Tables.Add(table);
        public void Commit() => Committed = true;
        public void Dispose() { }
    }
}
