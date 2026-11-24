using System.Data.Common;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.ReportImport.Cli.CommandLine;

public static class TeacherPromotionCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Contains("--source")) return CurrentTeacherImportCommand.Run(args, output, error);
        if (args.Contains("--help"))
        {
            output.WriteLine("Usage: teacher-promotion import --tech-file <normalized.xlsx> --tech-manifest <manifest.json> --hedb-file <normalized.xlsx> --hedb-manifest <manifest.json> --config <normalization.json> --target json|mssql [--output <new.json>]");
            return 0;
        }
        if (args.Length < 2 || args[1] != "import") return Usage(error, "Unsupported teacher promotion command.");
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
            return Usage(error, "Two source file/manifest pairs, --config, and --target are required.");
        if (target == "json" && !values.ContainsKey("--output"))
            return Usage(error, "JSON output path is required.");
        if (target == "mssql" && values.ContainsKey("--output"))
            return Usage(error, "MSSQL does not accept --output.");
        var persistenceTarget = target == "mssql" ? ReportPersistenceTarget.Mssql : ReportPersistenceTarget.Json;
        if (!PersistenceTargetPolicy.TryValidate(persistenceTarget, out var targetIssue))
            return Fail(output, targetIssue.Code, targetIssue.Message);
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
            return Fail(output, "ReferenceLookupUnavailable", "ConnectionStrings:Opendata is required.");
        try
        {
            var factory = new SqlConnectionFactory(connectionString);
            var boundary = new TeacherPromotionContractBoundary();
            var importer = new TeacherPromotionImporter(new TeacherClassHourWorksheetReader(),
                boundary, new DapperUniversityQueryService(factory), target == "mssql"
                    ? new SqlTeacherPromotionPersistence(new SqlAccountingDbContextFactory(connectionString),
                        new DapperSysSequenceService(), new TeacherPromotionTableGateway(), boundary, null,
                        new IPWeb.ReportImport.Cli.Infrastructure.Batch.SqlReportBatchService(IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchCatalog.LoadDefault()),
                        new Dictionary<string, string> { ["TVEDB"] = techManifest, ["HEDB"] = hedbManifest })
                    : null);
            var result = importer.Import(techFile, techManifest, hedbFile, hedbManifest,
                config, target, values.GetValueOrDefault("--output"));
            output.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
            return 0;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException
            or UnauthorizedAccessException or JsonException or ArgumentException or FormatException or DbException)
        { return Fail(output, "TeacherPromotionImportFailed", ex.Message); }
    }

    private static int Usage(TextWriter error, string message) { error.WriteLine(message); return 64; }
    private static int Fail(TextWriter output, string code, string message)
    { output.WriteLine(JsonSerializer.Serialize(new { success = false, code, message })); return 2; }
}
