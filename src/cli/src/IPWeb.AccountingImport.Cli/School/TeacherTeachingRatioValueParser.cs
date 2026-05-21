using System.Globalization;
using System.Text.RegularExpressions;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.School;

public static partial class TeacherTeachingRatioValueParser
{
    public static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (normalized.Contains('-', StringComparison.Ordinal))
        {
            normalized = normalized.Split('-', 2)[0].Trim();
        }

        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new SchoolImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, TeacherTeachingRatioField.Year.ToString()),
        ]);
    }

    public static string ParseSemester(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (normalized.Contains('-', StringComparison.Ordinal))
        {
            normalized = normalized.Split('-', 2)[1].Trim();
        }

        return normalized switch
        {
            "上" => "1",
            "下" => "2",
            "1" => "1",
            "2" => "2",
            _ => throw new SchoolImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, TeacherTeachingRatioField.Semester.ToString()),
            ]),
        };
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SchoolImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, TeacherTeachingRatioField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static int ParseAllocation(string rawValue, int rowNumber, TeacherTeachingRatioField field)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new SchoolImportException(
        [
            new("InvalidAllocation", $"Invalid allocation '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static decimal ParseRatio(string rawValue, int rowNumber, TeacherTeachingRatioField field)
    {
        var normalized = rawValue.Replace("%", string.Empty, StringComparison.Ordinal).Trim();
        if (decimal.TryParse(normalized, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var value))
        {
            return Math.Round(value * 100m, 2, MidpointRounding.AwayFromZero);
        }

        throw new SchoolImportException(
        [
            new("InvalidRatio", $"Invalid ratio '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static string InferDataSource(string filePath)
    {
        var value = filePath;
        string? id = null;
        if (EducationMinistryPattern().IsMatch(value))
        {
            id = "MOE";
        }

        if (HigherEducationPattern().IsMatch(value))
        {
            id = "HEDB";
        }

        if (TechnicalCollegePattern().IsMatch(value))
        {
            id = "TVEDB";
        }

        if (StatisticsDepartmentPattern().IsMatch(value))
        {
            id = "STAT";
        }

        if (AccountingDepartmentPattern().IsMatch(value))
        {
            id = "ACCOUNTING";
        }

        return string.IsNullOrWhiteSpace(id) ? "MOE" : id;
    }

    [GeneratedRegex("教.*育.*部")]
    private static partial Regex EducationMinistryPattern();

    [GeneratedRegex("高.*教")]
    private static partial Regex HigherEducationPattern();

    [GeneratedRegex("技.*專")]
    private static partial Regex TechnicalCollegePattern();

    [GeneratedRegex("統.*計.*處")]
    private static partial Regex StatisticsDepartmentPattern();

    [GeneratedRegex("會.*計.*處")]
    private static partial Regex AccountingDepartmentPattern();
}
