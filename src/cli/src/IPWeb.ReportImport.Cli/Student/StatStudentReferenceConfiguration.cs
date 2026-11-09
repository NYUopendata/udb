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

        if (string.IsNullOrWhiteSpace(ulistConnectionString))
        {
            configuration = default!;
            issue = new(
                "ReferenceConnectionMissing",
                "ConnectionStrings:Ulist is required for report-period (SYS_B_PERIOD) lookup.",
                "Ulist");
            return false;
        }

        configuration = new(
            opendataConnectionString.Trim(),
            ulistConnectionString.Trim());
        issue = default!;
        return true;
    }
}
