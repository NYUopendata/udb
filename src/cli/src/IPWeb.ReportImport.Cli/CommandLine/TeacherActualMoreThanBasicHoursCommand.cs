using System.Text;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Teacher;

namespace IPWeb.ReportImport.Cli.CommandLine;

public static class TeacherActualMoreThanBasicHoursCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error,
        Func<(string File, string Manifest, string Config, string ErrorOutput), string,
            (int Code, string Json)>? importer = null)
    {
        if (args.Contains("--help", StringComparer.Ordinal))
        {
            output.WriteLine("Usage: teacher-actual-more-than-basic-hours import --file <normalized.xlsx> --manifest <manifest.json> --config <mapping.json> --target json|mssql --error-output <issues.csv>");
            return 0;
        }
        if (args.Length < 2 || args[1] != "import") return Usage(error, "Unsupported teacher 20-1 command.");
        var allowed = new[] { "--file", "--manifest", "--config", "--target", "--error-output" }
            .ToHashSet(StringComparer.Ordinal);
        var options = new Dictionary<string, string>(StringComparer.Ordinal);
        for (var i = 2; i < args.Length; i += 2)
            if (i + 1 >= args.Length || !allowed.Contains(args[i])
                || args[i + 1].StartsWith("--", StringComparison.Ordinal)
                || !options.TryAdd(args[i], args[i + 1]))
                return Usage(error, "Unknown, duplicate, or incomplete option.");
        if (!options.TryGetValue("--target", out var target) || target is not ("json" or "mssql"))
            return Usage(error, "--target json|mssql is required.");
        if (!options.TryGetValue("--error-output", out var errorOutput)
            || !errorOutput.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            return Usage(error, "An --error-output CSV path is required.");
        try
        {
            WriteIssues(errorOutput, []);
            var issues = new List<TeacherActualMoreThanBasicHoursIssue>();
            CheckInput("--file", ".normalized.xlsx", "source", options, issues);
            CheckInput("--manifest", ".manifest.json", "manifest", options, issues);
            CheckInput("--config", ".json", "config", options, issues);
            if (issues.Count > 0) throw TeacherActualMoreThanBasicHoursValidationError.Create(issues);
            var paths = (options["--file"], options["--manifest"], options["--config"], errorOutput);
            var result = (importer ?? Import)(paths, target);
            output.WriteLine(result.Json);
            return result.Code;
        }
        catch (InvalidDataException ex) when (TeacherActualMoreThanBasicHoursValidationError.Issues(ex) is not null)
        {
            var issues = TeacherActualMoreThanBasicHoursValidationError.Issues(ex)!;
            if (!TryWriteIssues(errorOutput, issues, error)) return 2;
            output.WriteLine(JsonSerializer.Serialize(new { success = false,
                code = "TeacherActualMoreThanBasicHoursValidationFailed", errorOutput,
                issueCount = issues.Count, message = ex.Message }));
            return 2;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException
            or UnauthorizedAccessException or JsonException or ArgumentException or FormatException
            or KeyNotFoundException or System.Data.Common.DbException)
        {
            if (!TryWriteIssues(errorOutput,
                [new(0, "", ex is System.Data.Common.DbException ? "database" : "source",
                    "", ex.Message, [])], error)) return 2;
            output.WriteLine(JsonSerializer.Serialize(new { success = false,
                code = "TeacherActualMoreThanBasicHoursImportFailed", errorOutput, message = ex.Message }));
            return 2;
        }
    }

    private static (int Code, string Json) Import(
        (string File, string Manifest, string Config, string ErrorOutput) paths, string target)
    {
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:Opendata is required for school and period lookup.");
        var factory = new SqlConnectionFactory(connectionString);
        return new TeacherActualMoreThanBasicHoursImporter(new TeacherClassHourWorksheetReader(),
            new TeacherActualMoreThanBasicHoursContractBoundary(), new DapperUniversityQueryService(factory),
            new DapperTeacherClassHourReportMasterQuery(factory),
            target == "mssql" ? new SqlTeacherActualMoreThanBasicHoursPersistence(
                new SqlAccountingDbContextFactory(connectionString),
                new TeacherActualMoreThanBasicHoursTableGateway(), null, new IPWeb.ReportImport.Cli.Infrastructure.Batch.SqlReportBatchService(IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchCatalog.LoadDefault()), paths.Item2) : null).Import(paths, target);
    }

    private static void CheckInput(string option, string suffix, string column,
        IReadOnlyDictionary<string, string> options, ICollection<TeacherActualMoreThanBasicHoursIssue> issues)
    {
        options.TryGetValue(option, out var path);
        if (path is not null && path.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)
            && File.Exists(path)) return;
        issues.Add(new(0, "", column, path ?? "", "必要輸入路徑無效", []));
    }

    private static bool TryWriteIssues(string path, IReadOnlyList<TeacherActualMoreThanBasicHoursIssue> issues, TextWriter error)
    {
        try { WriteIssues(path, issues); return true; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { error.WriteLine("教20-1問題清單無法寫入：" + ex.Message); return false; }
    }

    private static void WriteIssues(string path, IReadOnlyList<TeacherActualMoreThanBasicHoursIssue> issues)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (directory is not null) Directory.CreateDirectory(directory);
        File.WriteAllText(path, new TeacherActualMoreThanBasicHoursContractBoundary().ProjectIssuesCsv(issues),
            new UTF8Encoding(false));
    }

    private static int Usage(TextWriter error, string message)
    { error.WriteLine(message); return 64; }
}
