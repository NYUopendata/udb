using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class FinancialSituationValueParser
{
    private static readonly NumberStyles CountStyles =
        NumberStyles.AllowThousands |
        NumberStyles.AllowDecimalPoint |
        NumberStyles.AllowLeadingSign;

    public static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year))
        {
            return year;
        }

        throw new AccountingImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, FinancialSituationField.Year.ToString()),
        ]);
    }

    public static int ParseCount(string rawValue, int rowNumber, FinancialSituationField field)
    {
        var normalized = rawValue
            .Trim()
            .Replace('，', ',')
            .Replace('−', '-')
            .Replace(" ", string.Empty, StringComparison.Ordinal)
            .Replace("\u3000", string.Empty, StringComparison.Ordinal);

        if (decimal.TryParse(normalized, CountStyles, CultureInfo.InvariantCulture, out var count) &&
            count == decimal.Truncate(count))
        {
            return decimal.ToInt32(count);
        }

        throw new AccountingImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new AccountingImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, FinancialSituationField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string InferDataSource(string filePath)
        => ReportDataSource.FromText(Path.GetFileName(filePath)).Id;

    public static string? NormalizeOptionalText(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
