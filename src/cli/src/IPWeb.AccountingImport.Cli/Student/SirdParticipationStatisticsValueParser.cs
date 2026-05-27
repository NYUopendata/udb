using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdParticipationStatisticsValueParser
{
    public const string CompetitionItem = "Competition";
    public const string ThesisItem = "Thesis";
    public const string InternationalConferenceItem = "InternationalConference";
    public const string DefaultArea = "-";
    public const string DefaultArticles = "-";
    public const string ThesisArticles = "ARTICLES";
    public const string ThesisPublishing = "PUBLISHING";
    public const string DefaultDepartmentPlaceholder = "-";

    public static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new SirdParticipationStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, SirdParticipationStatisticsField.Year.ToString()),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdParticipationStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, SirdParticipationStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeEducationSystemName(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new SirdParticipationStatisticsImportException(
        [
            new("MissingEducationSystemName", "Education system name is required.", rowNumber, SirdParticipationStatisticsField.EducationSystemName.ToString()),
        ]);
    }

    public static string NormalizeInSchoolStatus(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdParticipationStatisticsImportException(
            [
                new("MissingInSchoolStatus", "In-school status is required.", rowNumber, SirdParticipationStatisticsField.InSchool.ToString()),
            ]);
        }

        return normalized switch
        {
            "在學學生" => "INSTUDY",
            "當學年度畢業生" => "GRADUATE",
            _ when string.Equals(normalized, "INSTUDY", StringComparison.OrdinalIgnoreCase) => "INSTUDY",
            _ when string.Equals(normalized, "GRADUATE", StringComparison.OrdinalIgnoreCase) => "GRADUATE",
            _ => normalized,
        };
    }

    public static int ParseCount(string rawValue, int rowNumber, SirdParticipationStatisticsField field)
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

        throw new SirdParticipationStatisticsImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static string NormalizeDepartmentId(string rawValue)
        => string.IsNullOrWhiteSpace(rawValue) ? DefaultDepartmentPlaceholder : rawValue.Trim();

    public static string NormalizeDepartmentName(string rawValue)
        => string.IsNullOrWhiteSpace(rawValue) ? DefaultDepartmentPlaceholder : rawValue.Trim();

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

        if (normalized.Contains("統計處", StringComparison.OrdinalIgnoreCase))
        {
            return "STAT";
        }

        throw new SirdParticipationStatisticsImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }
}
