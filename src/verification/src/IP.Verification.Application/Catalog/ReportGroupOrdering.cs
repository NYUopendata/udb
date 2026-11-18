namespace IP.Verification.Application.Catalog;

// Server-side catalog projection for the exact requested report names, never client-supplied.
// Group order is catalog-owned; per-period report order is ReportConfig.DisplayOrder.
public sealed record ReportGroupOrder(string Report, int? GroupOrder);
public sealed record ReportGroupOrderingSnapshot(string Period, string Revision, DateTimeOffset ObservedAt,
    IReadOnlyList<ReportGroupOrder>? Entries);
public interface IReportGroupOrderingSource
{
    Task<ReportGroupOrderingSnapshot?> ReadAsync(string period, IReadOnlyList<string> reports, CancellationToken cancellationToken);
}
public sealed class UnconfiguredReportGroupOrderingSource : IReportGroupOrderingSource
{
    public Task<ReportGroupOrderingSnapshot?> ReadAsync(string period, IReadOnlyList<string> reports, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<ReportGroupOrderingSnapshot?>(null);
    }
}
