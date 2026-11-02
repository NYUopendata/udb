using System.Text.RegularExpressions;
using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class UniversityStatCode : TextValue
{
    private UniversityStatCode(string value) : base(value) { }
    public static FieldResult<UniversityStatCode> Parse(string? raw) => raw is null
        ? FieldResult<UniversityStatCode>.Unparsed(raw, "UniversityStatCode.Null", "統計代碼缺值")
        : FieldResult<UniversityStatCode>.Parsed(raw, new(raw), FieldChecks.Unless(
            Regex.IsMatch(raw, @"(^[0-9][AR][0-9]{2}$)|(^[0-9]{4}$)"), "UniversityStatCode.Format", "統計代碼格式錯誤"));
}
