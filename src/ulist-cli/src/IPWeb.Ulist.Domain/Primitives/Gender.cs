using System.Text.RegularExpressions;
using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class Gender : CodedTextValue
{
    private Gender(string id, string value) : base(id, value) { }
    public static FieldResult<Gender> Parse(string? raw)
    {
        if (raw is null) return FieldResult<Gender>.Unparsed(raw, "Gender.Null", "性別缺值");
        var id = raw.ToLowerInvariant() switch { "男" or "m" => "Male", "女" or "f" => "Female", _ => raw };
        // Preserve legacy substring matching and original spelling for male/female inputs.
        return FieldResult<Gender>.Parsed(raw, new(id, raw), FieldChecks.Unless(
            raw.Length != 0 && Regex.IsMatch(raw, "男|女|(?i)male|(?i)female|(?i)f|(?i)m"),
            "Gender.Format", "性別不可為空且須能轉換為正確代碼"));
    }
}
