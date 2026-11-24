using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.CommandLine;

public static class SirdJointDualDegreeStudentsStatisticsCommand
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
            output.WriteLine("Usage: ipweb-import student-sird-joint-dual-degree-students-statistics import --file <xlsx> [--sheet 學6(上下)] [--target json|mssql] [--output <artifact.json>] [--format json] [--university-lookup legacy|dapper] [--manifest <manifest.json>]");
            return 0;
        }

        if (args.Length < 2 ||
            args[0] != "student-sird-joint-dual-degree-students-statistics" ||
            args[1] != "import")
        {
            error.WriteLine("Unsupported command. Use: student-sird-joint-dual-degree-students-statistics import --file <xlsx>");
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

        if (target == SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json &&
            string.IsNullOrWhiteSpace(values.GetValueOrDefault("--output")))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new(
                "MissingOutputPath",
                "--output is required when --target json is used.",
                null,
                null)), JsonOptions));
            return 2;
        }

        var request = new SirdJointDualDegreeStudentsStatisticsImportRequest(
            FilePath: filePath,
            SheetName: values.GetValueOrDefault("--sheet"),
            DryRun: target == SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json,
            OutputFormat: "json",
            Target: target,
            OutputPath: values.GetValueOrDefault("--output"),
            SourceManifestPath: values.GetValueOrDefault("--manifest"));

        if (!TryCreateUniversityResolver(
                values.GetValueOrDefault("--university-lookup", "legacy"),
                out var universityResolver,
                out var resolverIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(resolverIssue), JsonOptions));
            return 2;
        }

        if (!TryCreateReferenceResolvers(out var eduSystemResolver, out var rptMstKeyResolver, out var referenceIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(referenceIssue), JsonOptions));
            return 2;
        }

        if (!TryCreatePersistence(target, out var persistence, out var persistenceIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(persistenceIssue), JsonOptions));
            return 2;
        }

        var importer = SirdJointDualDegreeStudentsStatisticsImporter.CreateDefault(
            persistence,
            universityResolver,
            eduSystemResolver,
            rptMstKeyResolver);
        var outcome = importer.Import(request);
        output.WriteLine(JsonSerializer.Serialize(outcome, JsonOptions));
        return outcome.Success ? 0 : 2;
    }

    private static bool TryParseTarget(
        IReadOnlyDictionary<string, string?> values,
        out SirdJointDualDegreeStudentsStatisticsPersistenceTarget target,
        out SirdJointDualDegreeStudentsStatisticsValidationIssue issue)
    {
        var rawTarget = values.GetValueOrDefault("--target");
        if (values.ContainsKey("--dry-run"))
        {
            if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
            {
                target = SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json;
                issue = new("DryRunTargetConflict", "--dry-run cannot be combined with --target mssql.", null, null);
                return false;
            }

            target = SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.IsNullOrWhiteSpace(rawTarget) || string.Equals(rawTarget, "json", StringComparison.OrdinalIgnoreCase))
        {
            target = SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
        {
            target = SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Mssql;
            issue = default!;
            return true;
        }

        target = SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json;
        issue = new("InvalidPersistenceTarget", $"Unsupported persistence target '{rawTarget}'.", null, null);
        return false;
    }

    private static bool TryCreatePersistence(
        SirdJointDualDegreeStudentsStatisticsPersistenceTarget target,
        out ISirdJointDualDegreeStudentsStatisticsPersistence persistence,
        out SirdJointDualDegreeStudentsStatisticsValidationIssue issue)
    {
        if (target == SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json)
        {
            persistence = new JsonSirdJointDualDegreeStudentsStatisticsPersistence();
            issue = default!;
            return true;
        }

        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            persistence = new JsonSirdJointDualDegreeStudentsStatisticsPersistence();
            issue = new("PersistenceUnavailable", "ConnectionStrings:Opendata is required when --target mssql is used.", null, null);
            return false;
        }

        persistence = new SqlSirdJointDualDegreeStudentsStatisticsPersistence(
            new SqlAccountingDbContextFactory(connectionString),
            new DapperSysSequenceService(), null, new SqlReportBatchService(ReportBatchCatalog.LoadDefault()));
        issue = default!;
        return true;
    }

    private static bool TryCreateUniversityResolver(
        string? lookupMode,
        out IUniversityKeyResolver universityResolver,
        out SirdJointDualDegreeStudentsStatisticsValidationIssue issue)
    {
        var mode = lookupMode ?? "legacy";
        if (!string.Equals(mode, "legacy", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase))
        {
            universityResolver = default!;
            issue = new("InvalidUniversityLookupMode", $"Unsupported university lookup mode '{mode}'.", null, null);
            return false;
        }

        var settings = CliSettings.LoadDefault();
        var opendataConnectionString = settings.GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(opendataConnectionString))
        {
            universityResolver = default!;
            issue = new("ReferenceLookupUnavailable", "ConnectionStrings:Opendata is required for university lookup.", null, null);
            return false;
        }

        var connectionFactory = new SqlConnectionFactory(opendataConnectionString);
        universityResolver = new LegacyUniversityKeyResolver(
            new DapperUniversityQueryService(connectionFactory),
            string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase) ? "Dapper" : "Legacy");
        issue = default!;
        return true;
    }

    private static bool TryCreateReferenceResolvers(
        out ISirdJointDualDegreeStudentsStatisticsEduSystemResolver eduSystemResolver,
        out ISirdJointDualDegreeStudentsStatisticsRptMstKeyResolver rptMstKeyResolver,
        out SirdJointDualDegreeStudentsStatisticsValidationIssue issue)
    {
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            eduSystemResolver = default!;
            rptMstKeyResolver = default!;
            issue = new("ReferenceLookupUnavailable", "ConnectionStrings:Opendata is required for reference lookup.", null, null);
            return false;
        }

        var connectionFactory = new SqlConnectionFactory(connectionString);
        eduSystemResolver = new DapperSirdJointDualDegreeStudentsStatisticsEduSystemResolver(connectionFactory);
        rptMstKeyResolver = new DapperSirdJointDualDegreeStudentsStatisticsRptMstKeyResolver(connectionFactory);
        issue = default!;
        return true;
    }

    private static ReportPersistenceTarget ToAccountingTarget(SirdJointDualDegreeStudentsStatisticsPersistenceTarget target)
        => target == SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Mssql
            ? ReportPersistenceTarget.Mssql
            : ReportPersistenceTarget.Json;

    private static SirdJointDualDegreeStudentsStatisticsValidationIssue ToStudentIssue(ValidationIssue issue)
        => new(issue.Code, issue.Message, issue.SourceRowNumber, issue.Field);

    private static SirdJointDualDegreeStudentsStatisticsImportOutcome FailedOutcome(
        SirdJointDualDegreeStudentsStatisticsValidationIssue issue)
        => new(
            Success: false,
            TableName: "SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS",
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

            string? next = i + 1 < args.Length ? args[i + 1] : null;
            if (next is not null && !next.StartsWith("--", StringComparison.Ordinal))
            {
                values[current] = next;
                i++;
            }
            else
            {
                values[current] = null;
            }
        }

        return values;
    }
}
