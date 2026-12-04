using IPWeb.Ulist.Domain.Seed;
using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class CreditValue : ValueObject
{
    public decimal Value { get; }
    private CreditValue(decimal value) => Value = value;
    public static FieldResult<CreditValue> Parse(string? raw) => ExactDecimal.TryParse(raw, out var value, out var precisionLoss)
        ? FieldResult<CreditValue>.Parsed(raw, new(value))
        : precisionLoss ? FieldResult<CreditValue>.Unparsed(raw, "CreditValue.Precision", "學分值超出可精確表示的十進位精度，保留原文且不自動捨入")
        : FieldResult<CreditValue>.Unparsed(raw, "CreditValue.Format", "學分或年限須為可解析的十進位數，不能以0代替非法值");
    protected override IEnumerable<object> GetEqualityComponents() { yield return Value; }
}
