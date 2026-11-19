using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed class LegacyConsolidatedCatalogTests
{
    [Fact]
    public async Task Active_current_report_is_selectable_for_both_legacy_stages()
    {
        var key = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CATALOG") ?? throw new InvalidOperationException("Catalog required.");
        var id = new LegacyResourceIdentifier().Encode(key);
        var result = await Catalog().FindAsync("verificationPeriods/" + id, "reports/" + id, CancellationToken.None);
        Assert.NotNull(result);
        Assert.True(result.PeriodActive);
        Assert.True(result.ReportSelectable);
        Assert.Equal(new[] { "first", "second" }, result.AllowedStages);
        Assert.False(string.IsNullOrWhiteSpace(result.Revision));
    }

    [Fact]
    public async Task Report_without_publication_selection_is_visible_but_ineligible_for_creation()
    {
        var period = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CATALOG") ?? throw new InvalidOperationException("Catalog required.");
        var report = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_HTTP_REPORT") ?? throw new InvalidOperationException("Report required.");
        var ids = new LegacyResourceIdentifier();
        var result = await Catalog().FindAsync("verificationPeriods/" + ids.Encode(period), "reports/" + ids.Encode(report), CancellationToken.None);
        Assert.NotNull(result);
        Assert.True(result.PeriodActive);
        Assert.False(result.ReportSelectable);
    }

    private LegacyConsolidatedConfigurationCatalog Catalog() => new(new(
        Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") ?? throw new InvalidOperationException("SQL connection required."),
        Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? throw new InvalidOperationException("SQL machine required.")));
}
