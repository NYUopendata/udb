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
/// 教9、教14～教18 人事處當期來源（契約 teacher-personnel-current-moe）：六支命令帶 --source moe 時改走此路徑；
/// 不帶 --source 時仍為 114 核准命令，行為不變。
/// </summary>
public static class CurrentPersonnelTeacherImportCommand
{
    public static IReadOnlyList<string> Commands => PersonnelTeacherCurrentContract.Commands;

    /// <summary>輸出一律 camelCase（契約 outputs：issues[].code、sourceRowNumber…；預覽 rows[].sourceRowNumber、values）。</summary>
    public static readonly JsonSerializerOptions Json = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Contains("--help"))
        {
            output.WriteLine($"Usage: {(args.Length > 0 ? args[0] : "<command>")} import --source moe --file <normalized.xlsx> --manifest <manifest.json> --config <config.json> --target json --output <preview.json> | --target mssql");
            return 0;
        }
        var allowed = new HashSet<string>(["--source", "--file", "--manifest", "--config", "--target", "--output"], StringComparer.Ordinal);
        var options = new Dictionary<string, string>(StringComparer.Ordinal);
        if (args.Length < 2 || args[1] != "import" || !Commands.Contains(args[0])) { error.WriteLine("Unsupported personnel teacher command."); return 64; }
        for (var i = 2; i < args.Length; i += 2)
            if (i + 1 >= args.Length || !allowed.Contains(args[i]) || args[i + 1].StartsWith("--", StringComparison.Ordinal) || !options.TryAdd(args[i], args[i + 1]))
            { error.WriteLine("Unknown, duplicate, or incomplete option."); return 64; }
        if (!new[] { "--source", "--file", "--manifest", "--config", "--target" }.All(options.ContainsKey)
            || options["--source"] != "moe" || options["--target"] is not ("json" or "mssql")
            || (options["--target"] == "json") != options.ContainsKey("--output"))
        { error.WriteLine("Use --source moe --file --manifest --config --target json|mssql; JSON requires --output, MSSQL forbids it."); return 64; }
        var target = options["--target"];
        if (!PersistenceTargetPolicy.TryValidate(target == "json" ? ReportPersistenceTarget.Json : ReportPersistenceTarget.Mssql, out var policy))
            return Fail(output, policy.Code, policy.Message, []);
        try
        {
            var spec = PersonnelTeacherCurrentContract.Spec(args[0]);
            var book = CurrentTeacherImportCommand.ReadVerified(options["--file"], options["--manifest"], options["--config"], spec.Headers.ToArray());
            var dataSource = DataSourceResolver.Resolve(options["--file"], book.FilePath, null);
            if (dataSource != PersonnelTeacherCurrentContract.DataSource)
                return Fail(output, "DataSourceMismatch", $"manifest 來源 {dataSource} 不是 MOE（--source moe）。", []);
            var cs = CliSettings.LoadDefault().GetConnectionString("Opendata")
                ?? throw new InvalidOperationException("Opendata reference connection is required.");
            var factory = new SqlConnectionFactory(cs);
            var universities = new DapperUniversityQueryService(factory);
            var periods = new DapperTeacherClassHourReportMasterQuery(factory);
            var plan = PersonnelTeacherCurrentContract.Prepare(args[0], book.Rows,
                id => universities.GetUniversityKeyByNormalizedId(id)?.UNIVERSITY_KEY,
                (year, semester) => periods.GetReportMasterKey(year, semester));
            if (plan.Issues.Count > 0)
            {
                if (target == "json") WritePreview(options["--output"], plan);
                return Fail(output, "PersonnelTeacherValidationFailed", $"來源驗證失敗，共 {plan.Issues.Count} 個問題。", plan.Issues, book.Rows.Count);
            }
            long? batchId = null;
            var written = 0;
            if (target == "json") WritePreview(options["--output"], plan);
            else
            {
                var result = new PersonnelTeacherCurrentPersistence(new SqlAccountingDbContextFactory(cs),
                    new SqlReportBatchService(ReportBatchCatalog.LoadDefault()), options["--manifest"], null,
                    spec.SequenceKeyColumn is null ? null : new DapperSysSequenceService()).Commit(plan);
                batchId = result.BatchId; written = result.Written;
            }
            output.WriteLine(JsonSerializer.Serialize(new
            {
                success = true, command = args[0], table = spec.Table, year = plan.Year, periodKeys = plan.PeriodKeys, dataSource,
                sourceRowCount = book.Rows.Count, preparedRowCount = plan.Rows.Count, committedRowCount = written, batchId, target,
                issues = Array.Empty<object>()
            }, Json));
            return 0;
        }
        catch (AccountingImportException ex)
        {
            return Fail(output, ex.Issues.FirstOrDefault()?.Code ?? "PersonnelTeacherImportFailed", ex.Message,
                ex.Issues.Select(i => new PersonnelCurrentIssue(i.Code, i.SourceRowNumber ?? 0, "", "", i.Field ?? "", "", i.Message)).ToArray());
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return Fail(output, "PersonnelTeacherImportFailed", ex.Message, []);
        }
    }

    private static void WritePreview(string path, PersonnelCurrentPlan plan)
    {
        using var stream = new FileStream(path, FileMode.CreateNew);
        JsonSerializer.Serialize(stream, new
        {
            schema = "ipweb.teacher.personnel-current-preview.v1", command = plan.Spec.Command, table = plan.Spec.Table,
            year = plan.Year, periodKeys = plan.PeriodKeys, issues = plan.Issues,
            writePlan = new { columns = plan.Spec.Columns.Select(c => c.Name), rows = plan.Rows }
        }, new JsonSerializerOptions(Json) { WriteIndented = true });
    }

    public static string FailureJson(string code, string message, IReadOnlyList<PersonnelCurrentIssue> issues, int? sourceRowCount = null)
        => JsonSerializer.Serialize(new { success = false, code, message, sourceRowCount, issues }, Json);

    private static int Fail(TextWriter output, string code, string message, IReadOnlyList<PersonnelCurrentIssue> issues, int? sourceRowCount = null)
    {
        output.WriteLine(FailureJson(code, message, issues, sourceRowCount));
        return 2;
    }
}
