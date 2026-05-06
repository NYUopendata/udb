using System.Text.RegularExpressions;
using IP.Report.Domain.Common;

namespace IP.Report.Domain.Shared;

public sealed class ReportYearType : Enumeration
{
    public static readonly ReportYearType NotAvailable = new(0, "N/A");
    public static readonly ReportYearType AcademicYear = new(1, "SY");
    public static readonly ReportYearType FinancialYear = new(2, "FY");

    private ReportYearType(int id, string name)
        : base(id, name)
    {
    }

    public static ReportYearType Infer(string? establishmentType, string filePath, IReadOnlyList<string> headers)
    {
        var fileName = Path.GetFileName(filePath);
        if (Regex.IsMatch(fileName, "私.*校"))
        {
            return AcademicYear;
        }

        if (Regex.IsMatch(fileName, "公.*校"))
        {
            return FinancialYear;
        }

        return NotAvailable;
    }
}
