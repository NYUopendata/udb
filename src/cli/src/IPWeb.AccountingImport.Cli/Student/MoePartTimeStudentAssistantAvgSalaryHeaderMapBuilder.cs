using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class MoePartTimeStudentAssistantAvgSalaryHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<MoePartTimeStudentAssistantAvgSalaryField, string[]> Aliases =
        new Dictionary<MoePartTimeStudentAssistantAvgSalaryField, string[]>
        {
            [MoePartTimeStudentAssistantAvgSalaryField.Year] = ["學年度", "年度"],
            [MoePartTimeStudentAssistantAvgSalaryField.UniversityId] = ["學校代碼", "學校統計處代碼", "學校代號"],
            [MoePartTimeStudentAssistantAvgSalaryField.WorkingMonth] = ["工作月數"],
            [MoePartTimeStudentAssistantAvgSalaryField.AwardBelow3000Count] = ["獎助生月支領金額人數月領3,000元以下"],
            [MoePartTimeStudentAssistantAvgSalaryField.Award3001To6000Count] = ["獎助生月支領金額人數月領3,001~6,000元以下"],
            [MoePartTimeStudentAssistantAvgSalaryField.Award6001To9000Count] = ["獎助生月支領金額人數月領6,001~9,000元以下"],
            [MoePartTimeStudentAssistantAvgSalaryField.Award9001ToHalfBaseCount] = ["獎助生月支領金額人數月領9,001~基本工資一半以下"],
            [MoePartTimeStudentAssistantAvgSalaryField.AwardHalfBaseToBaseCount] = ["獎助生月支領金額人數月領基本工資一半以上~未達基本工資以下"],
            [MoePartTimeStudentAssistantAvgSalaryField.AwardBaseAndAboveCount] = ["獎助生月支領金額人數月領基本工資以上"],
            [MoePartTimeStudentAssistantAvgSalaryField.LaborBelow3000Count] = ["勞僱型學生兼任助理月支領金額人數月領3,000元以下"],
            [MoePartTimeStudentAssistantAvgSalaryField.Labor3001To6000Count] = ["勞僱型學生兼任助理月支領金額人數月領3,001~6,000元以下"],
            [MoePartTimeStudentAssistantAvgSalaryField.Labor6001To9000Count] = ["勞僱型學生兼任助理月支領金額人數月領6,001~9,000元以下"],
            [MoePartTimeStudentAssistantAvgSalaryField.Labor9001ToHalfBaseCount] = ["勞僱型學生兼任助理月支領金額人數月領9,001~基本工資一半以下"],
            [MoePartTimeStudentAssistantAvgSalaryField.LaborHalfBaseToBaseCount] = ["勞僱型學生兼任助理月支領金額人數月領基本工資一半以上~未達基本工資以下"],
            [MoePartTimeStudentAssistantAvgSalaryField.LaborBaseAndAboveCount] = ["勞僱型學生兼任助理月支領金額人數月領基本工資以上"],
        };

    private static readonly MoePartTimeStudentAssistantAvgSalaryField[] RequiredFields =
    [
        MoePartTimeStudentAssistantAvgSalaryField.Year,
        MoePartTimeStudentAssistantAvgSalaryField.UniversityId,
        MoePartTimeStudentAssistantAvgSalaryField.WorkingMonth,
        MoePartTimeStudentAssistantAvgSalaryField.AwardBelow3000Count,
        MoePartTimeStudentAssistantAvgSalaryField.Award3001To6000Count,
        MoePartTimeStudentAssistantAvgSalaryField.Award6001To9000Count,
        MoePartTimeStudentAssistantAvgSalaryField.Award9001ToHalfBaseCount,
        MoePartTimeStudentAssistantAvgSalaryField.AwardHalfBaseToBaseCount,
        MoePartTimeStudentAssistantAvgSalaryField.AwardBaseAndAboveCount,
        MoePartTimeStudentAssistantAvgSalaryField.LaborBelow3000Count,
        MoePartTimeStudentAssistantAvgSalaryField.Labor3001To6000Count,
        MoePartTimeStudentAssistantAvgSalaryField.Labor6001To9000Count,
        MoePartTimeStudentAssistantAvgSalaryField.Labor9001ToHalfBaseCount,
        MoePartTimeStudentAssistantAvgSalaryField.LaborHalfBaseToBaseCount,
        MoePartTimeStudentAssistantAvgSalaryField.LaborBaseAndAboveCount,
    ];

    public static IReadOnlyList<string> LegacyHeaders =>
    [
        "學年度",
        "設立別",
        "學校類別",
        "學校代碼",
        "學校名稱",
        "工作月數",
        "獎助生月支領金額人數月領3,000元以下",
        "獎助生月支領金額人數月領3,001~6,000元以下",
        "獎助生月支領金額人數月領6,001~9,000元以下",
        "獎助生月支領金額人數月領9,001~基本工資一半以下",
        "獎助生月支領金額人數月領基本工資一半以上~未達基本工資以下",
        "獎助生月支領金額人數月領基本工資以上",
        "勞僱型學生兼任助理月支領金額人數月領3,000元以下",
        "勞僱型學生兼任助理月支領金額人數月領3,001~6,000元以下",
        "勞僱型學生兼任助理月支領金額人數月領6,001~9,000元以下",
        "勞僱型學生兼任助理月支領金額人數月領9,001~基本工資一半以下",
        "勞僱型學生兼任助理月支領金額人數月領基本工資一半以上~未達基本工資以下",
        "勞僱型學生兼任助理月支領金額人數月領基本工資以上",
    ];

    public static IReadOnlyDictionary<MoePartTimeStudentAssistantAvgSalaryField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<MoePartTimeStudentAssistantAvgSalaryField, int>();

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
            .Select(field => new MoePartTimeStudentAssistantAvgSalaryValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new MoePartTimeStudentAssistantAvgSalaryImportException(missing);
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
        catch (MoePartTimeStudentAssistantAvgSalaryImportException)
        {
            return false;
        }
    }
}
