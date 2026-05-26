using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class MoePartTimeStudentAssistantHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<MoePartTimeStudentAssistantField, string[]> Aliases =
        new Dictionary<MoePartTimeStudentAssistantField, string[]>
        {
            [MoePartTimeStudentAssistantField.Year] = ["學年度", "年度"],
            [MoePartTimeStudentAssistantField.UniversityId] = ["學校代碼", "學校統計處代碼", "學校代號"],
            [MoePartTimeStudentAssistantField.AwardCount] =
            [
                "獎助生人數",
                "獎助生人數(含研究獎助生、附服務負擔助學生)",
            ],
            [MoePartTimeStudentAssistantField.LaborCount] =
            [
                "勞僱型學生兼任助理人數",
                "勞僱型學生兼任助理人數(含研究助理、教學助理、工讀生)",
            ],
        };

    private static readonly MoePartTimeStudentAssistantField[] RequiredFields =
    [
        MoePartTimeStudentAssistantField.Year,
        MoePartTimeStudentAssistantField.UniversityId,
        MoePartTimeStudentAssistantField.AwardCount,
        MoePartTimeStudentAssistantField.LaborCount,
    ];

    public static IReadOnlyDictionary<MoePartTimeStudentAssistantField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<MoePartTimeStudentAssistantField, int>();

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
            .Select(field => new MoePartTimeStudentAssistantValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new MoePartTimeStudentAssistantImportException(missing);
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
        catch (MoePartTimeStudentAssistantImportException)
        {
            return false;
        }
    }
}
