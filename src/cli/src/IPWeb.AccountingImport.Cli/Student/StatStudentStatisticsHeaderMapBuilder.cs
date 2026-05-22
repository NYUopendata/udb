using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StatStudentStatisticsHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<StatStudentStatisticsField, string[]> Aliases =
        new Dictionary<StatStudentStatisticsField, string[]>
        {
            [StatStudentStatisticsField.Year] = ["學年度", "年度"],
            [StatStudentStatisticsField.Semester] = ["學期"],
            [StatStudentStatisticsField.UniversityId] = ["學校代碼", "學校代號", "學校統計處代碼"],
            [StatStudentStatisticsField.DepartmentId] = ["科系代碼", "科系代號"],
            [StatStudentStatisticsField.DepartmentName] = ["科系名稱", "系所名稱"],
            [StatStudentStatisticsField.Dns] = ["日夜別", "日間∕進修別", "日間/進修別"],
            [StatStudentStatisticsField.Level] = ["等級別"],
            [StatStudentStatisticsField.Class] = ["班次"],
            [StatStudentStatisticsField.CountyName] = ["縣市名稱"],
            [StatStudentStatisticsField.Total] = ["計", "總計"],
            [StatStudentStatisticsField.Male] = ["男", "男生"],
            [StatStudentStatisticsField.Female] = ["女", "女生"],
        };

    private static readonly StatStudentStatisticsField[] RequiredFields =
    [
        StatStudentStatisticsField.Year,
        StatStudentStatisticsField.UniversityId,
        StatStudentStatisticsField.DepartmentId,
        StatStudentStatisticsField.DepartmentName,
        StatStudentStatisticsField.Dns,
        StatStudentStatisticsField.Level,
        StatStudentStatisticsField.Male,
        StatStudentStatisticsField.Female,
    ];

    public static IReadOnlyDictionary<StatStudentStatisticsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<StatStudentStatisticsField, int>();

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
            .Select(field => new StatStudentStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new StatStudentStatisticsImportException(missing);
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
        catch (StatStudentStatisticsImportException)
        {
            return false;
        }
    }

    public static int CountKnownHeaders(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        return Aliases.Values
            .SelectMany(static aliases => aliases)
            .Select(HeaderMapBuilder.Normalize)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count(alias => normalizedHeaders.Contains(alias, StringComparer.OrdinalIgnoreCase));
    }
}
