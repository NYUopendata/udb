using System.Text.RegularExpressions;
using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class DepartmentStatCode : TextValue
{
    private DepartmentStatCode(string value) : base(value) { }
    public static FieldResult<DepartmentStatCode> Parse(string? raw) => raw is null
        ? FieldResult<DepartmentStatCode>.Unparsed(raw, "DepartmentStatCode.Null", "統計代碼缺值")
        : FieldResult<DepartmentStatCode>.Parsed(raw, new(raw), FieldChecks.Unless(
            Regex.IsMatch(raw, @"^\d{6,8}$"), "DepartmentStatCode.Format", "統計代碼格式錯誤"));
}
