using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class StatAccommodationStatusTests
{
    private static readonly string[] Headers = ["學年度", "學校代碼", "縣市名稱", "申請學校宿舍人數",
        "自有宿舍住宿人數男", "自有宿舍住宿人數女", "學校租賃宿舍住宿人數男", "學校租賃宿舍住宿人數女",
        "學生校外租屋人數男", "學生校外租屋人數女", "學校提供住宿之比例"];
    private static StatAccommodationStatusSourceWorkbook Source(string grade = "N", string applicants = "20", string percent = "66.7", string county = "臺北市", string year = "114", string semester = "1")
        => new(new SourceWorkbook("source.xlsx", "Sheet1", Headers,
            [new(2, [year, "0001", county, applicants, "3", "4", "5", "6", "7", "8", percent])], null), grade, semester);
    private static IReadOnlyList<StatAccommodationStatusRuledRow> Rules(IReadOnlyList<StatAccommodationStatusSourceWorkbook> sources, References? references = null)
        => new StatAccommodationStatusApplyBusinessRulesStage(new University(), references ?? new()).Execute(
            new StatAccommodationStatusValidateStage().Execute(sources));

    /// <summary>測試目標：來源campus/county粒度一對一，兩grade同校不得去重。</summary>
    [Fact]
    public void Two_profiles_keep_each_source_row_and_grade()
    {
        var ruled = Rules([Source(), Source("1", county: "新北市")]);
        Assert.Equal(2, ruled.Count);
        var rows = new StatAccommodationStatusShapeTargetStage().Execute(ruled);
        Assert.Equal(["N", "1"], rows.Select(r => r.Grade));
        Assert.Equal(["01", "02"], rows.Select(r => r.CountyId));
        Assert.All(rows, r => Assert.Equal("UNI-0001", r.UniversityKey));
        Assert.All(rows, r => Assert.Equal(66.7m, r.ResidencePercent));
        Assert.Equal(8, rows[1].OutsideResidenceFemale);
    }
    /// <summary>測試目標：依legacy style解析整數，失敗單欄0且其他欄保留。</summary>
    [Theory]
    [InlineData("1,000", 1000)]
    [InlineData("2.0", 2)]
    [InlineData("2.5", 0)]
    [InlineData("(3)", -3)]
    [InlineData("-4", -4)]
    [InlineData("", 0)]
    [InlineData("invalid", 0)]
    [InlineData("2147483648", 0)]
    [InlineData("1e3", 0)]
    public void Numeric_semantics_match_legacy(string input, int expected)
    {
        var row = Assert.Single(Rules([Source(applicants: input)]));
        Assert.Equal(expected, row.Values.NumberOfApplicants);
        Assert.Equal(3, row.Values.OwnersResidenceMale);
        Assert.Equal(8, row.Values.OutsideResidenceFemale);
    }
    /// <summary>測試目標：percent保留數字尺度，不除100或算公式取代。</summary>
    [Theory]
    [InlineData("66.7", "66.7")]
    [InlineData("66.7%", "0")]
    [InlineData("(1.25)", "-1.25")]
    [InlineData("-2.55", "-2.55")]
    [InlineData("", "0")]
    public void Percent_preserves_legacy_numeric_scale(string input, string expected)
        => Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), Assert.Single(Rules([Source(percent: input)])).Values.ResidencePercent);
    /// <summary>測試目標：county digits/hyphen清除後exact lookup，missing維持empty。</summary>
    [Theory]
    [InlineData("01-臺北市", "01")]
    [InlineData("未列縣市", "")]
    public void County_cleanup_and_missing_match_legacy(string name, string expected)
        => Assert.Equal(expected, Assert.Single(Rules([Source(county: name)])).CountyId);
    /// <summary>測試目標：合法Profile、sourceperiod、表頭是前置必要條件。</summary>
    [Theory]
    [InlineData("grade")]
    [InlineData("semester")]
    [InlineData("mixedYear")]
    [InlineData("empty")]
    [InlineData("missingHeader")]
    [InlineData("duplicateHeader")]
    public void Invalid_sources_are_rejected(string scenario)
    {
        var source = Source();
        IReadOnlyList<StatAccommodationStatusSourceWorkbook> sources = scenario switch
        {
            "grade" => [source with { Grade = "2" }],
            "semester" => [source with { Semester = "3" }],
            "mixedYear" => [source, Source(year: "113")],
            "empty" => [source with { Source = source.Source with { Rows = [] } }],
            "missingHeader" => [source with { Source = source.Source with { Headers = Headers[1..] } }],
            _ => [source with { Source = source.Source with { Headers = [.. Headers, Headers[0]] } }],
        };
        if (scenario == "mixedYear")
            Assert.Throws<AccountingImportException>(() => Rules(sources));
        else
            Assert.Throws<AccountingImportException>(() => new StatAccommodationStatusValidateStage().Execute(sources));
    }
    /// <summary>測試目標：報表主檔不可缺，SQL例外需明確來源歸屬。</summary>
    [Theory]
    [InlineData(false, "ReportMasterLookupNotFound")]
    [InlineData(true, "ReferenceLookupUnavailable")]
    public void Lookup_failure_preserves_source_row(bool unavailable, string code)
    {
        var ex = Assert.Throws<AccountingImportException>(() => Rules([Source()], new(missing: !unavailable, unavailable: unavailable)));
        var issue = Assert.Single(ex.Issues);
        Assert.Equal(code, issue.Code);
        Assert.Equal(2, issue.SourceRowNumber);
    }
    /// <summary>測試目標：落庫decimal(10,4)中點依SQL方向round，不改來源尺度。</summary>
    [Theory]
    [InlineData("1.23445", "1.2345")]
    [InlineData("-1.23445", "-1.2345")]
    public void Persisted_percent_rounds_four_decimals(string input, string expected)
    {
        var target = new StatAccommodationStatusShapeTargetStage().Execute(Rules([Source(percent: input)]));
        var plan = new StatAccommodationStatusPrepareWriteStage().Execute(target);
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), Assert.Single(plan.Rows).ResidencePercent);
    }
    private sealed class University : IUniversityKeyResolver
    {
        public string Mode => "test";
        public string Resolve(string id, int row) => "UNI-" + id;
    }
    private sealed class References(bool missing = false, bool unavailable = false) : IStatAccommodationStatusReferenceQueryService
    {
        public StatAccommodationStatusReportMasterKeyDto? GetReportMasterKey(string year, string semester)
            => unavailable ? throw new InvalidOperationException("unavailable") : missing ? null : new("RPTMST" + year + semester);
        public StatAccommodationStatusCountyIdDto? GetCountyId(string name)
            => name switch { "臺北市" => new("01"), "新北市" => new("02"), _ => null };
    }
}
