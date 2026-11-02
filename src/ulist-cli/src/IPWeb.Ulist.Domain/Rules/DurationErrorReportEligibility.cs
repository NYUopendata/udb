namespace IPWeb.Ulist.Domain.Rules;

public enum ErrorReportEligibility { Included, ExcludedUndeclaredDepartment, ExcludedSqlNull }
public static class DurationErrorReportEligibility
{
    /// <summary>僅判斷legacy三個NOT LIKE的資格；年份、來源與招生狀態由查詢範圍另行限制。</summary>
    public static ErrorReportEligibility Apply(string? additional, string? departmentName, string? comment)
    {
        if (new[] { additional, departmentName, comment }.Any(v => v?.Contains("不分系", StringComparison.Ordinal) == true))
            return ErrorReportEligibility.ExcludedUndeclaredDepartment;
        return additional is null || departmentName is null || comment is null
            ? ErrorReportEligibility.ExcludedSqlNull : ErrorReportEligibility.Included;
    }
}
