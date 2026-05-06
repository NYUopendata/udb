using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class PrivateCurrentExpenditureHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<PrivateCurrentExpenditureField, string[]> Aliases =
        new Dictionary<PrivateCurrentExpenditureField, string[]>
        {
            [PrivateCurrentExpenditureField.Year] = ["年度", "學年度"],
            [PrivateCurrentExpenditureField.EstablishmentType] = ["設立別"],
            [PrivateCurrentExpenditureField.SchoolCategory] = ["學校類別"],
            [PrivateCurrentExpenditureField.UniversityId] = ["學校代碼", "學校統計處代碼"],
            [PrivateCurrentExpenditureField.UniversityName] = ["學校名稱"],
            [PrivateCurrentExpenditureField.PersonnelAmount] = ["人事費支出(含退休撫卹+超額年金)金額"],
            [PrivateCurrentExpenditureField.PersonnelPercent] = ["人事費支出(含退休撫卹+超額年金)%"],
            [PrivateCurrentExpenditureField.AgencyAmount] = ["業務費(不含折舊及攤銷)金額"],
            [PrivateCurrentExpenditureField.AgencyPercent] = ["業務費(不含折舊及攤銷)%"],
            [PrivateCurrentExpenditureField.DepreciationAmount] = ["折舊及攤銷金額"],
            [PrivateCurrentExpenditureField.DepreciationPercent] = ["折舊及攤銷%"],
            [PrivateCurrentExpenditureField.ScholarshipAmount] = ["獎學金支出金額"],
            [PrivateCurrentExpenditureField.ScholarshipPercent] = ["獎學金支出%"],
            [PrivateCurrentExpenditureField.SubsidizeAmount] = ["補助弱勢清寒學生之助學性支出金額"],
            [PrivateCurrentExpenditureField.SubsidizePercent] = ["補助弱勢清寒學生之助學性支出%"],
            [PrivateCurrentExpenditureField.MaintenanceAmount] = ["建築物及設備之維護費用金額"],
            [PrivateCurrentExpenditureField.MaintenancePercent] = ["建築物及設備之維護費用%"],
            [PrivateCurrentExpenditureField.InterestExpenseAmount] = ["利息費用金額"],
            [PrivateCurrentExpenditureField.InterestExpensePercent] = ["利息費用%"],
            [PrivateCurrentExpenditureField.InvestmentLossAmount] = ["各項投資、基金及附屬機構損失金額"],
            [PrivateCurrentExpenditureField.InvestmentLossPercent] = ["各項投資、基金及附屬機構損失%"],
            [PrivateCurrentExpenditureField.OtherAmount] = ["其他校務支出金額"],
            [PrivateCurrentExpenditureField.OtherPercent] = ["其他校務支出%"],
            [PrivateCurrentExpenditureField.TotalAmount] = ["合計金額"],
            [PrivateCurrentExpenditureField.TotalPercent] = ["合計%"],
        };

    private static readonly PrivateCurrentExpenditureField[] RequiredFields =
    [
        PrivateCurrentExpenditureField.Year,
        PrivateCurrentExpenditureField.UniversityId,
        PrivateCurrentExpenditureField.PersonnelAmount,
        PrivateCurrentExpenditureField.PersonnelPercent,
        PrivateCurrentExpenditureField.AgencyAmount,
        PrivateCurrentExpenditureField.AgencyPercent,
        PrivateCurrentExpenditureField.DepreciationAmount,
        PrivateCurrentExpenditureField.DepreciationPercent,
        PrivateCurrentExpenditureField.ScholarshipAmount,
        PrivateCurrentExpenditureField.ScholarshipPercent,
        PrivateCurrentExpenditureField.SubsidizeAmount,
        PrivateCurrentExpenditureField.SubsidizePercent,
        PrivateCurrentExpenditureField.MaintenanceAmount,
        PrivateCurrentExpenditureField.MaintenancePercent,
        PrivateCurrentExpenditureField.InterestExpenseAmount,
        PrivateCurrentExpenditureField.InterestExpensePercent,
        PrivateCurrentExpenditureField.InvestmentLossAmount,
        PrivateCurrentExpenditureField.InvestmentLossPercent,
        PrivateCurrentExpenditureField.OtherAmount,
        PrivateCurrentExpenditureField.OtherPercent,
        PrivateCurrentExpenditureField.TotalAmount,
        PrivateCurrentExpenditureField.TotalPercent,
    ];

    public static IReadOnlyDictionary<PrivateCurrentExpenditureField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<PrivateCurrentExpenditureField, int>();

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
