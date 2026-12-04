using System.Text.RegularExpressions;
using IPWeb.Ulist.Domain.Seed;
using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class TelecomNumber : ValueObject
{
    public string Area { get; }
    public string Number { get; }
    public string? Extension { get; }
    private TelecomNumber(string area, string number, string? extension) => (Area, Number, Extension) = (area, number, extension);
    // Legacy has prefix matching; strengthening the regex would change accepted inputs.
    private const string Pattern = @"(^02)([0-9]{8})|^03[0-9]{7}|^037[0-9]{6}|(^042|^043)[0-9]{7}|(^047|^048)[0-9]{6}|(^049)([0-9]{7})|(^05)([0-9]{7})|(^06)([0-9]{7})|(^07)([0-9]{7})|(^089)([0-9]{6})|(^08)([0-9]{7})|(^082)([0-9]{6}|(^0836)([0-9]{5}))";
    public bool IsValidContactNumber
    {
        get
        {
            if (Area.Length == 0 && Number.Length == 0) return false;
            if (Area.Contains('無') || Number.Contains('無')) return true;
            var number = Number.Split('轉')[0];
            return Regex.IsMatch(Area + Regex.Replace(number, "[^0-9]", ""), Pattern);
        }
    }
    public static FieldResult<TelecomNumber> Parse(string? area, string? number, string? extension)
    {
        if (area is null || number is null) return FieldResult<TelecomNumber>.Unparsed(number, "Telecom.Null", "區碼或電話缺值，須保留欄位缺值來源");
        var value = new TelecomNumber(area, number, extension);
        return FieldResult<TelecomNumber>.Parsed(number, value, FieldChecks.Unless(value.IsValidContactNumber, "Telecom.Format", "電話或傳真格式錯誤"));
    }
    protected override IEnumerable<object> GetEqualityComponents() { yield return Area; yield return Number; yield return Extension!; }
}
