using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class RelatedRatioRoleTests
{
    private static readonly string[] Headers = ["年度", "學校代碼", "學雜費收入占總收入比率(%)", "負債占資產比率(%)", "速動比率(%)", "營運活動淨現金流量占流動負債比率(%)"];

    /// <summary>T01：Rules 維持來源粒度及具名比率，不先展開目標列。</summary>
    [Fact]
    public void Rules_preserve_two_source_rows_with_named_metrics()
    {
        var result = Rules(new Resolver(), ["113", "1", "1", "2", "3", "4"], ["114", "2", "5", "6", "7", "8"]);
        Assert.Equal(2, result.Rows.Count);
        var first = result.Rows[0];
        Assert.Equal("RelatedRatioBusinessRow", first.GetType().Name);
        foreach (var (name, value) in new[] { ("TotalIncomePercent", 1m), ("DebtsPercent", 2m), ("QuickPercent", 3m), ("CashFlowPercent", 4m) })
            Assert.Equal(value, first.GetType().GetProperty(name)!.GetValue(first));
    }

    /// <summary>T02：Shape 保留每個來源的完整欄位與固定四比率順序。</summary>
    [Fact]
    public void Shape_projects_two_sources_to_exact_ordered_rows()
    {
        var result = new RelatedRatioShapeTargetStage().Execute(Rules(new Resolver(),
            ["113", "1", "1", "2", "3", "4"], ["114", "2", "5", "6", "7", "8"]));
        Assert.Equal(new[] {
            new RelatedRatioRow(2,113,"N/A","0001","KEY-0001","TotalIncome",1m),
            new RelatedRatioRow(2,113,"N/A","0001","KEY-0001","Debts",2m),
            new RelatedRatioRow(2,113,"N/A","0001","KEY-0001","Quick",3m),
            new RelatedRatioRow(2,113,"N/A","0001","KEY-0001","CashFlow",4m),
            new RelatedRatioRow(3,114,"N/A","0002","KEY-0002","TotalIncome",5m),
            new RelatedRatioRow(3,114,"N/A","0002","KEY-0002","Debts",6m),
            new RelatedRatioRow(3,114,"N/A","0002","KEY-0002","Quick",7m),
            new RelatedRatioRow(3,114,"N/A","0002","KEY-0002","CashFlow",8m),
        }, result.Batch.Rows);
    }

    /// <summary>T04：後方必要欄位缺值優先於年份解析，且不查學校。</summary>
    [Fact]
    public void Missing_cashflow_precedes_invalid_year_and_lookup()
    {
        var resolver = new Resolver();
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() =>
            Rules(resolver, ["bad", "1", "1", "2", "3", ""])).Issues);
        Assert.Equal("MissingCellValue", issue.Code);
        Assert.Equal("CashFlowPercent", issue.Field);
        Assert.Empty(resolver.Calls);
    }

    /// <summary>T05：lookup exception 的全部 issues 先於年份錯誤保留。</summary>
    [Fact]
    public void Lookup_exception_preserves_all_issues_before_year_parsing()
    {
        var resolver = new Resolver(true);
        var issues = Assert.Throws<AccountingImportException>(() =>
            Rules(resolver, ["bad", "1", "1", "2", "3", "4"])).Issues;
        Assert.Equal(new[] { "LookupA", "LookupB" }, issues.Select(i => i.Code));
        Assert.Equal(new[] { "0001" }, resolver.Calls);
    }

    /// <summary>T06：同來源列多個非法比率僅回報第一個解析失敗。</summary>
    [Fact]
    public void First_invalid_percent_prevents_later_percent_errors()
    {
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() =>
            Rules(new Resolver(), ["113", "1", "bad-first", "bad-second", "3", "4"])).Issues);
        Assert.Equal("InvalidPercent", issue.Code);
        Assert.Contains("bad-first", issue.Message);
    }

    /// <summary>T07：跨列 issues 依來源序收集，後方合法列仍執行 lookup。</summary>
    [Fact]
    public void Errors_accumulate_in_source_order_without_skipping_later_rows()
    {
        var resolver = new Resolver();
        var issues = Assert.Throws<AccountingImportException>(() => Rules(resolver,
            ["bad", "1", "1", "2", "3", "4"], ["113", "2", "bad", "2", "3", "4"],
            ["114", "3", "1", "2", "3", "4"])).Issues;
        Assert.Equal(new[] { "InvalidYear", "InvalidPercent" }, issues.Select(i => i.Code));
        Assert.Equal(new int?[] { 2, 3 }, issues.Select(i => i.SourceRowNumber));
        Assert.Equal(new[] { "0001", "0002", "0003" }, resolver.Calls);
    }

    private static RelatedRatioBusinessRulesResult Rules(Resolver resolver, params string[][] rows)
    {
        var source = new SourceWorkbook("input.xlsx", "財1-5", Headers,
            rows.Select((r,i) => new WorksheetRow(i+2, r)).ToArray(), null);
        return new RelatedRatioApplyBusinessRulesStage(resolver).Execute(new RelatedRatioValidateStage().Execute(source));
    }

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
