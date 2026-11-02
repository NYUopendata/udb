using IPWeb.Ulist.Domain.Seed;
namespace IPWeb.Ulist.Domain.Primitives;

public abstract class TextValue : ValueObject
{
    public string Value { get; }
    protected TextValue(string value) => Value = value;
    protected override IEnumerable<object> GetEqualityComponents() { yield return Value; }
    public override string ToString() => Value;
}
