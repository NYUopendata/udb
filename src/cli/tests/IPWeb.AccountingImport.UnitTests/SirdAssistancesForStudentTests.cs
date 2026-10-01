using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdAssistancesForStudentTests
{
    private static readonly string[] Headers = ["學年度", "學期", "學校代碼", "助學措施類別",
        "補助人數(次)男", "補助人數(次)女", "教育部補助經費(A)男", "教育部補助經費(A)女", "學校自籌經費(B)男", "學校自籌經費(B)女"];
    private static SourceWorkbook Source(string kind, string male = "3", string femaleMoe = "100", string semester = "1")
        => new("source.xlsx", "Sheet1", Headers,
            [new(2, ["113", semester, "0001", kind, male, "4", "200", femaleMoe, "300", "400"])], null);
    private static IReadOnlyList<SirdAssistancesForStudentRuledRow> Rules(SourceWorkbook source)
        => new SirdAssistancesForStudentApplyBusinessRulesStage(new University(), new Report()).Execute(
            new SirdAssistancesForStudentValidateStage().Execute(source));

    /// <summary>測試目標：規則階段保持來源粒度，Shape才展開兩性別並保留numeric值。</summary>
    [Fact]
    public void Rules_keep_source_grain_and_shape_two_genders()
    {
        var ruled = Rules(Source("生活助學金"));
        Assert.Single(ruled);
        var rows = new SirdAssistancesForStudentShapeTargetStage().Execute(ruled);
        Assert.Equal(["Male", "Female"], rows.Select(r => r.Gender));
        Assert.Equal([3, 4], rows.Select(r => r.Count));
        Assert.Equal([200m, 100m], rows.Select(r => r.MoeDollar));
        Assert.Equal([300m, 400m], rows.Select(r => r.SchoolDollar));
    }
    /// <summary>測試目標：種類只依legacy exact字串映射，其餘名稱保留。</summary>
    [Theory]
    [InlineData("大專校院弱勢學生助學金", "A")]
    [InlineData("工讀助學金", "E")]
    [InlineData("生活助學金", "B")]
    [InlineData("研究生獎助學金", "F")]
    [InlineData("緊急紓困助學金", "C")]
    [InlineData("住宿優惠", "D")]
    [InlineData("校內住宿優惠", "校內住宿優惠")]
    [InlineData("  工讀助學金  ", "E")]
    [InlineData("  ", "")]
    public void Kind_mapping_matches_legacy(string source, string expected)
        => Assert.Equal(expected, Assert.Single(Rules(Source(source))).MeasuresKind);

    /// <summary>測試目標：單欄invalid numeric依legacy為0，不影响其他numeric欄。</summary>
    [Theory]
    [InlineData("")]
    [InlineData("invalid")]
    [InlineData("1,000")]
    [InlineData("2147483648")]
    [InlineData("1.5")]
    public void Invalid_numeric_retains_legacy_zero_and_other_values(string value)
    {
        var row = Assert.Single(Rules(Source("工讀助學金", value)));
        Assert.Equal(0, row.Male.Count);
        Assert.Equal(200, row.Male.MoeDollar);
        Assert.Equal(100, row.Female.MoeDollar);
    }
    /// <summary>測試目標：空資料停止於Validate。</summary>
    [Fact]
    public void Empty_data_is_rejected()
    {
        var input = Source("工讀助學金") with { Rows = [] };
        var ex = Assert.Throws<AccountingImportException>(() => new SirdAssistancesForStudentValidateStage().Execute(input));
        Assert.Contains(ex.Issues, i => i.Code == "MissingDataRows");
    }
    /// <summary>測試目標：失敗欄為0並繼續解析後續欄，負數依legacy保留。</summary>
    [Fact]
    public void Invalid_female_money_does_not_erase_school_money()
    {
        var row = Assert.Single(Rules(Source("工讀助學金", "-3", "2147483648")));
        Assert.Equal(-3, row.Male.Count);
        Assert.Equal(0, row.Female.MoeDollar);
        Assert.Equal(400, row.Female.SchoolDollar);
    }
    /// <summary>測試目標：多來源保留legacy全male後全female的順序。</summary>
    [Fact]
    public void Shape_preserves_male_major_order()
    {
        var source = Source("工讀助學金");
        source = source with { Rows = [source.Rows[0], source.Rows[0] with { RowNumber = 3 }] };
        var shaped = new SirdAssistancesForStudentShapeTargetStage().Execute(Rules(source));
        Assert.Equal([("Male",2),("Male",3),("Female",2),("Female",3)], shaped.Select(r => (r.Gender,r.SourceRowNumber)));
    }
    /// <summary>測試目標：表頭缺失或重複不能進入規則／寫入。</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Invalid_headers_are_rejected(bool duplicate)
    {
        var input = Source("工讀助學金") with { Headers = duplicate ? [.. Headers, Headers[0]] : Headers[1..] };
        Assert.Throws<AccountingImportException>(() => new SirdAssistancesForStudentValidateStage().Execute(input));
    }
    /// <summary>測試目標：同一來源混不同period被拒絕，避免legacyfirst-row覆蓋。</summary>
    [Fact]
    public void Mixed_period_is_rejected()
    {
        var input = Source("工讀助學金");
        input = input with { Rows = [input.Rows[0], input.Rows[0] with { Cells = ["113", "2", .. input.Rows[0].Cells.Skip(2)] }] };
        var ex = Assert.Throws<AccountingImportException>(() => new SirdAssistancesForStudentValidateStage().Execute(input));
        Assert.Contains(ex.Issues, i => i.Code == "MixedPeriod");
    }
    /// <summary>測試目標：period lookup缺失保留來源欄列。</summary>
    [Fact]
    public void Missing_period_key_identifies_source_row_and_field()
    {
        var source = new SirdAssistancesForStudentValidateStage().Execute(Source("工讀助學金"));
        var ex = Assert.Throws<AccountingImportException>(() => new SirdAssistancesForStudentApplyBusinessRulesStage(new University(), new Report(true)).Execute(source));
        var issue = Assert.Single(ex.Issues);
        Assert.Equal("ReportMasterLookupNotFound", issue.Code);
        Assert.Equal(2, issue.SourceRowNumber);
        Assert.Equal("Year", issue.Field);
    }
    /// <summary>測試目標：上／1或下／2代表相同學期。</summary>
    [Theory]
    [InlineData("上", "1")]
    [InlineData("下", "2")]
    public void Equivalent_semesters_are_one_period(string text, string number)
    {
        var input = Source("工讀助學金", semester: text);
        input = input with { Rows = [input.Rows[0], input.Rows[0] with { Cells = ["113", number, .. input.Rows[0].Cells.Skip(2)] }] };
        Assert.Equal(2, Rules(input).Count);
    }
    /// <summary>測試目標：QueryService例外保留來源歸屬，不進入Shape。</summary>
    [Fact]
    public void Query_exception_is_a_lookup_issue()
    {
        var input = new SirdAssistancesForStudentValidateStage().Execute(Source("工讀助學金"));
        var ex = Assert.Throws<AccountingImportException>(() => new SirdAssistancesForStudentApplyBusinessRulesStage(new University(), new BrokenReport()).Execute(input));
        Assert.Equal("ReportMasterLookupUnavailable", Assert.Single(ex.Issues).Code);
    }
    /// <summary>測試目標：學校未解析成key時停止。</summary>
    [Fact]
    public void Missing_university_is_an_issue()
    {
        var input = new SirdAssistancesForStudentValidateStage().Execute(Source("工讀助學金"));
        var ex = Assert.Throws<AccountingImportException>(() => new SirdAssistancesForStudentApplyBusinessRulesStage(new MissingUniversity(), new Report()).Execute(input));
        Assert.Equal("UniversityKeyNotFound", Assert.Single(ex.Issues).Code);
    }
    private sealed class BrokenReport : ISirdAssistancesForStudentReportMasterQueryService
    {
        public SirdAssistancesForStudentReportMasterKeyDto? GetKey(string year, string semester) => throw new InvalidOperationException("unavailable");
    }
    private sealed class MissingUniversity : IUniversityKeyResolver
    {
        public string Mode => "test";
        public string Resolve(string id, int row) => "";
    }
    private sealed class University : IUniversityKeyResolver
    {
        public string Mode => "test";
        public string Resolve(string id, int row) => "UNI-" + id;
    }
    private sealed class Report(bool missing = false) : ISirdAssistancesForStudentReportMasterQueryService
    {
        public SirdAssistancesForStudentReportMasterKeyDto? GetKey(string year, string semester) => missing ? null : new("RPTMST"+year+semester);
    }
}
