using System.Text.RegularExpressions;
using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class YesOrNo : TextValue
{
    private YesOrNo(string value) : base(value) { }
    public static FieldResult<YesOrNo> Parse(string? raw)
    {
        if (raw is null) return FieldResult<YesOrNo>.Unparsed(raw, "YesOrNo.Null", "旗標缺值");
        var value = raw switch { "是" => "Y", "否" => "N", _ => raw.ToUpperInvariant() };
        return FieldResult<YesOrNo>.Parsed(raw, new(value), FieldChecks.Unless(
            Regex.IsMatch(value, "^([YNyn是否-])$"), "YesOrNo.Format", "預設值為-，或值必須是Y或N"));
    }
}
