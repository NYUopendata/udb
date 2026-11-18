namespace IP.Verification.Application.Catalog;

// A server adapter must bind both canonical names to authoritative source identities and revision.
// This snapshot is never accepted from a client request.
public sealed record ConfigurationCatalogEntry(string PeriodName, string ReportName, string Revision,
    bool PeriodActive, bool ReportSelectable, IReadOnlyList<string> AllowedStages);
public interface IConfigurationCatalog
{
    Task<ConfigurationCatalogEntry?> FindAsync(string periodName, string reportName, CancellationToken cancellationToken);
}
public sealed class CatalogUnavailableException : Exception
{
    public CatalogUnavailableException() : base("Verification configuration catalog is unavailable.") { }
}
public sealed class UnconfiguredConfigurationCatalog : IConfigurationCatalog
{
    public Task<ConfigurationCatalogEntry?> FindAsync(string periodName, string reportName, CancellationToken cancellationToken)
        => throw new CatalogUnavailableException();
}
