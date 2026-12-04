using System.Text.RegularExpressions;
using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class PostalCode : TextValue
{
    private PostalCode(string value) : base(value) { }
    public static FieldResult<PostalCode> Parse(string? raw) => raw is null
        ? FieldResult<PostalCode>.Unparsed(raw, "PostalCode.Null", "郵遞區號缺值")
        : FieldResult<PostalCode>.Parsed(raw, new(raw), FieldChecks.Unless(
            Regex.IsMatch(raw, "\\A[0-9]{6}\\z"), "PostalCode.Format", "郵遞區號須為六位數字"));
}
