using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class TuitionsFeesIncomeHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<TuitionsFeesIncomeField, string[]> Aliases =
        new Dictionary<TuitionsFeesIncomeField, string[]>
        {
            [TuitionsFeesIncomeField.Year] = ["年度", "學年度"],
            [TuitionsFeesIncomeField.EstablishmentType] = ["設立別"],
            [TuitionsFeesIncomeField.SchoolCategory] = ["學校類別"],
            [TuitionsFeesIncomeField.UniversityId] = ["學校代碼", "學校統計處代碼"],
            [TuitionsFeesIncomeField.UniversityName] = ["學校名稱"],
            [TuitionsFeesIncomeField.TuitionIncome] = ["學雜費收入", "學雜費收入(單位:千元)"],
            [TuitionsFeesIncomeField.TotalIncome] = ["總收入", "業務總收入(總收入)", "業務總收入(總收入)(單位:千元)"],
            [TuitionsFeesIncomeField.IncomePercent] = ["學雜費收入占總收入比率", "學雜費收入占總收入比率%", "學雜費收入占總收入之比率(%)"],
        };

    private static readonly TuitionsFeesIncomeField[] RequiredFields =
    [
        TuitionsFeesIncomeField.Year,
        TuitionsFeesIncomeField.UniversityId,
        TuitionsFeesIncomeField.TuitionIncome,
        TuitionsFeesIncomeField.TotalIncome,
        TuitionsFeesIncomeField.IncomePercent,
    ];

    public static IReadOnlyDictionary<TuitionsFeesIncomeField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<TuitionsFeesIncomeField, int>();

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

    public static bool ShouldMultiplyPercentBy100(IReadOnlyList<string> headers, IReadOnlyDictionary<TuitionsFeesIncomeField, int> map)
    {
        var header = headers[map[TuitionsFeesIncomeField.IncomePercent]];
        return HeaderMapBuilder.Normalize(header)
            .Equals(HeaderMapBuilder.Normalize("學雜費收入占總收入比率"), StringComparison.OrdinalIgnoreCase);
    }
}
