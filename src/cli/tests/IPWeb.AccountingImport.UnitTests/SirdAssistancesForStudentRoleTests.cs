using System.Data;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdAssistancesForStudentRoleTests
{
    [Theory]
    [InlineData("0", "1")]
    [InlineData("-1", "1")]
    [InlineData("bad", "1")]
    [InlineData("113", "3")]
    public void Period_business_validation_belongs_to_Rules_before_queries(string year, string semester)
    {
        SirdAssistancesForStudentValidatedSource? input = null;
        Assert.Null(Record.Exception(() => input = new SirdAssistancesForStudentValidateStage().Execute(Source(year, semester))));
        var query = new Report(); var university = new University();
        var ex = Assert.Throws<AccountingImportException>(() => new SirdAssistancesForStudentApplyBusinessRulesStage(university, query).Execute(input!));
        var issue = Assert.Single(ex.Issues);
        Assert.Equal(("InvalidPeriod", 17, "Year"), (issue.Code, issue.SourceRowNumber, issue.Field));
        Assert.Equal(0, query.Calls); Assert.Equal(0, university.Calls);
    }
    [Theory]
    [InlineData("114", "1")]
    [InlineData("113", "2")]
    [InlineData("0113", "1")]
    public void Mixed_period_fails_before_any_query_preserving_raw_year_policy(string year, string semester)
    {
        var source = Source("113", "上"); source = source with { Rows = [source.Rows[0], Source(year, semester).Rows[0] with { RowNumber = 18 }] };
        SirdAssistancesForStudentValidatedSource? input = null;
        Assert.Null(Record.Exception(() => input = new SirdAssistancesForStudentValidateStage().Execute(source))); var query = new Report(); var university = new University();
        var ex = Assert.Throws<AccountingImportException>(() => new SirdAssistancesForStudentApplyBusinessRulesStage(university, query).Execute(input!));
        Assert.Contains(ex.Issues, i => i.Code == "MixedPeriod" && i.SourceRowNumber == 18 && i.Field == "Year");
        Assert.Equal(0, query.Calls); Assert.Equal(0, university.Calls);
    }
    [Fact]
    public void All_period_issues_are_collected_before_lookup()
    {
        var source = Source("0", "9"); source = source with { Rows = [source.Rows[0], Source("bad", "2").Rows[0] with { RowNumber = 18 }] };
        SirdAssistancesForStudentValidatedSource? input = null;
        Assert.Null(Record.Exception(() => input = new SirdAssistancesForStudentValidateStage().Execute(source))); var query = new Report(); var university = new University();
        var ex = Assert.Throws<AccountingImportException>(() => new SirdAssistancesForStudentApplyBusinessRulesStage(university, query).Execute(input!));
        Assert.Equal([("InvalidPeriod", 17), ("InvalidPeriod", 18), ("MixedPeriod", 18)], ex.Issues.Select(i => (i.Code, i.SourceRowNumber)));
        Assert.Equal(0, query.Calls); Assert.Equal(0, university.Calls);
    }
    [Fact]
    public void Structural_failure_has_priority_over_period_business_errors()
    {
        var source = Source("0", "9"); source = source with { Rows = [source.Rows[0], Source("113", "1").Rows[0] with { RowNumber = 18, Cells = Source("113", "1").Rows[0].Cells.Take(9).ToArray() }] };
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => new SirdAssistancesForStudentValidateStage().Execute(source)).Issues);
        Assert.Equal(("MissingCell", 18), (issue.Code, issue.SourceRowNumber));
    }
    [Fact]
    public void Missing_cell_is_a_structural_Validate_failure()
    {
        var source = Source("113", "1"); source = source with { Rows = [source.Rows[0] with { Cells = source.Rows[0].Cells.Take(9).ToArray() }] };
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => new SirdAssistancesForStudentValidateStage().Execute(source)).Issues);
        Assert.Equal(("MissingCell", 17), (issue.Code, issue.SourceRowNumber));
    }
    [Fact]
    public void Original_semester_numeric_kind_and_male_major_policy_remains()
    {
        var source = Source("113", "上"); source = source with { Rows = [source.Rows[0], Source("113", "1").Rows[0] with { RowNumber = 18 }] };
        var input = new SirdAssistancesForStudentValidateStage().Execute(source);
        var ruled = new SirdAssistancesForStudentApplyBusinessRulesStage(new University(), new Report()).Execute(input);
        Assert.Equal(2, ruled.Count); Assert.All(ruled, r => { Assert.Equal(-3, r.Male.Count); Assert.Equal(0, r.Male.MoeDollar); Assert.Equal(400, r.Female.SchoolDollar); Assert.Equal("D", r.MeasuresKind); });
        var shaped = new SirdAssistancesForStudentShapeTargetStage().Execute(ruled);
        Assert.Equal([("Male", 17), ("Male", 18), ("Female", 17), ("Female", 18)], shaped.Select(r => (r.Gender, r.SourceRowNumber)));
    }
    [Theory]
    [InlineData(0L)]
    [InlineData(2147483649L)]
    [InlineData(4294967295L)]
    public void Invalid_allocated_key_stops_before_Bulk(long key)
    {
        var context = new Context(); Action commit = () => new SqlSirdAssistancesForStudentPersistence(new Factory(context), new Sequence(key)).Commit(Plan(), new("in.xlsx", null, "TVEDB", ReportPersistenceTarget.Mssql));
        if (key == 0) Assert.Throws<InvalidOperationException>(commit); else Assert.Throws<OverflowException>(commit);
        Assert.Empty(context.Tables); Assert.False(context.Committed);
    }
    [Theory]
    [InlineData(1L, 0)]
    [InlineData(101L, 100)]
    [InlineData(2147483648L, int.MaxValue)]
    public void Valid_allocated_key_uses_original_global_key_minus_one(long key, int sequence)
    {
        var context = new Context(); new SqlSirdAssistancesForStudentPersistence(new Factory(context), new Sequence(key)).Commit(Plan(), new("in.xlsx", null, "TVEDB", ReportPersistenceTarget.Mssql));
        Assert.Equal(sequence, Assert.Single(context.Tables).Rows[0]["RPT_SEQ"]); Assert.Equal(key.ToString("X12"), context.Tables[0].Rows[0]["ASSISTANCES_KEY"]); Assert.True(context.Committed);
    }
    [Fact]
    public void Late_sequence_overflow_materializes_before_first_Bulk()
    {
        var context = new Context(); var plan = Plan(); plan = plan with { Rows = [plan.Rows[0], plan.Rows[0] with { RptSeq = 1 }] };
        Assert.Throws<OverflowException>(() => new SqlSirdAssistancesForStudentPersistence(new Factory(context), new Sequence(2147483648L)).Commit(plan, new("in.xlsx", null, "TVEDB", ReportPersistenceTarget.Mssql)));
        Assert.Empty(context.Tables); Assert.False(context.Committed);
    }
    [Fact]
    public void Late_DataTable_length_failure_materializes_before_first_Bulk()
    {
        var context = new Context(); var plan = Plan(); plan = plan with { Rows = [plan.Rows[0], plan.Rows[0] with { RptSeq = 1, MeasuresKind = new string('X', 101) }] };
        Assert.Throws<AccountingImportException>(() => new SqlSirdAssistancesForStudentPersistence(new Factory(context), new Sequence(1)).Commit(plan, new("in.xlsx", null, "TVEDB", ReportPersistenceTarget.Mssql)));
        Assert.Empty(context.Tables); Assert.False(context.Committed);
    }
    private static SourceWorkbook Source(string year, string semester)
        => new("in.xlsx", "Sheet1", ["學年度", "學期", "學校代碼", "助學措施類別", "補助人數(次)男", "補助人數(次)女", "教育部補助經費(A)男", "教育部補助經費(A)女", "學校自籌經費(B)男", "學校自籌經費(B)女"], [new(17, [year, semester, "0001", "校內住宿優惠", "-3", "4", "2147483648", "100", "300", "400"])], null);
    private static SirdAssistancesForStudentWritePlan Plan()
        => new("SIRD_ASSISTANCES_FOR_STUDENT", false, [new(0, "AS0000000001", 1, "RPTMST1131", "TVEDB", "UNI-0001", "B", "Male", 1, 2m, 3m, "Y", "N", "Robot", 1)]);
    private sealed class Report : ISirdAssistancesForStudentReportMasterQueryService
    { public int Calls { get; private set; } public SirdAssistancesForStudentReportMasterKeyDto? GetKey(string year, string semester) { Calls++; return new("RPTMST" + year + semester); } }
    private sealed class University : IUniversityKeyResolver
    { public string Mode => "Legacy"; public int Calls { get; private set; } public string Resolve(string id, int row) { Calls++; return "UNI-" + id; } }
    private sealed class Sequence(long start) : ISysSequenceService
    { public string[] GetsysKey(IAccountingDbContext context, string id, int count) => Enumerable.Range(0, count).Select(i => (start + i).ToString("X12")).ToArray(); }
    private sealed class Factory(Context context) : IAccountingDbContextFactory
    { public IAccountingDbContext Create() => context; }
    private sealed class Context : IAccountingDbContext
    {
        private readonly SirdAssistancesForStudentSchemaGuardTests.Fixture fixture = new();
        public IDbConnection Connection => fixture.Context.Connection; public IDbTransaction Transaction => fixture.Context.Transaction;
        public List<DataTable> Tables { get; } = []; public bool Committed { get; private set; }
        public void BulkInsert(DataTable table) => Tables.Add(table); public void Commit() => Committed = true; public void Dispose() { }
    }
}
