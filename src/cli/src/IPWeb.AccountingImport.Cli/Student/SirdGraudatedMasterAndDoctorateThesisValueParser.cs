using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdGraudatedMasterAndDoctorateThesisValueParser
{
    public static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new SirdGraudatedMasterAndDoctorateThesisImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, SirdGraudatedMasterAndDoctorateThesisField.Year.ToString()),
        ]);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdGraudatedMasterAndDoctorateThesisImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, SirdGraudatedMasterAndDoctorateThesisField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        SirdGraudatedMasterAndDoctorateThesisField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new SirdGraudatedMasterAndDoctorateThesisImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
        ]);
    }

    public static string NormalizeGroupingOrDash(string rawValue)
        => string.IsNullOrWhiteSpace(rawValue)
            ? "-"
            : rawValue.Trim();

    public static decimal ParseMetricOrZero(
        string rawValue,
        int rowNumber,
        SirdGraudatedMasterAndDoctorateThesisField field,
        bool percentage)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return 0m;
        }

        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        var containsPercent = normalized.Contains('%', StringComparison.Ordinal);
        if (containsPercent)
        {
            normalized = normalized.Replace("%", string.Empty, StringComparison.Ordinal);
        }

        if (decimal.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) &&
            value >= 0m)
        {
            if (percentage && !containsPercent)
            {
                value *= 100m;
            }

            return Math.Round(value, 3, MidpointRounding.AwayFromZero);
        }

        throw new SirdGraudatedMasterAndDoctorateThesisImportException(
        [
            new("InvalidMetricValue", $"Invalid metric value '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisDetailValue> BuildDetails(
        SirdGraudatedMasterAndDoctorateThesisRawRow raw,
        int rowNumber)
        =>
        [
            new("GraudatedCount", "A", ParseMetricOrZero(raw.GraudatedCount, rowNumber, SirdGraudatedMasterAndDoctorateThesisField.GraudatedCount, percentage: false)),
            new("AcademicResearchEthicsEducation", "A1", ParseMetricOrZero(raw.AcademicResearchEthicsEducationA1, rowNumber, SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA1, percentage: false)),
            new("AcademicResearchEthicsEducation", "A2", ParseMetricOrZero(raw.AcademicResearchEthicsEducationA2, rowNumber, SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA2, percentage: false)),
            new("AcademicResearchEthicsEducation", "A3", ParseMetricOrZero(raw.AcademicResearchEthicsEducationA3, rowNumber, SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA3, percentage: false)),
            new("AcademicResearchEthicsEducation", "B", ParseMetricOrZero(raw.AcademicResearchEthicsEducationB, rowNumber, SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationB, percentage: true)),
            new("Thesis", "C1", ParseMetricOrZero(raw.ThesisC1, rowNumber, SirdGraudatedMasterAndDoctorateThesisField.ThesisC1, percentage: false)),
            new("Thesis", "C2", ParseMetricOrZero(raw.ThesisC2, rowNumber, SirdGraudatedMasterAndDoctorateThesisField.ThesisC2, percentage: false)),
            new("Thesis", "C3", ParseMetricOrZero(raw.ThesisC3, rowNumber, SirdGraudatedMasterAndDoctorateThesisField.ThesisC3, percentage: false)),
            new("Thesis", "D", ParseMetricOrZero(raw.ThesisD, rowNumber, SirdGraudatedMasterAndDoctorateThesisField.ThesisD, percentage: true)),
            new("ExaminationCommittee", "E", ParseMetricOrZero(raw.ExaminationCommitteeE, rowNumber, SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeE, percentage: false)),
            new("ExaminationCommittee", "F", ParseMetricOrZero(raw.ExaminationCommitteeF, rowNumber, SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeF, percentage: false)),
            new("ExaminationCommittee", "G", ParseMetricOrZero(raw.ExaminationCommitteeG, rowNumber, SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeG, percentage: false)),
            new("ExaminationCommittee", "H", ParseMetricOrZero(raw.ExaminationCommitteeH, rowNumber, SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeH, percentage: true)),
        ];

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

        throw new SirdGraudatedMasterAndDoctorateThesisImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }
}
