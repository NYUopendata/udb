using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public static class FinancialSituationHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<FinancialSituationField, string[]> Aliases =
        new Dictionary<FinancialSituationField, string[]>
        {
            [FinancialSituationField.Year] = ["查核年度", "檢查年度"],
            [FinancialSituationField.EstablishmentType] = ["設立別"],
            [FinancialSituationField.SchoolCategory] = ["學校類別"],
            [FinancialSituationField.UniversityId] = ["學校代碼", "學校統計處代碼"],
            [FinancialSituationField.UniversityName] = ["學校名稱"],
            [FinancialSituationField.AuditRange] = ["受查範圍(年度)", "受查範圍(學年度)"],
            [FinancialSituationField.NoneCount] = ["未發現重大異常情形"],
            [FinancialSituationField.ImproveCount] = ["建議改進事項(件)"],
            [FinancialSituationField.ReviseCount] = ["更正事項(件)"],
            [FinancialSituationField.RecoverCount] = ["收回事項(件)"],
            [FinancialSituationField.InquiryCount] = ["查明事項(件)"],
            [FinancialSituationField.OtherCount] = ["其他事項(件)"],
            [FinancialSituationField.TraceFactor] = ["本部持續追蹤改善結果說明", "本部持續追蹤\n改善結果說明"],
            [FinancialSituationField.Result] = ["結果", "持續追蹤改善結果說明"],
            [FinancialSituationField.Comment] = ["備註"],
            [FinancialSituationField.TrackingDetail] = ["須持續追蹤改善明細"],
            [FinancialSituationField.TrackingTotalCount] = ["須持續追蹤改善件數"],
        };

    private static readonly FinancialSituationField[] PublicRequiredFields =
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

    private static readonly FinancialSituationField[] PrivateCpaAuditRequiredFields =
    [
        FinancialSituationField.Year,
        FinancialSituationField.UniversityId,
        FinancialSituationField.AuditRange,
        FinancialSituationField.NoneCount,
        FinancialSituationField.TrackingDetail,
        FinancialSituationField.TrackingTotalCount,
        FinancialSituationField.Result,
    ];

    public static (IReadOnlyDictionary<FinancialSituationField, int> HeaderMap, FinancialSituationSourceProfile SourceProfile) Build(
        IReadOnlyList<string> headers)
    {
        var publicMap = BuildMap(headers);
        var publicMissing = MissingRequiredFields(publicMap, PublicRequiredFields);
        if (publicMissing.Length == 0)
        {
            return (publicMap, FinancialSituationSourceProfile.PublicFinancialSituation);
        }

        var privateMissing = MissingRequiredFields(publicMap, PrivateCpaAuditRequiredFields);
        if (privateMissing.Length == 0)
        {
            return (publicMap, FinancialSituationSourceProfile.PrivateCpaAudit);
        }

        throw new AccountingImportException(ToMissingHeaderIssues(publicMissing));
    }

    private static IReadOnlyDictionary<FinancialSituationField, int> BuildMap(IReadOnlyList<string> headers)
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

        return map;
    }

    private static FinancialSituationField[] MissingRequiredFields(
        IReadOnlyDictionary<FinancialSituationField, int> map,
        IReadOnlyList<FinancialSituationField> requiredFields)
        => requiredFields.Where(field => !map.ContainsKey(field)).ToArray();

    private static ValidationIssue[] ToMissingHeaderIssues(IEnumerable<FinancialSituationField> missing)
        => missing
            .Select(field => new ValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();
}
