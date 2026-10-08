using System.Data.Common;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.CommandLine;

public static class TeacherEmploymentCounselorCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Contains("--help"))
        {
            output.WriteLine("Usage: teacher-employment-counselor import --tech-file <normalized.xlsx> --tech-manifest <manifest.json> --hedb-file <normalized.xlsx> --hedb-manifest <manifest.json> --config <normalization.json> --target json|mssql [--output <new.json> for json preview only]");
            return 0;
        }
        if (args.Length < 2 || args[1] != "import") return Usage(error, "Unsupported teacher employment counselor command.");
        var allowed = new HashSet<string>(["--tech-file", "--tech-manifest", "--hedb-file",
            "--hedb-manifest", "--config", "--target", "--output"], StringComparer.OrdinalIgnoreCase);
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 2; i < args.Length; i += 2)
        {
            if (i + 1 >= args.Length || !allowed.Contains(args[i])
                || args[i + 1].StartsWith("--", StringComparison.Ordinal)
                || !values.TryAdd(args[i], args[i + 1]))
                return Usage(error, "Unknown, duplicate, or incomplete option.");
        }
        if (!values.TryGetValue("--tech-file", out var techFile)
            || !values.TryGetValue("--tech-manifest", out var techManifest)
            || !values.TryGetValue("--hedb-file", out var hedbFile)
            || !values.TryGetValue("--hedb-manifest", out var hedbManifest)
            || !values.TryGetValue("--config", out var config)
            || !values.TryGetValue("--target", out var target)
            || target is not ("json" or "mssql"))
            return Usage(error, "Both source file/manifest pairs, --config, and --target are required.");
        if (target == "mssql" && values.ContainsKey("--output"))
            return Usage(error, "MSSQL process result is written to stdout; --output is only valid for JSON preview.");
        var policyTarget = target == "mssql" ? ReportPersistenceTarget.Mssql : ReportPersistenceTarget.Json;
        if (!PersistenceTargetPolicy.TryValidate(policyTarget, out var targetIssue))
            return Fail(output, targetIssue.Code, targetIssue.Message);
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
            return Fail(output, "ReferenceLookupUnavailable", "ConnectionStrings:Opendata is required.");
        try
        {
            var factory = new SqlConnectionFactory(connectionString);
            var boundary = new TeacherEmploymentCounselorContractBoundary();
            var importer = new TeacherEmploymentCounselorImporter(
                new TeacherClassHourWorksheetReader(), boundary,
                new TeacherEmploymentCounselorBatchBoundary(),
                new DapperUniversityQueryService(factory),
                new DapperTeacherClassHourReportMasterQuery(factory),
                target == "mssql" ? new SqlTeacherEmploymentCounselorPersistence(
                    new SqlAccountingDbContextFactory(connectionString),
                    new DapperSysSequenceService(),
                    new TeacherEmploymentCounselorTableGateway(), boundary) : null);
            var result = importer.Import(techFile, techManifest, hedbFile, hedbManifest,
                config, target, values.GetValueOrDefault("--output"));
            output.WriteLine(result.Json);
            return result.ExitCode;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException
            or UnauthorizedAccessException or JsonException or ArgumentException or FormatException or DbException)
        { return Fail(output, "TeacherEmploymentCounselorImportFailed", ex.Message); }
    }

    private static int Usage(TextWriter error, string message) { error.WriteLine(message); return 64; }
    private static int Fail(TextWriter output, string code, string message)
    { output.WriteLine(JsonSerializer.Serialize(new { success = false, code, message })); return 2; }
}
