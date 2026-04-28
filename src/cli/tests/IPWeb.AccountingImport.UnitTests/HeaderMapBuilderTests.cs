using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class HeaderMapBuilderTests
{
    [Fact]
    public void Build_maps_115_normalized_headers_to_contract_fields()
    {
        var headers = new[]
        {
            "學年度",
            "設立別",
            "學校類別",
            "學校統計處代碼",
            "學校名稱",
            "私立學校可用資金(單位：千元)",
            "營運活動淨現金流入(出)",
            "投資活動淨現金流入(出)",
            "籌資活動淨現金流入(出)",
            "匯率變動影響數",
            "小計",
        };

        var map = HeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[CashFlowsField.Year]);
        Assert.Equal(3, map[CashFlowsField.UniversityId]);
        Assert.Equal(5, map[CashFlowsField.AvailableFunds]);
        Assert.Equal(6, map[CashFlowsField.Business]);
        Assert.Equal(8, map[CashFlowsField.Financing]);
        Assert.Equal(10, map[CashFlowsField.Total]);
    }

    [Fact]
    public void Build_maps_legacy_single_row_headers()
    {
        var headers = new[]
        {
            "年度",
            "學校代碼",
            "學校可用資金",
            "業務活動之淨現金流入(出)",
            "投資活動之淨現金流入(出)",
            "融資活動之淨現金流入(出)",
            "匯率變動影響數",
            "合計",
        };

        var map = HeaderMapBuilder.Build(headers);

        Assert.Equal(1, map[CashFlowsField.UniversityId]);
        Assert.Equal(3, map[CashFlowsField.Business]);
        Assert.Equal(5, map[CashFlowsField.Financing]);
        Assert.Equal(7, map[CashFlowsField.Total]);
    }

    [Fact]
    public void Build_maps_headers_after_full_width_punctuation_and_space_normalization()
    {
        var headers = new[]
        {
            " 學 年 度 ",
            "學校代碼",
            "私立學校可用資金（單位：千元）",
            "業務活動淨現金流入(出)",
            "投資活動淨現金流入(出)",
            "籌資活動淨現金流入(出)",
            "匯率變動影響數",
            "小計",
        };

        var map = HeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[CashFlowsField.Year]);
        Assert.Equal(2, map[CashFlowsField.AvailableFunds]);
        Assert.Equal(3, map[CashFlowsField.Business]);
        Assert.Equal(5, map[CashFlowsField.Financing]);
        Assert.Equal(7, map[CashFlowsField.Total]);
    }

    [Fact]
    public void CountKnownHeaders_recognizes_configured_business_headers()
    {
        var count = HeaderMapBuilder.CountKnownHeaders(
        [
            "學年度",
            "學校統計處代碼",
            "營運活動淨現金流入(出)",
            "not-a-cash-flow-header",
        ]);

        Assert.Equal(3, count);
    }

    [Fact]
    public void Build_reports_missing_required_header()
    {
        var exception = Assert.Throws<AccountingImportException>(() =>
            HeaderMapBuilder.Build(["年度", "學校代碼", "學校可用資金"]));

        Assert.Contains(exception.Issues, issue => issue.Code == "MissingRequiredHeader");
        Assert.Contains(exception.Issues, issue => issue.Field == CashFlowsField.Business.ToString());
        Assert.Contains(exception.Issues, issue => issue.Field == CashFlowsField.Total.ToString());
    }
}
