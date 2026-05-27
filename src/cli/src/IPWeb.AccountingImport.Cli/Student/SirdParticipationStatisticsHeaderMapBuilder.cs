using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdParticipationStatisticsHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<SirdParticipationStatisticsField, string[]> Aliases =
        new Dictionary<SirdParticipationStatisticsField, string[]>
        {
            [SirdParticipationStatisticsField.Year] = ["學年度", "年度"],
            [SirdParticipationStatisticsField.UniversityId] = ["學校代碼", "學校代碼(統計處)", "學校統計處代碼", "學校代號"],
            [SirdParticipationStatisticsField.DepartmentId] = ["學系代碼", "系所代碼"],
            [SirdParticipationStatisticsField.DepartmentName] = ["學系名稱", "系所名稱"],
            [SirdParticipationStatisticsField.EducationSystemCode] = ["學制代碼"],
            [SirdParticipationStatisticsField.EducationSystemName] = ["學制名稱", "學制班別"],
            [SirdParticipationStatisticsField.InSchool] = ["學生在學情況"],
            [SirdParticipationStatisticsField.CompetitionCount] = ["參與競賽獲獎人次", "參與競獲獎人次"],
            [SirdParticipationStatisticsField.ThesisArticlesCount] = ["學生論文出版及展演活動-篇數(場數)", "學生論文出版及展演活動篇數(場數)"],
            [SirdParticipationStatisticsField.ThesisPublishingCount] = ["學生論文出版及展演活動-人次", "學生論文出版及展演活動人次"],
            [SirdParticipationStatisticsField.InternationalConferenceCount] = ["在學學生出席國際會議人次"],
        };

    private static readonly SirdParticipationStatisticsField[] RequiredFields =
    [
        SirdParticipationStatisticsField.Year,
        SirdParticipationStatisticsField.UniversityId,
        SirdParticipationStatisticsField.EducationSystemName,
        SirdParticipationStatisticsField.InSchool,
        SirdParticipationStatisticsField.CompetitionCount,
        SirdParticipationStatisticsField.ThesisArticlesCount,
        SirdParticipationStatisticsField.ThesisPublishingCount,
        SirdParticipationStatisticsField.InternationalConferenceCount,
    ];

    public static IReadOnlyList<string> GroupedHeaders =>
    [
        "學年度",
        "學校代碼(統計處)",
        "學校名稱",
        "學制代碼",
        "學制班別",
        "學生在學情況",
        "參與競賽獲獎人次",
        "學生論文出版及展演活動-篇數(場數)",
        "學生論文出版及展演活動-人次",
        "在學學生出席國際會議人次",
    ];

    public static IReadOnlyDictionary<SirdParticipationStatisticsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<SirdParticipationStatisticsField, int>();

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
            .Select(field => new SirdParticipationStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new SirdParticipationStatisticsImportException(missing);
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
        catch (SirdParticipationStatisticsImportException)
        {
            return false;
        }
    }
}
