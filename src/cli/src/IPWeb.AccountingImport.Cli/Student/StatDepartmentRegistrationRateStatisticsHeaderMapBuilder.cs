using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StatDepartmentRegistrationRateStatisticsHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<StatDepartmentRegistrationRateStatisticsField, string[]> Aliases =
        new Dictionary<StatDepartmentRegistrationRateStatisticsField, string[]>
        {
            [StatDepartmentRegistrationRateStatisticsField.Year] = ["學年度", "年度"],
            [StatDepartmentRegistrationRateStatisticsField.Semester] = ["學期"],
            [StatDepartmentRegistrationRateStatisticsField.UniversityId] = ["學校代碼", "學校代號", "學校統計處代碼"],
            [StatDepartmentRegistrationRateStatisticsField.DepartmentId] = ["科系代碼", "科系代號"],
            [StatDepartmentRegistrationRateStatisticsField.DepartmentName] = ["科系名稱", "系所名稱", "學系名稱"],
            [StatDepartmentRegistrationRateStatisticsField.Dns] = ["日夜別", "日間/進修", "日間∕進修", "日間/進修別", "日間∕進修別"],
            [StatDepartmentRegistrationRateStatisticsField.Level] = ["等級別", "學制", "學制別", "學制名稱"],
            [StatDepartmentRegistrationRateStatisticsField.RegisterPercent] = ["新生註冊率(含境外生)", "新生註冊率"],
            [StatDepartmentRegistrationRateStatisticsField.Features] = ["系所招生特色說明"],
            [StatDepartmentRegistrationRateStatisticsField.Website] = ["招生特色說明資訊網"],
            [StatDepartmentRegistrationRateStatisticsField.AllowedStudent] = ["核定總量招生名額"],
            [StatDepartmentRegistrationRateStatisticsField.KeepQualification] = ["新生保留入學資格人數"],
            [StatDepartmentRegistrationRateStatisticsField.RegisterCount] = ["實際註冊人數"],
            [StatDepartmentRegistrationRateStatisticsField.Published] = ["是否公布註冊率(1:公布2:不公布)", "是否公布註冊率(1:公布 2:不公布)"],
            [StatDepartmentRegistrationRateStatisticsField.ForeignRegisterCount] = ["境外新生實際註冊人數", "境外新生實際註冊人數(E)"],
        };

    private static readonly StatDepartmentRegistrationRateStatisticsField[] RequiredFields =
    [
        StatDepartmentRegistrationRateStatisticsField.Year,
        StatDepartmentRegistrationRateStatisticsField.UniversityId,
        StatDepartmentRegistrationRateStatisticsField.DepartmentId,
        StatDepartmentRegistrationRateStatisticsField.DepartmentName,
        StatDepartmentRegistrationRateStatisticsField.Dns,
        StatDepartmentRegistrationRateStatisticsField.Level,
        StatDepartmentRegistrationRateStatisticsField.RegisterPercent,
        StatDepartmentRegistrationRateStatisticsField.Features,
        StatDepartmentRegistrationRateStatisticsField.Website,
        StatDepartmentRegistrationRateStatisticsField.AllowedStudent,
        StatDepartmentRegistrationRateStatisticsField.KeepQualification,
        StatDepartmentRegistrationRateStatisticsField.RegisterCount,
        StatDepartmentRegistrationRateStatisticsField.Published,
        StatDepartmentRegistrationRateStatisticsField.ForeignRegisterCount,
    ];

    public static IReadOnlyDictionary<StatDepartmentRegistrationRateStatisticsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<StatDepartmentRegistrationRateStatisticsField, int>();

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
            .Select(field => new StatDepartmentRegistrationRateStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new StatDepartmentRegistrationRateStatisticsImportException(missing);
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
        catch (StatDepartmentRegistrationRateStatisticsImportException)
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
