using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdJointDualDegreeStudentsStatisticsValueParser
{
    public const string MaleGender = "Male";
    public const string FemaleGender = "Female";

    private static readonly IReadOnlyDictionary<string, string> DegreeCodes =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["學士"] = "1",
            ["碩士"] = "2",
            ["博士"] = "3",
            ["學士及碩士"] = "4",
            ["碩士及博士"] = "5",
            ["學士及碩士及博士"] = "6",
            ["副學士"] = "7",
            ["副學士及學士"] = "8",
        };

    public static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, SirdJointDualDegreeStudentsStatisticsField.Year.ToString()),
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
            _ => throw new SirdJointDualDegreeStudentsStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, SirdJointDualDegreeStudentsStatisticsField.Semester.ToString()),
            ]),
        };
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdJointDualDegreeStudentsStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, SirdJointDualDegreeStudentsStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        SirdJointDualDegreeStudentsStatisticsField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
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

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {SirdJointDualDegreeStudentsStatisticsField.DepartmentId}.", rowNumber, SirdJointDualDegreeStudentsStatisticsField.DepartmentId.ToString()),
        ]);
    }

    public static string NormalizeCooperationName(string rawValue)
    {
        var normalized = rawValue.Trim();
        return string.IsNullOrWhiteSpace(normalized) ? "無" : normalized;
    }

    public static string NormalizeCooperationEnglishName(string rawValue)
    {
        var normalized = rawValue.Trim();
        return string.IsNullOrWhiteSpace(normalized) ? "N/A" : normalized;
    }

    public static string ParseDegree(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdJointDualDegreeStudentsStatisticsImportException(
            [
                new("MissingDegree", "Degree is required.", rowNumber, SirdJointDualDegreeStudentsStatisticsField.Degree.ToString()),
            ]);
        }

        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var code) &&
            code is >= 1 and <= 8)
        {
            return code.ToString(CultureInfo.InvariantCulture);
        }

        if (DegreeCodes.TryGetValue(normalized, out var mapped))
        {
            return mapped;
        }

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
        [
            new("InvalidDegree", $"Invalid degree '{rawValue}'.", rowNumber, SirdJointDualDegreeStudentsStatisticsField.Degree.ToString()),
        ]);
    }

    public static int ParseCount(string rawValue, int rowNumber, SirdJointDualDegreeStudentsStatisticsField field)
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

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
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

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }
}
