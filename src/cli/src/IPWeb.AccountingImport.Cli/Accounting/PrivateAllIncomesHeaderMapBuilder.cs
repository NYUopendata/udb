using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class PrivateAllIncomesHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<PrivateAllIncomesField, string[]> Aliases =
        new Dictionary<PrivateAllIncomesField, string[]>
        {
            [PrivateAllIncomesField.Year] = ["年度", "學年度"],
            [PrivateAllIncomesField.EstablishmentType] = ["設立別"],
            [PrivateAllIncomesField.SchoolCategory] = ["學校類別"],
            [PrivateAllIncomesField.UniversityId] = ["學校代碼", "學校統計處代碼"],
            [PrivateAllIncomesField.UniversityName] = ["學校名稱"],
            [PrivateAllIncomesField.TuitionAmount] = ["學雜費收入金額"],
            [PrivateAllIncomesField.TuitionPercent] = ["學雜費收入%"],
            [PrivateAllIncomesField.IndustryAmount] = ["推廣及產學收入金額"],
            [PrivateAllIncomesField.IndustryPercent] = ["推廣及產學收入%"],
            [PrivateAllIncomesField.GrantsAmount] = ["補助收入金額"],
            [PrivateAllIncomesField.GrantsPercent] = ["補助收入%"],
            [PrivateAllIncomesField.ReceivedAmount] = ["受贈收入金額"],
            [PrivateAllIncomesField.ReceivedPercent] = ["受贈收入%"],
            [PrivateAllIncomesField.InterestAmount] = ["利息收入金額"],
            [PrivateAllIncomesField.InterestPercent] = ["利息收入%"],
            [PrivateAllIncomesField.InvestAmount] = ["投資、基金及附屬機構收益金額"],
            [PrivateAllIncomesField.InvestPercent] = ["投資、基金及附屬機構收益%"],
            [PrivateAllIncomesField.OtherAmount] = ["其他收入金額"],
            [PrivateAllIncomesField.OtherPercent] = ["其他收入%"],
            [PrivateAllIncomesField.TotalAmount] = ["合計金額"],
            [PrivateAllIncomesField.TotalPercent] = ["合計%"],
        };

    private static readonly PrivateAllIncomesField[] RequiredFields =
    [
        PrivateAllIncomesField.Year,
        PrivateAllIncomesField.UniversityId,
        PrivateAllIncomesField.TuitionAmount,
        PrivateAllIncomesField.TuitionPercent,
        PrivateAllIncomesField.IndustryAmount,
        PrivateAllIncomesField.IndustryPercent,
        PrivateAllIncomesField.GrantsAmount,
        PrivateAllIncomesField.GrantsPercent,
        PrivateAllIncomesField.ReceivedAmount,
        PrivateAllIncomesField.ReceivedPercent,
        PrivateAllIncomesField.InterestAmount,
        PrivateAllIncomesField.InterestPercent,
        PrivateAllIncomesField.InvestAmount,
        PrivateAllIncomesField.InvestPercent,
        PrivateAllIncomesField.OtherAmount,
        PrivateAllIncomesField.OtherPercent,
        PrivateAllIncomesField.TotalAmount,
        PrivateAllIncomesField.TotalPercent,
    ];

    public static IReadOnlyDictionary<PrivateAllIncomesField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<PrivateAllIncomesField, int>();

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
