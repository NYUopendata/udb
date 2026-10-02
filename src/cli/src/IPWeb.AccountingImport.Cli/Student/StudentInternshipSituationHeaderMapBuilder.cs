using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StudentInternshipSituationHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<StudentInternshipSituationField, string[]> Aliases =
        new Dictionary<StudentInternshipSituationField, string[]>
        {
            [StudentInternshipSituationField.Year] = ["學年度"],
            [StudentInternshipSituationField.UniversityId] = ["學校代碼"],
            [StudentInternshipSituationField.DepartmentId] = ["學系代碼", "系所代碼"],
            [StudentInternshipSituationField.DepartmentName] = ["學系名稱", "系所名稱"],
            [StudentInternshipSituationField.EducationSystemName] = ["學制名稱", "學制班別"],
            [StudentInternshipSituationField.WinterMaleCount] = ["寒假實習人次男"],
            [StudentInternshipSituationField.WinterFemaleCount] = ["寒假實習人次女"],
            [StudentInternshipSituationField.WinterTotalHours] = ["寒假實習總時數"],
            [StudentInternshipSituationField.SummerMaleCount] = ["暑假實習人次男", "暑期實習人次男"],
            [StudentInternshipSituationField.SummerFemaleCount] = ["暑假實習人次女", "暑期實習人次女"],
            [StudentInternshipSituationField.SummerTotalHours] = ["暑假實習總時數", "暑期實習總時數"],
            [StudentInternshipSituationField.SemesterMaleCount] = ["全學期/單一學期實習人次男"],
            [StudentInternshipSituationField.SemesterFemaleCount] = ["全學期/單一學期實習人次女"],
            [StudentInternshipSituationField.SemesterTotalHours] = ["全學期/單一學期實習總時數"],
            [StudentInternshipSituationField.InSemesterMaleCount] = ["學期期間實習人次男"],
            [StudentInternshipSituationField.InSemesterFemaleCount] = ["學期期間實習人次女"],
            [StudentInternshipSituationField.InSemesterTotalHours] = ["學期期間實習總時數"],
            [StudentInternshipSituationField.YearMaleCount] = ["全學年實習人次男", "全學年實習人數男"],
            [StudentInternshipSituationField.YearFemaleCount] = ["全學年實習人次女", "全學年實習人數女"],
            [StudentInternshipSituationField.YearTotalHours] = ["全學年實習總時數"],
        };

    private static readonly StudentInternshipSituationField[] RequiredFields =
    [
        StudentInternshipSituationField.Year,
        StudentInternshipSituationField.UniversityId,
        StudentInternshipSituationField.DepartmentId,
        StudentInternshipSituationField.DepartmentName,
        StudentInternshipSituationField.EducationSystemName,
        StudentInternshipSituationField.WinterMaleCount,
        StudentInternshipSituationField.WinterFemaleCount,
        StudentInternshipSituationField.WinterTotalHours,
        StudentInternshipSituationField.SummerMaleCount,
        StudentInternshipSituationField.SummerFemaleCount,
        StudentInternshipSituationField.SummerTotalHours,
        StudentInternshipSituationField.SemesterMaleCount,
        StudentInternshipSituationField.SemesterFemaleCount,
        StudentInternshipSituationField.SemesterTotalHours,
        StudentInternshipSituationField.InSemesterMaleCount,
        StudentInternshipSituationField.InSemesterFemaleCount,
        StudentInternshipSituationField.InSemesterTotalHours,
        StudentInternshipSituationField.YearMaleCount,
        StudentInternshipSituationField.YearFemaleCount,
        StudentInternshipSituationField.YearTotalHours,
    ];

    public static IReadOnlyList<string> LegacyHeaders =>
    [
        "學年度",
        "學校代碼",
        "學系代碼",
        "學系名稱",
        "學制名稱",
        "寒假實習人次男",
        "寒假實習人次女",
        "寒假實習總時數",
        "暑假實習人次男",
        "暑假實習人次女",
        "暑假實習總時數",
        "全學期/單一學期實習人次男",
        "全學期/單一學期實習人次女",
        "全學期/單一學期實習總時數",
        "學期期間實習人次男",
        "學期期間實習人次女",
        "學期期間實習總時數",
        "全學年實習人次男",
        "全學年實習人次女",
        "全學年實習總時數",
    ];

    public static IReadOnlyDictionary<StudentInternshipSituationField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<StudentInternshipSituationField, int>();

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
            .Select(field => new StudentInternshipSituationValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new StudentInternshipSituationImportException(missing);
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
        catch (StudentInternshipSituationImportException)
        {
            return false;
        }
    }
}

