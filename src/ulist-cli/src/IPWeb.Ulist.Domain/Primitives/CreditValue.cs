using System.Globalization;
using IPWeb.Ulist.Domain.Seed;
using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class CreditValue : ValueObject
{
    public decimal Value { get; }
    private CreditValue(decimal value) => Value = value;
    public static FieldResult<CreditValue> Parse(string? raw) => decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
        ? FieldResult<CreditValue>.Parsed(raw, new(value))
        : FieldResult<CreditValue>.Unparsed(raw, "CreditValue.Format", "學分或年限須為可解析的十進位數，不能以0代替非法值");
    protected override IEnumerable<object> GetEqualityComponents() { yield return Value; }
}
