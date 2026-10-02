using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdStudySituationStatisticsHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<SirdStudySituationStatisticsField, string[]> Aliases =
        new Dictionary<SirdStudySituationStatisticsField, string[]>
        {
            [SirdStudySituationStatisticsField.Year] = ["學年度", "年度"],
            [SirdStudySituationStatisticsField.Semester] = ["學期"],
            [SirdStudySituationStatisticsField.UniversityId] = ["學校代碼", "學校代碼(統計處)", "學校代號"],
            [SirdStudySituationStatisticsField.DepartmentId] = ["單位代碼", "單位代碼(統計處)", "單位代碼(統計處代碼)", "科系代碼"],
            [SirdStudySituationStatisticsField.DepartmentName] = ["單位名稱", "學系名稱", "科系名稱"],
            [SirdStudySituationStatisticsField.EducationSystemCode] = ["學制代碼"],
            [SirdStudySituationStatisticsField.EducationSystemName] = ["學制名稱", "學制班別", "學制班別(日間)"],
            [SirdStudySituationStatisticsField.Gender] = ["性別"],
            [SirdStudySituationStatisticsField.InterscholasticCount] = ["校際選課人次"],
            [SirdStudySituationStatisticsField.MinorCount] = ["輔系人次"],
            [SirdStudySituationStatisticsField.DoubleMajorCount] = ["雙主修人次"],
            [SirdStudySituationStatisticsField.CourseCount] = ["學分學程人次", "學分學程人次(含教育學程及一般學程)"],
            [SirdStudySituationStatisticsField.UnitCategory] = ["單位類別"],
        };

    private static readonly SirdStudySituationStatisticsField[] RequiredFields =
    [
        SirdStudySituationStatisticsField.Year,
        SirdStudySituationStatisticsField.Semester,
        SirdStudySituationStatisticsField.UniversityId,
        SirdStudySituationStatisticsField.DepartmentId,
        SirdStudySituationStatisticsField.DepartmentName,
        SirdStudySituationStatisticsField.EducationSystemName,
        SirdStudySituationStatisticsField.Gender,
        SirdStudySituationStatisticsField.InterscholasticCount,
        SirdStudySituationStatisticsField.MinorCount,
        SirdStudySituationStatisticsField.DoubleMajorCount,
        SirdStudySituationStatisticsField.CourseCount,
    ];

    public static IReadOnlyDictionary<SirdStudySituationStatisticsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<SirdStudySituationStatisticsField, int>();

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
            .Select(field => new SirdStudySituationStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new SirdStudySituationStatisticsImportException(missing);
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
        catch (SirdStudySituationStatisticsImportException)
        {
            return false;
        }
    }
}
