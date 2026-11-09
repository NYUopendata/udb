using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public static class StatStudentStatisticsHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<StatStudentStatisticsField, string[]> NormalAliases =
        new Dictionary<StatStudentStatisticsField, string[]>
        {
            [StatStudentStatisticsField.Year] = ["學年度", "年度"],
            [StatStudentStatisticsField.Semester] = ["學期"],
            [StatStudentStatisticsField.UniversityId] = ["學校代碼", "學校代號", "學校統計處代碼"],
            [StatStudentStatisticsField.DepartmentId] = ["科系代碼", "科系代號"],
            [StatStudentStatisticsField.DepartmentName] = ["科系名稱", "系所名稱"],
            [StatStudentStatisticsField.Dns] = ["日夜別", "日間∕進修別", "日間/進修別"],
            [StatStudentStatisticsField.Level] = ["等級別"],
            [StatStudentStatisticsField.EducationSystemName] = ["學制名稱", "學制班別"],
            [StatStudentStatisticsField.Class] = ["班次"],
            [StatStudentStatisticsField.CountyName] = ["縣市名稱"],
            [StatStudentStatisticsField.Total] = ["計", "總計"],
            [StatStudentStatisticsField.Male] = ["男", "男生"],
            [StatStudentStatisticsField.Female] = ["女", "女生"],
        };

    private static readonly IReadOnlyDictionary<StatStudentStatisticsField, string[]> GraduateAliases =
        new Dictionary<StatStudentStatisticsField, string[]>
        {
            [StatStudentStatisticsField.Year] = ["學年度", "年度"],
            [StatStudentStatisticsField.Semester] = ["學期"],
            [StatStudentStatisticsField.UniversityId] = ["學校代碼", "學校代號", "學校統計處代碼"],
            [StatStudentStatisticsField.DepartmentId] = ["科系代碼", "科系代號"],
            [StatStudentStatisticsField.DepartmentName] = ["科系名稱", "系所名稱"],
            [StatStudentStatisticsField.Dns] = ["日夜別", "日間∕進修別", "日間/進修別"],
            [StatStudentStatisticsField.Level] = ["等級別"],
            [StatStudentStatisticsField.EducationSystemName] = ["學制名稱", "學制班別"],
            [StatStudentStatisticsField.Class] = ["班次"],
            [StatStudentStatisticsField.CountyName] = ["縣市名稱"],
            [StatStudentStatisticsField.GraduateTotal] = ["畢業生數-小計", "總畢業生計", "總畢業生", "畢業總人數小計"],
            [StatStudentStatisticsField.GraduateMale] = ["畢業生數-男", "總畢業生男", "畢業男生", "畢業總人數男"],
            [StatStudentStatisticsField.GraduateFemale] = ["畢業生數-女", "總畢業生女", "畢業女生", "畢業總人數女"],
            [StatStudentStatisticsField.MinorGraduateTotal] = ["畢業生取得輔系資格人數-小計", "畢業生取得輔系資格人數計"],
            [StatStudentStatisticsField.MinorGraduateMale] = ["畢業生取得輔系資格人數-男", "畢業生取得輔系資格人數男"],
            [StatStudentStatisticsField.MinorGraduateFemale] = ["畢業生取得輔系資格人數-女", "畢業生取得輔系資格人數女"],
            [StatStudentStatisticsField.DoubleMajorGraduateTotal] = ["畢業生取得雙主修資格人數-小計", "畢業生取得雙主修資格人數計"],
            [StatStudentStatisticsField.DoubleMajorGraduateMale] = ["畢業生取得雙主修資格人數-男", "畢業生取得雙主修資格人數男"],
            [StatStudentStatisticsField.DoubleMajorGraduateFemale] = ["畢業生取得雙主修資格人數-女", "畢業生取得雙主修資格人數女"],
        };

    private static readonly StatStudentStatisticsField[] NormalRequiredFields =
    [
        StatStudentStatisticsField.Year,
        StatStudentStatisticsField.UniversityId,
        StatStudentStatisticsField.DepartmentId,
        StatStudentStatisticsField.DepartmentName,
        StatStudentStatisticsField.Male,
        StatStudentStatisticsField.Female,
    ];

    private static readonly StatStudentStatisticsField[] GraduateRequiredFields =
    [
        StatStudentStatisticsField.Year,
        StatStudentStatisticsField.UniversityId,
        StatStudentStatisticsField.DepartmentId,
        StatStudentStatisticsField.DepartmentName,
        StatStudentStatisticsField.GraduateMale,
        StatStudentStatisticsField.GraduateFemale,
        StatStudentStatisticsField.MinorGraduateMale,
        StatStudentStatisticsField.MinorGraduateFemale,
        StatStudentStatisticsField.DoubleMajorGraduateMale,
        StatStudentStatisticsField.DoubleMajorGraduateFemale,
    ];

    public static IReadOnlyDictionary<StatStudentStatisticsField, int> Build(
        IReadOnlyList<string> headers,
        out StatStudentStatisticsSliceMode sliceMode)
    {
        if (TryBuild(headers, out var map, out sliceMode, out var issues))
        {
            return map;
        }

        throw new StatStudentStatisticsImportException(issues);
    }

    public static bool TryBuild(
        IReadOnlyList<string> headers,
        out IReadOnlyDictionary<StatStudentStatisticsField, int> map,
        out StatStudentStatisticsSliceMode sliceMode,
        out IReadOnlyList<StatStudentStatisticsValidationIssue> issues)
    {
        var normalResult = TryBuildInternal(headers, NormalAliases, NormalRequiredFields);
        var graduateResult = TryBuildInternal(headers, GraduateAliases, GraduateRequiredFields);

        if (graduateResult.Success)
        {
            map = graduateResult.Map;
            sliceMode = StatStudentStatisticsSliceMode.Graduate;
            issues = [];
            return true;
        }

        if (normalResult.Success)
        {
            map = normalResult.Map;
            sliceMode = StatStudentStatisticsSliceMode.Normal;
            issues = [];
            return true;
        }

        var preferred = graduateResult.KnownHeaderCount >= normalResult.KnownHeaderCount
            ? graduateResult
            : normalResult;

        map = preferred.Map;
        sliceMode = graduateResult.KnownHeaderCount >= normalResult.KnownHeaderCount
            ? StatStudentStatisticsSliceMode.Graduate
            : StatStudentStatisticsSliceMode.Normal;
        issues = preferred.Issues;
        return false;
    }

    public static bool ContainsAllRequiredHeaders(IReadOnlyList<string> headers)
    {
        return TryBuild(headers, out _, out _, out _);
    }

    public static int CountKnownHeaders(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        return NormalAliases.Values
            .Concat(GraduateAliases.Values)
            .SelectMany(static aliases => aliases)
            .Select(HeaderMapBuilder.Normalize)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count(alias => normalizedHeaders.Contains(alias, StringComparer.OrdinalIgnoreCase));
    }

    private static HeaderBuildResult TryBuildInternal(
        IReadOnlyList<string> headers,
        IReadOnlyDictionary<StatStudentStatisticsField, string[]> aliases,
        IReadOnlyList<StatStudentStatisticsField> requiredFields)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<StatStudentStatisticsField, int>();

        foreach (var (field, fieldAliases) in aliases)
        {
            var normalizedAliases = fieldAliases.Select(HeaderMapBuilder.Normalize).ToArray();
            for (var index = 0; index < normalizedHeaders.Length; index++)
            {
                if (normalizedAliases.Contains(normalizedHeaders[index], StringComparer.OrdinalIgnoreCase))
                {
                    map[field] = index;
                    break;
                }
            }
        }

        var issues = requiredFields
            .Where(field => !map.ContainsKey(field))
            .Select(field => new StatStudentStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToList();
        if (!map.ContainsKey(StatStudentStatisticsField.EducationSystemName) &&
            (!map.ContainsKey(StatStudentStatisticsField.Dns) || !map.ContainsKey(StatStudentStatisticsField.Level)))
        {
            var missingDimensions = new[] { StatStudentStatisticsField.Dns, StatStudentStatisticsField.Level }
                .Where(field => !map.ContainsKey(field));
            issues.AddRange(missingDimensions.Select(field => new StatStudentStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}; provide both DNS/LEVEL or an education-system name.",
                null,
                field.ToString())));
        }

        return new HeaderBuildResult(
            issues.Count == 0,
            map,
            issues,
            map.Count);
    }

    private sealed record HeaderBuildResult(
        bool Success,
        IReadOnlyDictionary<StatStudentStatisticsField, int> Map,
        IReadOnlyList<StatStudentStatisticsValidationIssue> Issues,
        int KnownHeaderCount);
}
