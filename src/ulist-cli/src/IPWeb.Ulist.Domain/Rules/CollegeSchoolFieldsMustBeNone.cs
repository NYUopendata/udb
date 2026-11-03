namespace IPWeb.Ulist.Domain.Rules;

/// <summary>學校分類為學院時，學院識別碼與名稱必須皆填「無」；不改寫來源值。</summary>
public static class CollegeSchoolFieldsMustBeNone
{
    public static RuleResult Apply(string universitySort, string collegeId, string collegeName)
        => universitySort != "Col"
            ? new(RuleOutcome.NotApplicable)
            : collegeId == "無" && collegeName == "無"
                ? new(RuleOutcome.Passed)
                : new(RuleOutcome.Violated, new RuleIssue("UL-R25", "college-school-fields-must-be-none", "ERROR_COL",
                    "學校本身為學院時，校庫學院唯一識別碼及學院名稱須皆為無"));
}
