using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdContinuingEducationAndExchangeStudentsStatisticsHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<SirdContinuingEducationAndExchangeStudentsStatisticsField, string[]> Aliases =
        new Dictionary<SirdContinuingEducationAndExchangeStudentsStatisticsField, string[]>
        {
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.Year] = ["學年度", "年度"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.Semester] = ["學期"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.UniversityId] = ["學校代碼", "學校代碼(統計處)", "學校代號"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.CollegeName] = ["學院", "學院名稱"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.DepartmentId] = ["單位代碼", "單位代碼(統計處)", "單位代碼(統計處代碼)", "科系代碼"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.DepartmentName] = ["單位名稱", "學系名稱", "科系名稱"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.EducationSystemCode] = ["學制代碼"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.EducationSystemName] = ["學制名稱", "學制班別", "學制班別(日間)"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.NationId] = ["國別代碼", "對方學校(機構)國別(地區)代碼"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.NationName] = ["國別名稱", "對方學校(機構)國別(地區)", "對方學校國別名稱"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.CooperationName] = ["中文名稱", "對方學校(機構)中文名稱", "對方學校(機構)名稱-中文名稱"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.CooperationEnglishName] = ["英文名稱", "對方學校(機構)英文名稱", "對方學校(機構)名稱-英文名稱"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.DateType] = ["出國進修、交流期間"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.LearnChinese] = ["附設華語文中心"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.MaleCount] = ["男", "本國學生-男", "本國學生出國進修交流人數男", "本國學生出國進修、交流人數男"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.FemaleCount] = ["女", "本國學生-女", "本國學生出國進修交流人數女", "本國學生出國進修、交流人數女"],
            [SirdContinuingEducationAndExchangeStudentsStatisticsField.UnitCategory] = ["單位類別"],
        };

    private static readonly SirdContinuingEducationAndExchangeStudentsStatisticsField[] RequiredFields =
    [
        SirdContinuingEducationAndExchangeStudentsStatisticsField.Year,
        SirdContinuingEducationAndExchangeStudentsStatisticsField.Semester,
        SirdContinuingEducationAndExchangeStudentsStatisticsField.UniversityId,
        SirdContinuingEducationAndExchangeStudentsStatisticsField.CollegeName,
        SirdContinuingEducationAndExchangeStudentsStatisticsField.DepartmentId,
        SirdContinuingEducationAndExchangeStudentsStatisticsField.DepartmentName,
        SirdContinuingEducationAndExchangeStudentsStatisticsField.EducationSystemName,
        SirdContinuingEducationAndExchangeStudentsStatisticsField.NationId,
        SirdContinuingEducationAndExchangeStudentsStatisticsField.NationName,
        SirdContinuingEducationAndExchangeStudentsStatisticsField.CooperationName,
        SirdContinuingEducationAndExchangeStudentsStatisticsField.CooperationEnglishName,
        SirdContinuingEducationAndExchangeStudentsStatisticsField.DateType,
        SirdContinuingEducationAndExchangeStudentsStatisticsField.MaleCount,
        SirdContinuingEducationAndExchangeStudentsStatisticsField.FemaleCount,
    ];

    public static IReadOnlyList<string> GroupedHeaders =>
    [
        "學年度",
        "學期",
        "學校代碼",
        "學校名稱",
        "學院名稱",
        "單位代碼",
        "單位名稱",
        "學制代碼",
        "學制名稱",
        "國別代碼",
        "國別名稱",
        "中文名稱",
        "英文名稱",
        "出國進修、交流期間",
        "男",
        "女",
        "單位類別",
    ];

    public static IReadOnlyDictionary<SirdContinuingEducationAndExchangeStudentsStatisticsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<SirdContinuingEducationAndExchangeStudentsStatisticsField, int>();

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
            .Select(field => new SirdContinuingEducationAndExchangeStudentsStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(missing);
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
        catch (SirdContinuingEducationAndExchangeStudentsStatisticsImportException)
        {
            return false;
        }
    }
}
