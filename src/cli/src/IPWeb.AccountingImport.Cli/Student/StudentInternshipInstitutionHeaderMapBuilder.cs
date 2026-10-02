using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StudentInternshipInstitutionHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<StudentInternshipInstitutionField, string[]> Aliases =
        new Dictionary<StudentInternshipInstitutionField, string[]>
        {
            [StudentInternshipInstitutionField.Year] = ["學年度"],
            [StudentInternshipInstitutionField.UniversityId] = ["學校代碼"],
            [StudentInternshipInstitutionField.DepartmentId] = ["學系代碼", "系所代碼"],
            [StudentInternshipInstitutionField.DepartmentName] = ["學系名稱", "系所名稱"],
            [StudentInternshipInstitutionField.EducationSystemName] = ["學制名稱", "學制班別"],
            [StudentInternshipInstitutionField.Industry] = ["實習機構行業別"],
            [StudentInternshipInstitutionField.InstitutionCount] = ["實習機構數"],
            [StudentInternshipInstitutionField.LaborInsurance] = ["投保勞保", "僅勞保"],
            [StudentInternshipInstitutionField.InternshipInsurance] = ["投保校外實習保險", "僅校外實習保險"],
            [StudentInternshipInstitutionField.BothInsurances] = ["投保兩者皆有", "兩者皆有"],
            [StudentInternshipInstitutionField.NoInsurance] = ["投保兩者皆無", "兩者皆無"],
            [StudentInternshipInstitutionField.Salary] = ["待遇工資", "工資"],
            [StudentInternshipInstitutionField.Scholarship] = ["待遇獎學金", "獎學金"],
            [StudentInternshipInstitutionField.Allowance] = ["待遇津貼", "津貼"],
            [StudentInternshipInstitutionField.None] = ["待遇無", "無"],
        };

    private static readonly StudentInternshipInstitutionField[] RequiredFields =
    [
        StudentInternshipInstitutionField.Year,
        StudentInternshipInstitutionField.UniversityId,
        StudentInternshipInstitutionField.DepartmentId,
        StudentInternshipInstitutionField.DepartmentName,
        StudentInternshipInstitutionField.EducationSystemName,
        StudentInternshipInstitutionField.Industry,
        StudentInternshipInstitutionField.InstitutionCount,
        StudentInternshipInstitutionField.LaborInsurance,
        StudentInternshipInstitutionField.InternshipInsurance,
        StudentInternshipInstitutionField.BothInsurances,
        StudentInternshipInstitutionField.NoInsurance,
        StudentInternshipInstitutionField.Salary,
        StudentInternshipInstitutionField.Scholarship,
        StudentInternshipInstitutionField.Allowance,
        StudentInternshipInstitutionField.None,
    ];

    public static IReadOnlyList<string> LegacyHeaders =>
    [
        "學年度",
        "學校代碼",
        "學系代碼",
        "學系名稱",
        "學制名稱",
        "實習機構行業別",
        "實習機構數",
        "投保勞保",
        "投保校外實習保險",
        "投保兩者皆有",
        "投保兩者皆無",
        "待遇工資",
        "待遇獎學金",
        "待遇津貼",
        "待遇無",
    ];

    public static IReadOnlyDictionary<StudentInternshipInstitutionField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<StudentInternshipInstitutionField, int>();

        foreach (var (field, aliases) in Aliases)
        {
            var normalizedAliases = aliases.Select(HeaderMapBuilder.Normalize).ToArray();
            for (var index = 0; index < normalizedHeaders.Length; index++)
            {
                if (normalizedAliases.Contains(normalizedHeaders[index], StringComparer.OrdinalIgnoreCase))
                {
                    map[field] = index;
                    break;
                }
            }
        }

        var missing = RequiredFields
            .Where(field => !map.ContainsKey(field))
            .Select(field => new StudentInternshipInstitutionValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new StudentInternshipInstitutionImportException(missing);
        }

        return map;
    }

    public static bool ContainsAllRequiredHeaders(IReadOnlyList<string> headers)
    {
        try
        {
            _ = Build(headers);
            return true;
        }
        catch (StudentInternshipInstitutionImportException)
        {
            return false;
        }
    }
}
