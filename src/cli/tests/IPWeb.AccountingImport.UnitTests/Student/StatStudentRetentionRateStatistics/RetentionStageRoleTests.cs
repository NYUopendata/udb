using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class RetentionStageRoleTests
{

    [Fact]
    public void Rules_preserve_school_grain_before_multiple_system_projection()
        => Assert.Single(Rules(Source("0.87555", "16", "14", "0", "0", "0")).Rows);

    [Theory]
    [InlineData("2147483648", true)]
    [InlineData("2147483648.0", true)]
    [InlineData("2147483648", false)]
    [InlineData("2147483648.0", false)]
    public void Integral_count_above_Int32_range_is_a_business_validation_issue(string value, bool prior)
    {
        var error = Assert.Throws<StatStudentRetentionRateStatisticsImportException>(() =>
            Rules(Source("0.5", prior ? value : "1", prior ? "1" : value)));
        var issue = Assert.Single(error.Issues);
        Assert.Equal("InvalidCount", issue.Code);
        Assert.Equal(2, issue.SourceRowNumber);
        Assert.Equal(prior ? "ExFreshmanBachelorDay" : "CurrentSophomoreBachelorDay", issue.Field);
    }

    [Fact]
    public void Integral_decimal_Int32_max_remains_valid()
    {
        var target = new StatStudentRetentionRateStatisticsShapeTargetStage().Execute(
            Rules(Source("1", "2147483647.0", "2147483647.0")));
        Assert.Equal(5, target.Rows.Count);
        var row = target.Rows.Single(r => r.SystemId == "4R");
        Assert.Equal(int.MaxValue, row.ExFreshman);
        Assert.Equal(int.MaxValue, row.CurrentSophomore);
    }

    [Fact]
    public void All_absent_rates_still_project_all_five_systems_as_zero_like_legacy()
    {
        var rules = Rules(Source("", "invalid", "invalid"));
        Assert.Single(rules.Rows);
        var rows = new StatStudentRetentionRateStatisticsShapeTargetStage().Execute(rules).Rows;
        Assert.Equal(new[] { "4R", "4T", "2R", "2T", "5" }, rows.Select(r => r.SystemId));
        Assert.All(rows, r => Assert.Equal((0, 0, 0m), (r.ExFreshman, r.CurrentSophomore, r.ExRetentionRate)));
        Assert.Empty(rules.Diagnostics ?? []);
    }

    [Fact]
    public void Empty_metrics_still_require_period_lookup()
    {
        var stage = new StatStudentRetentionRateStatisticsApplyBusinessRulesStage(new University(), new MissingPeriod());
        var error = Assert.Throws<StatStudentRetentionRateStatisticsImportException>(() => stage.Execute(
            new StatStudentRetentionRateStatisticsValidateStage().Execute(Source("", "invalid", "invalid"))));
        Assert.Equal("PeriodLookupNotFound", Assert.Single(error.Issues).Code);
    }

    private sealed class MissingPeriod : IStatStudentRetentionRateStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber)
            => throw new StatStudentRetentionRateStatisticsImportException([new("PeriodLookupNotFound", "Missing period", sourceRowNumber, "Semester")]);
    }

    [Fact]
    public void Missing_rate_treats_non_numeric_paired_counts_as_zero_like_legacy()
    {
        var result = Rules(Source("", "invalid", "invalid", "0.5", "8", "4"));
        var rows = new StatStudentRetentionRateStatisticsShapeTargetStage().Execute(result).Rows;
        Assert.Equal(5, rows.Count);
        Assert.Equal((0, 0, 0m), (rows[0].ExFreshman, rows[0].CurrentSophomore, rows[0].ExRetentionRate));
        Assert.Equal((8, 4, 50m), (rows[1].ExFreshman, rows[1].CurrentSophomore, rows[1].ExRetentionRate));
    }

    [Fact]
    public void Blank_rate_means_zero_and_is_only_flagged_when_sophomores_contradict_it()
    {
        // Blank means 0: freshmen with no retained sophomores is a genuine 0% rate, not an error.
        var zero = Rules(Source("", "1161", "0"));
        var rows = new StatStudentRetentionRateStatisticsShapeTargetStage().Execute(zero).Rows;
        Assert.Equal((1161, 0, 0m), (rows[0].ExFreshman, rows[0].CurrentSophomore, rows[0].ExRetentionRate));
        Assert.Empty(zero.Diagnostics ?? []);

        var contradiction = Rules(Source("", "10", "8"));
        var d = Assert.Single(contradiction.Diagnostics ?? []);
        Assert.Equal(("RetentionRateBlankWithSophomores", 2), (d.Code, d.SourceRowNumber));
        Assert.Equal(0m, new StatStudentRetentionRateStatisticsShapeTargetStage().Execute(contradiction).Rows[0].ExRetentionRate);
    }

    [Fact]
    public void Unknown_school_skips_bad_numeric_after_required_cell_read()
    {
        var stage = new StatStudentRetentionRateStatisticsApplyBusinessRulesStage(new University(false), new Period());
        var skipped = stage.Execute(new StatStudentRetentionRateStatisticsValidateStage().Execute(Source("bad", "bad", "bad")));
        Assert.Empty(skipped.Rows);
        var notFound = Assert.Single(skipped.Diagnostics ?? []);
        Assert.Equal(("UniversityNotFoundSkipped", 2), (notFound.Code, notFound.SourceRowNumber));
        var missing = Source("bad", "bad", "bad");
        missing = missing with { Rows = [new(2, missing.Rows[0].Cells.Select((c,i) => i == 0 ? "" : c).ToArray())] };
        var error = Assert.Throws<StatStudentRetentionRateStatisticsImportException>(() => stage.Execute(
            new StatStudentRetentionRateStatisticsValidateStage().Execute(missing)));
        Assert.Equal("MissingCellValue", Assert.Single(error.Issues).Code);
    }

    [Theory]
    [InlineData("0.87555", "87.56")]
    [InlineData("1", "100")]
    [InlineData("1%", "1")]
    [InlineData("63.454", "63.45")]
    [InlineData("8.7555E-1", "87.56")]
    public void Retention_percent_keeps_fraction_percent_and_rounding_policy(string raw, string expected)
        => Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture),
            Assert.Single(Rules(Source(raw, "10", "5")).Rows).Systems.Single(s => s.Kind == StatStudentRetentionSystemKind.BachelorDay).RetentionPercent);

    [Fact]
    public void Shape_projects_all_five_systems_with_source_order_and_zero_metrics()
    {
        var rules = new StatStudentRetentionRateStatisticsBusinessRulesResult(
        [
            new(8, "114", "1", "0001", "UNI-A", "PERIOD-A",
            [new(StatStudentRetentionSystemKind.BachelorDay, 0, 0, 0), new(StatStudentRetentionSystemKind.BachelorNight, 10, 8, 80)]),
            new(9, "114", "1", "0002", "UNI-B", "PERIOD-B",
            [new(StatStudentRetentionSystemKind.AssociateDay, 20, 10, 50), new(StatStudentRetentionSystemKind.AssociateNight, 4, 3, 75),
             new(StatStudentRetentionSystemKind.FiveYear, 2, 1, 50)]),
        ], "Legacy");
        var target = new StatStudentRetentionRateStatisticsShapeTargetStage().Execute(rules);
        Assert.Equal(new[] { "4R", "4T", "2R", "2T", "5" }, target.Rows.Select(r => r.SystemId));
        Assert.Equal(new[] { "D", "N", "D", "N", "D" }, target.Rows.Select(r => r.Dns));
        Assert.Equal(new[] { "B", "B", "2", "2", "5" }, target.Rows.Select(r => r.Level));
        Assert.Equal(new[] { "UNI-A", "UNI-A", "UNI-B", "UNI-B", "UNI-B" }, target.Rows.Select(r => r.UniversityKey));
        Assert.Equal(new[] { 0, 10, 20, 4, 2 }, target.Rows.Select(r => r.ExFreshman));
        Assert.Equal(new[] { 0, 8, 10, 3, 1 }, target.Rows.Select(r => r.CurrentSophomore));
        Assert.Equal(new decimal[] { 0, 80, 50, 75, 50 }, target.Rows.Select(r => r.ExRetentionRate));
        Assert.All(target.Rows, row => Assert.Equal("STUDB", row.DataSource));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Missing_period_DTO_preserves_not_found_issue(string? key)
    {
        var error = Assert.Throws<StatStudentRetentionRateStatisticsImportException>(() =>
            new DapperStatStudentRetentionRateStatisticsPeriodKeyResolver(new PeriodQuery(key)).Resolve("114", "1", 17));
        var issue = Assert.Single(error.Issues);
        Assert.Equal("PeriodLookupNotFound", issue.Code);
        Assert.Equal(17, issue.SourceRowNumber);
        Assert.Equal("Semester", issue.Field);
    }

    [Fact]
    public void Resolved_period_key_is_trimmed_after_materialized_DTO()
        => Assert.Equal("PERIOD-A", new DapperStatStudentRetentionRateStatisticsPeriodKeyResolver(
            new PeriodQuery("  PERIOD-A  ")).Resolve("114", "1", 17));

    [Theory]
    [InlineData("Sequence contains more than one element")]
    [InlineData("Database unavailable")]
    public void Query_failure_preserves_unavailable_issue(string message)
    {
        var error = Assert.Throws<StatStudentRetentionRateStatisticsImportException>(() =>
            new DapperStatStudentRetentionRateStatisticsPeriodKeyResolver(new PeriodQuery(null, message)).Resolve("114", "1", 17));
        var issue = Assert.Single(error.Issues);
        Assert.Equal("PeriodLookupUnavailable", issue.Code);
        Assert.Equal(17, issue.SourceRowNumber);
        Assert.Equal("Semester", issue.Field);
        Assert.Equal(message, issue.Message);
    }

    private sealed class PeriodQuery(string? key, string? failure = null) : IStatStudentRetentionRateStatisticsPeriodQueryService
    {
        public StatStudentRetentionRateStatisticsPeriodKeyDto? GetPeriodKey(string year, string semester)
            => failure is not null ? throw new InvalidOperationException(failure) : key is null ? null : new(key);
    }

    private static StatStudentRetentionRateStatisticsBusinessRulesResult Rules(StatStudentRetentionRateStatisticsSourceWorkbook source)
        => new StatStudentRetentionRateStatisticsApplyBusinessRulesStage(new University(), new Period()).Execute(
            new StatStudentRetentionRateStatisticsValidateStage().Execute(source));

    private static StatStudentRetentionRateStatisticsSourceWorkbook Source(string rate, string prior, string current,
        string secondRate = "", string secondPrior = "", string secondCurrent = "")
        => new("source.xlsx", "學16.學士班以下就學穩定率",
        ["學年度", "學校代碼", "學校名稱", "前一學年度就學穩定率學士班(日間)", "前一學年度就學穩定率學士班(進修)",
         "前一學年度就學穩定率二專(日間)", "前一學年度就學穩定率二專(進修)", "前一學年度就學穩定率五專(含7)",
         "前一學年度1年級學生人數學士班(日間)", "前一學年度1年級學生人數學士班(進修)", "前一學年度1年級學生人數二專(日間)",
         "前一學年度1年級學生人數二專(進修)", "前一學年度1年級學生人數五專(含7)",
         "當學年度2年級學生人數學士班(日間)", "當學年度2年級學生人數學士班(進修)", "當學年度2年級學生人數二專(日間)",
         "當學年度2年級學生人數二專(進修)", "當學年度2年級學生人數五專(含7)"],
        [new(2, ["114", "1R04", "學校", rate, secondRate, "", "", "", prior, secondPrior, "", "", "", current, secondCurrent, "", "", ""])],
        "importexcel_flat_headers");

    private sealed class University(bool found = true) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string universityId, int sourceRowNumber) => found ? "UNI-" + universityId : "";
    }
    private sealed class Period : IStatStudentRetentionRateStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber) => $"PERIOD-{year}-{semester}";
    }
}
