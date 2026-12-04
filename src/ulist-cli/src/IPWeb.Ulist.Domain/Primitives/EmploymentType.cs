using System.Text.RegularExpressions;
using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class EmploymentType : CodedTextValue
{
    private EmploymentType(string id, string value) : base(id, value) { }
    public static FieldResult<EmploymentType> Parse(string? raw)
    {
        if (raw is null) return FieldResult<EmploymentType>.Unparsed(raw, "EmploymentType.Null", "專兼任缺值");
        var id = raw switch { "專任" => "Full", "兼任" => "Part", _ => raw };
        return FieldResult<EmploymentType>.Parsed(raw, new(id, raw), FieldChecks.Unless(
            raw.Length != 0 && Regex.IsMatch(raw, "專任|兼任|(?i)Full|(?i)Part"),
            "EmploymentType.Format", "專兼任不可為空且須能轉換為正確代碼"));
    }
}
