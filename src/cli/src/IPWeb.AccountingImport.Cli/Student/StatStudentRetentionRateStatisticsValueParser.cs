using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StatStudentRetentionRateStatisticsValueParser
{
    public const string DefaultDataSource = "STUDB";
    public const string DefaultSemester = "1";
    public const int LegacyStoredRetentionPercentScale = 2;

    public static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new StatStudentRetentionRateStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, StatStudentRetentionRateStatisticsField.Year.ToString()),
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
            _ => throw new StatStudentRetentionRateStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, StatStudentRetentionRateStatisticsField.Semester.ToString()),
            ]),
        };
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatStudentRetentionRateStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, StatStudentRetentionRateStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static bool HasMetric(string? rawValue)
        => !string.IsNullOrWhiteSpace(NormalizeNumericText(rawValue));

    public static int ParseRequiredCount(string? rawValue, int rowNumber, StatStudentRetentionRateStatisticsField field)
    {
        var normalized = NormalizeNumericText(rawValue);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatStudentRetentionRateStatisticsImportException(
            [
                new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
            ]);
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

        throw new StatStudentRetentionRateStatisticsImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static decimal ParseRetentionRate(string? rawValue, int rowNumber, StatStudentRetentionRateStatisticsField field)
    {
        var normalized = NormalizeNumericText(rawValue);
        if (!decimal.TryParse(
                normalized,
                NumberStyles.Float | NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture,
                out var value) ||
            value < 0)
        {
            throw new StatStudentRetentionRateStatisticsImportException(
            [
                new("InvalidPercent", $"Invalid retention rate '{rawValue}'.", rowNumber, field.ToString()),
            ]);
        }

        var scaled = rawValue is not null && rawValue.Contains('%', StringComparison.Ordinal)
            ? value
            : value <= 1m
                ? value * 100m
                : value;

        return Math.Round(scaled, LegacyStoredRetentionPercentScale, MidpointRounding.AwayFromZero);
    }

    private static string NormalizeNumericText(string? rawValue)
        => rawValue?
               .Replace(",", string.Empty, StringComparison.Ordinal)
               .Replace("%", string.Empty, StringComparison.Ordinal)
               .Trim()
            ?? string.Empty;
}
