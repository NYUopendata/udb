using System.Data.Common;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.Cli.CommandLine;

public static class TeacherNonRegularSalaryCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error)
        => Run(args, output, error, Import);

    public static int Run(string[] args, TextWriter output, TextWriter error,
        Func<string, string, string, string, (int ExitCode, string Json)> import)
        => Run(args, output, error, (file, manifest, config, target, _) => import(file, manifest, config, target));

    public static int Run(string[] args, TextWriter output, TextWriter error,
        Func<string, string, string, string, bool, (int ExitCode, string Json)> import)
    {
        if (args.Contains("--help"))
        {
            output.WriteLine("Usage: teacher-nonregular-salary import --file <normalized.xlsx> --manifest <manifest.json> --config <mapping.json> --target json|mssql [--preview-rows for JSON acceptance]");
            return 0;
        }
        if (args.Length < 2 || args[1] != "import") return Usage(error, "Unsupported teacher nonregular salary command.");
        var allowed = new HashSet<string>(["--file", "--manifest", "--config", "--target"],
            StringComparer.OrdinalIgnoreCase);
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var previewRows = false;
        for (var i = 2; i < args.Length;)
        {
            if (args[i] == "--preview-rows")
            {
                if (previewRows) return Usage(error, "--preview-rows may appear once.");
                previewRows = true; i++; continue;
            }
            if (i + 1 >= args.Length || !allowed.Contains(args[i])
                || args[i + 1].StartsWith("--", StringComparison.Ordinal)
                || !values.TryAdd(args[i], args[i + 1]))
                return Usage(error, "Unknown, duplicate, or incomplete option.");
            i += 2;
        }
        if (!values.TryGetValue("--file", out var file)
            || !values.TryGetValue("--manifest", out var manifest)
            || !values.TryGetValue("--config", out var config)
            || !values.TryGetValue("--target", out var target)
            || target is not ("json" or "mssql"))
            return Usage(error, "--file, --manifest, --config, and --target json|mssql are required.");
        if (!file.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            return Usage(error, "--file must be normalized xlsx.");
        if (!manifest.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            return Usage(error, "--manifest must be JSON.");
        if (!config.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            return Usage(error, "--config must be JSON.");
        if (target == "mssql" && previewRows)
            return Usage(error, "--preview-rows is only valid with --target json.");
        if (!File.Exists(file) || !File.Exists(manifest) || !File.Exists(config))
            return Usage(error, "Normalized xlsx, manifest, and config files are required.");
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(manifest));
            if (doc.RootElement.GetProperty("schema").GetString() != "ipweb.teacher.normalized-sheet.v1")
                return Usage(error, "Manifest schema is invalid.");
            var result = import(file, manifest, config, target, previewRows);
            output.WriteLine(result.Json);
            return result.ExitCode;
        }
        catch (JsonException) { return Usage(error, "Manifest JSON format is invalid."); }
        catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException
            or UnauthorizedAccessException or ArgumentException or FormatException or DbException)
        {
            output.WriteLine(JsonSerializer.Serialize(new
            { success = false, code = "TeacherNonRegularSalaryImportFailed", message = ex.Message }));
            return 2;
        }
    }

    private static (int ExitCode, string Json) Import(string file, string manifest, string config,
        string target, bool previewRows)
    {
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:Opendata is required for source-master lookup.");
        var factory = new SqlConnectionFactory(connectionString);
        var boundary = new TeacherNonRegularSalaryContractBoundary();
        var persistence = target == "mssql" ? new SqlTeacherNonRegularSalaryPersistence(
            new SqlAccountingDbContextFactory(connectionString), new DapperSysSequenceService(),
            new TeacherNonRegularSalaryTableGateway(), boundary) : null;
        var importer = new TeacherNonRegularSalaryImporter(new TeacherClassHourWorksheetReader(),
            boundary, new DapperUniversityQueryService(factory), persistence);
        return importer.Import(file, manifest, config, target, previewRows);
    }

    private static int Usage(TextWriter error, string message) { error.WriteLine(message); return 64; }
}
