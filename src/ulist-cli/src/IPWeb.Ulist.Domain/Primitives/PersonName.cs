using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class PersonName : TextValue
{
    private PersonName(string value) : base(value) { }
    public static FieldResult<PersonName> Parse(string? raw) => raw is null
        ? FieldResult<PersonName>.Unparsed(raw, "PersonName.Null", "姓名缺值，舊檢查無法求值")
        : FieldResult<PersonName>.Parsed(raw, new(raw), FieldChecks.Unless(
            !raw.Contains('?') && !raw.Contains("&#", StringComparison.Ordinal),
            "PersonName.Unreadable", "姓名含有不知名字元"));
}
