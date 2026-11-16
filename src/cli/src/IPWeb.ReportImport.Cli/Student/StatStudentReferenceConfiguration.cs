namespace IPWeb.ReportImport.Cli.Student;

public sealed record StatStudentReferenceConfiguration(
    string OpendataConnectionString,
    string UlistConnectionString);

public sealed record StatStudentReferenceConfigurationIssue(
    string Code,
    string Message,
    string? Field);

public static class StatStudentReferenceConfigurationFactory
{
    public static bool TryCreate(
        string? opendataConnectionString,
        string? ulistConnectionString,
        out StatStudentReferenceConfiguration configuration,
        out StatStudentReferenceConfigurationIssue issue)
    {
        if (string.IsNullOrWhiteSpace(opendataConnectionString))
        {
            configuration = default!;
            issue = new(
                "ReferenceConnectionMissing",
                "ConnectionStrings:Opendata is required for university and education-system lookups.",
                "Opendata");
            return false;
        }

        // Report periods are resolved from Opendata (HEIP) SYS_RPT_MST like the legacy importer; Ulist is no longer required.
        configuration = new(
            opendataConnectionString.Trim(),
            ulistConnectionString?.Trim() ?? string.Empty);
        issue = default!;
        return true;
    }
}
