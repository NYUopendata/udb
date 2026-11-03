namespace IPWeb.Ulist.Domain.Rules;

/// <summary>每校可匯入的校區至少一筆為校本部（分類代碼0）；不以公函發送地判斷。</summary>
public static class MainCampusCanNotBeEmpty
{
    public static RuleResult Apply(IEnumerable<string?> campusCategoryIds)
        => campusCategoryIds.Any(id => id == "0")
            ? new(RuleOutcome.Passed)
            : new(RuleOutcome.Violated, new RuleIssue("UL-R04", "main-campus-missing", "ERROR_ADDRESS", "無校本部"));
}
