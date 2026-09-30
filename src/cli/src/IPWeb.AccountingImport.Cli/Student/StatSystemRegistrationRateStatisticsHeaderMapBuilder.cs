using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StatSystemRegistrationRateStatisticsHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<StatSystemRegistrationRateStatisticsField, string[]> Aliases =
        new Dictionary<StatSystemRegistrationRateStatisticsField, string[]>
        {
            [StatSystemRegistrationRateStatisticsField.Year] = ["學年度", "年度"],
            [StatSystemRegistrationRateStatisticsField.Semester] = ["學期"],
            [StatSystemRegistrationRateStatisticsField.UniversityId] = ["學校代碼", "學校代號", "學校統計處代碼"],
            [StatSystemRegistrationRateStatisticsField.Dns] = ["日夜別", "日間/進修", "日間∕進修", "日間/進修別", "日間∕進修別"],
            [StatSystemRegistrationRateStatisticsField.Level] = ["等級別", "學制", "學制別", "學制名稱"],
            [StatSystemRegistrationRateStatisticsField.RegisterPercent] = ["新生註冊率(含境外生)", "新生註冊率"],
            [StatSystemRegistrationRateStatisticsField.Features] = ["各學制招生特色說明", "學制招生特色說明"],
            [StatSystemRegistrationRateStatisticsField.AllowedStudent] = ["核定總量招生名額"],
            [StatSystemRegistrationRateStatisticsField.KeepQualification] = ["新生保留入學資格人數"],
            [StatSystemRegistrationRateStatisticsField.RegisterCount] = ["實際註冊人數"],
            [StatSystemRegistrationRateStatisticsField.ForeignRegisterCount] = ["境外新生實際註冊人數", "境外新生實際註冊人數(E)"],
        };

    private static readonly StatSystemRegistrationRateStatisticsField[] RequiredFields =
    [
        StatSystemRegistrationRateStatisticsField.Year,
        StatSystemRegistrationRateStatisticsField.UniversityId,
        StatSystemRegistrationRateStatisticsField.Dns,
        StatSystemRegistrationRateStatisticsField.Level,
        StatSystemRegistrationRateStatisticsField.RegisterPercent,
        StatSystemRegistrationRateStatisticsField.Features,
        StatSystemRegistrationRateStatisticsField.AllowedStudent,
        StatSystemRegistrationRateStatisticsField.KeepQualification,
        StatSystemRegistrationRateStatisticsField.RegisterCount,
        StatSystemRegistrationRateStatisticsField.ForeignRegisterCount,
    ];

    public static IReadOnlyDictionary<StatSystemRegistrationRateStatisticsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<StatSystemRegistrationRateStatisticsField, int>();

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
            .Select(field => new StatSystemRegistrationRateStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new StatSystemRegistrationRateStatisticsImportException(missing);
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
        catch (StatSystemRegistrationRateStatisticsImportException)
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
