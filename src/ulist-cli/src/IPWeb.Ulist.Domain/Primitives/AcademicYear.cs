using System.Globalization;
using System.Text.RegularExpressions;
using IPWeb.Ulist.Domain.Seed;
using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class AcademicYear : ValueObject
{
    public int Value { get; }
    private AcademicYear(int value) => Value = value;
    public static FieldResult<AcademicYear> Parse(string? raw) => raw is not null
        && Regex.IsMatch(raw, @"^\d+$") && int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
        ? FieldResult<AcademicYear>.Parsed(raw, new(value))
        : FieldResult<AcademicYear>.Unparsed(raw, "AcademicYear.Format", "學年度為數字格式，請確認欄位值");
    protected override IEnumerable<object> GetEqualityComponents() { yield return Value; }
}
