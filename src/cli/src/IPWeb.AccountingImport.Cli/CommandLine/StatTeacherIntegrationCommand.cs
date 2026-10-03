using System.Text.Json;
using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Teacher;

namespace IPWeb.AccountingImport.Cli.CommandLine;

public static class StatTeacherIntegrationCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Contains("--help"))
        {
            output.WriteLine("Usage: teacher-stat-teacher-integration import --file <normalized.xlsx> --manifest <normalization.manifest.json> [--sheet <name>] [--target json|mssql] [--output <new.json>] [--dry-run]");
            return 0;
        }
        if (args.Length < 2 || args[0] != "teacher-stat-teacher-integration" || args[1] != "import")
        { error.WriteLine("Unsupported teacher integration command."); return 64; }
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var allowed = new HashSet<string>(["--file", "--manifest", "--sheet", "--target", "--output"], StringComparer.OrdinalIgnoreCase);
        for (var i = 2; i < args.Length; i++)
        {
            if (args[i] == "--dry-run")
            {
                if (!values.TryAdd(args[i], "true"))
                { error.WriteLine("Unknown, duplicate, or incomplete option."); return 64; }
                continue;
            }
            if (!allowed.Contains(args[i]) || i + 1 == args.Length || args[i + 1].StartsWith("--") || values.ContainsKey(args[i]))
            { error.WriteLine("Unknown, duplicate, or incomplete option."); return 64; }
            values.Add(args[i], args[++i]);
        }
        if (!values.TryGetValue("--file", out var file) || string.IsNullOrWhiteSpace(file) || !values.TryGetValue("--manifest", out var manifest) || string.IsNullOrWhiteSpace(manifest))
        { error.WriteLine("--file and --manifest are required."); return 64; }
        var rawTarget = values.GetValueOrDefault("--target", "json");
        if (values.ContainsKey("--dry-run") && rawTarget.Equals("mssql", StringComparison.OrdinalIgnoreCase))
            return Fail(output, "DryRunTargetConflict", "--dry-run cannot be combined with --target mssql.");
        if (!rawTarget.Equals("json", StringComparison.OrdinalIgnoreCase) && !rawTarget.Equals("mssql", StringComparison.OrdinalIgnoreCase))
            return Fail(output, "InvalidPersistenceTarget", "Supported targets are json and mssql.");
        var target = rawTarget.Equals("mssql", StringComparison.OrdinalIgnoreCase) ? ReportPersistenceTarget.Mssql : ReportPersistenceTarget.Json;
        if (target == ReportPersistenceTarget.Json && string.IsNullOrWhiteSpace(values.GetValueOrDefault("--output")))
            return Fail(output, "MissingOutputPath", "--output must specify a new JSON artifact path.");
        if (!PersistenceTargetPolicy.TryValidate(target, out var policyIssue)) return Fail(output, policyIssue.Code, policyIssue.Message);
        var settings = CliSettings.LoadDefault();
        var opendata = settings.GetConnectionString("Opendata"); var ulist = settings.GetConnectionString("Ulist");
        if (string.IsNullOrWhiteSpace(opendata) || string.IsNullOrWhiteSpace(ulist))
            return Fail(output, "ReferenceLookupUnavailable", "Opendata and Ulist connection configuration is required.");
        IStatTeacherIntegrationPersistence persistence = target == ReportPersistenceTarget.Json
            ? new JsonStatTeacherIntegrationPersistence()
            : new SqlStatTeacherIntegrationPersistence(new SqlAccountingDbContextFactory(opendata), new DapperSysSequenceService());
        var importer = new StatTeacherIntegrationImporter(new(), new DapperUniversityQueryService(new SqlConnectionFactory(opendata)),
            new StatTeacherIntegrationPeriodQueryService(new SqlConnectionFactory(ulist)), persistence);
        var result = importer.Import(new(file, values.GetValueOrDefault("--sheet"), target == ReportPersistenceTarget.Json, "json", manifest, target, values.GetValueOrDefault("--output")));
        output.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true }));
        return result.Success ? 0 : 2;
    }
    private static int Fail(TextWriter output, string code, string message)
    {
        output.WriteLine(JsonSerializer.Serialize(new StatTeacherIntegrationImportOutcome(false, "STAT_TEACHER_INTEGATION_STATISTICS", 0, 0, [], [new(code, message, null, null)], null), new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        return 2;
    }
}
