using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StatUniversityRegistrationRateStatisticsValueParser
{
    private static readonly Regex NumericHtmlEntityPattern = new(@"&#\w+;", RegexOptions.Compiled);

    public const string DefaultDataSource = "STAT";
    public const string DefaultSemester = "1";
    public const int FeaturesMaxLength = 800;
    public const int LegacyStoredRegisterPercentScale = 4;

    public static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new StatUniversityRegistrationRateStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, StatUniversityRegistrationRateStatisticsField.Year.ToString()),
        ]);
    }

    public static string ParseSemester(string? rawValue, int rowNumber)
    {
        var normalized = rawValue?.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return DefaultSemester;
        }

        return normalized switch
        {
            "上" => "1",
            "下" => "2",
            "1" => "1",
            "2" => "2",
            _ => throw new StatUniversityRegistrationRateStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, StatUniversityRegistrationRateStatisticsField.Semester.ToString()),
            ]),
        };
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatUniversityRegistrationRateStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, StatUniversityRegistrationRateStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        StatUniversityRegistrationRateStatisticsField field,
        int? maxLength = null)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatUniversityRegistrationRateStatisticsImportException(
            [
                new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
            ]);
        }

        if (maxLength is not null && normalized.Length > maxLength.Value)
        {
            throw new StatUniversityRegistrationRateStatisticsImportException(
            [
                new("FieldTooLong", $"Value '{normalized}' exceeds max length {maxLength.Value}.", rowNumber, field.ToString()),
            ]);
        }

        return normalized;
    }

    public static string? NormalizeOptionalText(
        string? rawValue,
        int rowNumber,
        StatUniversityRegistrationRateStatisticsField field,
        int? maxLength = null)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return null;
        }

        return NormalizeRequiredText(rawValue, rowNumber, field, maxLength);
    }

    public static string? NormalizeLegacyFeatures(string? rawValue, int rowNumber)
    {
        var normalized = NormalizeOptionalText(
            rawValue,
            rowNumber,
            StatUniversityRegistrationRateStatisticsField.Features,
            maxLength: FeaturesMaxLength);
        if (normalized is null)
        {
            return null;
        }

        var decoded = NumericHtmlEntityPattern.Replace(
            normalized,
            match => WebUtility.HtmlDecode(match.Value));
        return decoded.Replace("'", "''", StringComparison.Ordinal);
    }

    public static int ParseCount(string? rawValue, int rowNumber, StatUniversityRegistrationRateStatisticsField field)
    {
        var normalized = NormalizeNumericText(rawValue);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return 0;
        }

        if (int.TryParse(
                normalized,
                NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var value) &&
            value >= 0)
        {
            return value;
        }

        if (decimal.TryParse(
                normalized,
                NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var decimalValue) &&
            decimalValue >= 0 &&
            decimal.Truncate(decimalValue) == decimalValue)
        {
            return decimal.ToInt32(decimalValue);
        }

        throw new StatUniversityRegistrationRateStatisticsImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static int? ParseOptionalCount(string? rawValue, int rowNumber, StatUniversityRegistrationRateStatisticsField field)
    {
        var normalized = NormalizeNumericText(rawValue);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return null;
        }

        return ParseCount(normalized, rowNumber, field);
    }

    public static decimal ParseRegisterPercent(string? rawValue, int rowNumber)
    {
        var normalized = NormalizeNumericText(rawValue);
        if (decimal.TryParse(
                normalized,
                NumberStyles.Float | NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture,
                out var value) &&
            value >= 0)
        {
            return Math.Round(value, LegacyStoredRegisterPercentScale, MidpointRounding.AwayFromZero);
        }

        throw new StatUniversityRegistrationRateStatisticsImportException(
        [
            new("InvalidPercent", $"Invalid percent '{rawValue}'.", rowNumber, StatUniversityRegistrationRateStatisticsField.RegisterPercent.ToString()),
        ]);
    }

    private static string NormalizeNumericText(string? rawValue)
        => rawValue?
               .Replace(",", string.Empty, StringComparison.Ordinal)
               .Replace("%", string.Empty, StringComparison.Ordinal)
               .Trim()
           ?? string.Empty;
}
