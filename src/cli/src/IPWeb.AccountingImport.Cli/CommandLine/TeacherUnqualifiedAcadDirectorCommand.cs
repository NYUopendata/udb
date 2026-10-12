using System.Data.Common;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.Cli.CommandLine;

public static class TeacherUnqualifiedAcadDirectorCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error)
        => Run(args, output, error, Import);

    public static int Run(string[] args, TextWriter output, TextWriter error,
        Func<IReadOnlyList<(string File, string Manifest, string Config)>, string,
            (int Code, string Json)> importer)
    {
        if (args.Contains("--help"))
        {
            output.WriteLine("Usage: teacher-unqualified-acad-director import --tvedb-file/manifest/config <paths> --hedb-file/manifest/config <paths> --target json|mssql");
            return 0;
        }
        if (args.Length < 2 || args[1] != "import") return Usage(error, "Unsupported teacher 12 command.");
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
            if (!file.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)
                || !manifest.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
                || !config.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
                || !File.Exists(file) || !File.Exists(manifest) || !File.Exists(config))
                return Usage(error, $"{prefix} normalized xlsx, manifest JSON, or config JSON is missing.");
            sources.Add((file, manifest, config));
        }
        try
        {
            for (var i = 0; i < sources.Count; i++)
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(sources[i].Manifest));
                if (doc.RootElement.GetProperty("schema").GetString() != "ipweb.teacher.normalized-sheet.v1")
                    return Usage(error, $"{prefixes[i]} manifest schema is invalid.");
            }
            var result = importer(sources, target);
            output.WriteLine(result.Json);
            return result.Code;
        }
        catch (TeacherUnqualifiedAcadDirectorValidationException ex)
        {
            output.WriteLine(JsonSerializer.Serialize(new
            {
                success = false, code = "TeacherUnqualifiedAcadDirectorValidationFailed",
                message = ex.Message,
                issues = ex.Issues.Select(issue => new
                {
                    source = issue.Source, sourceRowNumber = issue.SourceRowNumber,
                    originalCells = issue.OriginalCells, status = "rejected", reason = issue.Reason
                })
            }));
            return 2;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException
            or UnauthorizedAccessException or JsonException or ArgumentException or FormatException or DbException)
        {
            output.WriteLine(JsonSerializer.Serialize(new
            { success = false, code = "TeacherUnqualifiedAcadDirectorImportFailed", message = ex.Message }));
            return 2;
        }
    }

    private static (int Code, string Json) Import(
        IReadOnlyList<(string File, string Manifest, string Config)> sources, string target)
    {
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:Opendata is required for source-master lookup.");
        var factory = new SqlConnectionFactory(connectionString);
        var importer = new TeacherUnqualifiedAcadDirectorImporter(new TeacherClassHourWorksheetReader(),
            new TeacherUnqualifiedAcadDirectorContractBoundary(), new DapperUniversityQueryService(factory),
            target == "mssql" ? new SqlTeacherUnqualifiedAcadDirectorPersistence(
                new SqlAccountingDbContextFactory(connectionString), new DapperSysSequenceService(),
                new TeacherUnqualifiedAcadDirectorTableGateway()) : null);
        return importer.Import(sources, target);
    }

    private static int Usage(TextWriter error, string message)
    { error.WriteLine(message); return 64; }
}
