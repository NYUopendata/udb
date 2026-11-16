using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.CommandLine;

public static class StatDropOutStudentStatisticsCommand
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
            output.WriteLine("Usage: ipweb-import student-stat-drop-out-student-statistics import --file <xlsx> [--sheet 學14] [--data-source STAT|TVEDB|HEDB] [--target json|mssql] [--output <artifact.json>] [--format json] [--university-lookup legacy|dapper]");
            return 0;
        }

        if (args.Length < 2 || args[0] != "student-stat-drop-out-student-statistics" || args[1] != "import")
        {
            error.WriteLine("Unsupported command. Use: student-stat-drop-out-student-statistics import --file <xlsx>");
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

        if (!StatStudentDataSource.TryNormalize(values.GetValueOrDefault("--data-source"), out var dataSource))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new(
                "InvalidDataSource",
                "--data-source must be STAT, TVEDB, or HEDB.",
                null,
                "DataSource")), JsonOptions));
            return 2;
        }

        if (target == StatDropOutStudentStatisticsPersistenceTarget.Json &&
            string.IsNullOrWhiteSpace(values.GetValueOrDefault("--output")))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new(
                "MissingOutputPath",
                "--output is required when --target json is used.",
                null,
                null)), JsonOptions));
            return 2;
        }

        var request = new StatDropOutStudentStatisticsImportRequest(
            FilePath: filePath,
            SheetName: values.GetValueOrDefault("--sheet") ?? "學14",
            DryRun: target == StatDropOutStudentStatisticsPersistenceTarget.Json,
            OutputFormat: "json",
            Target: target,
            OutputPath: values.GetValueOrDefault("--output"),
            DataSource: dataSource);

        if (!TryCreateReferenceResolvers(
                values.GetValueOrDefault("--university-lookup", "legacy"),
                out var universityResolver,
                out var periodResolver,
                out var educationSystemResolver,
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

        var importer = StatDropOutStudentStatisticsImporter.CreateDefault(
            persistence,
            universityResolver,
            periodResolver,
            educationSystemResolver);
        var outcome = importer.Import(request);
        output.WriteLine(JsonSerializer.Serialize(outcome, JsonOptions));
        return outcome.Success ? 0 : 2;
    }

    private static bool TryParseTarget(
        IReadOnlyDictionary<string, string?> values,
        out StatDropOutStudentStatisticsPersistenceTarget target,
        out StatDropOutStudentStatisticsValidationIssue issue)
    {
        var rawTarget = values.GetValueOrDefault("--target");
        if (values.ContainsKey("--dry-run"))
        {
            if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
            {
                target = StatDropOutStudentStatisticsPersistenceTarget.Json;
                issue = new("DryRunTargetConflict", "--dry-run cannot be combined with --target mssql.", null, null);
                return false;
            }

            target = StatDropOutStudentStatisticsPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.IsNullOrWhiteSpace(rawTarget) || string.Equals(rawTarget, "json", StringComparison.OrdinalIgnoreCase))
        {
            target = StatDropOutStudentStatisticsPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
        {
            target = StatDropOutStudentStatisticsPersistenceTarget.Mssql;
            issue = default!;
            return true;
        }

        target = StatDropOutStudentStatisticsPersistenceTarget.Json;
        issue = new("InvalidPersistenceTarget", $"Unsupported persistence target '{rawTarget}'.", null, null);
        return false;
    }

    private static bool TryCreatePersistence(
        StatDropOutStudentStatisticsPersistenceTarget target,
        out IStatDropOutStudentStatisticsPersistence persistence,
        out StatDropOutStudentStatisticsValidationIssue issue)
    {
        if (target == StatDropOutStudentStatisticsPersistenceTarget.Json)
        {
            persistence = new JsonStatDropOutStudentStatisticsPersistence();
            issue = default!;
            return true;
        }

        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            persistence = new JsonStatDropOutStudentStatisticsPersistence();
            issue = new(
                "PersistenceUnavailable",
                "ConnectionStrings:Opendata is required when --target mssql is used.",
                null,
                null);
            return false;
        }

        persistence = new SqlStatDropOutStudentStatisticsPersistence(
            new SqlAccountingDbContextFactory(connectionString),
            new DapperSysSequenceService());
        issue = default!;
        return true;
    }

    private static bool TryCreateReferenceResolvers(
        string? lookupMode,
        out IUniversityKeyResolver universityResolver,
        out IStatDropOutStudentStatisticsPeriodKeyResolver periodResolver,
        out IStatStudentEducationSystemResolver educationSystemResolver,
        out StatDropOutStudentStatisticsValidationIssue issue)
    {
        var mode = lookupMode ?? "legacy";
        if (!string.Equals(mode, "legacy", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase))
        {
            universityResolver = default!;
            periodResolver = default!;
            educationSystemResolver = default!;
            issue = new("InvalidUniversityLookupMode", $"Unsupported university lookup mode '{mode}'.", null, null);
            return false;
        }

        var settings = CliSettings.LoadDefault();
        if (!StatStudentReferenceConfigurationFactory.TryCreate(
                settings.GetConnectionString("Opendata"),
                settings.GetConnectionString("Ulist"),
                out var referenceConfiguration,
                out var configurationIssue))
        {
            universityResolver = default!;
            periodResolver = default!;
            educationSystemResolver = default!;
            issue = new(configurationIssue.Code, configurationIssue.Message, null, configurationIssue.Field);
            return false;
        }

        universityResolver = new LegacyUniversityKeyResolver(
            new DapperUniversityQueryService(new SqlConnectionFactory(referenceConfiguration.OpendataConnectionString)),
            string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase) ? "Dapper" : "Legacy");
        periodResolver = new DapperStatDropOutStudentStatisticsPeriodKeyResolver(
            new DapperStatDropOutStudentStatisticsPeriodQueryService(new SqlConnectionFactory(referenceConfiguration.OpendataConnectionString)));
        educationSystemResolver = new DapperStatStudentEducationSystemResolver(new SqlConnectionFactory(referenceConfiguration.OpendataConnectionString));
        issue = default!;
        return true;
    }

    private static ReportPersistenceTarget ToAccountingTarget(StatDropOutStudentStatisticsPersistenceTarget target)
        => target == StatDropOutStudentStatisticsPersistenceTarget.Mssql
            ? ReportPersistenceTarget.Mssql
            : ReportPersistenceTarget.Json;

    private static StatDropOutStudentStatisticsValidationIssue ToStudentIssue(ValidationIssue issue)
        => new(issue.Code, issue.Message, issue.SourceRowNumber, issue.Field);

    private static StatDropOutStudentStatisticsImportOutcome FailedOutcome(
        StatDropOutStudentStatisticsValidationIssue issue)
        => new(
            Success: false,
            TableName: "STAT_DROP_OUT_STUDENT_STATISTICS",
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
