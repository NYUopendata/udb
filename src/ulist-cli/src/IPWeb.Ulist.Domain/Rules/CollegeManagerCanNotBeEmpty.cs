namespace IPWeb.Ulist.Domain.Rules;

public static class CollegeManagerCanNotBeEmpty
{
    /// <summary>學院內仍有未停招學系且非不分院時，必須有學院主管；與系主管是否缺漏無關。
    /// 空中大學（學校類別 Air）的學院是以校名代填，沒有學院主管，2026-11-09 使用者確認不適用。</summary>
    public static RuleResult Apply(bool hasCollegeManager, bool hasRecruitingDepartment, string? collegeName, bool airUniversity = false)
    {
        if (hasCollegeManager) return new(RuleOutcome.Passed);
        if (airUniversity) return new(RuleOutcome.NotApplicable);
        if (!hasRecruitingDepartment) return new(RuleOutcome.NotApplicable);
        if (collegeName is null) return new(RuleOutcome.Indeterminate);
        if (collegeName.Contains("不分院", StringComparison.Ordinal)) return new(RuleOutcome.NotApplicable);
        return new(RuleOutcome.Violated, new RuleIssue("UL-R06", "missing-manager", "ERROR_COL_M", "學院無任何學院主管"));
    }
}
