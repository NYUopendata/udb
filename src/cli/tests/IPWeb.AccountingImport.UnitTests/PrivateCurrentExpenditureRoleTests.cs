using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PrivateCurrentExpenditureRoleTests
{
    private static readonly string[] Headers = ["學年度", "學校代碼", "人事費支出(含退休撫卹+超額年金)金額", "人事費支出(含退休撫卹+超額年金)%", "業務費(不含折舊及攤銷)金額", "業務費(不含折舊及攤銷)%", "折舊及攤銷金額", "折舊及攤銷%", "獎學金支出金額", "獎學金支出%", "補助弱勢清寒學生之助學性支出金額", "補助弱勢清寒學生之助學性支出%", "建築物及設備之維護費用金額", "建築物及設備之維護費用%", "利息費用金額", "利息費用%", "各項投資、基金及附屬機構損失金額", "各項投資、基金及附屬機構損失%", "其他校務支出金額", "其他校務支出%", "合計金額", "合計%"];
    private static readonly string[] Kinds = ["PERSONNEL", "AGENCY", "DEPRECIATION", "SCHOLARSHIP", "SUBSIDIZE", "MAINTENANCE", "INTEREST_EXPENSE", "INVESTMENT_LOSS", "OTHER", "TOTAL"];
    private static readonly string[] Fields = ["Personnel", "Agency", "Depreciation", "Scholarship", "Subsidize", "Maintenance", "InterestExpense", "InvestmentLoss", "Other", "Total"];
    private static string[] Row(string year = "113", string school = "1", int offset = 0)
        => new[] { year, school }.Concat(Enumerable.Range(1, 20).Select(i => (i + offset).ToString())).ToArray();

    /// <summary>P01：來源粒度與二十個具名值，不先產生目標列。</summary>
    [Fact]
    public void Rules_keep_two_sources_with_all_named_metrics()
    {
        var rows = Rules(new Resolver(), Row(), Row("114", "2", 20)).Rows;
        Assert.Equal(2, rows.Count);
        for (var source = 0; source < 2; source++)
        {
            var row = rows[source];
            Assert.Equal("PrivateCurrentExpenditureBusinessRow", row.GetType().Name);
            for (var index = 0; index < 10; index++)
            {
                Assert.Equal((decimal)(source * 20 + index * 2 + 1), row.GetType().GetProperty(Fields[index] + "Amount")!.GetValue(row));
                Assert.Equal((decimal)(source * 20 + index * 2 + 2), row.GetType().GetProperty(Fields[index] + "Percent")!.GetValue(row));
            }
        }
    }

    /// <summary>P02：逐record核對來源識別與十類目標；TOTAL使用來源值，不重新加總。</summary>
    [Fact]
    public void Shape_preserves_every_value_order_and_source_total()
    {
        var rows = new PrivateCurrentExpenditureShapeTargetStage().Execute(Rules(new Resolver(), Row(), Row("114", "2", 20))).Batch.Rows;
        var expected = Enumerable.Range(0, 2).SelectMany(source => Enumerable.Range(0, 10).Select(index =>
            new PrivateCurrentExpenditureRow(source + 2, source + 113, "SY", "ACCOUNTING", "000" + (source + 1), "KEY-000" + (source + 1),
                Kinds[index], source * 20 + index * 2 + 1, source * 20 + index * 2 + 2))).ToArray();
        Assert.Equal(expected, rows);
    }

    [Fact]
    public void Missing_last_required_cell_precedes_lookup_and_invalid_year()
    {
        var row = Row("bad"); row[^1] = ""; row[2] = "bad";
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
        Assert.Equal("InvalidAmount", issue.Code); Assert.Equal("PersonnelAmount", issue.Field);
    }

    [Fact]
    public void Percent_error_precedes_later_expenditure_amount_error()
    {
        var row = Row(); row[3] = "bad"; row[4] = "bad";
        var issue = Assert.Single(Assert.Throws<AccountingImportException>(() => Rules(new Resolver(), row)).Issues);
        Assert.Equal("InvalidPercent", issue.Code); Assert.Equal("PersonnelPercent", issue.Field);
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

    private static PrivateCurrentExpenditureBusinessRulesResult Rules(Resolver resolver, params string[][] rows)
        => new PrivateCurrentExpenditureApplyBusinessRulesStage(resolver).Execute(new PrivateCurrentExpenditureValidateStage().Execute(
            new SourceWorkbook("私立學校-會計處.xlsx", "財2-7", Headers, rows.Select((r,i) => new WorksheetRow(i+2, r)).ToArray(), null)));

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
