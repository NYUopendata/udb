using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PrivateAllIncomesRoleTests
{
    private static readonly string[] Headers = ["學年度", "學校代碼", "學雜費收入金額", "學雜費收入%", "推廣及產學收入金額", "推廣及產學收入%", "補助收入金額", "補助收入%", "受贈收入金額", "受贈收入%", "利息收入金額", "利息收入%", "投資、基金及附屬機構收益金額", "投資、基金及附屬機構收益%", "其他收入金額", "其他收入%", "合計金額", "合計%"];
    private static readonly string[] Kinds = ["TUITION", "INDUSTRY", "GRANTS", "RECEIVED", "INTEREST", "INVEST", "OTHER", "TOTAL"];
    private static readonly string[] Fields = ["Tuition", "Industry", "Grants", "Received", "Interest", "Invest", "Other", "Total"];
    private static string[] Row(string year = "113", string school = "1", int offset = 0)
        => new[] { year, school }.Concat(Enumerable.Range(1, 16).Select(i => (i + offset).ToString())).ToArray();

    /// <summary>P01：來源粒度與十六個具名值，不先產生目標列。</summary>
    [Fact]
    public void Rules_keep_two_sources_with_all_named_metrics()
    {
        var rows = Rules(new Resolver(), Row(), Row("114", "2", 20)).Rows;
        Assert.Equal(2, rows.Count);
        for (var source = 0; source < 2; source++)
        {
            var row = rows[source];
            Assert.Equal("PrivateAllIncomesBusinessRow", row.GetType().Name);
            for (var index = 0; index < 8; index++)
            {
                Assert.Equal((decimal)(source * 20 + index * 2 + 1), row.GetType().GetProperty(Fields[index] + "Amount")!.GetValue(row));
                Assert.Equal((decimal)(source * 20 + index * 2 + 2), row.GetType().GetProperty(Fields[index] + "Percent")!.GetValue(row));
            }
        }
    }

    /// <summary>P02：逐record核對來源識別與八類目標；TOTAL使用來源值，不重新加總。</summary>
    [Fact]
    public void Shape_preserves_every_value_order_and_source_total()
    {
        var rows = new PrivateAllIncomesShapeTargetStage().Execute(Rules(new Resolver(), Row(), Row("114", "2", 20))).Batch.Rows;
        var expected = Enumerable.Range(0, 2).SelectMany(source => Enumerable.Range(0, 8).Select(index =>
            new PrivateAllIncomesRow(source + 2, source + 113, "SY", "ACCOUNTING", "000" + (source + 1), "KEY-000" + (source + 1),
                Kinds[index], source * 20 + index * 2 + 1, source * 20 + index * 2 + 2))).ToArray();
        Assert.Equal(expected, rows);
    }

    [Fact]
    public void Missing_last_required_cell_precedes_lookup_and_invalid_year()
    {
        var row = Row("bad"); row[^1] = "";
        var resolver = new Resolver();
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => Rules(resolver, row)).Issues);
        Assert.Equal("MissingCellValue", issue.Code);
        Assert.Equal("TotalPercent", issue.Field);
        Assert.Empty(resolver.Calls);
    }

    [Fact]
    public void Lookup_preserves_all_exception_issues_before_year_error()
    {
        var issues = Assert.Throws<AccountingImportException>(() => Rules(new Resolver(true), Row("bad"))).Issues;
        Assert.Equal(new[] { "LookupA", "LookupB" }, issues.Select(i => i.Code));
    }

    [Fact]
    public void First_amount_error_precedes_its_percent_error()
    {
        var row = Row(); row[2] = "bad"; row[3] = "bad";
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => Rules(new Resolver(), row)).Issues);
        Assert.Equal("InvalidAmount", issue.Code); Assert.Equal("TuitionAmount", issue.Field);
    }

    [Fact]
    public void Percent_error_precedes_later_income_amount_error()
    {
        var row = Row(); row[3] = "bad"; row[4] = "bad";
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => Rules(new Resolver(), row)).Issues);
        Assert.Equal("InvalidPercent", issue.Code); Assert.Equal("TuitionPercent", issue.Field);
    }

    [Fact]
    public void Errors_preserve_source_order_and_still_visit_later_rows()
    {
        var row = Row("114", "2"); row[4] = "bad";
        var resolver = new Resolver();
        var issues = Assert.Throws<AccountingImportException>(() => Rules(resolver, Row("bad"), row, Row("115", "3"))).Issues;
        Assert.Equal(new[] { "InvalidYear", "InvalidAmount" }, issues.Select(i => i.Code));
        Assert.Equal(new int?[] { 2, 3 }, issues.Select(i => i.SourceRowNumber));
        Assert.Equal(new[] { "0001", "0002", "0003" }, resolver.Calls);
    }

    private static PrivateAllIncomesBusinessRulesResult Rules(Resolver resolver, params string[][] rows)
        => new PrivateAllIncomesApplyBusinessRulesStage(resolver).Execute(new PrivateAllIncomesValidateStage().Execute(
            new SourceWorkbook("私立學校-會計處.xlsx", "財2-6", Headers, rows.Select((r,i) => new WorksheetRow(i+2, r)).ToArray(), null)));

    private sealed class Resolver(bool fail = false) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public List<string> Calls { get; } = [];
        public string Resolve(string id, int row)
        {
            Calls.Add(id);
            if (fail) throw new AccountingImportException([new("LookupA", "first", row, null), new("LookupB", "second", row, null)]);
            return "KEY-" + id;
        }
    }
}
