using System.Globalization;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Research;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class IndustryResearchTests
{
    private static readonly string[] Headers = ["年度", "學校代碼", "學校名稱", "代表單位", "全校總經費",
        "政府部門資助產學合作計畫", "政府部門資助產學合作基礎/環境建構之補助計畫", "政府部門資助學術研究計畫", "政府部門資助委訓計畫", "政府部門資助其他計畫",
        "企業部門資助產學合作計畫", "企業部門資助產學合作基礎/環境建構之補助計畫", "企業部門資助委訓計畫",
        "其他單位資助產學合作計畫", "其他單位資助產學合作基礎/環境建構之補助計畫", "其他單位資助委訓計畫"];

    [Theory]
    [InlineData("unknown.xlsx", "")]
    [InlineData("/高教/unknown.xlsx", "HEDB")]
    [InlineData("/高教/技專/unknown.xlsx", "TVEDB")]
    [InlineData("高教.xlsx", "HEDB")]
    [InlineData("技專.xlsx", "TVEDB")]
    [InlineData("高教技專統計處.xlsx", "STAT")]
    [InlineData("高教技專.xlsx", "TVEDB")]
    public void Source_classification_preserves_legacy_last_matching_rule(string file, string expected)
        => DataSourceAssert.Expect(expected, () => Apply(Source(file: file)).DataSource);

    [Theory]
    [InlineData("1.5", 2)]
    [InlineData("-1.5", -2)]
    [InlineData("(1,234.5)", -1235)]
    [InlineData(" +1,234.4 ", 1234)]
    [InlineData("0", 0)]
    public void Signed_amounts_keep_legacy_rounding(string amount, decimal expected)
    {
        var previous = CultureInfo.CurrentCulture;
        try { CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("zh-TW"); Assert.Equal(expected, Apply(Source(amount)).Rows[0].Metrics.Total); }
        finally { CultureInfo.CurrentCulture = previous; }
    }

    [Fact]
    public void Decimal_parser_uses_current_culture()
    {
        var previous = CultureInfo.CurrentCulture;
        try { CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE"); Assert.Equal(1235, Apply(Source("1.234,5")).Rows[0].Metrics.Total); }
        finally { CultureInfo.CurrentCulture = previous; }
    }

    [Theory]
    [InlineData("")]
    [InlineData("1e3")]
    [InlineData("NULL")]
    public void Invalid_amount_is_structured_failure(string amount)
    {
        Assert.Throws<AccountingImportException>(() => Apply(Source(amount)));
    }

    [Theory]
    [InlineData("113", 113)]
    [InlineData(" +113 ", 113)]
    [InlineData("", 0)]
    [InlineData("-1", -1)]
    public void Year_keeps_SQL_int_semantics(string year, int expected)
        => Assert.Equal(expected, Apply(Source(year: year)).Rows[0].Year);

    [Theory]
    [InlineData("113.0")]
    [InlineData("2147483648")]
    public void Invalid_year_is_structured_failure(string year)
        => Assert.Throws<AccountingImportException>(() => Apply(Source(year: year)));

    [Fact]
    public void Missing_school_keeps_hyphen()
        => Assert.Equal("-", Apply(Source()).Rows[0].UniversityKey);

    [Fact]
    public void Current_school_key_consumes_readonly_snapshot()
    {
        Assert.Equal("KNOWN", Apply(Source() with { UniversityKeys = new Dictionary<string, string?> { ["0001"] = "KNOWN" } }).Rows[0].UniversityKey);
    }

    [Fact]
    public void Missing_representative_header_is_not_synthesized()
    {
        var source = Source();
        Assert.Throws<AccountingImportException>(() => new IndustryResearchValidateStage().Execute(source with { Headers = Headers.Where(x => x != "代表單位").ToArray() }));
    }

    [Fact]
    public void Rules_preserve_source_grain_and_shape_owns_twelve_buckets()
    {
        var ruled = Apply(Source("-2"));
        Assert.Single(ruled.Rows);
        var shaped = new IndustryResearchShapeTargetStage().Execute(ruled);
        Assert.Equal(new[] { "T/N", "G/A", "G/B", "G/C", "G/D", "G/E1", "E/A", "E/B", "E/D", "O/A", "O/B", "O/D" }, shaped.Rows.Select(x => x.FundCategory + "/" + x.ProjectCategory));
        Assert.All(shaped.Rows, x => Assert.Equal(-2, x.Amount));
    }

    [Theory]
    [InlineData("999999999999.5")]
    [InlineData("-999999999999.5")]
    public void Target_decimal_capacity_fails_after_rounding(string value)
        => Assert.Throws<AccountingImportException>(() => new IndustryResearchShapeTargetStage().Execute(Apply(Source(value))));

    private static IndustryResearchRuled Apply(IndustryResearchSource source)
        => new IndustryResearchApplyBusinessRulesStage()
            .Execute(new IndustryResearchValidateStage().Execute(source));

    /// <summary>Every uncommitted row keeps a zero identity placeholder regardless of row index.</summary>
    [Fact]
    public void Prepare_does_not_predict_database_identity()
    {
        var request=new ImportRequest("source.xlsx",null,true,"json",null);
        var context=new AccountingSeedPipelineContext(request);
        var shaped=new IndustryResearchShapeTargetStage().Execute(Apply(Source()));
        var plan=new IndustryResearchPrepareWriteStage(context,()=>new DateTime(2026,10,6)).Execute(shaped);
        Assert.Equal(12,plan.Rows.Count);
        Assert.All(plan.Rows,row=>Assert.Equal(0,row.RPT_SEQ));
    }

    private static IndustryResearchSource Source(string amount = "1", string file = "高教.xlsx", string year = "113")
        => new(file, Headers, [new WorksheetRow(2, new[] { year, "0001", "校名", " 學校 " }.Concat(Enumerable.Repeat(amount, 12)).ToArray())], new Dictionary<string, string?> { ["0001"] = null });
}
