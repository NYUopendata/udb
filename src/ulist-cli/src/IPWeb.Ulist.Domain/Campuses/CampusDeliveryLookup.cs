namespace IPWeb.Ulist.Domain.Campuses;

public sealed record CampusInput(string SourceRowId, string Provider, string SchoolId,
    string? Name, string? Address, string? DeliveryFlag);

/// <param name="Category">Baseline campus category id (SYS_B_UNIVERSITY_AREA.UNIVERSITY_TYPE, 0=校本部); read-only
/// context for the pre-import compensation step, not used by the delivery lookup.</param>
/// <param name="Detail">Other baseline campus fields, used only by the pre-import compensation step.</param>
public sealed record CampusBaselineRow(string Provider, string SchoolId, string? Name,
    string? Address, string? DeliveryFlag, string UniversityKey, string CampusKey, string? Category = null,
    CampusBaselineDetail? Detail = null);

public sealed record CampusBaselineDetail(string? PostalCode, string? CountyId, string? CountyName, string? ThirdDistrict,
    string? PhoneArea, string? Phone, string? Extension, string? FaxArea, string? Fax);

public sealed record CampusDeliveryResult(CampusInput Input, string Status, string? DeliveryFlag,
    string? IssueCode, string? BaselineUniversityKey = null, string? BaselineCampusKey = null,
    string? BaselineIssueCode = null, string? ConfirmedDeliverySourceRowId = null);

/// <summary>使用一次載入的校區清單比對公函發送地；校區分類不參與旗標推算。</summary>
public sealed class CampusDeliveryLookup
{
    private readonly Dictionary<(string, string, string?, string?), CampusBaselineRow[]> _rows;

    public CampusDeliveryLookup(IEnumerable<CampusBaselineRow> rows)
    {
        _rows = rows.GroupBy(r => (r.Provider, r.SchoolId, r.Name, r.Address))
            .ToDictionary(g => g.Key, g => g.ToArray());
    }

    public CampusDeliveryResult Apply(CampusInput input)
    {
        if (!Missing(input.DeliveryFlag))
            return new(input, "SourceValuePreserved", input.DeliveryFlag, null);
        if (Missing(input.Provider) || Missing(input.SchoolId) || Missing(input.Name) || Missing(input.Address))
            return Unresolved(input, "CampusMatchKeyMissing");
        if (!_rows.TryGetValue((input.Provider, input.SchoolId, input.Name, input.Address), out var matches))
            return Unresolved(input, "CampusBaselineNotMatched");
        if (matches.Length != 1)
            return Unresolved(input, "CampusBaselineAmbiguous");
        var previous = matches[0];
        if (previous.DeliveryFlag is not ("Y" or "N"))
            return Unresolved(input, "CampusBaselineInvalidFlag");
        return new(input, "Filled", previous.DeliveryFlag, null, previous.UniversityKey, previous.CampusKey);
    }

    private static bool Missing(string? value) => value is null or "" or "-";
    private static CampusDeliveryResult Unresolved(CampusInput input, string issue) =>
        new(input, "Unresolved", input.DeliveryFlag, issue);
}
