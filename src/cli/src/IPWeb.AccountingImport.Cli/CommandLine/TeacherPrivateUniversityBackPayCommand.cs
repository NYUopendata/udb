using System.Text.Json;
using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.Cli.CommandLine;

public static class TeacherPrivateUniversityBackPayCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error,
        Func<(string File, string Manifest, string Config, string ErrorOutput), string,
            (int Code, string Json)>? importer = null)
    {
        if (args.Contains("--help", StringComparer.Ordinal))
        {
            output.WriteLine("Usage: teacher-private-university-back-pay import --file <normalized.xlsx> --manifest <manifest.json> --config <mapping.json> --target json|mssql --error-output <issues.xlsx>");
            return 0;
        }
        if (args.Length < 2 || args[1] != "import") return Usage(error, "Unsupported teacher 18 command.");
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
        if (!options.TryGetValue("--error-output", out var errorOutput)
            || !errorOutput.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            return Usage(error, "An --error-output .xlsx path is required.");
        var boundary = new TeacherPrivateUniversityBackPayContractBoundary();
        try
        {
            boundary.ProjectIssuesXlsx(errorOutput, []);
            var inputIssues = new List<TeacherPrivateUniversityBackPayIssue>();
            CheckInput("--file", ".normalized.xlsx", "source", "核定正規化平面 XLSX 路徑無效", options, inputIssues);
            CheckInput("--manifest", ".manifest.json", "manifest", "正規化 manifest JSON 路徑無效", options, inputIssues);
            CheckInput("--config", ".json", "config", "JSON mapping 路徑無效", options, inputIssues);
            if (inputIssues.Count > 0) throw TeacherPrivateUniversityBackPayValidationError.Create(inputIssues);
            var paths = (File: options["--file"], Manifest: options["--manifest"],
                Config: options["--config"], ErrorOutput: errorOutput);
            var result = (importer ?? Import)(paths, target);
            output.WriteLine(result.Json);
            return result.Code;
        }
        catch (InvalidDataException ex) when (TeacherPrivateUniversityBackPayValidationError.Issues(ex) is not null)
        {
            var issues = TeacherPrivateUniversityBackPayValidationError.Issues(ex)!;
            if (!TryWriteIssues(boundary, errorOutput, issues, error)) return 2;
            output.WriteLine(JsonSerializer.Serialize(new { success = false,
                code = "TeacherPrivateUniversityBackPayValidationFailed", errorOutput,
                issueCount = issues.Count, message = ex.Message }));
            return 2;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException
            or UnauthorizedAccessException or JsonException or ArgumentException or FormatException
            or KeyNotFoundException or System.Data.Common.DbException)
        {
            var issue = new TeacherPrivateUniversityBackPayIssue(null, [], GeneralIssueColumn(ex),
                ex.Message, "", "");
            if (!TryWriteIssues(boundary, errorOutput, [issue], error)) return 2;
            output.WriteLine(JsonSerializer.Serialize(new { success = false,
                code = "TeacherPrivateUniversityBackPayImportFailed", errorOutput,
                message = ex.Message }));
            return 2;
        }
    }

    private static (int Code, string Json) Import(
        (string File, string Manifest, string Config, string ErrorOutput) paths, string target)
    {
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:Opendata is required for school lookup.");
        var factory = new SqlConnectionFactory(connectionString);
        var importer = new TeacherPrivateUniversityBackPayImporter(
            new TeacherClassHourWorksheetReader(), new TeacherPrivateUniversityBackPayContractBoundary(),
            new DapperUniversityQueryService(factory),
            target == "mssql" ? new SqlTeacherPrivateUniversityBackPayPersistence(
                new SqlAccountingDbContextFactory(connectionString),
                new TeacherPrivateUniversityBackPayTableGateway()) : null);
        return importer.Import(paths, target);
    }

    private static void CheckInput(string option, string suffix, string column, string reason,
        IReadOnlyDictionary<string, string> options,
        ICollection<TeacherPrivateUniversityBackPayIssue> issues)
    {
        options.TryGetValue(option, out var path);
        if (path is not null && path.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)
            && File.Exists(path)) return;
        issues.Add(new(null, [], column, reason + (path is null ? "" : $"：{path}"), "", ""));
    }

    private static bool TryWriteIssues(TeacherPrivateUniversityBackPayContractBoundary boundary,
        string path, IReadOnlyList<TeacherPrivateUniversityBackPayIssue> issues, TextWriter error)
    {
        try { boundary.ProjectIssuesXlsx(path, issues); return true; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
            or InvalidDataException or ArgumentException)
        { error.WriteLine("教18問題 Excel 無法寫入：" + ex.Message); return false; }
    }

    private static string GeneralIssueColumn(Exception ex)
    {
        if (ex is System.Data.Common.DbException or InvalidOperationException) return "database";
        if (ex is JsonException or KeyNotFoundException
            || ex.Message.Contains("manifest", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("報告", StringComparison.Ordinal)) return "manifest";
        return "source";
    }

    private static int Usage(TextWriter error, string message)
    { error.WriteLine(message); return 64; }
}
