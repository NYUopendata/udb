using System.Text;
using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class ExpertiseText : TextValue
{
    private ExpertiseText(string value) : base(value) { }
    public int ReportingHalfUnits => Value.EnumerateRunes().Sum(r =>
        r.Value is >= 'A' and <= 'Z' or >= 'a' and <= 'z' ? 1 : 2);
    public decimal ReportingLength => ReportingHalfUnits / 2m;
    public bool ExceedsReportingLength => ReportingHalfUnits > 70;
    public bool ExceedsStorage(int utf16Limit) => Value.Length > utf16Limit;
    public static FieldResult<ExpertiseText> Parse(string? raw)
    {
        if (raw is null) return FieldResult<ExpertiseText>.Unparsed(raw, "Expertise.Null", "專長缺值，舊檢查無法求值");
        var value = new ExpertiseText(raw);
        var issues = new List<FieldIssue>();
        if (raw.Length == 0 || raw.Contains('?')) issues.Add(FieldChecks.Quality("Expertise.Unreadable", "專長空白或含問號"));
        if (value.ExceedsReportingLength) issues.Add(FieldChecks.Quality("Expertise.ReportingLength", "專長超過35中文字當量"));
        return FieldResult<ExpertiseText>.Parsed(raw, value, issues.ToArray());
    }
}
