using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class EmailAddress : TextValue
{
    private EmailAddress(string value) : base(value) { }
    private static bool Valid(string raw)
    {
        if (raw.Length == 0) return false;
        if (raw.Contains('無')) return true;
        return System.Net.Mail.MailAddress.TryCreate(raw, out _);
    }
    public static FieldResult<EmailAddress> Parse(string? raw) => raw is null
        ? FieldResult<EmailAddress>.Unparsed(raw, "EmailAddress.Null", "欄位缺值")
        : FieldResult<EmailAddress>.Parsed(raw, new(raw), FieldChecks.Unless(Valid(raw), "EmailAddress.Format", "電子郵件格式錯誤"));
}
