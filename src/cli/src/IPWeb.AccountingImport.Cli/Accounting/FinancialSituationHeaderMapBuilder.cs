using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class FinancialSituationHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<FinancialSituationField, string[]> Aliases =
        new Dictionary<FinancialSituationField, string[]>
        {
            [FinancialSituationField.Year] = ["查核年度"],
            [FinancialSituationField.EstablishmentType] = ["設立別"],
            [FinancialSituationField.SchoolCategory] = ["學校類別"],
            [FinancialSituationField.UniversityId] = ["學校代碼", "學校統計處代碼"],
            [FinancialSituationField.UniversityName] = ["學校名稱"],
            [FinancialSituationField.AuditRange] = ["受查範圍(年度)"],
            [FinancialSituationField.NoneCount] = ["未發現重大異常情形"],
            [FinancialSituationField.ImproveCount] = ["建議改進事項(件)"],
            [FinancialSituationField.ReviseCount] = ["更正事項(件)"],
            [FinancialSituationField.RecoverCount] = ["收回事項(件)"],
            [FinancialSituationField.InquiryCount] = ["查明事項(件)"],
            [FinancialSituationField.OtherCount] = ["其他事項(件)"],
            [FinancialSituationField.TraceFactor] = ["本部持續追蹤改善結果說明", "本部持續追蹤\n改善結果說明"],
            [FinancialSituationField.Result] = ["結果"],
            [FinancialSituationField.Comment] = ["備註"],
        };

    private static readonly FinancialSituationField[] RequiredFields =
    [
        FinancialSituationField.Year,
        FinancialSituationField.UniversityId,
        FinancialSituationField.AuditRange,
        FinancialSituationField.NoneCount,
        FinancialSituationField.ImproveCount,
        FinancialSituationField.ReviseCount,
        FinancialSituationField.RecoverCount,
        FinancialSituationField.InquiryCount,
        FinancialSituationField.OtherCount,
        FinancialSituationField.TraceFactor,
    ];

    public static IReadOnlyDictionary<FinancialSituationField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<FinancialSituationField, int>();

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
            .Select(field => new ValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new CashFlowsImportException(missing);
        }

        return map;
    }
}
