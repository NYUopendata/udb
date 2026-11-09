using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.ReportImport.Cli.CommandLine;

internal static class PersistenceTargetPolicy
{
    public static bool TryValidate(ReportPersistenceTarget target, out ValidationIssue issue)
    {
        var settings = CliSettings.LoadDefault();
        if (settings.IsTargetAllowed(target))
        {
            issue = default!;
            return true;
        }

        issue = new(
            "PersistenceTargetNotAllowed",
            $"The active environment '{settings.EnvironmentName}' does not allow --target {target.ToString().ToLowerInvariant()}.",
            null,
            null);
        return false;
    }
}
