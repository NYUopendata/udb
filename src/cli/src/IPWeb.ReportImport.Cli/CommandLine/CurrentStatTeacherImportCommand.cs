using System.Text.Encodings.Web;
using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Normalization;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Teacher;

namespace IPWeb.ReportImport.Cli.CommandLine;

/// <summary>
/// 教1（教師系列）、教5、教6 統計處當期來源（契約 teacher-stat-current）：三支命令帶 --source stat 時改走此路徑；
/// 不帶 --source 時仍為 114 核准命令，行為不變。
/// </summary>
public static class CurrentStatTeacherImportCommand
{
    public static IReadOnlyList<string> Commands => StatTeacherCurrentContract.Commands;

    public static readonly JsonSerializerOptions Json = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Contains("--help"))
        {
            output.WriteLine($"Usage: {(args.Length > 0 ? args[0] : "<command>")} import --source stat --file <normalized.xlsx> --manifest <manifest.json> --config <config.json> --target json --output <preview.json> | --target mssql");
            return 0;
        }
        var allowed = new HashSet<string>(["--source", "--file", "--manifest", "--config", "--target", "--output"], StringComparer.Ordinal);
        var options = new Dictionary<string, string>(StringComparer.Ordinal);
        if (args.Length < 2 || args[1] != "import" || !Commands.Contains(args[0])) { error.WriteLine("Unsupported stat teacher command."); return 64; }
        for (var i = 2; i < args.Length; i += 2)
            if (i + 1 >= args.Length || !allowed.Contains(args[i]) || args[i + 1].StartsWith("--", StringComparison.Ordinal) || !options.TryAdd(args[i], args[i + 1]))
            { error.WriteLine("Unknown, duplicate, or incomplete option."); return 64; }
        if (!new[] { "--source", "--file", "--manifest", "--config", "--target" }.All(options.ContainsKey)
            || options["--source"] != "stat" || options["--target"] is not ("json" or "mssql")
            || (options["--target"] == "json") != options.ContainsKey("--output"))
        { error.WriteLine("Use --source stat --file --manifest --config --target json|mssql; JSON requires --output, MSSQL forbids it."); return 64; }
        var target = options["--target"];
        if (!PersistenceTargetPolicy.TryValidate(target == "json" ? ReportPersistenceTarget.Json : ReportPersistenceTarget.Mssql, out var policy))
            return Fail(output, policy.Code, policy.Message, []);
        try
        {
            var command = args[0];
            var declared = DeclaredHeaders(options["--manifest"]);
            var expected = StatTeacherCurrentContract.ExpectedHeaders(command, declared)
                ?? throw new AccountingImportException([new("HeaderMismatch", "標準化表頭與契約不符（教6 年度須連續）。", null, null)]);
            var book = CurrentTeacherImportCommand.ReadVerified(options["--file"], options["--manifest"], options["--config"], expected);
            var dataSource = DataSourceResolver.Resolve(options["--file"], book.FilePath, null);
            if (dataSource != StatTeacherCurrentContract.DataSource)
                return Fail(output, "DataSourceMismatch", $"manifest 來源 {dataSource} 不是 STAT（--source stat）。", [], book.Rows.Count);
            var settings = CliSettings.LoadDefault();
            var cs = settings.GetConnectionString("Opendata")
                ?? throw new InvalidOperationException("Opendata reference connection is required.");
            var factory = new SqlConnectionFactory(cs);
            var universities = new DapperUniversityQueryService(factory);
            Func<string, string?>? ulist = null, heip = null;
            if (command == StatTeacherCurrentContract.Integration)
            {
                var ulistCs = settings.GetConnectionString("Ulist");
                if (string.IsNullOrWhiteSpace(ulistCs)) throw new InvalidOperationException("Ulist connection is required for SYS_B_PERIOD.");
                var periods = new StatTeacherIntegrationPeriodQueryService(new SqlConnectionFactory(ulistCs)).ReadPeriods();
                ulist = year =>
                {
                    var keys = periods.Where(p => p.Year == year && p.Semester == "1").Select(p => p.PeriodKey).Distinct().ToArray();
                    return keys.Length switch { 0 => null, 1 => keys[0], _ => throw new InvalidOperationException($"SYS_B_PERIOD {year}/1 有 {keys.Length} 個期別鍵") };
                };
                var master = new DapperTeacherClassHourReportMasterQuery(factory);
                heip = year => master.GetReportMasterKey(year, "1");
            }
            var plan = StatTeacherCurrentContract.Prepare(command, book.Headers, book.Rows,
                id => universities.GetUniversityKey(id)?.UNIVERSITY_KEY, ulist, heip);
            if (plan.Issues.Count > 0)
            {
                if (target == "json") WritePreview(options["--output"], plan);
                return Fail(output, "StatTeacherValidationFailed", $"來源驗證失敗，共 {plan.Issues.Count} 個問題。", plan.Issues, book.Rows.Count);
            }
            long? batchId = null;
            var written = 0;
            if (target == "json") WritePreview(options["--output"], plan);
            else
            {
                var result = new StatTeacherCurrentPersistence(new SqlAccountingDbContextFactory(cs), new DapperSysSequenceService(),
                    new SqlReportBatchService(ReportBatchCatalog.LoadDefault()), options["--manifest"]).Commit(plan);
                batchId = result.BatchId; written = result.Written;
            }
            output.WriteLine(JsonSerializer.Serialize(new
            {
                success = true, command, table = plan.Spec.Table, year = plan.Year, periodKey = plan.PeriodKey, dataSource,
                sourceRowCount = book.Rows.Count, preparedRowCount = plan.Rows.Count, committedRowCount = written, batchId, target,
                issues = Array.Empty<object>()
            }, Json));
            return 0;
        }
        catch (AccountingImportException ex)
        {
            return Fail(output, ex.Issues.FirstOrDefault()?.Code ?? "StatTeacherImportFailed", ex.Message,
                ex.Issues.Select(i => new StatCurrentIssue(i.Code, i.SourceRowNumber ?? 0, "", i.Field ?? "", "", i.Message)).ToArray());
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return Fail(output, "StatTeacherImportFailed", ex.Message, []);
        }
    }

    /// <summary>manifest 宣告的標準化表頭；實際綁定與逐列核對仍由 ReadVerified 執行。</summary>
    private static string[] DeclaredHeaders(string manifest)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(manifest));
        return doc.RootElement.GetProperty("headers").EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
    }

    private static void WritePreview(string path, StatCurrentPlan plan)
    {
        using var stream = new FileStream(path, FileMode.CreateNew);
        JsonSerializer.Serialize(stream, new
        {
            schema = "ipweb.teacher.stat-current-preview.v1", command = plan.Spec.Command, table = plan.Spec.Table,
            year = plan.Year, periodKey = plan.PeriodKey, issues = plan.Issues,
            writePlan = new { keyColumn = plan.Spec.KeyColumn, columns = plan.Spec.Columns.Select(c => c.Name), rows = plan.Rows }
        }, new JsonSerializerOptions(Json) { WriteIndented = true });
    }

    public static string FailureJson(string code, string message, IReadOnlyList<StatCurrentIssue> issues, int? sourceRowCount = null)
        => JsonSerializer.Serialize(new { success = false, code, message, sourceRowCount, issues }, Json);

    private static int Fail(TextWriter output, string code, string message, IReadOnlyList<StatCurrentIssue> issues, int? sourceRowCount = null)
    {
        output.WriteLine(FailureJson(code, message, issues, sourceRowCount));
        return 2;
    }
}
