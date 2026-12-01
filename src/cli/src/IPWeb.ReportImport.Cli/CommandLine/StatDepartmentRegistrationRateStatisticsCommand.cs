using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Normalization;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.CommandLine;

public static class StatDepartmentRegistrationRateStatisticsCommand
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Length == 0 || args.Contains("--help", StringComparer.OrdinalIgnoreCase))
        {
            output.WriteLine("Usage: ipweb-import student-stat-department-registration-rate-statistics import --file <xlsx> [--manifest <normalization.manifest.json>] [--sheet 學12-1] [--target json|mssql] [--output <artifact.json>] [--format json] [--university-lookup legacy|dapper]");
            return 0;
        }

        if (args.Length < 2 || args[0] != "student-stat-department-registration-rate-statistics" || args[1] != "import")
        {
            error.WriteLine("Unsupported command. Use: student-stat-department-registration-rate-statistics import --file <xlsx>");
            return 64;
        }

        var values = ParseOptions(args.Skip(2).ToArray());
        if (!values.TryGetValue("--file", out var filePath) || string.IsNullOrWhiteSpace(filePath))
        {
            error.WriteLine("Missing required option: --file <xlsx>");
            return 64;
        }

        var format = values.GetValueOrDefault("--format", "json");
        if (!string.Equals(format, "json", StringComparison.OrdinalIgnoreCase))
        {
            error.WriteLine("Only --format json is supported.");
            return 64;
        }

        if (!TryParseTarget(values, out var target, out var targetIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(targetIssue), JsonOptions));
            return 2;
        }

        if (!PersistenceTargetPolicy.TryValidate(ToAccountingTarget(target), out var targetPolicyIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(ToStudentIssue(targetPolicyIssue)), JsonOptions));
            return 2;
        }

        if (target == StatDepartmentRegistrationRateStatisticsPersistenceTarget.Json &&
            string.IsNullOrWhiteSpace(values.GetValueOrDefault("--output")))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new(
                "MissingOutputPath",
                "--output is required when --target json is used.",
                null,
                null)), JsonOptions));
            return 2;
        }

        // 表冊批次（契約 report_batch，2026-12-01）：帶 --manifest 時來源由 manifest／標準化檔名判斷，必須為 STAT。
        var manifestPath = values.GetValueOrDefault("--manifest");
        if (values.ContainsKey("--manifest") && string.IsNullOrWhiteSpace(manifestPath))
        {
            error.WriteLine("Missing value for option: --manifest <normalization.manifest.json>");
            return 64;
        }
        if (manifestPath is not null)
        {
            string? resolved;
            try { resolved = DataSourceResolver.Resolve(filePath, null, null); }
            catch (AccountingImportException ex)
            {
                var first = ex.Issues.FirstOrDefault();
                output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new(first?.Code ?? "DataSourceUnresolved", first?.Message ?? ex.Message, null, "DataSource")), JsonOptions));
                return 2;
            }
            if (resolved != "STAT")
            {
                output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new(
                    "DataSourceMismatch", $"manifest 來源 {resolved} 不是 STAT。", null, "DataSource")), JsonOptions));
                return 2;
            }
        }

        var request = new StatDepartmentRegistrationRateStatisticsImportRequest(
            FilePath: filePath,
            SheetName: values.GetValueOrDefault("--sheet") ?? "學12-1",
            DryRun: target == StatDepartmentRegistrationRateStatisticsPersistenceTarget.Json,
            OutputFormat: "json",
            Target: target,
            OutputPath: values.GetValueOrDefault("--output"),
            SourceManifestPath: manifestPath);

        if (!TryCreateReferenceResolvers(
                values.GetValueOrDefault("--university-lookup", "legacy"),
                out var universityResolver,
                out var periodResolver,
                out var resolverIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(resolverIssue), JsonOptions));
            return 2;
        }

        if (!TryCreatePersistence(target, out var persistence, out var persistenceIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(persistenceIssue), JsonOptions));
            return 2;
        }

        var importer = StatDepartmentRegistrationRateStatisticsImporter.CreateDefault(
            persistence,
            universityResolver,
            periodResolver);
        var outcome = importer.Import(request);
        output.WriteLine(JsonSerializer.Serialize(outcome, JsonOptions));
        return outcome.Success ? 0 : 2;
    }

    private static bool TryParseTarget(
        IReadOnlyDictionary<string, string?> values,
        out StatDepartmentRegistrationRateStatisticsPersistenceTarget target,
        out StatDepartmentRegistrationRateStatisticsValidationIssue issue)
    {
        var rawTarget = values.GetValueOrDefault("--target");
        if (values.ContainsKey("--dry-run"))
        {
            if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
            {
                target = StatDepartmentRegistrationRateStatisticsPersistenceTarget.Json;
                issue = new("DryRunTargetConflict", "--dry-run cannot be combined with --target mssql.", null, null);
                return false;
            }

            target = StatDepartmentRegistrationRateStatisticsPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.IsNullOrWhiteSpace(rawTarget) || string.Equals(rawTarget, "json", StringComparison.OrdinalIgnoreCase))
        {
            target = StatDepartmentRegistrationRateStatisticsPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
        {
            target = StatDepartmentRegistrationRateStatisticsPersistenceTarget.Mssql;
            issue = default!;
            return true;
        }

        target = StatDepartmentRegistrationRateStatisticsPersistenceTarget.Json;
        issue = new("InvalidPersistenceTarget", $"Unsupported persistence target '{rawTarget}'.", null, null);
        return false;
    }

    private static bool TryCreatePersistence(
        StatDepartmentRegistrationRateStatisticsPersistenceTarget target,
        out IStatDepartmentRegistrationRateStatisticsPersistence persistence,
        out StatDepartmentRegistrationRateStatisticsValidationIssue issue)
    {
        if (target == StatDepartmentRegistrationRateStatisticsPersistenceTarget.Json)
        {
            persistence = new JsonStatDepartmentRegistrationRateStatisticsPersistence();
            issue = default!;
            return true;
        }

        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            persistence = new JsonStatDepartmentRegistrationRateStatisticsPersistence();
            issue = new(
                "PersistenceUnavailable",
                "ConnectionStrings:Opendata is required when --target mssql is used.",
                null,
                null);
            return false;
        }

        persistence = new SqlStatDepartmentRegistrationRateStatisticsPersistence(
            new SqlAccountingDbContextFactory(connectionString),
            new DapperSysSequenceService(), null, new SqlReportBatchService(ReportBatchCatalog.LoadDefault()));
        issue = default!;
        return true;
    }

    private static bool TryCreateReferenceResolvers(
        string? lookupMode,
        out IUniversityKeyResolver universityResolver,
        out IStatDepartmentRegistrationRateStatisticsPeriodKeyResolver periodResolver,
        out StatDepartmentRegistrationRateStatisticsValidationIssue issue)
    {
        var mode = lookupMode ?? "legacy";
        if (!string.Equals(mode, "legacy", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase))
        {
            universityResolver = default!;
            periodResolver = default!;
            issue = new("InvalidUniversityLookupMode", $"Unsupported university lookup mode '{mode}'.", null, null);
            return false;
        }

        var settings = CliSettings.LoadDefault();
        var opendataConnectionString = settings.GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(opendataConnectionString))
        {
            universityResolver = default!;
            periodResolver = default!;
            issue = new(
                "ReferenceLookupUnavailable",
                "ConnectionStrings:Opendata is required for legacy university lookup.",
                null,
                null);
            return false;
        }

        // Legacy parity (ImportExcel Public.GetRptMstKey on HEIP_Conn): report periods come from the target (Opendata/HEIP) SYS_RPT_MST.
        var periodConnectionString = opendataConnectionString;

        universityResolver = new LegacyUniversityKeyResolver(
            new DapperUniversityQueryService(new SqlConnectionFactory(opendataConnectionString)),
            string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase) ? "Dapper" : "Legacy");
        periodResolver = new DapperStatDepartmentRegistrationRateStatisticsPeriodKeyResolver(
            new SqlConnectionFactory(periodConnectionString));
        issue = default!;
        return true;
    }

    private static ReportPersistenceTarget ToAccountingTarget(StatDepartmentRegistrationRateStatisticsPersistenceTarget target)
        => target == StatDepartmentRegistrationRateStatisticsPersistenceTarget.Mssql
            ? ReportPersistenceTarget.Mssql
            : ReportPersistenceTarget.Json;

    private static StatDepartmentRegistrationRateStatisticsValidationIssue ToStudentIssue(ValidationIssue issue)
        => new(issue.Code, issue.Message, issue.SourceRowNumber, issue.Field);

    private static StatDepartmentRegistrationRateStatisticsImportOutcome FailedOutcome(
        StatDepartmentRegistrationRateStatisticsValidationIssue issue)
        => new(
            Success: false,
            TableName: "STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS",
            SourceRowCount: 0,
            PreparedRowCount: 0,
            StageTraces: [],
            Issues: [issue],
            Persistence: null);

    private static Dictionary<string, string?> ParseOptions(string[] args)
    {
        var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < args.Length; i++)
        {
            var current = args[i];
            if (current == "--dry-run")
            {
                values[current] = "true";
                continue;
            }

            if (!current.StartsWith("--", StringComparison.Ordinal))
            {
                continue;
            }

            if (i + 1 >= args.Length || args[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                values[current] = null;
                continue;
            }

            values[current] = args[++i];
        }

        return values;
    }
}
