using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class WebAddress : TextValue
{
    private WebAddress(string value) : base(value) { }
    private static bool Valid(string raw)
    {
        return raw.Length != 0 && (raw.Contains('無') || Uri.TryCreate(raw, UriKind.Absolute, out _));
    }
    public static FieldResult<WebAddress> Parse(string? raw) => raw is null
        ? FieldResult<WebAddress>.Unparsed(raw, "WebAddress.Null", "欄位缺值")
        : FieldResult<WebAddress>.Parsed(raw, new(raw), FieldChecks.Unless(Valid(raw), "WebAddress.Format", "網址格式錯誤"));
}
