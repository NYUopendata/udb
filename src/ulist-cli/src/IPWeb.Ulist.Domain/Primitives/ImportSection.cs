using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class ImportSection : TextValue
{
    private ImportSection(string value) : base(value) { }
    public string LegacyValue => Value.ToUpperInvariant();
    public static FieldResult<ImportSection> Parse(string? raw) => raw is "first" or "second" or "third"
        ? FieldResult<ImportSection>.Parsed(raw, new(raw))
        : FieldResult<ImportSection>.Unparsed(raw, "Section.Invalid", "匯入版本須為first、second或third");
}
