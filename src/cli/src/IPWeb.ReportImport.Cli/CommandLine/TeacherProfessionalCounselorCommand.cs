using System.Text.Json;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.ReportImport.Cli.CommandLine;

public static class TeacherProfessionalCounselorCommand
{
    public const string Name = "teacher-professional-counselor";
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Contains("--help"))
        {
            output.WriteLine("Usage: teacher-professional-counselor import --source hedb|tvedb --file <standard.xlsx> --manifest <manifest.json> --config <normalization.json> --target json|mssql [--output <new.json> for json only]");
            return 0;
        }
        var allowed = new HashSet<string>(["--source", "--file", "--manifest", "--config", "--target", "--output"]);
        var options = new Dictionary<string, string>();
        if (args.Length < 2 || args[1] != "import") return 64;
        for (var i = 2; i < args.Length; i += 2)
            if (i + 1 >= args.Length || !allowed.Contains(args[i]) || args[i + 1].StartsWith("--") || !options.TryAdd(args[i], args[i + 1]))
            { error.WriteLine("Unknown, duplicate, or incomplete option."); return 64; }
        if (!new[] { "--source", "--file", "--manifest", "--config", "--target" }.All(options.ContainsKey)
            || options["--source"] is not ("hedb" or "tvedb") || options["--target"] is not ("json" or "mssql")
            || (options["--target"] == "json") != options.ContainsKey("--output"))
        { error.WriteLine("Provide one source and its standard file, manifest, config; JSON requires --output."); return 64; }
        var sql = options["--target"] == "mssql";
        if (!PersistenceTargetPolicy.TryValidate(sql ? ReportPersistenceTarget.Mssql : ReportPersistenceTarget.Json, out var issue))
        { output.WriteLine(JsonSerializer.Serialize(new { success = false, issue.Code, issue.Message })); return 2; }
        ProfessionalCounselorRow[] rows = [];
        var sheet = "";
        var state = "not_started";
        string? failure = null;
        string? diagnosticOutput = null;
        try
        {
            using var config = JsonDocument.Parse(File.ReadAllText(options["--config"]));
            using var manifest = JsonDocument.Parse(File.ReadAllText(options["--manifest"]));
            var mapping = config.RootElement.GetProperty("mappings").EnumerateArray()
                .Single(m => m.GetProperty("id").GetString() == manifest.RootElement.GetProperty("configId").GetString());
            var source = options["--source"].ToUpperInvariant();
            if (mapping.GetProperty("target").GetProperty("dataSource").GetString() != source)
                throw new InvalidDataException("CLI source differs from normalized config source.");
            var book = CurrentTeacherImportCommand.ReadVerified(options["--file"], options["--manifest"], options["--config"],
                TeacherProfessionalCounselorContractBoundary.Headers);
            sheet = book.SheetName;
            rows = new TeacherProfessionalCounselorContractBoundary().Parse(book.Rows, source);
            var connection = CliSettings.LoadDefault().GetConnectionString("Opendata")
                ?? throw new InvalidOperationException("Opendata connection is required.");
            var factory = new SqlConnectionFactory(connection);
            var schools = new DapperUniversityQueryService(factory);
            var periods = new DapperTeacherClassHourReportMasterQuery(factory);
            TeacherProfessionalCounselorReferences.Resolve(rows,
                id => schools.GetUniversityKey(id)?.UNIVERSITY_KEY, periods.GetReportMasterKey);
            if (sql)
            {
                state = "writing";
                new TeacherProfessionalCounselorPersistence(new SqlAccountingDbContextFactory(connection), new DapperSysSequenceService(), new IPWeb.ReportImport.Cli.Infrastructure.Batch.SqlReportBatchService(IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchCatalog.LoadDefault()), options["--manifest"]).Commit(rows);
                state = "committed";
            }
            else
            {
                using var stream = new FileStream(options["--output"], FileMode.CreateNew);
                JsonSerializer.Serialize(stream, new { schema = "ipweb.teacher.professional-counselor-preview.v1", rows }, JsonOptions);
                state = "preview";
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            failure = ex.Message;
            state = state == "writing" ? "rolled_back" : "blocked";
            foreach (var row in rows.Where(r => r.Status == "ready")) row.Status = "not_committed";
        }
        try { diagnosticOutput = CurrentTeacherDirectHours.ExportDiagnostics(options["--file"], sheet, rows.SelectMany(r => r.Diagnostics).ToArray()); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { failure = (failure is null ? "" : failure + "; ") + "Diagnostic export failed: " + ex.Message; }
        var rejected = rows.Count(r => r.Status == "rejected");
        var result = new { schema = "ipweb.teacher.professional-counselor-result.v1", success = failure is null && rejected == 0,
            transactionStatus = state, sourceRowCount = rows.Length, written = rows.Count(r => r.Status == "written"),
            ignored = rows.Count(r => r.Status == "ignored"), rejected, notCommitted = rows.Count(r => r.Status == "not_committed"),
            warningCount = rows.Sum(r => r.Diagnostics.Count(d => d.Disposition == "warning")), diagnosticOutput, failure, rows };
        output.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
        return failure is not null ? 2 : rejected > 0 ? 1 : 0;
    }

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
}
