using System.Globalization;
using System.Text.RegularExpressions;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static partial class BalanceOfPaymentsValueParser
{
    public static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year))
        {
            return year;
        }

        throw new AccountingImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, BalanceOfPaymentsField.Year.ToString()),
        ]);
    }

    public static decimal ParseAmount(string rawValue, int rowNumber, BalanceOfPaymentsField field)
    {
        var normalized = rawValue.Trim();
        if (LegacyCurrencyPattern().IsMatch(normalized) &&
            decimal.TryParse(normalized, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount))
        {
            return amount;
        }

        throw new AccountingImportException(
        [
            new("InvalidAmount", $"Invalid amount '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new AccountingImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, BalanceOfPaymentsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string InferDataSource(string filePath)
        => ReportDataSource.FromText(Path.GetFileName(filePath)).Id;

    [GeneratedRegex(@"^-?[0-9]{1,}(\.[0-9]{1,})?$", RegexOptions.CultureInvariant)]
    private static partial Regex LegacyCurrencyPattern();
}
