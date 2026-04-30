using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class WebAddressHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<WebAddressField, string[]> Aliases =
        new Dictionary<WebAddressField, string[]>
        {
            [WebAddressField.Year] = ["年度", "學年度"],
            [WebAddressField.EstablishmentType] = ["設立別"],
            [WebAddressField.SchoolCategory] = ["學校類別"],
            [WebAddressField.UniversityId] = ["學校代碼", "學校統計處代碼"],
            [WebAddressField.UniversityName] = ["學校名稱"],
            [WebAddressField.WebAddress] = ["財務公告網址", "財務報表公告網址"],
        };

    private static readonly WebAddressField[] RequiredFields =
    [
        WebAddressField.Year,
        WebAddressField.UniversityId,
        WebAddressField.WebAddress,
    ];

    public static IReadOnlyDictionary<WebAddressField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<WebAddressField, int>();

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
