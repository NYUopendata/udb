namespace IPWeb.Ulist.Domain.Rules;

public static class ImportDurationValidation
{
    /// <summary>保留FrmRptQueryImport各檢查位置及重複issue；不分系的對外呈現另由輸出規則處理。</summary>
    public static RuleResult Apply(string? stop, decimal? requiredYear, decimal? maxYear, decimal? credit, string? comment)
    {
        if (stop != "Y") return new(RuleOutcome.NotApplicable);
        var issues = new List<RuleIssue>();
        void Add(string checkId) => issues.Add(new("UL-R11", checkId, "ERROR_DEP_DET", "畢業學分或修業年限為0"));
        void Missing(string checkId, string label) => issues.Add(new("UL-R11", checkId, "ERROR_DEP_DET", label + "未提供；保留NULL，需確認是否適用"));
        if (requiredYear is null) Missing("required-year-missing", "一般修業年限");
        if (maxYear is null) Missing("maximum-year-missing", "最高修業年限");
        if (credit is null) Missing("required-credit-missing", "畢業學分");
        if (requiredYear == 0) Add("required-year-equals");
        if (maxYear == 0) Add("maximum-year-equals");
        if (requiredYear == 0) Add("required-year-operator");
        if (maxYear == 0) Add("maximum-year-operator");
        if (credit == 0) Add("required-credit-operator");
        if (comment is null)
        {
            issues.Add(new("UL-R11", "comment-null", "DATA_INDETERMINATE", "備註為NULL，舊程式Contains無法求值"));
            return new(RuleOutcome.Indeterminate, issues.ToArray());
        }
        if (credit == 0 && !comment.Contains("不分", StringComparison.Ordinal)) Add("required-credit-comment");
        return new(issues.Count == 0 ? RuleOutcome.Passed : RuleOutcome.Violated, issues.ToArray());
    }
}
