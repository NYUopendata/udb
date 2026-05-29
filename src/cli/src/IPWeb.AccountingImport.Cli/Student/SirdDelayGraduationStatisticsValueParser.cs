using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdDelayGraduationStatisticsValueParser
{
    public const string MaleGender = "Male";
    public const string FemaleGender = "Female";

    public static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, SirdDelayGraduationStatisticsField.Year.ToString()),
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
            _ => throw new SirdDelayGraduationStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, SirdDelayGraduationStatisticsField.Semester.ToString()),
            ]),
        };
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdDelayGraduationStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, SirdDelayGraduationStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        SirdDelayGraduationStatisticsField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new SirdDelayGraduationStatisticsImportException(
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

        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {SirdDelayGraduationStatisticsField.DepartmentId}.", rowNumber, SirdDelayGraduationStatisticsField.DepartmentId.ToString()),
        ]);
    }

    public static string NormalizeCollegeName(string rawValue)
        => rawValue.Trim();

    public static string ParseGender(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdDelayGraduationStatisticsImportException(
            [
                new("MissingCellValue", $"Missing required value for {SirdDelayGraduationStatisticsField.Gender}.", rowNumber, SirdDelayGraduationStatisticsField.Gender.ToString()),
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

    public static string ParseStatus(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdDelayGraduationStatisticsImportException(
            [
                new("MissingCellValue", $"Missing required value for {SirdDelayGraduationStatisticsField.Status}.", rowNumber, SirdDelayGraduationStatisticsField.Status.ToString()),
            ]);
        }

        if (string.Equals(normalized, "原住民族學生", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "Y", StringComparison.OrdinalIgnoreCase))
        {
            return "Y";
        }

        if (string.Equals(normalized, "非原住民族學生", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "N", StringComparison.OrdinalIgnoreCase))
        {
            return "N";
        }

        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("InvalidStatus", $"Invalid status '{rawValue}'.", rowNumber, SirdDelayGraduationStatisticsField.Status.ToString()),
        ]);
    }

    public static int ParseDelayTime(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdDelayGraduationStatisticsImportException(
            [
                new("MissingCellValue", $"Missing required value for {SirdDelayGraduationStatisticsField.DelayTime}.", rowNumber, SirdDelayGraduationStatisticsField.DelayTime.ToString()),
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

        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("InvalidDelayTime", $"Invalid delay time '{rawValue}'.", rowNumber, SirdDelayGraduationStatisticsField.DelayTime.ToString()),
        ]);
    }

    public static int ParseFactorCount(string rawValue, int rowNumber, SirdDelayGraduationStatisticsField field)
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

        throw new SirdDelayGraduationStatisticsImportException(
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

        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }
}
