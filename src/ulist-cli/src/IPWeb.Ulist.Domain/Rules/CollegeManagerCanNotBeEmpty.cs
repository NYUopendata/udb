namespace IPWeb.Ulist.Domain.Rules;

public static class CollegeManagerCanNotBeEmpty
{
    /// <summary>使用舊碼在同一學院累積的系主管缺漏旗標；不把院主管改成無條件必填。</summary>
    public static RuleResult Apply(bool hasCollegeManager, bool hasRecruitingDepartmentMissingManager, string? collegeName)
    {
        if (hasCollegeManager) return new(RuleOutcome.Passed);
        if (!hasRecruitingDepartmentMissingManager) return new(RuleOutcome.NotApplicable);
        if (collegeName is null) return new(RuleOutcome.Indeterminate);
        if (collegeName.Contains("不分院", StringComparison.Ordinal)) return new(RuleOutcome.NotApplicable);
        return new(RuleOutcome.Violated, new RuleIssue("UL-R06", "missing-manager", "ERROR_COL_M", "學院無任何學院主管"));
    }
}
