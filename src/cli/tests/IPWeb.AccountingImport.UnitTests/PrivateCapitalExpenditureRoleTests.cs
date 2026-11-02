using System.Globalization;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PrivateCapitalExpenditureRoleTests
{
    private static readonly string[] Headers = ["學年度", "學校代碼", "機械儀器及設備", "圖書及博物", "無形資產", "土地及土地改良物", "房屋及建築", "其他動產及不動產", "合計"];
    private static readonly string[] Kinds = ["EQUIPMENT", "LIBEARY", "INTANGIBLE", "LAND", "BUILDING", "OTHER", "TOTAL"];
    private static readonly string[] Fields = ["Equipment", "Libeary", "Intangible", "Land", "Building", "Other", "Total"];
    private static readonly decimal[] Amounts = [1.23456m, -2.34567m, 0m, 4m, 5m, 6m, 99.99999m];
    private static string[] Row(string year = "113", string school = "1", int offset = 0)
        => new[] { year, school }.Concat(Amounts.Select(i => (i + offset).ToString(CultureInfo.InvariantCulture))).ToArray();

    /// <summary>C01：來源粒度與七個具名值，不先產生目標列。</summary>
    [Fact]
    public void Rules_keep_two_sources_with_all_named_amounts()
    {
        var rows = Rules(new Resolver(), Row(), Row("114", "2", 20)).Rows;
        Assert.Equal(2, rows.Count);
        for (var source = 0; source < 2; source++)
        {
            var row = rows[source];
            Assert.Equal("PrivateCapitalExpenditureBusinessRow", row.GetType().Name);
            for (var index = 0; index < 7; index++)
                Assert.Equal(Amounts[index] + source * 20, row.GetType().GetProperty(Fields[index] + "Amount")!.GetValue(row));
        }
    }

    /// <summary>C02：逐record核來源識別、七類與第五位；TOTAL使用來源值。</summary>
    [Fact]
    public void Shape_preserves_every_value_order_and_source_total()
    {
        var rows = new PrivateCapitalExpenditureShapeTargetStage().Execute(Rules(new Resolver(), Row(), Row("114", "2", 20))).Batch.Rows;
        var expected = Enumerable.Range(0, 2).SelectMany(source => Enumerable.Range(0, 7).Select(index =>
            new PrivateCapitalExpenditureRow(source + 2, source + 113, "SY", "ACCOUNTING", "000" + (source + 1), "KEY-000" + (source + 1),
                Kinds[index], Amounts[index] + source * 20))).ToArray();
        Assert.Equal(expected, rows);
    }

    [Fact]
    public void Missing_last_required_cell_precedes_lookup_and_invalid_year()
    {
        var row = Row("bad"); row[^1] = ""; row[2] = "bad";
        var resolver = new Resolver();
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => Rules(resolver, row)).Issues);
        Assert.Equal("MissingCellValue", issue.Code);
        Assert.Equal("TotalAmount", issue.Field);
        Assert.Empty(resolver.Calls);
    }

    [Fact]
    public void Lookup_preserves_all_exception_issues_before_year_error()
    {
        var issues = Assert.Throws<AccountingImportException>(() => Rules(new Resolver(true), Row("bad"))).Issues;
        Assert.Equal(new[] { "LookupA", "LookupB" }, issues.Select(i => i.Code));
    }

    [Fact]
    public void First_amount_error_precedes_later_amount_error()
    {
        var row = Row(); row[2] = "bad"; row[3] = "bad";
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => Rules(new Resolver(), row)).Issues);
        Assert.Equal("InvalidAmount", issue.Code); Assert.Equal("EquipmentAmount", issue.Field);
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

    [Fact]
    public void Invalid_year_precedes_invalid_amount()
    {
        var row = Row("bad"); row[2] = "bad";
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => Rules(new Resolver(), row)).Issues);
        Assert.Equal("InvalidYear", issue.Code);
    }

    private static PrivateCapitalExpenditureBusinessRulesResult Rules(Resolver resolver, params string[][] rows)
        => new PrivateCapitalExpenditureApplyBusinessRulesStage(resolver).Execute(new PrivateCapitalExpenditureValidateStage().Execute(
            new SourceWorkbook("私立學校-會計處.xlsx", "財2-8", Headers, rows.Select((r,i) => new WorksheetRow(i+2, r)).ToArray(), null)));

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
