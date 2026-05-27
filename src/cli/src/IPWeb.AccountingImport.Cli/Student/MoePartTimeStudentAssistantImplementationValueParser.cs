using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class MoePartTimeStudentAssistantImplementationValueParser
{
    public const string WorkStudyCategory = "工讀助學金";
    public const string LivingCategory = "生活助學金";
    public const string PureAssistanceType = "純助學型";
    public const string LaborEmploymentType = "勞僱型";
    public const string ServiceObligationType = "附服務負擔型";

    public static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, MoePartTimeStudentAssistantImplementationField.Year.ToString()),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new MoePartTimeStudentAssistantImplementationImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, MoePartTimeStudentAssistantImplementationField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static int ParseCountOrZero(string rawValue, int rowNumber, MoePartTimeStudentAssistantImplementationField field)
    {
        if (ShouldTreatAsZero(rawValue))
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

        throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static decimal ParseAmountOrZero(string rawValue, int rowNumber, MoePartTimeStudentAssistantImplementationField field)
    {
        if (ShouldTreatAsZero(rawValue))
        {
            return 0m;
        }

        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value >= 0m)
        {
            return Math.Round(value, 0, MidpointRounding.AwayFromZero);
        }

        throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("InvalidAmount", $"Invalid amount '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static decimal ParseHourOrZero(string rawValue, int rowNumber, MoePartTimeStudentAssistantImplementationField field)
    {
        if (ShouldTreatAsZero(rawValue))
        {
            return 0m;
        }

        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value >= 0m)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }

        throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("InvalidHour", $"Invalid hour '{rawValue}'.", rowNumber, field.ToString()),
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

        throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

    private static bool ShouldTreatAsZero(string rawValue)
        => string.IsNullOrWhiteSpace(rawValue) ||
           string.Equals(rawValue.Trim(), "NULL", StringComparison.OrdinalIgnoreCase);
}
