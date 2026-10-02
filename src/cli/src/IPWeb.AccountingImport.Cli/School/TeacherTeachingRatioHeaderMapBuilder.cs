using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.School;

public static class TeacherTeachingRatioHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<TeacherTeachingRatioField, string[]> Aliases =
        new Dictionary<TeacherTeachingRatioField, string[]>
        {
            [TeacherTeachingRatioField.Year] = ["學年度", "年度"],
            [TeacherTeachingRatioField.Semester] = ["學期"],
            [TeacherTeachingRatioField.UniversityId] = ["學校代碼", "學校統計處代碼"],
            [TeacherTeachingRatioField.FullTimeTeacherRequiredCourses] = ["專任教師授課數必修"],
            [TeacherTeachingRatioField.FullTimeTeacherElectiveCourses] = ["專任教師授課數選修"],
            [TeacherTeachingRatioField.PartTimeTeacherRequiredCourses] = ["兼任教師授課數必修"],
            [TeacherTeachingRatioField.PartTimeTeacherElectiveCourses] = ["兼任教師授課數選修"],
            [TeacherTeachingRatioField.FullTimeTeacherAllocationRatio] = ["專任教師授課比率", "由專任教師授課比率(%)"],
            [TeacherTeachingRatioField.PartTimeTeacherAllocationRatio] = ["兼任教師授課比率", "由兼任教師授課比率(%)"],
        };

    private static readonly TeacherTeachingRatioField[] RequiredFields =
    [
        TeacherTeachingRatioField.Year,
        TeacherTeachingRatioField.Semester,
        TeacherTeachingRatioField.UniversityId,
        TeacherTeachingRatioField.FullTimeTeacherRequiredCourses,
        TeacherTeachingRatioField.FullTimeTeacherElectiveCourses,
        TeacherTeachingRatioField.PartTimeTeacherRequiredCourses,
        TeacherTeachingRatioField.PartTimeTeacherElectiveCourses,
        TeacherTeachingRatioField.FullTimeTeacherAllocationRatio,
        TeacherTeachingRatioField.PartTimeTeacherAllocationRatio,
    ];

    public static IReadOnlyList<string> LegacyHeaders =>
    [
        "學年度",
        "學期",
        "學校代碼",
        "專任教師授課數必修",
        "專任教師授課數選修",
        "兼任教師授課數必修",
        "兼任教師授課數選修",
        "專任教師授課比率",
        "兼任教師授課比率",
    ];

    public static IReadOnlyDictionary<TeacherTeachingRatioField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<TeacherTeachingRatioField, int>();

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
            .Select(field => new TeacherTeachingRatioValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new SchoolImportException(missing);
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
        catch (SchoolImportException)
        {
            return false;
        }
    }
}
