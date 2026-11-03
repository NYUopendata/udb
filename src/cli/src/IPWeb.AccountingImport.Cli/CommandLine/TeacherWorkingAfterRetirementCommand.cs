using System.Data.Common;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.Cli.CommandLine;

public static class TeacherWorkingAfterRetirementCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error)
        => Run(args, output, error, Import);

    public static int Run(string[] args, TextWriter output, TextWriter error,
        Func<(string File, string Manifest, string Config), string,
            (int Code, string Json)> importer)
    {
        if (args.Contains("--help"))
        {
            output.WriteLine("Usage: teacher-working-after-retirement import --file <normalized.xlsx> --manifest <manifest.json> --config <mapping.json> --target json|mssql");
            return 0;
        }
        if (args.Length < 2 || args[1] != "import")
            return Usage(error, "Unsupported teacher 14 command.");
        var allowed = new[] { "--file", "--manifest", "--config", "--target" }
            .ToHashSet(StringComparer.Ordinal);
        var options = new Dictionary<string, string>(StringComparer.Ordinal);
        for (var i = 2; i < args.Length; i += 2)
        {
            if (i + 1 >= args.Length || !allowed.Contains(args[i])
                || args[i + 1].StartsWith("--", StringComparison.Ordinal)
                || !options.TryAdd(args[i], args[i + 1]))
                return Usage(error, "Unknown, duplicate, or incomplete option.");
        }
        if (!options.TryGetValue("--target", out var target) || target is not ("json" or "mssql"))
            return Usage(error, "--target json|mssql is required.");
        if (!options.TryGetValue("--file", out var file)
            || !options.TryGetValue("--manifest", out var manifest)
            || !options.TryGetValue("--config", out var config))
            return Usage(error, "Normalized file, manifest, and config are required.");
        if (!file.EndsWith(".normalized.xlsx", StringComparison.OrdinalIgnoreCase)
            || !manifest.EndsWith(".manifest.json", StringComparison.OrdinalIgnoreCase)
            || !config.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
            || !File.Exists(file) || !File.Exists(manifest) || !File.Exists(config))
            return Usage(error, "Normalized xlsx, manifest JSON, or config JSON is missing.");
        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(manifest));
            if (document.RootElement.GetProperty("schema").GetString()
                != "ipweb.teacher.normalized-sheet.v1")
                return Usage(error, "Normalized manifest schema is invalid.");
            var result = importer((file, manifest, config), target);
            output.WriteLine(result.Json);
            return result.Code;
        }
        catch (TeacherWorkingAfterRetirementValidationException ex)
        {
            output.WriteLine(JsonSerializer.Serialize(new
            {
                success = false, code = "TeacherWorkingAfterRetirementValidationFailed",
                message = ex.Message,
                issues = ex.SourceRows.Select(row => new
                {
                    sourceRowNumber = row.OriginalRowNumber,
                    originalCells = row.OriginalCells,
                    status = "rejected", reason = ex.Message
                })
            }));
            return 2;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException
            or InvalidOperationException or UnauthorizedAccessException or JsonException
            or ArgumentException or FormatException or DbException)
        {
            output.WriteLine(JsonSerializer.Serialize(new
            {
                success = false, code = "TeacherWorkingAfterRetirementImportFailed",
                message = ex.Message
            }));
            return 2;
        }
    }

    private static (int Code, string Json) Import(
        (string File, string Manifest, string Config) source, string target)
    {
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:Opendata is required for school lookup.");
        var factory = new SqlConnectionFactory(connectionString);
        var importer = new TeacherWorkingAfterRetirementImporter(
            new TeacherClassHourWorksheetReader(),
            new TeacherWorkingAfterRetirementContractBoundary(),
            new DapperUniversityQueryService(factory),
            target == "mssql" ? new SqlTeacherWorkingAfterRetirementPersistence(
                new SqlAccountingDbContextFactory(connectionString),
                new TeacherWorkingAfterRetirementTableGateway()) : null);
        return importer.Import(source, target);
    }

    private static int Usage(TextWriter error, string message)
    {
        error.WriteLine(message);
        return 64;
    }
}
