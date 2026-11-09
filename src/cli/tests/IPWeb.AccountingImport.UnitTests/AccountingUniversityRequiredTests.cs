using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

/// <summary>Accounting imports must never persist an empty university key; unresolved schools fail the batch with row numbers.</summary>
public sealed class AccountingUniversityRequiredTests
{
    private sealed class Resolver(params string[] unknown) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string id, int row) => unknown.Contains(id) ? "" : "KEY-" + id;
    }

    [Fact]
    public void ResolveRequired_returns_key_when_found()
        => Assert.Equal("KEY-0001", new Resolver().ResolveRequired("0001", 2));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ResolveRequired_rejects_blank_key_with_row_number(string blank)
    {
        var resolver = new BlankResolver(blank);
        var error = Assert.Throws<AccountingImportException>(() => resolver.ResolveRequired("1085", 9));
        var issue = Assert.Single(error.Issues);
        Assert.Equal(("UniversityLookupNotFound", 9, "UniversityId"), (issue.Code, issue.SourceRowNumber, issue.Field));
        Assert.Contains("1085", issue.Message);
    }

    [Fact]
    public void Accounting_rules_fail_whole_batch_listing_every_unresolved_row()
    {
        string[] headers = ["年度", "學校代碼", "學雜費收入占總收入比率(%)", "負債占資產比率(%)", "速動比率(%)", "營運活動淨現金流量占流動負債比率(%)"];
        var source = new SourceWorkbook("input.xlsx", "財1-5", headers,
            [new WorksheetRow(2, ["113", "1", "1", "2", "3", "4"]), new WorksheetRow(3, ["113", "1085", "1", "2", "3", "4"]), new WorksheetRow(4, ["113", "1086", "1", "2", "3", "4"])], null);
        var stage = new RelatedRatioApplyBusinessRulesStage(new Resolver("1085", "1086"));
        var error = Assert.Throws<AccountingImportException>(() => stage.Execute(new RelatedRatioValidateStage().Execute(source)));
        Assert.Equal(new int?[] { 3, 4 }, error.Issues.Where(i => i.Code == "UniversityLookupNotFound").Select(i => i.SourceRowNumber).ToArray());
    }

    private sealed class BlankResolver(string value) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string id, int row) => value;
    }
}
