using IPWeb.Ulist.Domain.Campuses;
namespace IPWeb.Ulist.Application;

public sealed record CampusQueryScope(int? Year = null, int? Semester = null);
public sealed record CampusSnapshot(int Year, int Semester, string Section, string PeriodKey,
    IReadOnlyList<CampusBaselineRow> Rows);

public interface ICampusQueryService
{
    Task<CampusSnapshot> ReadPublishedSecondAsync(CampusQueryScope scope, CancellationToken cancellationToken);
}

public sealed record CampusComparison(CampusSnapshot Baseline, IReadOnlyList<CampusDeliveryResult> Rows);

/// <summary>整批只查詢一次基準清單，再於記憶體套用每筆來源校區的補值規則。</summary>
public sealed class CompareCampusDeliveryService(ICampusQueryService query)
{
    public async Task<CampusComparison> ExecuteAsync(IEnumerable<CampusInput> inputs, CampusQueryScope scope,
        CancellationToken cancellationToken = default)
    {
        var rows = inputs.ToArray();
        if (rows.Select(r => r.SourceRowId).Distinct(StringComparer.Ordinal).Count() != rows.Length)
            throw new ArgumentException("DuplicateSourceRowId", nameof(inputs));
        var snapshot = await query.ReadPublishedSecondAsync(scope, cancellationToken);
        if (snapshot.Section != "second" || (scope.Year is { } year && snapshot.Year != year) ||
            (scope.Semester is { } semester && snapshot.Semester != semester))
            throw new InvalidOperationException("CampusBaselineScopeMismatch");
        var lookup = new CampusDeliveryLookup(snapshot.Rows);
        var results = rows.Select(lookup.Apply).ToArray();
        return new(snapshot, new SchoolMustHaveSingleDeliveryCampus().Apply(results));
    }
}
