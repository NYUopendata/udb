using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class WebAddressValueParser
{
    public static int ParseYear(string rawValue, int rowNumber)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            throw new AccountingImportException(
            [
                new("MissingYear", "Year is required.", rowNumber, WebAddressField.Year.ToString()),
            ]);
        }

        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year))
        {
            return year;
        }

        throw new AccountingImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, WebAddressField.Year.ToString()),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new AccountingImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, WebAddressField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeWebAddress(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new AccountingImportException(
        [
            new("MissingWebAddress", "Web address is required.", rowNumber, WebAddressField.WebAddress.ToString()),
        ]);
    }

    public static string InferDataSource(string filePath)
        => ReportDataSource.FromText(Path.GetFileName(filePath)).Id;
}
