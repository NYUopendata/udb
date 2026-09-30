using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StatUniversityRegistrationRateStatisticsHeaderMapBuilder
{
    private static readonly string[] RejectedAliases =
    [
        "日夜別",
        "日間/進修",
        "日間∕進修",
        "日間/進修別",
        "日間∕進修別",
        "等級別",
        "學制",
        "學制別",
        "學制名稱",
    ];

    private static readonly IReadOnlyDictionary<StatUniversityRegistrationRateStatisticsField, string[]> Aliases =
        new Dictionary<StatUniversityRegistrationRateStatisticsField, string[]>
        {
            [StatUniversityRegistrationRateStatisticsField.Year] = ["學年度", "年度"],
            [StatUniversityRegistrationRateStatisticsField.Semester] = ["學期"],
            [StatUniversityRegistrationRateStatisticsField.UniversityId] = ["學校代碼", "學校代號", "學校統計處代碼"],
            [StatUniversityRegistrationRateStatisticsField.RegisterPercent] = ["新生註冊率(含境外生)", "新生註冊率"],
            [StatUniversityRegistrationRateStatisticsField.Features] = ["各校招生特色說明", "各學制招生特色說明", "招生特色說明", "特色說明"],
            [StatUniversityRegistrationRateStatisticsField.AllowedStudent] = ["核定總量招生名額"],
            [StatUniversityRegistrationRateStatisticsField.KeepQualification] = ["新生保留入學資格人數"],
            [StatUniversityRegistrationRateStatisticsField.RegisterCount] = ["實際註冊人數"],
            [StatUniversityRegistrationRateStatisticsField.ForeignRegisterCount] = ["境外新生實際註冊人數", "境外新生實際註冊人數(E)"],
        };

    private static readonly StatUniversityRegistrationRateStatisticsField[] RequiredFields =
    [
        StatUniversityRegistrationRateStatisticsField.Year,
        StatUniversityRegistrationRateStatisticsField.UniversityId,
        StatUniversityRegistrationRateStatisticsField.RegisterPercent,
        StatUniversityRegistrationRateStatisticsField.Features,
        StatUniversityRegistrationRateStatisticsField.AllowedStudent,
        StatUniversityRegistrationRateStatisticsField.KeepQualification,
        StatUniversityRegistrationRateStatisticsField.RegisterCount,
        StatUniversityRegistrationRateStatisticsField.ForeignRegisterCount,
    ];

    public static IReadOnlyDictionary<StatUniversityRegistrationRateStatisticsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var unexpected = RejectedAliases
            .Select(HeaderMapBuilder.Normalize)
            .FirstOrDefault(alias => normalizedHeaders.Contains(alias, StringComparer.OrdinalIgnoreCase));
        if (unexpected is not null)
        {
            throw new StatUniversityRegistrationRateStatisticsImportException(
            [
                new("UnexpectedHeader", $"Header '{unexpected}' is not supported for university-level registration statistics.", null, null),
            ]);
        }

        var map = new Dictionary<StatUniversityRegistrationRateStatisticsField, int>();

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
            .Select(field => new StatUniversityRegistrationRateStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new StatUniversityRegistrationRateStatisticsImportException(missing);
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
        catch (StatUniversityRegistrationRateStatisticsImportException)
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
