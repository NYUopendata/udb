using System.Text.RegularExpressions;
using IP.Report.Domain.Common;

namespace IP.Report.Domain.Shared;

public sealed class ReportYearType : Enumeration
{
    public static readonly ReportYearType AcademicYear = new(1, "SY");
    public static readonly ReportYearType FinancialYear = new(2, "FY");

    private ReportYearType(int id, string name)
        : base(id, name)
    {
    }

    public static ReportYearType Infer(string? establishmentType, string filePath, IReadOnlyList<string> headers)
    {
        if (!string.IsNullOrWhiteSpace(establishmentType))
        {
            if (establishmentType.Contains("私", StringComparison.Ordinal))
            {
                return AcademicYear;
            }

            if (establishmentType.Contains("公", StringComparison.Ordinal) ||
                establishmentType.Contains("國", StringComparison.Ordinal))
            {
                return FinancialYear;
            }
        }

        var fileName = Path.GetFileName(filePath);
        if (Regex.IsMatch(fileName, "私.*校|私立"))
        {
            return AcademicYear;
        }

        if (Regex.IsMatch(fileName, "公.*校|國立"))
        {
            return FinancialYear;
        }

        return headers.Any(header => header.Contains("私立", StringComparison.Ordinal))
            ? AcademicYear
            : FinancialYear;
    }
}
