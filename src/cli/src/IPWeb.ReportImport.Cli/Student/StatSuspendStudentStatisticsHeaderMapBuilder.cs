using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public static class StatSuspendStudentStatisticsHeaderMapBuilder
{
    private static readonly string[] RejectedAliases =
    [
        "學期內新辦理",
    ];

    private static readonly IReadOnlyDictionary<StatSuspendStudentStatisticsField, string[]> Aliases =
        new Dictionary<StatSuspendStudentStatisticsField, string[]>
        {
            [StatSuspendStudentStatisticsField.Year] = ["學年度", "年度"],
            [StatSuspendStudentStatisticsField.Semester] = ["學期"],
            [StatSuspendStudentStatisticsField.UniversityId] = ["學校代碼", "學校代號", "學校統計處代碼"],
            [StatSuspendStudentStatisticsField.DepartmentId] = ["科系代碼", "科系代號", "科系代碼(113版)", "科系代號(113版)", "系所代碼", "單位代碼(統計處代碼)"],
            [StatSuspendStudentStatisticsField.DepartmentName] = ["科系名稱", "系所名稱", "單位名稱"],
            [StatSuspendStudentStatisticsField.Dns] = ["日夜別", "日間/進修", "日間∕進修", "日間/進修別"],
            [StatSuspendStudentStatisticsField.Level] = ["等級別", "學制", "學位班別", "學制別"],
            [StatSuspendStudentStatisticsField.EducationSystemName] = ["學制名稱", "學制班別"],
            [StatSuspendStudentStatisticsField.Gender] = ["性別"],
            [StatSuspendStudentStatisticsField.StudentTotal] = ["學生總人數"],
            [StatSuspendStudentStatisticsField.SuspendTotal] = ["於學期底處於休學狀態之人數總計", "至學期底總休學人數總計", "總休學人數總計"],
            [StatSuspendStudentStatisticsField.SelfInjuries] = ["學生自請休學原因傷病", "於學期底處於休學狀態之人數學生自請休學原因傷病", "傷病學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.SelfEconomy] = ["學生自請休學原因經濟困難", "於學期底處於休學狀態之人數學生自請休學原因經濟困難", "經濟困難學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.SelfExpectation] = ["學生自請休學原因就讀學校、科系不符期待", "於學期底處於休學狀態之人數學生自請休學原因就讀學校、科系不符期待", "就讀學校、科系不符期待學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.SelfStudies] = ["學生自請休學原因學業成績不佳", "於學期底處於休學狀態之人數學生自請休學原因學業成績不佳", "學業成績不佳學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.SelfWork] = ["學生自請休學原因工作", "於學期底處於休學狀態之人數學生自請休學原因工作", "工作學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.SelfPregnant] = ["學生自請休學原因懷孕", "於學期底處於休學狀態之人數學生自請休學原因懷孕", "懷孕學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.SelfParental] = ["學生自請休學原因育嬰", "於學期底處於休學狀態之人數學生自請休學原因育嬰", "育嬰學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.SelfConscript] = ["學生自請休學原因兵役", "於學期底處於休學狀態之人數學生自請休學原因兵役", "兵役學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.SelfAbroad] = ["學生自請休學原因出國", "於學期底處於休學狀態之人數學生自請休學原因出國", "出國學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.SelfDissertation] = ["學生自請休學原因論文撰寫", "於學期底處於休學狀態之人數學生自請休學原因論文撰寫", "論文撰寫學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.SelfEnvironment] = ["學生自請休學原因就學環境", "於學期底處於休學狀態之人數學生自請休學原因就學環境", "就學環境學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.SelfFamily] = ["學生自請休學原因家務或家人照顧", "於學期底處於休學狀態之人數學生自請休學原因家務或家人照顧", "家務或家人照顧學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.SelfExam] = ["學生自請休學原因考試訓練", "於學期底處於休學狀態之人數學生自請休學原因考試訓練", "考試訓練學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.SelfOther] = ["學生自請休學原因其他", "於學期底處於休學狀態之人數學生自請休學原因其他", "其他學生自請休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.OrderedViolate] = ["學校勒令休學原因違反校規", "於學期底處於休學狀態之人數學校勒令休學原因違反校規", "違反校規學校勒令休學原因至學期底總休學人數"],
            [StatSuspendStudentStatisticsField.OrderedOther] = ["學校勒令休學原因其他", "於學期底處於休學狀態之人數學校勒令休學原因其他", "其他學校勒令休學原因至學期底總休學人數"],
        };

    private static readonly StatSuspendStudentStatisticsField[] RequiredFields =
    [
        StatSuspendStudentStatisticsField.Year,
        StatSuspendStudentStatisticsField.UniversityId,
        StatSuspendStudentStatisticsField.DepartmentId,
        StatSuspendStudentStatisticsField.DepartmentName,
        StatSuspendStudentStatisticsField.Gender,
        StatSuspendStudentStatisticsField.StudentTotal,
        StatSuspendStudentStatisticsField.SuspendTotal,
        StatSuspendStudentStatisticsField.SelfInjuries,
        StatSuspendStudentStatisticsField.SelfEconomy,
        StatSuspendStudentStatisticsField.SelfExpectation,
        StatSuspendStudentStatisticsField.SelfStudies,
        StatSuspendStudentStatisticsField.SelfWork,
        StatSuspendStudentStatisticsField.SelfPregnant,
        StatSuspendStudentStatisticsField.SelfParental,
        StatSuspendStudentStatisticsField.SelfConscript,
        StatSuspendStudentStatisticsField.SelfAbroad,
        StatSuspendStudentStatisticsField.SelfDissertation,
        StatSuspendStudentStatisticsField.SelfEnvironment,
        StatSuspendStudentStatisticsField.SelfFamily,
        StatSuspendStudentStatisticsField.SelfExam,
        StatSuspendStudentStatisticsField.SelfOther,
        StatSuspendStudentStatisticsField.OrderedViolate,
        StatSuspendStudentStatisticsField.OrderedOther,
    ];

    public static IReadOnlyDictionary<StatSuspendStudentStatisticsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var unexpected = RejectedAliases
            .Select(HeaderMapBuilder.Normalize)
            .FirstOrDefault(alias => normalizedHeaders.Any(header => header.Contains(alias, StringComparison.OrdinalIgnoreCase)));
        if (unexpected is not null)
        {
            throw new StatSuspendStudentStatisticsImportException(
            [
                new("UnexpectedHeader", $"Header '{unexpected}' is not supported for 學13 raw 114 grouped-header semantics.", null, null),
            ]);
        }

        var map = new Dictionary<StatSuspendStudentStatisticsField, int>();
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
            .Select(field => new StatSuspendStudentStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToList();

        if (!map.ContainsKey(StatSuspendStudentStatisticsField.EducationSystemName) &&
            (!map.ContainsKey(StatSuspendStudentStatisticsField.Dns) || !map.ContainsKey(StatSuspendStudentStatisticsField.Level)))
        {
            missing.Add(new(
                "MissingRequiredHeader",
                "Provide both DNS/LEVEL headers or an education-system name header.",
                null,
                "Dns,Level"));
        }

        if (missing.Count > 0)
        {
            throw new StatSuspendStudentStatisticsImportException(missing);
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
        catch (StatSuspendStudentStatisticsImportException)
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
