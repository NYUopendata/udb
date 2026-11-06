using IPWeb.Ulist.Domain.Primitives;
namespace IPWeb.Ulist.Domain.Rules;

public sealed record TeacherQualityInput(string Path, string Role, string Name, string? Expertise,
    TelecomNumber? Phone, TelecomNumber? Fax, string? Email);
public sealed record LegacyQualityIssue(string Table, string Form, string Kind, string Message, string CheckId);

public static class TeacherImportQuality
{
    public static IReadOnlyList<LegacyQualityIssue> Apply(TeacherQualityInput input)
    {
        var issues = new List<LegacyQualityIssue>();
        var (table, prefix, managerLabel, teacherLabel) = input.Path switch
        {
            "University" => ("SYS_B_UNI_TEA", "U", "行政主管", "校聘教師"),
            "College" => ("SYS_B_COL_TEA", "C", "學院主管", "學院聘教師"),
            "Department" => ("SYS_B_DEP_TEA", "D", "學系主管", "學系聘教師"),
            _ => throw new ArgumentException("UnknownTeacherPath", nameof(input))
        };
        var isManager = input.Role is "Manager" or "President" or "V_President";
        void Add(string kind, string message, string check) => issues.Add(new(table, prefix + (isManager ? "_MANAGER" : "_TEACHER"), kind, message, check));
        var badName = !PersonName.Parse(input.Name).IsValid;
        if (isManager)
        {
            if (input.Phone?.IsValidContactNumber != true) Add("ERROR_PHONE", managerLabel + "電話格式", "manager-phone");
            if (input.Fax?.IsValidContactNumber != true) Add("ERROR_FAX", managerLabel + "傳真格式", "manager-fax");
            if (!EmailAddress.Parse(input.Email ?? "").IsValid) Add("ERROR_MAIL", managerLabel + "電子郵件格式", "manager-email");
            if (badName)
            {
                Add("ERROR_STRING", managerLabel + "姓名亂碼", "manager-name");
                if (input.Path == "College") Add("ERROR_STRING", managerLabel + "姓名亂碼", "manager-name-repeated");
            }
        }
        // All teacher paths participate, including the previously unreachable legacy College branch.
        if (input.Role == "Teacher")
        {
            if (badName) Add("ERROR_STRING", teacherLabel + "姓名亂碼", "teacher-name");
            var expertise = ExpertiseText.Parse(input.Expertise ?? "");
            if (expertise.Issues.Any(i => i.Code == "Expertise.Unreadable"))
            {
                Add("ERROR_STRING", teacherLabel + "學術專長亂碼", "teacher-expertise");
                if (input.Path == "University") Add("ERROR_STRING", teacherLabel + "學術專長字數超過", "teacher-expertise-repeated");
            }
        }
        // Explicit user rule, including College teachers: Chinese/punctuation=1, ASCII letters=0.5.
        if (input.Role == "Teacher" && ExpertiseText.Parse(input.Expertise ?? "").Value!.ExceedsReportingLength)
            Add("ERROR_STRING", teacherLabel + "學術專長超過35中文字當量", "approved-reporting-length");
        return issues.AsReadOnly();
    }
}
