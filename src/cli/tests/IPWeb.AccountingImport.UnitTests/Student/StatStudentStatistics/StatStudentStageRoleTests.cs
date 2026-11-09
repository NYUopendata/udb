using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatStudentStageRoleTests
{
    /// <summary>已核准的中間業務粒度：每筆來源系所保留一筆，不先展目標性別列。</summary>
    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    [InlineData(false, 2)]
    public void Rules_preserve_one_department_per_accepted_source_row(bool graduate, int sourceCount)
    {
        var input = Source(graduate, "B", "2", "3", sourceCount);
        var rules = new StatStudentStatisticsApplyBusinessRulesStage(new University(), new Period())
            .Execute(new StatStudentStatisticsValidateStage().Execute(input));
        Assert.Equal(sourceCount, rules.Rows.Count);
    }

    [Fact]
    public void Integrated_seven_year_filter_preserves_period_lookup_before_numeric_parsing()
    {
        var source = new StatStudentStatisticsValidateStage().Execute(Source(true, "7", "invalid", "invalid"));
        Assert.Empty(new StatStudentStatisticsApplyBusinessRulesStage(new University(), new Period()).Execute(source).Rows);
        var error = Assert.Throws<StatStudentStatisticsImportException>(() =>
            new StatStudentStatisticsApplyBusinessRulesStage(new University(), new Period(fail: true)).Execute(source));
        Assert.Equal("PeriodLookupNotFound", Assert.Single(error.Issues).Code);
    }

    [Fact]
    public void Unknown_school_in_graduate_slice_is_reported_and_flows_to_write_plan()
    {
        var rules = new StatStudentStatisticsApplyBusinessRulesStage(new University(found: false), new Period())
            .Execute(new StatStudentStatisticsValidateStage().Execute(Source(true, "B", "2", "3")));
        Assert.Empty(rules.Rows);
        var notFound = Assert.Single(rules.Diagnostics ?? []);
        Assert.Equal("UniversityNotFoundSkipped", notFound.Code);
        var batch = new StatStudentStatisticsShapeTargetStage().Execute(rules);
        var plan = new StatStudentStatisticsPrepareWriteStage().Execute(new(batch, true));
        Assert.Equal(rules.Diagnostics, plan.Diagnostics);
    }

    [Fact]
    public void Unknown_school_skips_nonblank_invalid_counts_after_reading_required_cells()
    {
        var rules = new StatStudentStatisticsApplyBusinessRulesStage(new University(found: false), new Period());
        var badNumeric = new StatStudentStatisticsValidateStage().Execute(Source(false, "B", "invalid", "invalid"));
        var skipped = rules.Execute(badNumeric);
        Assert.Empty(skipped.Rows);
        Assert.Equal("UniversityNotFoundSkipped", Assert.Single(skipped.Diagnostics ?? []).Code);
        var missingRequired = new StatStudentStatisticsValidateStage().Execute(Source(false, "B", "", "invalid"));
        Assert.Equal("MissingCellValue", Assert.Single(Assert.Throws<StatStudentStatisticsImportException>(
            () => rules.Execute(missingRequired)).Issues).Code);
    }

    [Fact]
    public void Shape_owns_status_and_gender_projection_with_source_order_and_zero_rows()
    {
        StatStudentStatisticsRuledRow Ruled(int source, string key, params StatStudentStatisticsGenderCounts[] counts)
            => new(source, "113", "2", "0001", key, "PERIOD-113-2", "DEPT", "教育學系", "B", "D", counts, null);
        var rules = new StatStudentStatisticsBusinessRulesResult(
        [
            Ruled(8, "UNI-A", new StatStudentStatisticsGenderCounts(StatStudentStatisticsCountKind.Normal, 0, 5)),
            Ruled(9, "UNI-B", new StatStudentStatisticsGenderCounts(StatStudentStatisticsCountKind.Graduate, 2, 3),
                new StatStudentStatisticsGenderCounts(StatStudentStatisticsCountKind.Minor, 0, 0), new StatStudentStatisticsGenderCounts(StatStudentStatisticsCountKind.DoubleMajor, 1, 0)),
        ], "Legacy");
        var target = new StatStudentStatisticsShapeTargetStage().Execute(rules);
        Assert.Equal(new[] { 0, 5, 2, 3, 0, 0, 1, 0 }, target.Rows.Select(r => r.Count));
        Assert.Equal(new[] { "Normal", "Normal", "Graduate", "Graduate", "MinorGraduate", "MinorGraduate", "DoubleMajorGraduate", "DoubleMajorGraduate" }, target.Rows.Select(r => r.Status));
        Assert.Equal(new[] { "Male", "Female", "Male", "Female", "Male", "Female", "Male", "Female" }, target.Rows.Select(r => r.Gender));
        Assert.Equal(new[] { "UNI-A", "UNI-A", "UNI-B", "UNI-B", "UNI-B", "UNI-B", "UNI-B", "UNI-B" }, target.Rows.Select(r => r.UniversityKey));
        Assert.All(target.Rows, row => { Assert.Equal("STAT", row.DataSource); Assert.Equal(0, row.Grade); Assert.Equal("-", row.CountyId); });
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Missing_period_DTO_preserves_not_found_issue(string? key)
    {
        var error = Assert.Throws<StatStudentStatisticsImportException>(() =>
            new DapperStatStudentStatisticsPeriodKeyResolver(new PeriodQuery(key)).Resolve("113", "2", 17));
        var issue = Assert.Single(error.Issues);
        Assert.Equal("PeriodLookupNotFound", issue.Code);
        Assert.Equal(17, issue.SourceRowNumber);
        Assert.Equal("Semester", issue.Field);
    }

    [Fact]
    public void Resolved_period_key_is_trimmed_after_materialized_DTO()
        => Assert.Equal("PERIOD-113-2", new DapperStatStudentStatisticsPeriodKeyResolver(
            new PeriodQuery("  PERIOD-113-2  ")).Resolve("113", "2", 17));

    [Theory]
    [InlineData("Sequence contains more than one element")]
    [InlineData("Database unavailable")]
    public void Query_failures_preserve_period_unavailable_issue(string message)
    {
        var error = Assert.Throws<StatStudentStatisticsImportException>(() =>
            new DapperStatStudentStatisticsPeriodKeyResolver(new PeriodQuery(null, message)).Resolve("113", "2", 17));
        var issue = Assert.Single(error.Issues);
        Assert.Equal("PeriodLookupUnavailable", issue.Code);
        Assert.Equal(17, issue.SourceRowNumber);
        Assert.Equal("Semester", issue.Field);
        Assert.Equal(message, issue.Message);
    }

    private sealed class PeriodQuery(string? key, string? failure = null) : IStatStudentStatisticsPeriodQueryService
    {
        public StatStudentStatisticsPeriodKeyDto? GetPeriodKey(string year, string semester)
            => failure is not null ? throw new InvalidOperationException(failure) : key is null ? null : new(key);
    }

    private static StatStudentStatisticsSourceWorkbook Source(bool graduate, string level, string male, string female, int count = 1)
    {
        string[] headers = graduate
            ? ["學年度", "學校代碼", "科系代碼", "科系名稱", "日夜別", "等級別", "總畢業生男", "總畢業生女", "畢業生取得輔系資格人數男", "畢業生取得輔系資格人數女", "畢業生取得雙主修資格人數男", "畢業生取得雙主修資格人數女"]
            : ["學年度", "學校代碼", "科系代碼", "科系名稱", "日夜別", "等級別", "男", "女"];
        return new("source.xlsx", "sheet", headers, Enumerable.Range(1, count).Select(i =>
            new StatStudentStatisticsWorksheetRow(i + 1, graduate
                ? ["114", "0001", $"DEPT-{i}", "教育學系", "D", level, male, female, "0", "0", "1", "1"]
                : ["114", "0001", $"DEPT-{i}", "教育學系", "D", level, male, female])).ToArray(), "importexcel_flat_headers");
    }

    private sealed class University(bool found = true) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string universityId, int sourceRowNumber) => found ? "UNI-" + universityId : "";
    }
    private sealed class Period(bool fail = false) : IStatStudentStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber)
            => fail ? throw new StatStudentStatisticsImportException([new("PeriodLookupNotFound", "Missing period", sourceRowNumber, "Semester")]) : $"PERIOD-{year}-{semester}";
    }
}
