using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdStudySituationStatisticsValueParser
{
    public const string MaleGender = "Male";
    public const string FemaleGender = "Female";
    public const string InterscholasticStudyKind = "Interscholastic";
    public const string MinorStudyKind = "Minor";
    public const string DoubleMajorStudyKind = "DoubleMajor";
    public const string CouresStudyKind = "Coures";

    public static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new SirdStudySituationStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, SirdStudySituationStatisticsField.Year.ToString()),
        ]);
    }

    public static int ParseSemester(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        return normalized switch
        {
            "上" => 1,
            "下" => 2,
            "1" => 1,
            "2" => 2,
            _ => throw new SirdStudySituationStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, SirdStudySituationStatisticsField.Semester.ToString()),
            ]),
        };
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdStudySituationStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, SirdStudySituationStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        SirdStudySituationStatisticsField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new SirdStudySituationStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
        ]);
    }

    public static string NormalizeDepartmentId(string rawValue, string departmentName, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        if (!string.IsNullOrWhiteSpace(departmentName))
        {
            return "N/A";
        }

        throw new SirdStudySituationStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {SirdStudySituationStatisticsField.DepartmentId}.", rowNumber, SirdStudySituationStatisticsField.DepartmentId.ToString()),
        ]);
    }

    public static string ParseGender(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdStudySituationStatisticsImportException(
            [
            new("MissingCellValue", $"Missing required value for {SirdStudySituationStatisticsField.Gender}.", rowNumber, SirdStudySituationStatisticsField.Gender.ToString()),
            ]);
        }

        if (string.Equals(normalized, "男", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "M", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, MaleGender, StringComparison.OrdinalIgnoreCase))
        {
            return MaleGender;
        }

        if (string.Equals(normalized, "女", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "F", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, FemaleGender, StringComparison.OrdinalIgnoreCase))
        {
            return FemaleGender;
        }

        return normalized;
    }

    public static int ParseCount(string rawValue, int rowNumber, SirdStudySituationStatisticsField field)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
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

        throw new SirdStudySituationStatisticsImportException(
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

        throw new SirdStudySituationStatisticsImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }
}
