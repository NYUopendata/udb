namespace IPWeb.Ulist.Domain.Rules;

/// <summary>每校至少保留一名校聘、院聘或系聘教師；由應用層提供該校正常教師是否存在的事實。</summary>
public static class UniversityTeacherCanNotBeEmpty
{
    public static RuleResult Apply(bool hasTeacher)
        => hasTeacher
            ? new(RuleOutcome.Passed)
            : new(RuleOutcome.Violated, new RuleIssue("UL-R24", "university-teacher-missing", "ERROR_TEACHER", "學校無任何師資"));
}
