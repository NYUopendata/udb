using System.Globalization;
using System.Text.RegularExpressions;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static partial class MoePartTimeStudentAssistantAvgSalaryValueParser
{
    public const string AwardAssistantType = "獎助生";
    public const string LaborAssistantType = "勞僱型學生兼任助理";

    public const string Below3000SalaryType = "3000";
    public const string Salary3001To6000Type = "6000";
    public const string Salary6001To9000Type = "9000";
    public const string Salary9001ToHalfBaseType = "9000-half";
    public const string SalaryHalfBaseToBaseType = "half-base";
    public const string SalaryBaseAndAboveType = "base";

    public static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new MoePartTimeStudentAssistantAvgSalaryImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, MoePartTimeStudentAssistantAvgSalaryField.Year.ToString()),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new MoePartTimeStudentAssistantAvgSalaryImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, MoePartTimeStudentAssistantAvgSalaryField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeWorkingMonth(string rawValue, int rowNumber)
    {
        var normalized = Regex.Replace(rawValue.Trim(), @"\s+", string.Empty);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new MoePartTimeStudentAssistantAvgSalaryImportException(
            [
                new("MissingWorkingMonth", "Working month is required.", rowNumber, MoePartTimeStudentAssistantAvgSalaryField.WorkingMonth.ToString()),
            ]);
        }

        var match = WorkingMonthPattern().Match(normalized);
        if (!match.Success ||
            !int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var month) ||
            month < 1 ||
            month > 12)
        {
            throw new MoePartTimeStudentAssistantAvgSalaryImportException(
            [
                new("InvalidWorkingMonth", $"Invalid working month '{rawValue}'.", rowNumber, MoePartTimeStudentAssistantAvgSalaryField.WorkingMonth.ToString()),
            ]);
        }

        return month == 12 ? "12個月內" : $"{month}個月";
    }

    public static int ParseCountOrZero(string rawValue, int rowNumber, MoePartTimeStudentAssistantAvgSalaryField field)
    {
        if (string.IsNullOrWhiteSpace(rawValue) ||
            string.Equals(rawValue.Trim(), "NULL", StringComparison.OrdinalIgnoreCase))
        {
            return 0;
        }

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

        throw new MoePartTimeStudentAssistantAvgSalaryImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static string InferDataSource(string filePath)
    {
        var normalized = Path.GetFullPath(filePath).Trim();
        if (normalized.Contains("高教", StringComparison.OrdinalIgnoreCase))
        {
            return "HEDB";
        }

        if (normalized.Contains("技職", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("技專", StringComparison.OrdinalIgnoreCase))
        {
            return "TVEDB";
        }

        throw new MoePartTimeStudentAssistantAvgSalaryImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

    [GeneratedRegex(@"^([0-9]{1,2})個月(?:內)?$", RegexOptions.CultureInvariant)]
    private static partial Regex WorkingMonthPattern();
}
