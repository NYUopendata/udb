using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StatForeignStudentStatisticsValueParser
{
    public const string DefaultDataSource = "STAT";
    public const string DefaultSemester = "1";
    public const string DefaultAreaName = "-";
    public const string DefaultNation = "-";
    public const string DefaultAdmission = "-";
    public const string DefaultGrade = "-";

    public static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new StatForeignStudentStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, StatForeignStudentStatisticsField.Year.ToString()),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatForeignStudentStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, StatForeignStudentStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        StatForeignStudentStatisticsField field,
        int? maxLength = null)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatForeignStudentStatisticsImportException(
            [
                new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
            ]);
        }

        if (maxLength is not null && normalized.Length > maxLength.Value)
        {
            throw new StatForeignStudentStatisticsImportException(
            [
                new("FieldTooLong", $"Value '{normalized}' exceeds max length {maxLength.Value}.", rowNumber, field.ToString()),
            ]);
        }

        return normalized;
    }

    public static string NormalizeOptionalText(
        string? rawValue,
        int rowNumber,
        StatForeignStudentStatisticsField field,
        string defaultValue,
        int? maxLength = null)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return defaultValue;
        }

        return NormalizeRequiredText(rawValue, rowNumber, field, maxLength);
    }

    public static int ParseCount(string? rawValue, int rowNumber, StatForeignStudentStatisticsField field)
    {
        var normalized = NormalizeNumericText(rawValue);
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

        throw new StatForeignStudentStatisticsImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static int? ParseOptionalCount(string? rawValue, int rowNumber, StatForeignStudentStatisticsField field)
        => IsMissingValue(rawValue)
            ? null
            : ParseCount(rawValue, rowNumber, field);

    public static decimal ParseOptionalPercent(string? rawValue, int rowNumber, StatForeignStudentStatisticsField field)
    {
        if (IsMissingValue(rawValue))
        {
            return 0m;
        }

        var normalized = NormalizeNumericText(rawValue);
        if (decimal.TryParse(
                normalized,
                NumberStyles.Float | NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture,
                out var value) &&
            value >= 0)
        {
            return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
        }

        throw new StatForeignStudentStatisticsImportException(
        [
            new("InvalidPercent", $"Invalid percent '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static string ParseNation(string? rawValue, int rowNumber)
        => NormalizeOptionalText(rawValue, rowNumber, StatForeignStudentStatisticsField.Nation, DefaultNation, maxLength: 12);

    public static string ParseGrade(string? rawValue, int rowNumber, string defaultValue = DefaultGrade)
        => NormalizeOptionalText(rawValue, rowNumber, StatForeignStudentStatisticsField.Grade, defaultValue, maxLength: 3);

    public static void EnsureTotalMatches(int? total, int male, int female, int rowNumber, StatForeignStudentStatisticsField field)
    {
        if (total is null || total.Value == male + female)
        {
            return;
        }

        throw new StatForeignStudentStatisticsImportException(
        [
            new("TotalMismatch", $"Total {total.Value} does not equal male + female {male + female}.", rowNumber, field.ToString()),
        ]);
    }

    public static string DataTypeFor(StatForeignStudentStatisticsSheetKind sheetKind)
        => sheetKind == StatForeignStudentStatisticsSheetKind.CurrentStudents ? "PERCENTAGE" : "NATION";

    private static string NormalizeNumericText(string? rawValue)
        => rawValue?
               .Replace(",", string.Empty, StringComparison.Ordinal)
               .Replace("%", string.Empty, StringComparison.Ordinal)
               .Trim()
           ?? string.Empty;

    private static bool IsMissingValue(string? rawValue)
        => string.IsNullOrWhiteSpace(rawValue) ||
           string.Equals(rawValue.Trim(), "-", StringComparison.Ordinal) ||
           string.Equals(rawValue.Trim(), "--", StringComparison.Ordinal);
}
