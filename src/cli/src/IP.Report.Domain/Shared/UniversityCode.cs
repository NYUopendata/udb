using System.Text.RegularExpressions;
using IP.Report.Domain.Common;

namespace IP.Report.Domain.Shared;

public sealed class UniversityCode : ValueObject
{
    private UniversityCode(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static UniversityCode FromText(string rawValue)
    {
        var normalized = rawValue.Trim();
        return new UniversityCode(Regex.IsMatch(normalized, @"^\d+$")
            ? normalized.PadLeft(4, '0')
            : normalized);
    }

    public static implicit operator string(UniversityCode code) => code.Value;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
