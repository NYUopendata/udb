using System.Globalization;
using IPWeb.Ulist.Domain.Seed;
using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class StudyDuration : ValueObject
{
    public decimal Value { get; }
    private StudyDuration(decimal value) => Value = value;
    public static FieldResult<StudyDuration> Parse(string? raw) => decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
        ? FieldResult<StudyDuration>.Parsed(raw, new(value))
        : FieldResult<StudyDuration>.Unparsed(raw, "StudyDuration.Format", "學分或年限須為可解析的十進位數，不能以0代替非法值");
    protected override IEnumerable<object> GetEqualityComponents() { yield return Value; }
}
