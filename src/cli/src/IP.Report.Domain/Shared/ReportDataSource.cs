using System.Text.RegularExpressions;
using IP.Report.Domain.Common;

namespace IP.Report.Domain.Shared;

public sealed class ReportDataSource : ValueObject
{
    private ReportDataSource(string id, string sourceText)
    {
        Id = id;
        SourceText = sourceText;
    }

    public string Id { get; }

    public string SourceText { get; }

    public static ReportDataSource FromText(string? sourceText)
    {
        var value = sourceText ?? string.Empty;
        if (Regex.IsMatch(value, "教.*育.*部"))
        {
            return new ReportDataSource("MOE", value);
        }

        if (Regex.IsMatch(value, "高.*教"))
        {
            return new ReportDataSource("HEDB", value);
        }

        if (Regex.IsMatch(value, "技.*專"))
        {
            return new ReportDataSource("TVEDB", value);
        }

        if (Regex.IsMatch(value, "統.*計.*處"))
        {
            return new ReportDataSource("STAT", value);
        }

        if (Regex.IsMatch(value, "會.*計.*處"))
        {
            return new ReportDataSource("ACCOUNTING", value);
        }

        return new ReportDataSource("N/A", value);
    }

    public static implicit operator string(ReportDataSource dataSource) => dataSource.Id;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Id;
        yield return SourceText;
    }
}
