using System.Data;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class StudbSuspensionRoleTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Year_invariant_belongs_to_Rules_before_any_lookup(int year)
    {
        StudbSuspensionValidatedSource? validated = null;
        Assert.Null(Record.Exception(() => validated = new StudbSuspensionValidateStage().Execute(Source(year))));
        var university = new University();
        var education = new Education();
        var ex = Assert.Throws<AccountingImportException>(() => new StudbSuspensionApplyBusinessRulesStage(university, education).Execute(validated!));
        var issue = Assert.Single(ex.Issues);
        Assert.Equal(("InvalidYear", "Year"), (issue.Code, issue.Field));
        Assert.Equal("Academic year must be positive.", issue.Message);
        Assert.Null(issue.SourceRowNumber);
        Assert.Equal(0, university.Calls);
        Assert.Equal(0, education.Calls);
    }
    [Fact]
    public void Typed_structural_error_precedes_business_year_without_aggregate_engine()
    {
        var source = Source(0);
        source = source with { Source = source.Source with { Headers = Headers.Where(h => h != "學位").ToArray() } };
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => new StudbSuspensionValidateStage().Execute(source)).Issues);
        Assert.Equal(("MissingRequiredHeader", "學位"), (issue.Code, issue.Field));
    }
    [Theory]
    [InlineData("DataSource")]
    [InlineData("UniversityKey")]
    [InlineData("EducationSystemId")]
    public void Shape_owns_target_key_capacity(string field)
    {
        var ruled = Ruled();
        ruled = field switch {
            "DataSource" => ruled with { DataSource = new string('X', 13) },
            "UniversityKey" => ruled with { UniversityKey = new string('X', 13) },
            _ => ruled with { EducationSystemId = new string('X', 13) },
        };
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => new StudbSuspensionShapeTargetStage().Execute([ruled])).Issues);
        Assert.Equal(("FieldTooLong", field, 7), (issue.Code, issue.Field, issue.SourceRowNumber));
    }
    [Theory]
    [InlineData("DataSource")]
    [InlineData("UniversityKey")]
    [InlineData("EducationSystemId")]
    public void Legal_twelve_character_keys_and_all_eight_counts_are_preserved(string field)
    {
        var ruled = Ruled();
        var key = new string('X', 12);
        ruled = field switch {
            "DataSource" => ruled with { DataSource = key },
            "UniversityKey" => ruled with { UniversityKey = key },
            _ => ruled with { EducationSystemId = key },
        };
        var row = Assert.Single(new StudbSuspensionShapeTargetStage().Execute([ruled]));
        Assert.Equal(ruled.DataSource, row.DataSource);
        Assert.Equal(ruled.UniversityKey, row.UniversityKey);
        Assert.Equal(ruled.EducationSystemId, row.EducationSystemId);
        Assert.Equal(new[] { 20, 7, 5, 8, 6, 1, 4, 1 }, new[] { row.TotalSuspensionByYear, row.OriginalSchool, row.OtherSchool, row.NotStudying, row.OriginalSameDegree, row.OriginalDifferentDegree, row.OtherSameDegree, row.OtherDifferentDegree });
    }
    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void Original_signed_Count_policy_does_not_validate_or_rewrite_subtotals(int total)
    {
        var source = Source();
        var cells = source.Source.Rows[0].Cells.ToArray();
        cells[2] = total.ToString(System.Globalization.CultureInfo.CurrentCulture);
        source = source with { Source = source.Source with { Rows = [new(7, cells)] } };
        var ruled = new StudbSuspensionApplyBusinessRulesStage(new University(), new Education()).Execute(new StudbSuspensionValidateStage().Execute(source));
        var plan = new StudbSuspensionPrepareWriteStage().Execute(new StudbSuspensionShapeTargetStage().Execute(ruled));
        Assert.Equal(total, Assert.Single(plan.Rows).TotalSuspensionByYear);
        Assert.Equal(7, plan.Rows[0].OriginalSchool);
    }
    [Fact]
    public void Rules_keep_resolved_long_key_until_Shape()
    {
        var ruled = new StudbSuspensionApplyBusinessRulesStage(new University(new string('X', 13)), new Education()).Execute(new StudbSuspensionValidateStage().Execute(Source()));
        Assert.Equal(13, Assert.Single(ruled).UniversityKey.Length);
        Assert.Throws<AccountingImportException>(() => new StudbSuspensionShapeTargetStage().Execute(ruled));
    }
    [Fact]
    public void Unknown_education_system_empty_id_remains_legal()
    {
        var ruled = new StudbSuspensionApplyBusinessRulesStage(new University(), new Education(null)).Execute(new StudbSuspensionValidateStage().Execute(Source()));
        Assert.Equal("", Assert.Single(new StudbSuspensionShapeTargetStage().Execute(ruled)).EducationSystemId);
    }
    [Theory]
    [InlineData(0L)]
    [InlineData(2147483649L)]
    [InlineData(4294967295L)]
    public void Invalid_allocated_key_stops_before_Bulk(long key)
    {
        var context = new Context();
        Action commit = () => new SqlStudbSuspensionPersistence(new Factory(context), new Sequence(key)).Commit(Plan(), Request());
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
        Assert.Null(Record.Exception(() => new SqlStudbSuspensionPersistence(new Factory(context), new Sequence(key)).Commit(Plan(), Request())));
        Assert.Equal(expected, Assert.Single(context.Tables).Rows[0]["RPT_SEQ"]);
        Assert.True(context.Committed);
    }
    [Fact]
    public void Late_sequence_overflow_materializes_before_first_Bulk()
    {
        var context = new Context();
        var plan = Plan() with { Rows = [Plan().Rows[0], Plan().Rows[0] with { RptSeq = 1 }] };
        Assert.Throws<OverflowException>(() => new SqlStudbSuspensionPersistence(new Factory(context), new Sequence(2147483648L)).Commit(plan, Request()));
        Assert.Empty(context.Tables);
        Assert.False(context.Committed);
    }
    [Fact]
    public void Late_DataTable_capacity_failure_also_precedes_first_Bulk()
    {
        var context = new Context();
        var plan = Plan() with { Rows = [Plan().Rows[0], Plan().Rows[0] with { RptSeq = 1, UniversityKey = new string('X', 13) }] };
        Assert.Throws<ArgumentException>(() => new SqlStudbSuspensionPersistence(new Factory(context), new Sequence(1)).Commit(plan, Request()));
        Assert.Empty(context.Tables);
        Assert.False(context.Committed);
    }
    [Fact]
    public void Existing_count_failure_precedes_missing_university_without_any_lookup()
    {
        var source = Source(); var cells = source.Source.Rows[0].Cells.ToArray(); cells[2] = "bad";
        source = source with { Source = source.Source with { Rows = [new(7, cells)] } };
        var university = new University(""); var education = new Education();
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => new StudbSuspensionApplyBusinessRulesStage(university, education).Execute(new StudbSuspensionValidateStage().Execute(source))).Issues);
        Assert.Equal(("InvalidInteger", Headers[2], 7), (issue.Code, issue.Field, issue.SourceRowNumber));
        Assert.Equal(0, university.Calls); Assert.Equal(0, education.Calls);
    }
    private static readonly string[] Headers = ["學校代碼", "學位", "該學年度至學期底總休學人數", "次學年度第1學期原校在學", "次學年度第1學期他校在學", "次學年度第1學期未在學者", "原校在學同學位", "原校在學不同學位", "他校在學同學位", "他校在學不同學位"];
    private static StudbSuspensionSourceWorkbook Source(int year = 113)
        => new(new("in.xlsx", "休學(全)", Headers, [new(7, ["0001", "博士班", "20", "7", "5", "8", "6", "1", "4", "1"])], null), year);
    private static StudbSuspensionRuledRow Ruled() => new(7, 113, "STUDB", "UNI-0001", "D1", new(20, 7, 5, 8, 6, 1, 4, 1));
    private static StudbSuspensionWritePlan Plan() => new("STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT", false, [new(0, 113, "STUDB", "UNI-0001", "D1", 20, 7, 5, 8, 6, 1, 4, 1, "N", "Robot", 1)]);
    private static StudbSuspensionImportRequest Request() => new("in.xlsx", null, 113, ReportPersistenceTarget.Mssql);
    private sealed class University(string key = "UNI-0001") : IUniversityKeyResolver
    {
        public int Calls { get; private set; }
        public string Mode => "Test";
        public string Resolve(string id, int row) { Calls++; return key; }
    }
    private sealed class Education(string? id = "D1") : IStudbSuspensionReferenceQueryService
    {
        public int Calls { get; private set; }
        public StudbSuspensionEducationSystemReference? GetEducationSystemId(string name) { Calls++; return id is null ? null : new(id); }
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
