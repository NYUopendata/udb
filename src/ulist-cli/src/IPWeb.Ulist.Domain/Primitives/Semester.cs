using System.Text.RegularExpressions;
using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class Semester : TextValue
{
    private Semester(string value) : base(value) { }
    public static FieldResult<Semester> Parse(string? raw)
    {
        if (raw is null) return FieldResult<Semester>.Unparsed(raw, "Semester.Null", "學期缺值");
        var value = raw switch { "上" => "1", "下" => "2", _ => raw };
        return FieldResult<Semester>.Parsed(raw, new(value), FieldChecks.Unless(
            Regex.IsMatch(value, "^([上下12])$"), "Semester.Format", "無法轉換學期，請確認格式"));
    }
}
