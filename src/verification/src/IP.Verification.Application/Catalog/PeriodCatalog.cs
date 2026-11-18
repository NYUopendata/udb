namespace IP.Verification.Application.Catalog;

// Period eligibility is source-owned. Stage dates are explicit management input, never inferred from year/semester.
public sealed record PeriodCatalogEntry(string Name, string Revision, bool Active);
public interface IPeriodCatalog
{
    Task<PeriodCatalogEntry?> FindAsync(string periodName, CancellationToken cancellationToken);
}
public sealed class UnconfiguredPeriodCatalog : IPeriodCatalog
{
    public Task<PeriodCatalogEntry?> FindAsync(string periodName, CancellationToken cancellationToken)
        => throw new CatalogUnavailableException();
}
