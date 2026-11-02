using IPWeb.Ulist.Domain.Primitives;
namespace IPWeb.Ulist.Domain.Rules;

public static class CampusImportQuality
{
    public static IReadOnlyList<LegacyQualityIssue> Apply(string postalCode, TelecomNumber phone, TelecomNumber fax, string address, string campusName)
    {
        var issues = new List<LegacyQualityIssue>();
        void Add(string kind, string message, string check) => issues.Add(new("SYS_B_UNIVERSITY_AREA", "U_AREA", kind, message, check));
        if (!PostalCode.Parse(postalCode).IsValid) Add("ERROR_AREA_ID", "郵遞區號錯誤", "postal-code");
        if (!phone.IsValidContactNumber) Add("ERROR_PHONE", "校區電話格式錯誤", "phone");
        if (!fax.IsValidContactNumber) Add("ERROR_FAX", "校區傳真格式錯誤", "fax");
        if (address.Contains('?') || campusName.Contains("&#", StringComparison.Ordinal)) Add("ERROR_STRING", "校區地址亂碼", "address");
        return issues.AsReadOnly();
    }
}
public static class OrganizationContactQuality
{
    public static IReadOnlyList<LegacyQualityIssue> Apply(bool isAdministrativeUnit, TelecomNumber phone, TelecomNumber fax, string email, string website)
    {
        var table = isAdministrativeUnit ? "SYS_B_UNIT" : "SYS_B_DEPARTMENT";
        var form = isAdministrativeUnit ? "U_UNIT" : "U_DEPARTMENT";
        var label = isAdministrativeUnit ? "單位" : "學系";
        var issues = new List<LegacyQualityIssue>();
        void Add(string kind, string message, string check) => issues.Add(new(table, form, kind, message, check));
        if (!phone.IsValidContactNumber) Add("ERROR_PHONE", label + "電話格式", "phone");
        // Original unit/department fax checks discard the suffix after '#'.
        if (!TelecomNumber.Parse(fax.Area, fax.Number.Split('#')[0], fax.Extension).IsValid) Add("ERROR_FAX", label + "傳真格式", "fax");
        if (!EmailAddress.Parse(email).IsValid) Add("ERROR_MAIL", label + "電子郵件格式", "email");
        if (!WebAddress.Parse(website).IsValid) Add("ERROR_WEBSITE", "網址格式錯誤", "website");
        return issues.AsReadOnly();
    }
}
public static class UniversityImportQuality
{
    public static IReadOnlyList<LegacyQualityIssue> Apply(string comment, IReadOnlyList<string> milestones, bool hasCampus, bool hasManager, bool hasCollege)
    {
        var issues = new List<LegacyQualityIssue>();
        void Add(string table, string form, string kind, string message, string check) => issues.Add(new(table, form, kind, message, check));
        if (comment.IndexOfAny(['#', '&', '?']) >= 0) Add("SYS_B_UNIVERSITY", "U_DATA", "ERROR_STRING", "含有不知名字元", "comment");
        if (comment.Contains("<br>", StringComparison.Ordinal)) Add("SYS_B_UNIVERSITY", "U_DATA", "ERROR_WEBSITE", "網址錯誤", "comment-br");
        if (milestones.Count == 0) Add("SYS_B_UNIVERSITY_DETAIL", "U_DATE", "ERROR_DATE", "無任何沿革", "history-empty");
        if (!milestones.Contains("Build")) Add("SYS_B_UNIVERSITY_DETAIL", "U_DATE", "ERROR_DATE", "無創校沿革", "history-no-build");
        if (!hasCampus)
        {
            Add("SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "無校區資料", "campus-empty-in-comment");
            Add("SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "學校無任何校區", "campus-empty-in-import");
        }
        // Legacy Where(...) == null never emits a main-campus issue.
        if (!hasManager) Add("SYS_B_UNI_TEA", "U_MANAGER", "ERROR_UNI_M", "學校無任何行政主管", "school-manager");
        if (!hasCollege) Add("SYS_B_COLLEGE", "U_COLLEGE", "ERROR_COL", "學校無任何學院", "college-empty");
        return issues.AsReadOnly();
    }
}
public static class ProjectedCampusMustKeepSingleDelivery
{
    public static bool Apply(IEnumerable<string?> flags) => flags.Count(flag => flag == "Y") == 1;
}
