using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class RelatedRatioHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<RelatedRatioField, string[]> Aliases =
        new Dictionary<RelatedRatioField, string[]>
        {
            [RelatedRatioField.Year] = ["年度", "學年度"],
            [RelatedRatioField.EstablishmentType] = ["設立別"],
            [RelatedRatioField.SchoolCategory] = ["學校類別"],
            [RelatedRatioField.UniversityId] = ["學校代碼", "學校統計處代碼"],
            [RelatedRatioField.FundName] = ["基金名稱"],
            [RelatedRatioField.TotalIncomePercent] = ["學雜費收入占總收入比率(%)", "學雜費收入占總收入比率100", "學雜費收入占總收入比率"],
            [RelatedRatioField.DebtsPercent] = ["負債占資產比率(%)", "負債占總資產比率(%)", "負債占資產比率100", "負債占資產比率"],
            [RelatedRatioField.QuickPercent] = ["速動比率(%)", "速動比率100", "速動比率"],
            [RelatedRatioField.CashFlowPercent] = ["營運活動淨現金流量占流動負債比率(%)", "營運活動淨現金流量占流動負債比率100", "營運活動淨現金流量占流動負債比率"],
        };

    private static readonly RelatedRatioField[] RequiredFields =
    [
        RelatedRatioField.Year,
        RelatedRatioField.UniversityId,
        RelatedRatioField.TotalIncomePercent,
        RelatedRatioField.DebtsPercent,
        RelatedRatioField.QuickPercent,
        RelatedRatioField.CashFlowPercent,
    ];

    public static IReadOnlyDictionary<RelatedRatioField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<RelatedRatioField, int>();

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
            throw new AccountingImportException(missing);
        }

        return map;
    }

    public static bool ShouldMultiplyPercentBy100(
        IReadOnlyList<string> headers,
        IReadOnlyDictionary<RelatedRatioField, int> map,
        RelatedRatioField field)
    {
        var header = headers[map[field]];
        return HeaderMapBuilder.Normalize(header).Contains("100", StringComparison.OrdinalIgnoreCase);
    }
}
