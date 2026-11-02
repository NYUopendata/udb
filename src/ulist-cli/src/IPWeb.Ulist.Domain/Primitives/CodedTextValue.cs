namespace IPWeb.Ulist.Domain.Primitives;

public abstract class CodedTextValue : TextValue
{
    public string Id { get; }
    protected CodedTextValue(string id, string value) : base(value) => Id = id;
    protected override IEnumerable<object> GetEqualityComponents() { yield return Id; yield return Value; }
}
