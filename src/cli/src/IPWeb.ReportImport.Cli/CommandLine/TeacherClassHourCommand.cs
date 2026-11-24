using System.Data.Common;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.ReportImport.Cli.CommandLine;

public static class TeacherClassHourCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Contains("--help"))
        {
            output.WriteLine("Usage: teacher-class-hour import --source tvedb|hedb --file <normalized.xlsx> --manifest <manifest.json> --target json|mssql [--output <new.json>]");
            return 0;
        }
        if (args.Length < 2 || args[0] != "teacher-class-hour" || args[1] != "import")
            return Usage(error, "Unsupported teacher class hour command.");
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var allowed = new HashSet<string>(["--source", "--file", "--manifest", "--target", "--output"], StringComparer.OrdinalIgnoreCase);
        for (var i = 2; i < args.Length; i++)
        {
            if (!allowed.Contains(args[i]) || i + 1 >= args.Length || args[i + 1].StartsWith("--", StringComparison.Ordinal)
                || !values.TryAdd(args[i], args[i + 1]))
                return Usage(error, "Unknown, duplicate, or incomplete option.");
            i++;
        }
        if (!values.TryGetValue("--source", out var sourceText) || !values.TryGetValue("--file", out var file)
            || !values.TryGetValue("--manifest", out var manifest) || !values.TryGetValue("--target", out var targetText))
            return Usage(error, "--source, --file, --manifest and --target are required.");
        var source = sourceText.ToLowerInvariant() switch
        {
            "tvedb" => TeacherClassHourSourceKind.Tvedb,
            "hedb" => TeacherClassHourSourceKind.Hedb,
            _ => (TeacherClassHourSourceKind?)null
        };
        if (source is null) return Usage(error, "--source must be tvedb or hedb.");
        var target = targetText.ToLowerInvariant() switch
        {
            "json" => ReportPersistenceTarget.Json,
            "mssql" => ReportPersistenceTarget.Mssql,
            _ => (ReportPersistenceTarget?)null
        };
        if (target is null) return Usage(error, "--target must be json or mssql.");
        if (target == ReportPersistenceTarget.Json && string.IsNullOrWhiteSpace(values.GetValueOrDefault("--output")))
            return Usage(error, "--output is required for JSON preview.");
        if (target == ReportPersistenceTarget.Mssql && values.ContainsKey("--output"))
            return Usage(error, "--output is only for JSON preview.");
        if (!PersistenceTargetPolicy.TryValidate(target.Value, out var issue))
            return Fail(output, issue.Code, issue.Message);
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
            return Fail(output, "ReferenceLookupUnavailable", "ConnectionStrings:Opendata is required for university and report master lookup.");
        return RunImport(() =>
        {
            var factory = new SqlConnectionFactory(connectionString);
            ITeacherClassHourPersistence persistence = target == ReportPersistenceTarget.Json
                ? new JsonTeacherClassHourPersistence(values["--output"])
                : new SqlTeacherClassHourPersistence(new SqlAccountingDbContextFactory(connectionString), new DapperSysSequenceService(), new TeacherClassHourTableGateway(), null, new IPWeb.ReportImport.Cli.Infrastructure.Batch.SqlReportBatchService(IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchCatalog.LoadDefault()), manifest);
            var importer = new TeacherClassHourImporter(new TeacherClassHourWorksheetReader(),
                new DapperUniversityQueryService(factory), new DapperTeacherClassHourReportMasterQuery(factory), persistence);
            return importer.Import(file, manifest, source.Value);
        }, targetText, values.GetValueOrDefault("--output"), output);
    }

    internal static int RunImport(Func<TeacherClassHourResult> import, string targetText, string? outputPath, TextWriter output)
    {
        try
        {
            var result = import();
            output.WriteLine(JsonSerializer.Serialize(new { result.Success, result.SourceRowCount, result.WrittenRowCount,
                result.SourceSha256, result.SourceSheet, target = targetText.ToLowerInvariant(),
                outputPath = targetText.Equals("json", StringComparison.OrdinalIgnoreCase) ? outputPath : null },
                new JsonSerializerOptions(JsonSerializerDefaults.Web)));
            return 0;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException or UnauthorizedAccessException or JsonException or ArgumentException or FormatException or DbException)
        {
            return Fail(output, "TeacherClassHourImportFailed", ex.Message);
        }
    }

    private static int Usage(TextWriter error, string message) { error.WriteLine(message); return 64; }
    private static int Fail(TextWriter output, string code, string message)
    {
        output.WriteLine(JsonSerializer.Serialize(new { success = false, code, message }));
        return 2;
    }
}
