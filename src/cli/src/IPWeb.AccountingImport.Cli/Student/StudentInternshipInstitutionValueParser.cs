using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static partial class StudentInternshipInstitutionValueParser
{
    public static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new StudentInternshipInstitutionImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, StudentInternshipInstitutionField.Year.ToString()),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StudentInternshipInstitutionImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, StudentInternshipInstitutionField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeDepartmentId(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipInstitutionField.DepartmentId, "Department id is required.");

    public static string NormalizeDepartmentName(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipInstitutionField.DepartmentName, "Department name is required.");

    public static string NormalizeEducationSystemName(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipInstitutionField.EducationSystemName, "Education system name is required.");

    public static string NormalizeIndustry(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipInstitutionField.Industry, "Industry is required.");

    public static int ParseCount(string rawValue, int rowNumber, StudentInternshipInstitutionField field)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new StudentInternshipInstitutionImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static IReadOnlyList<StudentInternshipInstitutionEquityCount> ParseEquityCounts(
        StudentInternshipInstitutionRawRow raw,
        int rowNumber)
        =>
        [
            new("insurance", "i1", ParseCount(raw.LaborInsurance, rowNumber, StudentInternshipInstitutionField.LaborInsurance)),
            new("insurance", "i2", ParseCount(raw.InternshipInsurance, rowNumber, StudentInternshipInstitutionField.InternshipInsurance)),
            new("insurance", "i3", ParseCount(raw.BothInsurances, rowNumber, StudentInternshipInstitutionField.BothInsurances)),
            new("insurance", "i4", ParseCount(raw.NoInsurance, rowNumber, StudentInternshipInstitutionField.NoInsurance)),
            new("salary", "s1", ParseCount(raw.Salary, rowNumber, StudentInternshipInstitutionField.Salary)),
            new("salary", "s2", ParseCount(raw.Scholarship, rowNumber, StudentInternshipInstitutionField.Scholarship)),
            new("salary", "s3", ParseCount(raw.Allowance, rowNumber, StudentInternshipInstitutionField.Allowance)),
            new("salary", "s4", ParseCount(raw.None, rowNumber, StudentInternshipInstitutionField.None)),
        ];

    public static string CreateDeterministicId(
        string year,
        string universityId,
        string departmentId,
        string departmentName,
        string educationSystemName,
        string industry,
        int rowNumber)
    {
        var identifier = $"{year}-S21-{universityId}-{departmentId}-{StableToken(departmentName)}-{StableToken(educationSystemName)}-{StableToken(industry)}";
        if (identifier.Length <= 70)
        {
            return identifier;
        }

        throw new StudentInternshipInstitutionImportException(
        [
            new("IdentifierTooLong", $"Deterministic identifier exceeds 70 characters: '{identifier}'.", rowNumber, null),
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

        throw new StudentInternshipInstitutionImportException(
        [
            new("InvalidDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

    private static string NormalizeRequired(
        string rawValue,
        int rowNumber,
        StudentInternshipInstitutionField field,
        string message)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new StudentInternshipInstitutionImportException(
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
