using System.Globalization;
using System.Text.RegularExpressions;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class CashFlowsValueParser
{
    private static readonly NumberStyles AmountStyles =
        NumberStyles.AllowParentheses |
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

        throw new CashFlowsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, CashFlowsField.Year.ToString()),
        ]);
    }

    public static decimal ParseAmount(string rawValue, int rowNumber, CashFlowsField field)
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

        throw new CashFlowsImportException(
        [
            new("InvalidAmount", $"Invalid amount '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new CashFlowsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, CashFlowsField.UniversityId.ToString()),
            ]);
        }

        return Regex.IsMatch(normalized, @"^\d+$")
            ? normalized.PadLeft(4, '0')
            : normalized;
    }

    public static string InferYearType(string? establishmentType, string filePath, IReadOnlyList<string> headers)
    {
        if (!string.IsNullOrWhiteSpace(establishmentType))
        {
            if (establishmentType.Contains("私", StringComparison.Ordinal))
            {
                return "SY";
            }

            if (establishmentType.Contains("公", StringComparison.Ordinal) ||
                establishmentType.Contains("國", StringComparison.Ordinal))
            {
                return "FY";
            }
        }

        var fileName = Path.GetFileName(filePath);
        if (Regex.IsMatch(fileName, "私.*校|私立"))
        {
            return "SY";
        }

        if (Regex.IsMatch(fileName, "公.*校|國立"))
        {
            return "FY";
        }

        return headers.Any(header => header.Contains("私立", StringComparison.Ordinal)) ? "SY" : "FY";
    }

    public static string InferDataSource(string filePath)
    {
        var fileName = Path.GetFileName(filePath);
        if (Regex.IsMatch(fileName, "教.*育.*部"))
        {
            return "MOE";
        }

        if (Regex.IsMatch(fileName, "高.*教"))
        {
            return "HEDB";
        }

        if (Regex.IsMatch(fileName, "技.*專"))
        {
            return "TVEDB";
        }

        if (Regex.IsMatch(fileName, "統.*計.*處"))
        {
            return "STAT";
        }

        return "ACCOUNTING";
    }
}
