using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class StudbSuspensionTests
{
    private static readonly string[] Headers = ["學校代碼", "學位", "該學年度至學期底總休學人數", "次學年度第1學期原校在學", "次學年度第1學期他校在學", "次學年度第1學期未在學者", "原校在學同學位", "原校在學不同學位", "他校在學同學位", "他校在學不同學位"];
    private static StudbSuspensionSourceWorkbook Source(string number = "20", int countIndex = 2, string degree = "博士班", int year = 113)
    {
        string[] cells = ["0001", degree, "20", "7", "5", "8", "6", "1", "4", "1"];
        cells[countIndex] = number;
        return new(new SourceWorkbook("source.xlsx", "休學(全)", Headers, [new(7, cells)], null), year);
    }
    private static IReadOnlyList<StudbSuspensionRuledRow> Rules(StudbSuspensionSourceWorkbook source, References? reference = null)
        => new StudbSuspensionApplyBusinessRulesStage(new University(), reference ?? new()).Execute(new StudbSuspensionValidateStage().Execute(source));

    [Theory]
    [InlineData("+12", 12)]
    [InlineData("-3", -3)]
    [InlineData(" 20 ", 20)]
    public void Signed_integer_counts_preserve_original_year(string value, int expected)
    {
        var row = Assert.Single(Rules(Source(value)));
        Assert.Equal(expected, row.Counts.TotalSuspensionByYear);
        Assert.Equal(113, row.Year);
        Assert.Equal("D1", row.EducationSystemId);
        Assert.Equal(1, row.Counts.OtherDifferentDegree);
    }
    [Theory]
    [InlineData("2.5", 2)]
    [InlineData("1,000", 2)]
    [InlineData("1e3", 2)]
    [InlineData("2147483648", 2)]
    [InlineData("", 2)]
    [InlineData("bad", 9)]
    [InlineData("2147483648", 9)]
    public void Invalid_integer_stops_with_exact_source_field(string value, int field)
    {
        var ex = Assert.Throws<AccountingImportException>(() => Rules(Source(value, field)));
        var issue = Assert.Single(ex.Issues);
        Assert.Equal("InvalidInteger", issue.Code);
        Assert.Equal(7, issue.SourceRowNumber);
        Assert.Equal(Headers[field], issue.Field);
    }
    [Fact]
    public void Same_school_different_degrees_preserve_two_rows_in_one_plan()
    {
        var ruled = Rules(Source()).Concat(Rules(Source(degree: "五專"))).ToArray();
        var plan = new StudbSuspensionPrepareWriteStage().Execute(new StudbSuspensionShapeTargetStage().Execute(ruled));
        Assert.Equal(2, plan.Rows.Count);
        Assert.Equal(["D1", "D2"], plan.Rows.Select(r => r.EducationSystemId));
        Assert.Equal([0, 1], plan.Rows.Select(r => r.RptSeq));
        Assert.All(plan.Rows, r => Assert.Equal("STUDB", r.DataSource));
        Assert.All(plan.Rows, r => Assert.Equal("N", r.Active));
    }
    [Fact]
    public void Unknown_degree_keeps_legacy_empty_id()
        => Assert.Equal("", Assert.Single(Rules(Source(degree: "未知"))).EducationSystemId);
    [Fact]
    public void Reference_unavailable_reports_source_field()
    {
        var ex = Assert.Throws<AccountingImportException>(() => Rules(Source(), new(true)));
        var issue = Assert.Single(ex.Issues);
        Assert.Equal("ReferenceLookupUnavailable", issue.Code);
        Assert.Equal(7, issue.SourceRowNumber);
        Assert.Equal("EducationSystem", issue.Field);
    }
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Invalid_year_is_rejected(int year)
        => Assert.Contains(Assert.Throws<AccountingImportException>(() => new StudbSuspensionValidateStage().Execute(Source(year: year))).Issues, i => i.Code == "InvalidYear");
    [Fact]
    public void Missing_required_header_is_rejected()
    {
        var source = Source();
        source = source with { Source = source.Source with { Headers = Headers.Skip(1).ToArray() } };
        Assert.Contains(Assert.Throws<AccountingImportException>(() => new StudbSuspensionValidateStage().Execute(source)).Issues, i => i.Code == "MissingRequiredHeader");
    }
    [Fact]
    public void Empty_workbook_is_rejected()
    {
        var source = Source();
        source = source with { Source = source.Source with { Rows = [] } };
        Assert.Contains(Assert.Throws<AccountingImportException>(() => new StudbSuspensionValidateStage().Execute(source)).Issues, i => i.Code == "MissingDataRows");
    }
    private sealed class University : IUniversityKeyResolver
    {
        public string Mode => "test";
        public string Resolve(string id, int row) => "UNI-"+id;
    }
    private sealed class References(bool unavailable = false) : IStudbSuspensionReferenceQueryService
    {
        public StudbSuspensionEducationSystemReference? GetEducationSystemId(string name)
            => unavailable ? throw new InvalidOperationException("unavailable") : name switch { "博士班" => new("D1"), "五專" => new("D2"), _ => null };
    }
}
