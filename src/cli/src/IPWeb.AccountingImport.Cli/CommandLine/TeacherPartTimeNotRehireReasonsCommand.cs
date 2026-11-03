using System.Text.Json;
using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.Cli.CommandLine;

public static class TeacherPartTimeNotRehireReasonsCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error,
        Func<(string File, string Manifest, string Config, string ErrorOutput), string,
            (int Code, string Json)>? importer = null)
    {
        if (args.Contains("--help", StringComparer.Ordinal))
        {
            output.WriteLine("Usage: teacher-part-time-not-rehire-reasons import --file <normalized.xlsx> --manifest <manifest.json> --config <mapping.json> --target json|mssql --error-output <issues.csv>");
            return 0;
        }
        if (args.Length < 2 || args[1] != "import") return Usage(error, "Unsupported teacher 16 command.");
        var allowed = new[] { "--file", "--manifest", "--config", "--target", "--error-output" }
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
            || !file.EndsWith(".normalized.xlsx", StringComparison.OrdinalIgnoreCase) || !File.Exists(file))
            return Usage(error, "A normalized xlsx --file is required.");
        if (!options.TryGetValue("--manifest", out var manifest)
            || !manifest.EndsWith(".manifest.json", StringComparison.OrdinalIgnoreCase)
            || !File.Exists(manifest))
            return Usage(error, "A manifest JSON --manifest is required.");
        if (!options.TryGetValue("--config", out var config)
            || !config.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
            || !File.Exists(config))
            return Usage(error, "A config JSON --config is required.");
        if (!options.TryGetValue("--error-output", out var errorOutput)
            || !errorOutput.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            return Usage(error, "An --error-output CSV path is required.");
        try
        {
            // Confirm the requested local issue file is writable before any SQL commit path.
            WriteIssues(errorOutput, []);
            var paths = (File: file, Manifest: manifest, Config: config, ErrorOutput: errorOutput);
            var result = (importer ?? Import)(paths, target);
            output.WriteLine(result.Json);
            return result.Code;
        }
        catch (InvalidDataException ex) when (TeacherPartTimeNotRehireValidationError.Issues(ex) is not null)
        {
            var issues = TeacherPartTimeNotRehireValidationError.Issues(ex)!;
            try { WriteIssues(errorOutput, issues); }
            catch (Exception writeEx) when (writeEx is IOException or UnauthorizedAccessException)
            {
                error.WriteLine("教16錯誤清單無法寫入：" + writeEx.Message);
                return 2;
            }
            output.WriteLine(JsonSerializer.Serialize(new
            {
                success = false, code = "TeacherPartTimeNotRehireValidationFailed",
                errorOutput, issueCount = issues.Count, message = ex.Message
            }));
            return 2;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException
            or InvalidOperationException or UnauthorizedAccessException or JsonException
            or ArgumentException or FormatException or System.Data.Common.DbException)
        {
            try { WriteIssues(errorOutput, [new(0, "", "輸入或交易", "", ex.Message)]); }
            catch (Exception writeEx) when (writeEx is IOException or UnauthorizedAccessException)
            {
                error.WriteLine("教16錯誤清單無法寫入：" + writeEx.Message);
                return 2;
            }
            output.WriteLine(JsonSerializer.Serialize(new
            {
                success = false, code = "TeacherPartTimeNotRehireImportFailed",
                errorOutput, message = ex.Message
            }));
            return 2;
        }
    }

    private static (int Code, string Json) Import(
        (string File, string Manifest, string Config, string ErrorOutput) source, string target)
    {
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:Opendata is required for school lookup.");
        var factory = new SqlConnectionFactory(connectionString);
        var importer = new TeacherPartTimeNotRehireReasonsImporter(
            new TeacherClassHourWorksheetReader(),
            new TeacherPartTimeNotRehireReasonsContractBoundary(),
            new DapperUniversityQueryService(factory),
            target == "mssql" ? new SqlTeacherPartTimeNotRehirePersistence(
                new SqlAccountingDbContextFactory(connectionString),
                new TeacherPartTimeNotRehireTableGateway()) : null);
        return importer.Import(source, target);
    }

    private static void WriteIssues(string path, IReadOnlyList<TeacherPartTimeNotRehireIssue> issues)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (directory is not null) Directory.CreateDirectory(directory);
        File.WriteAllText(path,
            new TeacherPartTimeNotRehireReasonsContractBoundary().ProjectIssuesCsv(issues),
            new System.Text.UTF8Encoding(false));
    }

    private static int Usage(TextWriter error, string message)
    {
        error.WriteLine(message);
        return 64;
    }
}
