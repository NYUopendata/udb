namespace IPWeb.ReportImport.Cli.Student;

public static class StatStudentDataSource
{
    public const string Default = "STAT";

    public static bool TryNormalize(string? value, out string dataSource)
    {
        var normalized = string.IsNullOrWhiteSpace(value)
            ? Default
            : value.Trim().ToUpperInvariant();

        if (normalized is "STAT" or "TVEDB" or "HEDB")
        {
            dataSource = normalized;
            return true;
        }

        dataSource = Default;
        return false;
    }
}
