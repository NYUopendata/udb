using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class RelatedRatioValueParser
{
    private static readonly NumberStyles PercentStyles =
        NumberStyles.AllowParentheses |
        NumberStyles.AllowThousands |
        NumberStyles.AllowDecimalPoint |
        NumberStyles.AllowLeadingSign |
        NumberStyles.AllowExponent;

    public static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year))
        {
            return year;
        }

        throw new AccountingImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, RelatedRatioField.Year.ToString()),
        ]);
    }

    public static decimal ParsePercent(string rawValue, bool multiplyBy100, int rowNumber)
    {
        var normalized = rawValue
            .Trim()
            .Replace('％', '%')
            .Replace("%", string.Empty, StringComparison.Ordinal)
            .Replace('，', ',')
            .Replace('−', '-')
            .Replace(" ", string.Empty, StringComparison.Ordinal)
            .Replace("\u3000", string.Empty, StringComparison.Ordinal);

        if (decimal.TryParse(normalized, PercentStyles, CultureInfo.InvariantCulture, out var percent))
        {
            return Math.Round(multiplyBy100 ? percent * 100 : percent, 2, MidpointRounding.AwayFromZero);
        }

        throw new AccountingImportException(
        [
            new("InvalidPercent", $"Invalid percent '{rawValue}'.", rowNumber, null),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new AccountingImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, RelatedRatioField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string InferDataSource(string filePath)
        => ReportDataSource.FromText(Path.GetFileName(filePath)).Id;
}
