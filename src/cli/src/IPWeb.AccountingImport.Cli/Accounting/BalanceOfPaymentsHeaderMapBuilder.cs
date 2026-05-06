using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class BalanceOfPaymentsHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<BalanceOfPaymentsField, string[]> Aliases =
        new Dictionary<BalanceOfPaymentsField, string[]>
        {
            [BalanceOfPaymentsField.Year] = ["年度", "學年度"],
            [BalanceOfPaymentsField.EstablishmentType] = ["設立別"],
            [BalanceOfPaymentsField.SchoolCategory] = ["學校類別"],
            [BalanceOfPaymentsField.UniversityId] = ["學校代碼", "學校統計處代碼"],
            [BalanceOfPaymentsField.UniversityName] = ["學校名稱"],
            [BalanceOfPaymentsField.Income] = ["各項收入"],
            [BalanceOfPaymentsField.Expenditure] = ["各項支出"],
            [BalanceOfPaymentsField.SurplusOrDeficit] = ["本期餘絀"],
            [BalanceOfPaymentsField.AccumulatedProfitAndLoss] = ["累積餘絀"],
        };

    private static readonly BalanceOfPaymentsField[] RequiredFields =
    [
        BalanceOfPaymentsField.Year,
        BalanceOfPaymentsField.UniversityId,
        BalanceOfPaymentsField.Income,
        BalanceOfPaymentsField.Expenditure,
        BalanceOfPaymentsField.SurplusOrDeficit,
        BalanceOfPaymentsField.AccumulatedProfitAndLoss,
    ];

    public static IReadOnlyDictionary<BalanceOfPaymentsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<BalanceOfPaymentsField, int>();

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
}
