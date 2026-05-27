using System.Globalization;
using System.Text.RegularExpressions;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static partial class SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser
{
    public static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.Year.ToString()),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
        ]);
    }

    public static string NormalizeTextOrDash(string rawValue)
        => string.IsNullOrWhiteSpace(rawValue)
            ? "-"
            : rawValue.Trim();

    public static string NormalizeDegreeShortNameOrDash(string rawValue)
    {
        var normalized = string.IsNullOrWhiteSpace(rawValue)
            ? string.Empty
            : WhiteSpacePattern().Replace(rawValue.Trim(), string.Empty);
        return string.IsNullOrWhiteSpace(normalized) ? "-" : normalized;
    }

    public static int ParseCount(string rawValue, int rowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField field)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(
                normalized,
                NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var value) &&
            value >= 0)
        {
            return value;
        }

        throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static string InferDataSource(string filePath)
    {
        var normalized = Path.GetFullPath(filePath).Trim();
        if (normalized.Contains("高教", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("校庫", StringComparison.OrdinalIgnoreCase))
        {
            return "HEDB";
        }

        if (normalized.Contains("技職", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("技專", StringComparison.OrdinalIgnoreCase))
        {
            return "TVEDB";
        }

        throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant)]
    private static partial Regex WhiteSpacePattern();
}
