using System.Text.RegularExpressions;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class HeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<CashFlowsField, string[]> Aliases =
        new Dictionary<CashFlowsField, string[]>
        {
            [CashFlowsField.Year] = ["年度", "學年度"],
            [CashFlowsField.EstablishmentType] = ["設立別"],
            [CashFlowsField.SchoolCategory] = ["學校類別"],
            [CashFlowsField.UniversityId] = ["學校代碼", "學校統計處代碼"],
            [CashFlowsField.UniversityName] = ["學校名稱"],
            [CashFlowsField.AvailableFunds] = ["學校可用資金", "私立學校可用資金", "私立學校可用資金(單位:千元)"],
            [CashFlowsField.Business] = ["業務活動之淨現金流入(出)", "業務活動淨現金流入(出)", "營運活動淨現金流入(出)"],
            [CashFlowsField.Investment] = ["投資活動之淨現金流入(出)", "投資活動淨現金流入(出)"],
            [CashFlowsField.Financing] = ["融資活動之淨現金流入(出)", "融資活動淨現金流入(出)", "籌資活動淨現金流入(出)"],
            [CashFlowsField.RemittanceSpread] = ["匯率變動影響數"],
            [CashFlowsField.Total] = ["合計", "小計"],
        };

    private static readonly CashFlowsField[] RequiredFields =
    [
        CashFlowsField.Year,
        CashFlowsField.UniversityId,
        CashFlowsField.AvailableFunds,
        CashFlowsField.Business,
        CashFlowsField.Investment,
        CashFlowsField.Financing,
        CashFlowsField.RemittanceSpread,
        CashFlowsField.Total,
    ];

    public static IReadOnlyDictionary<CashFlowsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(Normalize).ToArray();
        var map = new Dictionary<CashFlowsField, int>();

        foreach (var (field, aliases) in Aliases)
        {
            var normalizedAliases = aliases.Select(Normalize).ToArray();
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

    public static int CountKnownHeaders(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(Normalize).ToArray();
        return Aliases.Values
            .SelectMany(static aliases => aliases)
            .Select(Normalize)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count(alias => normalizedHeaders.Contains(alias, StringComparer.OrdinalIgnoreCase));
    }

    public static string Normalize(string value)
    {
        var normalized = value
            .Trim()
            .Replace('（', '(')
            .Replace('）', ')')
            .Replace('：', ':')
            .Replace(" ", string.Empty, StringComparison.Ordinal)
            .Replace("\u3000", string.Empty, StringComparison.Ordinal);

        return Regex.Replace(normalized, @"\s+", string.Empty);
    }
}
