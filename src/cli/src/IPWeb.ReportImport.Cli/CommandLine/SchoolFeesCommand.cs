using System.Text.Json;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.School;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.ReportImport.Cli.CommandLine;

public static class SchoolFeesCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Contains("--help"))
        {
            output.WriteLine("Usage: ipweb-import school-fees-charges-standards import --file <normalized.xlsx> --manifest <manifest.json> [--sheet <name>] --target json|mssql [--output <artifact.json>] [--dry-run]");
            return 0;
        }
        if (args.Length < 2 || args[0] != "school-fees-charges-standards" || args[1] != "import")
        { error.WriteLine("Unsupported command."); return 64; }
        var options = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        for (var i = 2; i < args.Length; i++)
        {
            var name = args[i];
            if (name == "--dry-run") { options[name] = "true"; continue; }
            if (name is not ("--file" or "--sheet" or "--target" or "--output" or "--format" or "--manifest") ||
                i + 1 >= args.Length || args[i + 1].StartsWith("--"))
            { error.WriteLine("Invalid option or missing option value."); return 64; }
            options[name] = args[++i];
        }
        if (!options.TryGetValue("--file", out var file) || string.IsNullOrWhiteSpace(file))
        { error.WriteLine("Missing --file."); return 64; }
        if (options.GetValueOrDefault("--format", "json") != "json")
        { error.WriteLine("Only --format json is supported."); return 64; }
        var targetName = options.GetValueOrDefault("--target", "json");
        if (targetName is not ("json" or "mssql")) return Fail("InvalidPersistenceTarget");
        if (targetName == "mssql" && options.ContainsKey("--dry-run")) return Fail("DryRunTargetConflict");
        if (string.IsNullOrWhiteSpace(options.GetValueOrDefault("--manifest"))) return Fail("MissingSourceManifest");
        var target = targetName == "mssql" ? ReportPersistenceTarget.Mssql : ReportPersistenceTarget.Json;
        if (!PersistenceTargetPolicy.TryValidate(target, out var issue)) return Fail(issue.Code);
        if (target == ReportPersistenceTarget.Json && string.IsNullOrWhiteSpace(options.GetValueOrDefault("--output")))
            return Fail("MissingOutputPath");
        var connection = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connection)) return Fail("ReferenceLookupUnavailable");
        var factory = new SqlConnectionFactory(connection);
        ISchoolFeesPersistence persistence = target == ReportPersistenceTarget.Json ? new JsonSchoolFeesPersistence()
            : new SqlSchoolFeesPersistence(new SqlAccountingDbContextFactory(connection), new DapperSysSequenceService(),
                new IPWeb.ReportImport.Cli.Infrastructure.Batch.SqlReportBatchService(IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchCatalog.LoadDefault()));
        var importer = new SchoolFeesImporter(new(), new DapperUniversityQueryService(factory),
            new SchoolFeesSystemQueryService(factory), persistence);
        var outcome = importer.Import(new(file, options.GetValueOrDefault("--sheet"), target == ReportPersistenceTarget.Json,
            "json", options.GetValueOrDefault("--manifest"), target, options.GetValueOrDefault("--output")));
        output.WriteLine(JsonSerializer.Serialize(outcome, new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true }));
        return outcome.Success ? 0 : 2;

        int Fail(string code)
        {
            output.WriteLine(JsonSerializer.Serialize(new { success = false, issues = new[] { new { code } } }));
            return 2;
        }
    }
}
