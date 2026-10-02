using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.CommandLine;

public static class StatForeignStudentStatisticsCommand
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
            output.WriteLine("Usage: ipweb-import student-stat-foreign-student-statistics import --file <xlsx> [--sheet 學3-1~4] [--target json|mssql] [--output <artifact.json>] [--format json] [--university-lookup legacy|dapper]");
            return 0;
        }

        if (args.Length < 2 || args[0] != "student-stat-foreign-student-statistics" || args[1] != "import")
        {
            error.WriteLine("Unsupported command. Use: student-stat-foreign-student-statistics import --file <xlsx>");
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

        if (target == StatForeignStudentStatisticsPersistenceTarget.Json && string.IsNullOrWhiteSpace(values.GetValueOrDefault("--output")))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new(
                "MissingOutputPath",
                "--output is required when --target json is used.",
                null,
                null)), JsonOptions));
            return 2;
        }

        var request = new StatForeignStudentStatisticsImportRequest(
            FilePath: filePath,
            SheetName: values.GetValueOrDefault("--sheet"),
            DryRun: target == StatForeignStudentStatisticsPersistenceTarget.Json,
            OutputFormat: "json",
            Target: target,
            OutputPath: values.GetValueOrDefault("--output"));

        if (!TryCreateReferenceResolvers(
                values.GetValueOrDefault("--university-lookup", "legacy"),
                out var universityResolver,
                out var reportMasterResolver,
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

        var importer = StatForeignStudentStatisticsImporter.CreateDefault(persistence, universityResolver, reportMasterResolver);
        var outcome = importer.Import(request);
        output.WriteLine(JsonSerializer.Serialize(outcome, JsonOptions));
        return outcome.Success ? 0 : 2;
    }

    private static bool TryParseTarget(
        IReadOnlyDictionary<string, string?> values,
        out StatForeignStudentStatisticsPersistenceTarget target,
        out StatForeignStudentStatisticsValidationIssue issue)
    {
        var rawTarget = values.GetValueOrDefault("--target");
        if (values.ContainsKey("--dry-run"))
        {
            if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
            {
                target = StatForeignStudentStatisticsPersistenceTarget.Json;
                issue = new("DryRunTargetConflict", "--dry-run cannot be combined with --target mssql.", null, null);
                return false;
            }

            target = StatForeignStudentStatisticsPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.IsNullOrWhiteSpace(rawTarget) || string.Equals(rawTarget, "json", StringComparison.OrdinalIgnoreCase))
        {
            target = StatForeignStudentStatisticsPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
        {
            target = StatForeignStudentStatisticsPersistenceTarget.Mssql;
            issue = default!;
            return true;
        }

        target = StatForeignStudentStatisticsPersistenceTarget.Json;
        issue = new("InvalidPersistenceTarget", $"Unsupported persistence target '{rawTarget}'.", null, null);
        return false;
    }

    private static bool TryCreatePersistence(
        StatForeignStudentStatisticsPersistenceTarget target,
        out IStatForeignStudentStatisticsPersistence persistence,
        out StatForeignStudentStatisticsValidationIssue issue)
    {
        if (target == StatForeignStudentStatisticsPersistenceTarget.Json)
        {
            persistence = new JsonStatForeignStudentStatisticsPersistence();
            issue = default!;
            return true;
        }

        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            persistence = new JsonStatForeignStudentStatisticsPersistence();
            issue = new("PersistenceUnavailable", "ConnectionStrings:Opendata is required when --target mssql is used.", null, null);
            return false;
        }

        persistence = new SqlStatForeignStudentStatisticsPersistence(
            new SqlAccountingDbContextFactory(connectionString),
            new DapperSysSequenceService());
        issue = default!;
        return true;
    }

    private static bool TryCreateReferenceResolvers(
        string? lookupMode,
        out IUniversityKeyResolver universityResolver,
        out IStatForeignStudentStatisticsRptMstKeyResolver reportMasterResolver,
        out StatForeignStudentStatisticsValidationIssue issue)
    {
        var mode = lookupMode ?? "legacy";
        if (!string.Equals(mode, "legacy", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase))
        {
            universityResolver = default!;
            reportMasterResolver = default!;
            issue = new("InvalidUniversityLookupMode", $"Unsupported university lookup mode '{mode}'.", null, null);
            return false;
        }

        var settings = CliSettings.LoadDefault();
        var opendataConnectionString = settings.GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(opendataConnectionString))
        {
            universityResolver = default!;
            reportMasterResolver = default!;
            issue = new("ReferenceLookupUnavailable", "ConnectionStrings:Opendata is required for legacy university lookup.", null, null);
            return false;
        }

        var universityConnectionFactory = new SqlConnectionFactory(opendataConnectionString);
        var reportMasterConnectionString = settings.GetConnectionString("Ulist");
        if (string.IsNullOrWhiteSpace(reportMasterConnectionString))
        {
            reportMasterConnectionString = opendataConnectionString;
        }

        var reportMasterConnectionFactory = new SqlConnectionFactory(reportMasterConnectionString);
        universityResolver = new LegacyUniversityKeyResolver(
            new DapperUniversityQueryService(universityConnectionFactory),
            string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase) ? "Dapper" : "Legacy");
        reportMasterResolver = new DapperStatForeignStudentStatisticsRptMstKeyResolver(
            new DapperStatForeignStudentStatisticsReportMasterQueryService(reportMasterConnectionFactory));
        issue = default!;
        return true;
    }

    private static ReportPersistenceTarget ToAccountingTarget(StatForeignStudentStatisticsPersistenceTarget target)
        => target == StatForeignStudentStatisticsPersistenceTarget.Mssql
            ? ReportPersistenceTarget.Mssql
            : ReportPersistenceTarget.Json;

    private static StatForeignStudentStatisticsValidationIssue ToStudentIssue(ValidationIssue issue)
        => new(issue.Code, issue.Message, issue.SourceRowNumber, issue.Field);

    private static StatForeignStudentStatisticsImportOutcome FailedOutcome(StatForeignStudentStatisticsValidationIssue issue)
        => new(
            Success: false,
            TableName: "STAT_FOREIGN_STUDENT_STATISTICS",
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
