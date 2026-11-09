using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public static class StatDropOutStudentStatisticsHeaderMapBuilder
{
    private static readonly string[] RejectedAliases =
    [
        "志趣不合",
        "生涯規劃",
    ];

    private static readonly IReadOnlyDictionary<StatDropOutStudentStatisticsField, string[]> Aliases =
        new Dictionary<StatDropOutStudentStatisticsField, string[]>
        {
            [StatDropOutStudentStatisticsField.Year] = ["學年度", "年度"],
            [StatDropOutStudentStatisticsField.Semester] = ["學期"],
            [StatDropOutStudentStatisticsField.UniversityId] = ["學校代碼", "學校代號", "學校統計處代碼"],
            [StatDropOutStudentStatisticsField.DepartmentId] = ["科系代碼", "科系代號", "科系代碼(113版)", "科系代號(113版)", "系所代碼", "單位代碼(統計處代碼)"],
            [StatDropOutStudentStatisticsField.DepartmentName] = ["科系名稱", "系所名稱", "單位名稱"],
            [StatDropOutStudentStatisticsField.Dns] = ["日夜別", "日間/進修", "日間∕進修", "日間/進修別"],
            [StatDropOutStudentStatisticsField.Level] = ["等級別", "學制", "學位班別", "學制別"],
            [StatDropOutStudentStatisticsField.EducationSystemName] = ["學制名稱", "學制班別"],
            [StatDropOutStudentStatisticsField.Class] = ["班次", "學制名稱"],
            [StatDropOutStudentStatisticsField.Gender] = ["性別"],
            [StatDropOutStudentStatisticsField.StudentTotal] = ["學生總人數"],
            [StatDropOutStudentStatisticsField.DropOutTotal] = ["學期間退學人數總計", "總計"],
            [StatDropOutStudentStatisticsField.StudentInitiatedSubtotal] = ["學生自請退學小計", "學期間退學人數學生自請退學小計"],
            [StatDropOutStudentStatisticsField.SelfExpectation] = ["學生自請退學原因就讀學校、科系不符期待", "學期間退學人數學生自請退學因就讀學校、科系不符期待", "就讀學校、科系不符期待學生自請退學學期間退學人數"],
            [StatDropOutStudentStatisticsField.SelfPregnant] = ["學生自請退學原因懷孕", "學期間退學人數學生自請退學因懷孕", "懷孕學生自請退學學期間退學人數"],
            [StatDropOutStudentStatisticsField.SelfParental] = ["學生自請退學原因育嬰", "學期間退學人數學生自請退學因育嬰", "育嬰學生自請退學學期間退學人數"],
            [StatDropOutStudentStatisticsField.SelfInjuries] = ["學生自請退學原因傷病", "學期間退學人數學生自請退學因傷病", "傷病學生自請退學學期間退學人數"],
            [StatDropOutStudentStatisticsField.SelfEconomy] = ["學生自請退學原因經濟困難", "學期間退學人數學生自請退學因經濟困難", "經濟困難學生自請退學學期間退學人數"],
            [StatDropOutStudentStatisticsField.SelfWork] = ["學生自請退學原因工作", "學期間退學人數學生自請退學因工作", "工作學生自請退學學期間退學人數"],
            [StatDropOutStudentStatisticsField.SelfOther] = ["學生自請退學原因其他(不含死亡)", "學期間退學人數學生自請退學其他(不含死亡)", "其他(不含死亡)學生自請退學學期間退學人數"],
            [StatDropOutStudentStatisticsField.UniversityOrderedSubtotal] = ["學校勒令退學小計", "學期間退學人數學校勒令退學小計"],
            [StatDropOutStudentStatisticsField.OrderedStudies] = ["學校勒令退學原因成績不佳或曠課時數過多", "學期間退學人數學校勒令退學因成績不佳或曠課時數過多", "成績不佳或曠課時數過多學校勒令退學學期間退學人數"],
            [StatDropOutStudentStatisticsField.OrderedConduct] = ["學校勒令退學原因操行成績低於標準", "學期間退學人數學校勒令退學因操行成績低於標準", "操行成績低於標準學校勒令退學學期間退學人數"],
            [StatDropOutStudentStatisticsField.OrderedOverdue] = ["學校勒令退學原因逾期未註冊", "學期間退學人數學校勒令退學因逾期未註冊", "逾期未註冊學校勒令退學學期間退學人數"],
            [StatDropOutStudentStatisticsField.OrderedResumed] = ["學校勒令退學原因休學逾期未復學", "學期間退學人數學校勒令退學因休學逾期未復學", "休學逾期未復學學校勒令退學學期間退學人數"],
            [StatDropOutStudentStatisticsField.OrderedOther] = ["學校勒令退學原因其他(不含開除學籍及死亡)", "學期間退學人數學校勒令退學其他(不含開除學籍及死亡)", "其他(不含開除學籍及死亡)學校勒令退學學期間退學人數"],
        };

    private static readonly StatDropOutStudentStatisticsField[] RequiredFields =
    [
        StatDropOutStudentStatisticsField.Year,
        StatDropOutStudentStatisticsField.Semester,
        StatDropOutStudentStatisticsField.UniversityId,
        StatDropOutStudentStatisticsField.DepartmentId,
        StatDropOutStudentStatisticsField.DepartmentName,
        StatDropOutStudentStatisticsField.Class,
        StatDropOutStudentStatisticsField.Gender,
        StatDropOutStudentStatisticsField.StudentTotal,
        StatDropOutStudentStatisticsField.DropOutTotal,
        StatDropOutStudentStatisticsField.StudentInitiatedSubtotal,
        StatDropOutStudentStatisticsField.SelfExpectation,
        StatDropOutStudentStatisticsField.SelfPregnant,
        StatDropOutStudentStatisticsField.SelfParental,
        StatDropOutStudentStatisticsField.SelfInjuries,
        StatDropOutStudentStatisticsField.SelfEconomy,
        StatDropOutStudentStatisticsField.SelfWork,
        StatDropOutStudentStatisticsField.SelfOther,
        StatDropOutStudentStatisticsField.UniversityOrderedSubtotal,
        StatDropOutStudentStatisticsField.OrderedStudies,
        StatDropOutStudentStatisticsField.OrderedConduct,
        StatDropOutStudentStatisticsField.OrderedOverdue,
        StatDropOutStudentStatisticsField.OrderedResumed,
        StatDropOutStudentStatisticsField.OrderedOther,
    ];

    public static IReadOnlyDictionary<StatDropOutStudentStatisticsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var unexpected = RejectedAliases
            .Select(HeaderMapBuilder.Normalize)
            .FirstOrDefault(alias => normalizedHeaders.Any(header => header.Contains(alias, StringComparison.OrdinalIgnoreCase)));
        if (unexpected is not null)
        {
            throw new StatDropOutStudentStatisticsImportException(
            [
                new("UnexpectedHeader", $"Header '{unexpected}' is not supported for 學14 raw 114 grouped-header semantics.", null, null),
            ]);
        }

        var map = new Dictionary<StatDropOutStudentStatisticsField, int>();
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
            .Select(field => new StatDropOutStudentStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToList();

        if (!map.ContainsKey(StatDropOutStudentStatisticsField.EducationSystemName) &&
            (!map.ContainsKey(StatDropOutStudentStatisticsField.Dns) || !map.ContainsKey(StatDropOutStudentStatisticsField.Level)))
        {
            missing.Add(new(
                "MissingRequiredHeader",
                "Provide both DNS/LEVEL headers or an education-system name header.",
                null,
                "Dns,Level"));
        }

        if (missing.Count > 0)
        {
            throw new StatDropOutStudentStatisticsImportException(missing);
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
        catch (StatDropOutStudentStatisticsImportException)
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
