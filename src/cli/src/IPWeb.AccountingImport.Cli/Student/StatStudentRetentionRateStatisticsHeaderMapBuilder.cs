using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StatStudentRetentionRateStatisticsHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<StatStudentRetentionRateStatisticsField, string[]> Aliases =
        new Dictionary<StatStudentRetentionRateStatisticsField, string[]>
        {
            [StatStudentRetentionRateStatisticsField.Year] = ["學年度", "年度"],
            [StatStudentRetentionRateStatisticsField.UniversityId] = ["學校代碼", "學校代號", "學校代碼(統計處)", "學校統計處代碼"],
            [StatStudentRetentionRateStatisticsField.RetentionRateBachelorDay] = ["前一學年度就學穩定率學士班(日間)"],
            [StatStudentRetentionRateStatisticsField.RetentionRateBachelorNight] = ["前一學年度就學穩定率學士班(進修)"],
            [StatStudentRetentionRateStatisticsField.RetentionRateAssociateDay] = ["前一學年度就學穩定率二專(日間)"],
            [StatStudentRetentionRateStatisticsField.RetentionRateAssociateNight] = ["前一學年度就學穩定率二專(進修)"],
            [StatStudentRetentionRateStatisticsField.RetentionRateFiveYear] = ["前一學年度就學穩定率五專(含7)"],
            [StatStudentRetentionRateStatisticsField.ExFreshmanBachelorDay] = ["前一學年度1年級學生人數學士班(日間)"],
            [StatStudentRetentionRateStatisticsField.ExFreshmanBachelorNight] = ["前一學年度1年級學生人數學士班(進修)"],
            [StatStudentRetentionRateStatisticsField.ExFreshmanAssociateDay] = ["前一學年度1年級學生人數二專(日間)"],
            [StatStudentRetentionRateStatisticsField.ExFreshmanAssociateNight] = ["前一學年度1年級學生人數二專(進修)"],
            [StatStudentRetentionRateStatisticsField.ExFreshmanFiveYear] = ["前一學年度1年級學生人數五專(含7)"],
            [StatStudentRetentionRateStatisticsField.CurrentSophomoreBachelorDay] = ["當學年度2年級學生人數學士班(日間)"],
            [StatStudentRetentionRateStatisticsField.CurrentSophomoreBachelorNight] = ["當學年度2年級學生人數學士班(進修)"],
            [StatStudentRetentionRateStatisticsField.CurrentSophomoreAssociateDay] = ["當學年度2年級學生人數二專(日間)"],
            [StatStudentRetentionRateStatisticsField.CurrentSophomoreAssociateNight] = ["當學年度2年級學生人數二專(進修)"],
            [StatStudentRetentionRateStatisticsField.CurrentSophomoreFiveYear] = ["當學年度2年級學生人數五專(含7)"],
        };

    private static readonly StatStudentRetentionRateStatisticsField[] RequiredFields =
    [
        StatStudentRetentionRateStatisticsField.Year,
        StatStudentRetentionRateStatisticsField.UniversityId,
        StatStudentRetentionRateStatisticsField.RetentionRateBachelorDay,
        StatStudentRetentionRateStatisticsField.RetentionRateBachelorNight,
        StatStudentRetentionRateStatisticsField.RetentionRateAssociateDay,
        StatStudentRetentionRateStatisticsField.RetentionRateAssociateNight,
        StatStudentRetentionRateStatisticsField.RetentionRateFiveYear,
        StatStudentRetentionRateStatisticsField.ExFreshmanBachelorDay,
        StatStudentRetentionRateStatisticsField.ExFreshmanBachelorNight,
        StatStudentRetentionRateStatisticsField.ExFreshmanAssociateDay,
        StatStudentRetentionRateStatisticsField.ExFreshmanAssociateNight,
        StatStudentRetentionRateStatisticsField.ExFreshmanFiveYear,
        StatStudentRetentionRateStatisticsField.CurrentSophomoreBachelorDay,
        StatStudentRetentionRateStatisticsField.CurrentSophomoreBachelorNight,
        StatStudentRetentionRateStatisticsField.CurrentSophomoreAssociateDay,
        StatStudentRetentionRateStatisticsField.CurrentSophomoreAssociateNight,
        StatStudentRetentionRateStatisticsField.CurrentSophomoreFiveYear,
    ];

    public static IReadOnlyDictionary<StatStudentRetentionRateStatisticsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<StatStudentRetentionRateStatisticsField, int>();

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
            .Select(field => new StatStudentRetentionRateStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new StatStudentRetentionRateStatisticsImportException(missing);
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
        catch (StatStudentRetentionRateStatisticsImportException)
        {
            return false;
        }
    }
}
