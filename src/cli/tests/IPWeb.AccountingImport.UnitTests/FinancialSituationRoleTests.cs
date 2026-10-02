using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class FinancialSituationRoleTests
{
    private static readonly string[] PublicHeaders = ["查核年度", "學校代碼", "受查範圍(年度)", "未發現重大異常情形", "建議改進事項(件)", "更正事項(件)", "收回事項(件)", "查明事項(件)", "其他事項(件)", "本部持續追蹤改善結果說明", "結果", "備註"];
    private static readonly string[] PrivateHeaders = ["檢查年度", "學校代碼", "受查範圍(學年度)", "未發現重大異常情形", "須持續追蹤改善明細", "須持續追蹤改善件數", "持續追蹤改善結果說明", "備註"];
    private static string[] PublicRow() => ["114", "1", "112、113", "", "0", "-2", "3", "", "", "trace", "explicit", "comment"];
    private static string[] PrivateRow(string total = "3", string detail = "建議改進事項：2件。其他事項：1件。") => ["114", "1", "112.113", "V", detail, total, "result", "comment"];

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Rules_keep_duplicate_source_rows_as_two_business_records(bool privateProfile)
    {
        var row = privateProfile ? PrivateRow() : PublicRow();
        var resolver = new Resolver();
        var rules = Rules(privateProfile, resolver, row, row);
        Assert.Equal(2, rules.Rows.Count);
        Assert.Equal(new[] { "0001", "0001" }, resolver.Calls);
    }

    [Fact]
    public void Rules_retain_blank_source_even_when_no_target_situation_exists()
    {
        var row = PublicRow(); Array.Fill(row, "", 3, 9);
        var rules = Rules(false, new Resolver(), row);
        Assert.Single(rules.Rows);
        Assert.Empty(new FinancialSituationShapeTargetStage().Execute(rules).Batch.Rows);
    }

    [Fact]
    public void Rules_expose_six_named_nullable_counts_without_target_tokens()
    {
        var row = Assert.Single(Rules(false, new Resolver(), PublicRow()).Rows);
        var type = row.GetType();
        Assert.Null(type.GetProperty("Situation"));
        string[] names = ["NoneCount", "ImproveCount", "ReviseCount", "RecoverCount", "InquiryCount", "OtherCount"];
        int?[] expected = [null, 0, -2, 3, null, null];
        for (var i = 0; i < names.Length; i++)
        {
            var property = type.GetProperty(names[i]); Assert.NotNull(property);
            Assert.Equal(typeof(int?), property.PropertyType);
            Assert.Equal(expected[i], property.GetValue(row));
        }
    }

    [Fact]
    public void Shape_preserves_public_zero_negative_order_and_explicit_text_for_duplicate_sources()
    {
        var rows = new FinancialSituationShapeTargetStage().Execute(Rules(false, new Resolver(), PublicRow(), PublicRow())).Batch.Rows;
        var expected = Enumerable.Range(2, 2).SelectMany(n => new[]
        {
            new FinancialSituationRow(n,114,"ACCOUNTING","0001","KEY-0001","112、113","IMPROVE",null,0,"explicit","comment"),
            new FinancialSituationRow(n,114,"ACCOUNTING","0001","KEY-0001","112、113","REVISE",null,-2,"explicit","comment"),
            new FinancialSituationRow(n,114,"ACCOUNTING","0001","KEY-0001","112、113","RECOVER",null,3,"explicit","comment"),
            new FinancialSituationRow(n,114,"ACCOUNTING","0001","KEY-0001","112、113","TRACE",null,0,"explicit","comment")
        });
        Assert.Equal(expected, rows);
    }

    [Theory]
    [InlineData("3", "建議改進事項：2件。其他事項：1件。", "NONE,IMPROVE,OTHER,TRACE", "1,2,1,0")]
    [InlineData("2", "未標籤", "NONE,IMPROVE,TRACE", "1,2,0")]
    [InlineData("2", "建議改進事項：0件。", "NONE,IMPROVE,TRACE", "1,2,0")]
    [InlineData("0", "建議改進事項：999999999999999999件。", "NONE,TRACE", "1,0")]
    [InlineData("-2", "建議改進事項：1件。", "NONE,TRACE", "1,0")]
    [InlineData("", "", "NONE", "1")]
    public void Private_profile_preserves_positive_total_rules_and_trace(string total, string detail, string kinds, string counts)
    {
        var rows = new FinancialSituationShapeTargetStage().Execute(Rules(true, new Resolver(), PrivateRow(total, detail))).Batch.Rows;
        Assert.Equal(kinds.Split(','), rows.Select(r => r.Situation));
        Assert.Equal(counts.Split(',').Select(int.Parse), rows.Select(r => r.Count));
        Assert.All(rows, r => { Assert.Equal("result", r.Result); Assert.Equal("comment", r.Comment); Assert.Equal(r.Situation == "TRACE" ? detail : null, r.Factor); });
    }

    [Fact]
    public void Public_required_audit_precedes_lookup_and_invalid_year()
    {
        var row = PublicRow(); row[0]="bad"; row[2]=""; var resolver=new Resolver();
        var issue=Assert.Single(Assert.Throws<AccountingImportException>(()=>Rules(false,resolver,row)).Issues);
        Assert.Equal("MissingCellValue",issue.Code); Assert.Equal("AuditRange",issue.Field); Assert.Empty(resolver.Calls);
    }

    [Fact]
    public void Private_lookup_and_year_precede_required_audit()
    {
        var row=PrivateRow(); row[0]="bad"; row[2]=""; var resolver=new Resolver();
        var issue=Assert.Single(Assert.Throws<AccountingImportException>(()=>Rules(true,resolver,row)).Issues);
        Assert.Equal("InvalidYear",issue.Code); Assert.Equal(new[]{"0001"},resolver.Calls);
    }

    [Fact]
    public void Errors_accumulate_by_source_and_keep_all_lookup_issues()
    {
        var row=PublicRow(); row[0]="bad"; var next=PublicRow();next[1]="2";next[4]="bad";var resolver=new Resolver(true);
        var issues=Assert.Throws<AccountingImportException>(()=>Rules(false,resolver,row,next,PublicRow())).Issues;
        Assert.Equal(new[]{"LookupA","LookupB","InvalidCount","LookupA","LookupB"},issues.Select(i=>i.Code));
        Assert.Equal(new int?[]{2,2,3,4,4},issues.Select(i=>i.SourceRowNumber));
    }

    [Fact]
    public void Private_partial_mismatch_remains_business_error()
    {
        var issue=Assert.Single(Assert.Throws<AccountingImportException>(()=>Rules(true,new Resolver(),PrivateRow("3","建議改進事項：1件"))).Issues);
        Assert.Equal("PrivateCpaAuditCountMismatch",issue.Code);
    }

    [Fact]
    public void Private_positive_label_overflow_remains_overflow_exception()
        => Assert.Throws<OverflowException>(()=>Rules(true,new Resolver(),PrivateRow("3","建議改進事項：999999999999件")));

    private static FinancialSituationBusinessRulesResult Rules(bool privateProfile, Resolver resolver, params string[][] rows)
        => new FinancialSituationApplyBusinessRulesStage(resolver).Execute(new FinancialSituationValidateStage().Execute(
            new SourceWorkbook("會計處.xlsx","test",privateProfile ? PrivateHeaders : PublicHeaders,rows.Select((r,i)=>new WorksheetRow(i+2,r)).ToArray(),null)));
    private sealed class Resolver(bool failFirst=false) : IUniversityKeyResolver
    {
        public string Mode=>"Legacy";
        public List<string> Calls {get;}=[];
        public string Resolve(string id,int row)
        {
            Calls.Add(id);
            if(failFirst && id=="0001") throw new AccountingImportException([new("LookupA","first",row,null),new("LookupB","second",row,null)]);
            return "KEY-"+id;
        }
    }
}
