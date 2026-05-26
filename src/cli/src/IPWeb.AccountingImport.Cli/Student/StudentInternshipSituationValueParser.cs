using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static partial class StudentInternshipSituationValueParser
{
    public static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new StudentInternshipSituationImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, StudentInternshipSituationField.Year.ToString()),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StudentInternshipSituationImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, StudentInternshipSituationField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeDepartmentId(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipSituationField.DepartmentId, "Department id is required.");

    public static string NormalizeDepartmentName(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipSituationField.DepartmentName, "Department name is required.");

    public static string NormalizeEducationSystemName(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipSituationField.EducationSystemName, "Education system name is required.");

    public static int ParseCount(string rawValue, int rowNumber, StudentInternshipSituationField field)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new StudentInternshipSituationImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static decimal ParseTotalHour(string rawValue, int rowNumber, StudentInternshipSituationField field)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }

        throw new StudentInternshipSituationImportException(
        [
            new("InvalidTotalHour", $"Invalid total hour '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static IReadOnlyList<StudentInternshipSituationPeriodStatCount> ParsePeriodStats(
        StudentInternshipSituationRawRow raw,
        int rowNumber)
        =>
        [
            new("winter", "Male", ParseCount(raw.WinterMaleCount, rowNumber, StudentInternshipSituationField.WinterMaleCount)),
            new("winter", "Female", ParseCount(raw.WinterFemaleCount, rowNumber, StudentInternshipSituationField.WinterFemaleCount)),
            new("summer", "Male", ParseCount(raw.SummerMaleCount, rowNumber, StudentInternshipSituationField.SummerMaleCount)),
            new("summer", "Female", ParseCount(raw.SummerFemaleCount, rowNumber, StudentInternshipSituationField.SummerFemaleCount)),
            new("semester", "Male", ParseCount(raw.SemesterMaleCount, rowNumber, StudentInternshipSituationField.SemesterMaleCount)),
            new("semester", "Female", ParseCount(raw.SemesterFemaleCount, rowNumber, StudentInternshipSituationField.SemesterFemaleCount)),
            new("in_semester", "Male", ParseCount(raw.InSemesterMaleCount, rowNumber, StudentInternshipSituationField.InSemesterMaleCount)),
            new("in_semester", "Female", ParseCount(raw.InSemesterFemaleCount, rowNumber, StudentInternshipSituationField.InSemesterFemaleCount)),
            new("year", "Male", ParseCount(raw.YearMaleCount, rowNumber, StudentInternshipSituationField.YearMaleCount)),
            new("year", "Female", ParseCount(raw.YearFemaleCount, rowNumber, StudentInternshipSituationField.YearFemaleCount)),
        ];

    public static IReadOnlyList<StudentInternshipSituationPeriodHour> ParsePeriodHours(
        StudentInternshipSituationRawRow raw,
        int rowNumber)
        =>
        [
            new("winter", ParseTotalHour(raw.WinterTotalHours, rowNumber, StudentInternshipSituationField.WinterTotalHours)),
            new("summer", ParseTotalHour(raw.SummerTotalHours, rowNumber, StudentInternshipSituationField.SummerTotalHours)),
            new("semester", ParseTotalHour(raw.SemesterTotalHours, rowNumber, StudentInternshipSituationField.SemesterTotalHours)),
            new("in_semester", ParseTotalHour(raw.InSemesterTotalHours, rowNumber, StudentInternshipSituationField.InSemesterTotalHours)),
            new("year", ParseTotalHour(raw.YearTotalHours, rowNumber, StudentInternshipSituationField.YearTotalHours)),
        ];

    public static string CreateDeterministicId(
        string year,
        string universityId,
        string departmentId,
        string departmentName,
        string educationSystemName,
        int rowNumber)
    {
        var identifier = $"{year}-S20-{universityId}-{departmentId}-{StableToken(departmentName)}-{StableToken(educationSystemName)}";
        if (identifier.Length <= 50)
        {
            return identifier;
        }

        throw new StudentInternshipSituationImportException(
        [
            new("IdentifierTooLong", $"Deterministic identifier exceeds 50 characters: '{identifier}'.", rowNumber, null),
        ]);
    }

    public static string InferDataSource(string filePath)
    {
        var value = filePath;
        if (HigherEducationPattern().IsMatch(value))
        {
            return "HEDB";
        }

        if (TechnicalCollegePattern().IsMatch(value))
        {
            return "TVEDB";
        }

        if (EducationMinistryPattern().IsMatch(value))
        {
            return "MOE";
        }

        if (StatisticsDepartmentPattern().IsMatch(value))
        {
            return "STAT";
        }

        if (AccountingDepartmentPattern().IsMatch(value))
        {
            return "ACCOUNTING";
        }

        throw new StudentInternshipSituationImportException(
        [
            new("InvalidDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

    private static string NormalizeRequired(
        string rawValue,
        int rowNumber,
        StudentInternshipSituationField field,
        string message)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new StudentInternshipSituationImportException(
        [
            new("MissingCellValue", message, rowNumber, field.ToString()),
        ]);
    }

    private static string StableToken(string rawValue)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawValue.Trim()));
        return Convert.ToHexString(bytes)[..12];
    }

    [GeneratedRegex("教.*育.*部")]
    private static partial Regex EducationMinistryPattern();

    [GeneratedRegex("高.*教")]
    private static partial Regex HigherEducationPattern();

    [GeneratedRegex("技.*專|技.*職")]
    private static partial Regex TechnicalCollegePattern();

    [GeneratedRegex("統.*計.*處")]
    private static partial Regex StatisticsDepartmentPattern();

    [GeneratedRegex("會.*計.*處")]
    private static partial Regex AccountingDepartmentPattern();
}

