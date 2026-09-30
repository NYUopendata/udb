using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StatStudentStatisticsValueParser
{
    public const string DefaultDataSource = "STAT";
    public const string DefaultStudentStatus = "Normal";
    public const string GraduateStudentStatus = "Graduate";
    public const string MinorGraduateStudentStatus = "MinorGraduate";
    public const string DoubleMajorGraduateStudentStatus = "DoubleMajorGraduate";
    public const string DefaultNormalSemester = "1";
    public const string DefaultGraduateSemester = "2";
    public const string DefaultCountyId = "-";
    public const int LegacyStoredGrade = 0;

    public static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new StatStudentStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, StatStudentStatisticsField.Year.ToString()),
        ]);
    }

    public static string ParseSemester(string? rawValue, int rowNumber, StatStudentStatisticsSliceMode sliceMode)
    {
        var normalized = rawValue?.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return sliceMode == StatStudentStatisticsSliceMode.Graduate
                ? DefaultGraduateSemester
                : DefaultNormalSemester;
        }

        return normalized switch
        {
            "上" => "1",
            "下" => "2",
            "1" => "1",
            "2" => "2",
            _ => throw new StatStudentStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, StatStudentStatisticsField.Semester.ToString()),
            ]),
        };
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatStudentStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, StatStudentStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeRequiredText(string rawValue, int rowNumber, StatStudentStatisticsField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new StatStudentStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
        ]);
    }

    public static int ParseCount(string rawValue, int rowNumber, StatStudentStatisticsField field)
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

        throw new StatStudentStatisticsImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static void EnsureTotalMatches(int? total, int male, int female, int rowNumber, StatStudentStatisticsField field)
    {
        if (total is null || total.Value == male + female)
        {
            return;
        }

        throw new StatStudentStatisticsImportException(
        [
            new("TotalMismatch", $"Total {total.Value} does not equal male + female {male + female}.", rowNumber, field.ToString()),
        ]);
    }
}
