using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class PrivateCapitalExpenditureHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<PrivateCapitalExpenditureField, string[]> Aliases =
        new Dictionary<PrivateCapitalExpenditureField, string[]>
        {
            [PrivateCapitalExpenditureField.Year] = ["年度", "學年度"],
            [PrivateCapitalExpenditureField.EstablishmentType] = ["設立別"],
            [PrivateCapitalExpenditureField.SchoolCategory] = ["學校類別"],
            [PrivateCapitalExpenditureField.UniversityId] = ["學校代碼", "學校統計處代碼"],
            [PrivateCapitalExpenditureField.UniversityName] = ["學校名稱"],
            [PrivateCapitalExpenditureField.EquipmentAmount] = ["機械儀器及設備"],
            [PrivateCapitalExpenditureField.LibearyAmount] = ["圖書及博物"],
            [PrivateCapitalExpenditureField.IntangibleAmount] = ["無形資產"],
            [PrivateCapitalExpenditureField.LandAmount] = ["土地及土地改良物"],
            [PrivateCapitalExpenditureField.BuildingAmount] = ["房屋及建築"],
            [PrivateCapitalExpenditureField.OtherAmount] = ["其他動產及不動產"],
            [PrivateCapitalExpenditureField.TotalAmount] = ["合計"],
        };

    private static readonly PrivateCapitalExpenditureField[] RequiredFields =
    [
        PrivateCapitalExpenditureField.Year,
        PrivateCapitalExpenditureField.UniversityId,
        PrivateCapitalExpenditureField.EquipmentAmount,
        PrivateCapitalExpenditureField.LibearyAmount,
        PrivateCapitalExpenditureField.IntangibleAmount,
        PrivateCapitalExpenditureField.LandAmount,
        PrivateCapitalExpenditureField.BuildingAmount,
        PrivateCapitalExpenditureField.OtherAmount,
        PrivateCapitalExpenditureField.TotalAmount,
    ];

    public static IReadOnlyDictionary<PrivateCapitalExpenditureField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<PrivateCapitalExpenditureField, int>();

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
