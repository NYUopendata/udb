using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class BalanceSheetHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<BalanceSheetField, string[]> Aliases =
        new Dictionary<BalanceSheetField, string[]>
        {
            [BalanceSheetField.Year] = ["年度", "學年度"],
            [BalanceSheetField.EstablishmentType] = ["設立別"],
            [BalanceSheetField.SchoolCategory] = ["學校類別"],
            [BalanceSheetField.UniversityId] = ["學校代碼", "學校統計處代碼"],
            [BalanceSheetField.UniversityName] = ["學校名稱"],
            [BalanceSheetField.Liabilities] = ["負債金額", "負債金額(單位:千元)"],
            [BalanceSheetField.Assets] = ["資產金額", "總資產金額", "總資產金額(單位:千元)"],
            [BalanceSheetField.BalancePercent] = ["負債占資產比率", "負債占資產比率%", "負債占總資產比率(%)"],
        };

    private static readonly BalanceSheetField[] RequiredFields =
    [
        BalanceSheetField.Year,
        BalanceSheetField.UniversityId,
        BalanceSheetField.Liabilities,
        BalanceSheetField.Assets,
        BalanceSheetField.BalancePercent,
    ];

    public static IReadOnlyDictionary<BalanceSheetField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<BalanceSheetField, int>();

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

    public static bool ShouldMultiplyPercentBy100(IReadOnlyList<string> headers, IReadOnlyDictionary<BalanceSheetField, int> map)
    {
        var header = headers[map[BalanceSheetField.BalancePercent]];
        return HeaderMapBuilder.Normalize(header)
            .Equals(HeaderMapBuilder.Normalize("負債占資產比率"), StringComparison.OrdinalIgnoreCase);
    }
}
