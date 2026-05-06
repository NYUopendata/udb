using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class PrivateCurrentExpenditureValueParser
{
    private static readonly NumberStyles AmountStyles =
        NumberStyles.AllowParentheses |
        NumberStyles.AllowThousands |
        NumberStyles.AllowDecimalPoint |
        NumberStyles.AllowLeadingSign;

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
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, PrivateCurrentExpenditureField.Year.ToString()),
        ]);
    }

    public static decimal ParseAmount(string rawValue, int rowNumber, PrivateCurrentExpenditureField field)
    {
        var normalized = rawValue
            .Trim()
            .Replace('，', ',')
            .Replace('−', '-')
            .Replace(" ", string.Empty, StringComparison.Ordinal)
            .Replace("\u3000", string.Empty, StringComparison.Ordinal);

        if (decimal.TryParse(normalized, AmountStyles, CultureInfo.InvariantCulture, out var amount))
        {
            return amount;
        }

        throw new AccountingImportException(
        [
            new("InvalidAmount", $"Invalid amount '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static decimal ParsePercent(string rawValue, int rowNumber, PrivateCurrentExpenditureField field)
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
            return Math.Round(percent, 2, MidpointRounding.AwayFromZero);
        }

        throw new AccountingImportException(
        [
            new("InvalidPercent", $"Invalid percent '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new AccountingImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, PrivateCurrentExpenditureField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string InferYearType(string? establishmentType, string filePath, IReadOnlyList<string> headers)
        => ReportYearType.Infer(establishmentType, filePath, headers).Name;

    public static string InferDataSource(string filePath)
        => ReportDataSource.FromText(Path.GetFileName(filePath)).Id;
}
