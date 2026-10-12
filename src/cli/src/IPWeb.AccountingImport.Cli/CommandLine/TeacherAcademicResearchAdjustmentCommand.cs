using System.Text;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.Cli.CommandLine;

public static class TeacherAcademicResearchAdjustmentCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error,
        Func<(string File, string Manifest, string Config, string ErrorOutput), string,
            (int Code, string Json)>? importer = null)
    {
        if (args.Contains("--help", StringComparer.Ordinal))
        {
            output.WriteLine("Usage: teacher-academic-research-adjustment import --file <normalized.xlsx> --manifest <manifest.json> --config <mapping.json> --target json|mssql --error-output <issues.csv>");
            return 0;
        }
        if (args.Length < 2 || args[1] != "import") return Usage(error, "Unsupported teacher 17 command.");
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
            || !errorOutput.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            return Usage(error, "An --error-output CSV path is required.");
        try
        {
            WriteIssues(errorOutput, []);
            var inputIssues = new List<TeacherAcademicResearchAdjustmentIssue>();
            CheckInput("--file", ".normalized.xlsx", "source", "核定正規化平面 XLSX 路徑無效", options, inputIssues);
            CheckInput("--manifest", ".manifest.json", "manifest", "正規化 manifest JSON 路徑無效", options, inputIssues);
            CheckInput("--config", ".json", "config", "JSON mapping 路徑無效", options, inputIssues);
            if (inputIssues.Count > 0) throw TeacherAcademicResearchAdjustmentValidationError.Create(inputIssues);
            var file = options["--file"];
            var manifest = options["--manifest"];
            var config = options["--config"];
            var paths = (File: file, Manifest: manifest, Config: config, ErrorOutput: errorOutput);
            var result = (importer ?? Import)(paths, target);
            output.WriteLine(result.Json);
            return result.Code;
        }
        catch (InvalidDataException ex) when (TeacherAcademicResearchAdjustmentValidationError.Issues(ex) is not null)
        {
            var issues = TeacherAcademicResearchAdjustmentValidationError.Issues(ex)!;
            if (!TryWriteIssues(errorOutput, issues, error)) return 2;
            output.WriteLine(JsonSerializer.Serialize(new { success = false,
                code = "TeacherAcademicResearchAdjustmentValidationFailed", errorOutput,
                issueCount = issues.Count, message = ex.Message }));
            return 2;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException
            or UnauthorizedAccessException or JsonException or ArgumentException or FormatException
            or KeyNotFoundException
            or System.Data.Common.DbException)
        {
            if (!TryWriteIssues(errorOutput,
                [new(0, "", GeneralIssueColumn(ex), "", ex.Message, "", "")], error)) return 2;
            output.WriteLine(JsonSerializer.Serialize(new { success = false,
                code = "TeacherAcademicResearchAdjustmentImportFailed", errorOutput,
                message = ex.Message }));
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
        var importer = new TeacherAcademicResearchAdjustmentImporter(
            new TeacherClassHourWorksheetReader(),
            new TeacherAcademicResearchAdjustmentContractBoundary(),
            new DapperUniversityQueryService(factory),
            new DapperTeacherClassHourReportMasterQuery(factory),
            target == "mssql" ? new SqlTeacherAcademicResearchAdjustmentPersistence(
                new SqlAccountingDbContextFactory(connectionString),
                new TeacherAcademicResearchAdjustmentTableGateway()) : null);
        return importer.Import(paths, target);
    }

    private static bool TryWriteIssues(string path,
        IReadOnlyList<TeacherAcademicResearchAdjustmentIssue> issues, TextWriter error)
    {
        try { WriteIssues(path, issues); return true; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { error.WriteLine("教17問題清單無法寫入：" + ex.Message); return false; }
    }

    private static void CheckInput(string option, string suffix, string column,
        string reason, IReadOnlyDictionary<string, string> options,
        ICollection<TeacherAcademicResearchAdjustmentIssue> issues)
    {
        options.TryGetValue(option, out var path);
        if (path is not null && path.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)
            && File.Exists(path)) return;
        issues.Add(new(0, "", column, path ?? "", reason, "", ""));
    }

    private static string GeneralIssueColumn(Exception ex)
    {
        if (ex is System.Data.Common.DbException or InvalidOperationException) return "database";
        if (ex is JsonException or KeyNotFoundException
            || ex.Message.Contains("manifest", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("報告", StringComparison.Ordinal)) return "manifest";
        return "source";
    }

    private static void WriteIssues(string path, IReadOnlyList<TeacherAcademicResearchAdjustmentIssue> issues)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (directory is not null) Directory.CreateDirectory(directory);
        File.WriteAllText(path,
            new TeacherAcademicResearchAdjustmentContractBoundary().ProjectIssuesCsv(issues),
            new UTF8Encoding(false));
    }

    private static int Usage(TextWriter error, string message)
    { error.WriteLine(message); return 64; }
}
