using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdInternationalUniversityCooperationHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<SirdInternationalUniversityCooperationField, string[]> Aliases =
        new Dictionary<SirdInternationalUniversityCooperationField, string[]>
        {
            [SirdInternationalUniversityCooperationField.Year] = ["學年度", "年度"],
            [SirdInternationalUniversityCooperationField.UniversityId] = ["學校代碼", "學校代碼(統計處)", "學校代號"],
            [SirdInternationalUniversityCooperationField.UniversityName] = ["學校名稱"],
            [SirdInternationalUniversityCooperationField.NationId] = ["國別代碼", "合作國別(地區)代碼"],
            [SirdInternationalUniversityCooperationField.NationName] = ["國別名稱", "合作國別(地區)"],
            [SirdInternationalUniversityCooperationField.PartnerCount] = ["姊妹校數", "與國外及兩岸大學建立姊妹校數"],
            [SirdInternationalUniversityCooperationField.DualDegreeCount] = ["雙聯學制學校數", "建立跨國學位合作(雙聯學制)學校數"],
            [SirdInternationalUniversityCooperationField.ExchangeProgrammeCount] = ["交流計畫件數", "與國外及兩岸學校進行學術合作交流計畫-件數"],
            [SirdInternationalUniversityCooperationField.ExchangeProgrammeAmount] = ["交流計畫金額", "與國外及兩岸學校進行學術合作交流計畫-金額"],
        };

    private static readonly SirdInternationalUniversityCooperationField[] RequiredFields =
    [
        SirdInternationalUniversityCooperationField.Year,
        SirdInternationalUniversityCooperationField.UniversityId,
        SirdInternationalUniversityCooperationField.NationId,
        SirdInternationalUniversityCooperationField.PartnerCount,
        SirdInternationalUniversityCooperationField.DualDegreeCount,
        SirdInternationalUniversityCooperationField.ExchangeProgrammeCount,
        SirdInternationalUniversityCooperationField.ExchangeProgrammeAmount,
    ];

    public static IReadOnlyList<string> GroupedHeaders =>
    [
        "學年度",
        "學校代碼",
        "學校名稱",
        "國別代碼",
        "國別名稱",
        "姊妹校數",
        "雙聯學制學校數",
        "交流計畫件數",
        "交流計畫金額",
    ];

    public static IReadOnlyDictionary<SirdInternationalUniversityCooperationField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<SirdInternationalUniversityCooperationField, int>();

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
            .Select(field => new SirdInternationalUniversityCooperationValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new SirdInternationalUniversityCooperationImportException(missing);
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
        catch (SirdInternationalUniversityCooperationImportException)
        {
            return false;
        }
    }
}
