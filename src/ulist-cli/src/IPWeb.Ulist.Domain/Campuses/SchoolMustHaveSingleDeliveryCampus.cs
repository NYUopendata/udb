namespace IPWeb.Ulist.Domain.Campuses;

/// <summary>每校恰好一筆公函發送地為Y；唯一確認後其餘為N，無法確認時整校待處理。</summary>
public sealed class SchoolMustHaveSingleDeliveryCampus
{
    public IReadOnlyList<CampusDeliveryResult> Apply(IReadOnlyList<CampusDeliveryResult> candidates)
    {
        var output = candidates.ToArray();
        foreach (var school in candidates.Select((row, index) => (row, index))
                     .GroupBy(item => (item.row.Input.Provider, item.row.Input.SchoolId)))
        {
            var selected = school.Where(item => item.row.DeliveryFlag == "Y").ToArray();
            if (selected.Length != 1)
            {
                var issue = selected.Length == 0 ? "SchoolDeliveryCampusMissing" : "SchoolDeliveryCampusMultiple";
                foreach (var (row, index) in school)
                    output[index] = row with { Status = "Unresolved", DeliveryFlag = null,
                        IssueCode = issue, BaselineIssueCode = row.IssueCode };
                continue;
            }
            var selectedId = selected[0].row.Input.SourceRowId;
            foreach (var (row, index) in school)
            {
                if (row.Input.SourceRowId == selectedId || row.DeliveryFlag == "N")
                    output[index] = row with { ConfirmedDeliverySourceRowId = selectedId };
                else
                    output[index] = row with { Status = "DerivedNonDelivery", DeliveryFlag = "N", IssueCode = null,
                        BaselineIssueCode = row.IssueCode, ConfirmedDeliverySourceRowId = selectedId };
            }
        }
        return Array.AsReadOnly(output);
    }
}
