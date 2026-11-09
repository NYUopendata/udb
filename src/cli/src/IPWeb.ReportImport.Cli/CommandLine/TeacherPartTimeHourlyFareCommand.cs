using System.Data.Common;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Teacher;

namespace IPWeb.ReportImport.Cli.CommandLine;

public static class TeacherPartTimeHourlyFareCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error)
        => args.Contains("--source") ? CurrentTeacherImportCommand.Run(args, output, error) : Run(args, output, error, Import);

    public static int Run(string[] args, TextWriter output, TextWriter error,
        Func<IReadOnlyList<(string File, string Manifest, string Config)>, string,
            (int Code, string Json)> importer)
    {
        if (args.Contains("--help"))
        {
            output.WriteLine("Usage: teacher-part-time-hourly-fare import --tvedb-file/manifest/config <paths> --hedb-file/manifest/config <paths> --target json|mssql");
            return 0;
        }
        if (args.Length < 2 || args[1] != "import") return Usage(error, "Unsupported teacher 13 command.");
        var prefixes = new[] { "tvedb", "hedb" };
        var allowed = prefixes.SelectMany(p => new[] { $"--{p}-file", $"--{p}-manifest", $"--{p}-config" })
            .Append("--target").ToHashSet(StringComparer.Ordinal);
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        for (var i = 2; i < args.Length; i += 2)
        {
            if (i + 1 >= args.Length || !allowed.Contains(args[i])
                || args[i + 1].StartsWith("--", StringComparison.Ordinal)
                || !values.TryAdd(args[i], args[i + 1]))
                return Usage(error, "Unknown, duplicate, or incomplete option.");
        }
        if (!values.TryGetValue("--target", out var target) || target is not ("json" or "mssql"))
            return Usage(error, "--target json|mssql is required.");
        var sources = new List<(string File, string Manifest, string Config)>(2);
        foreach (var prefix in prefixes)
        {
            if (!values.TryGetValue($"--{prefix}-file", out var file)
                || !values.TryGetValue($"--{prefix}-manifest", out var manifest)
                || !values.TryGetValue($"--{prefix}-config", out var config))
                return Usage(error, $"{prefix} normalized file, manifest, and config are required.");
            if (!file.EndsWith(".normalized.xlsx", StringComparison.OrdinalIgnoreCase)
                || !manifest.EndsWith(".manifest.json", StringComparison.OrdinalIgnoreCase)
                || !config.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
                || !File.Exists(file) || !File.Exists(manifest) || !File.Exists(config))
                return Usage(error, $"{prefix} normalized xlsx, manifest JSON, or config JSON is missing.");
            sources.Add((file, manifest, config));
        }
        try
        {
            foreach (var source in sources)
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(source.Manifest));
                if (doc.RootElement.GetProperty("schema").GetString() != "ipweb.teacher.normalized-sheet.v1")
                    return Usage(error, "Normalized manifest schema is invalid.");
            }
            var result = importer(sources, target);
            output.WriteLine(result.Json);
            return result.Code;
        }
        catch (TeacherPartTimeHourlyFareValidationException ex)
        {
            output.WriteLine(JsonSerializer.Serialize(new
            {
                success = false, code = "TeacherPartTimeHourlyFareValidationFailed", message = ex.Message,
                issues = ex.SourceRows.Select(row => new
                { source = row.SourceId, sourceRowNumber = row.OriginalRowNumber,
                  originalCells = row.OriginalCells, status = "rejected", reason = ex.Message })
            }));
            return 2;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException
            or UnauthorizedAccessException or JsonException or ArgumentException or FormatException or DbException)
        {
            output.WriteLine(JsonSerializer.Serialize(new
            { success = false, code = "TeacherPartTimeHourlyFareImportFailed", message = ex.Message }));
            return 2;
        }
    }

    private static (int Code, string Json) Import(
        IReadOnlyList<(string File, string Manifest, string Config)> sources, string target)
    {
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:Opendata is required for reference lookup.");
        var factory = new SqlConnectionFactory(connectionString);
        var importer = new TeacherPartTimeHourlyFareImporter(new TeacherClassHourWorksheetReader(),
            new TeacherPartTimeHourlyFareContractBoundary(), new DapperUniversityQueryService(factory),
            new DapperTeacherClassHourReportMasterQuery(factory),
            target == "mssql" ? new SqlTeacherPartTimeHourlyFarePersistence(
                new SqlAccountingDbContextFactory(connectionString), new DapperSysSequenceService(),
                new TeacherPartTimeHourlyFareTableGateway()) : null);
        return importer.Import(sources, target);
    }

    private static int Usage(TextWriter error, string message)
    { error.WriteLine(message); return 64; }
}
