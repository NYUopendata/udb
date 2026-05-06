using System.Reflection;

namespace IP.Report.Domain.Common;

public abstract class Enumeration : IComparable
{
    protected Enumeration(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public int Id { get; }

    public string Name { get; }

    public override string ToString() => Name;

    public int CompareTo(object? other)
        => other is Enumeration enumeration ? Id.CompareTo(enumeration.Id) : 1;

    public override bool Equals(object? obj)
        => obj is Enumeration other && GetType() == obj.GetType() && Id == other.Id;

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);

    public static IEnumerable<T> GetAll<T>() where T : Enumeration
        => typeof(T)
            .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(static field => field.GetValue(null))
            .OfType<T>();
}
