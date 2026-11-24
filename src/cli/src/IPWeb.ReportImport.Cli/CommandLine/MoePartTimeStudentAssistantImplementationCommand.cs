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

public static class MoePartTimeStudentAssistantImplementationCommand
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
            output.WriteLine("Usage: ipweb-import student-moe-part-time-student-assistant-implementation import --file <xlsx> [--sheet <sheet>] [--source-profile moe-long-v1 --data-source HEDB|TVEDB --manifest <normalizer.manifest.json>] [--target json|mssql] [--output <artifact.json>] [--format json] [--university-lookup legacy|dapper]");
            return 0;
        }

        if (args.Length < 2 || args[0] != "student-moe-part-time-student-assistant-implementation" || args[1] != "import")
        {
            error.WriteLine("Unsupported command. Use: student-moe-part-time-student-assistant-implementation import --file <xlsx>");
            return 64;
        }

        var values = ParseOptions(args.Skip(2).ToArray());
        if (!values.TryGetValue("--file", out var filePath) || string.IsNullOrWhiteSpace(filePath))
        {
            error.WriteLine("Missing required option: --file <xlsx>");
            return 64;
        }

        var sourceProfile = values.GetValueOrDefault("--source-profile");
        var dataSource = values.GetValueOrDefault("--data-source");
        var sourceManifest = values.GetValueOrDefault("--manifest");
        var hasSourceProfileOption = sourceProfile is not null || dataSource is not null || sourceManifest is not null;
        if (hasSourceProfileOption &&
            (string.IsNullOrWhiteSpace(sourceProfile) || string.IsNullOrWhiteSpace(dataSource) || string.IsNullOrWhiteSpace(sourceManifest)))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new(
                "SourceProfileOptionsRequired",
                "--source-profile, --data-source and --manifest must be supplied together.",
                null,
                "SourceProfile")), JsonOptions));
            return 2;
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

        if (target == MoePartTimeStudentAssistantImplementationPersistenceTarget.Json &&
            string.IsNullOrWhiteSpace(values.GetValueOrDefault("--output")))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new(
                "MissingOutputPath",
                "--output is required when --target json is used.",
                null,
                null)), JsonOptions));
            return 2;
        }

        var request = new MoePartTimeStudentAssistantImplementationImportRequest(
            FilePath: filePath,
            SheetName: values.GetValueOrDefault("--sheet"),
            DryRun: target == MoePartTimeStudentAssistantImplementationPersistenceTarget.Json,
            OutputFormat: "json",
            Target: target,
            OutputPath: values.GetValueOrDefault("--output"),
            SourceProfile: sourceProfile,
            DataSource: dataSource,
            SourceManifestPath: sourceManifest);

        if (!TryCreateUniversityResolver(
                values.GetValueOrDefault("--university-lookup", "legacy"),
                out var universityResolver,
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

        var importer = MoePartTimeStudentAssistantImplementationImporter.CreateDefault(persistence, universityResolver);
        var outcome = importer.Import(request);
        output.WriteLine(JsonSerializer.Serialize(outcome, JsonOptions));
        return outcome.Success ? 0 : 2;
    }

    private static bool TryParseTarget(
        IReadOnlyDictionary<string, string?> values,
        out MoePartTimeStudentAssistantImplementationPersistenceTarget target,
        out MoePartTimeStudentAssistantImplementationValidationIssue issue)
    {
        var rawTarget = values.GetValueOrDefault("--target");
        if (values.ContainsKey("--dry-run"))
        {
            if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
            {
                target = MoePartTimeStudentAssistantImplementationPersistenceTarget.Json;
                issue = new("DryRunTargetConflict", "--dry-run cannot be combined with --target mssql.", null, null);
                return false;
            }

            target = MoePartTimeStudentAssistantImplementationPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.IsNullOrWhiteSpace(rawTarget) || string.Equals(rawTarget, "json", StringComparison.OrdinalIgnoreCase))
        {
            target = MoePartTimeStudentAssistantImplementationPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
        {
            target = MoePartTimeStudentAssistantImplementationPersistenceTarget.Mssql;
            issue = default!;
            return true;
        }

        target = MoePartTimeStudentAssistantImplementationPersistenceTarget.Json;
        issue = new("InvalidPersistenceTarget", $"Unsupported persistence target '{rawTarget}'.", null, null);
        return false;
    }

    private static bool TryCreatePersistence(
        MoePartTimeStudentAssistantImplementationPersistenceTarget target,
        out IMoePartTimeStudentAssistantImplementationPersistence persistence,
        out MoePartTimeStudentAssistantImplementationValidationIssue issue)
    {
        if (target == MoePartTimeStudentAssistantImplementationPersistenceTarget.Json)
        {
            persistence = new JsonMoePartTimeStudentAssistantImplementationPersistence();
            issue = default!;
            return true;
        }

        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            persistence = new JsonMoePartTimeStudentAssistantImplementationPersistence();
            issue = new("PersistenceUnavailable", "ConnectionStrings:Opendata is required when --target mssql is used.", null, null);
            return false;
        }

        persistence = new SqlMoePartTimeStudentAssistantImplementationPersistence(
            new SqlAccountingDbContextFactory(connectionString),
            new DapperSysSequenceService(), null, new SqlReportBatchService(ReportBatchCatalog.LoadDefault()));
        issue = default!;
        return true;
    }

    private static bool TryCreateUniversityResolver(
        string? lookupMode,
        out IUniversityKeyResolver universityResolver,
        out MoePartTimeStudentAssistantImplementationValidationIssue issue)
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

    private static ReportPersistenceTarget ToAccountingTarget(MoePartTimeStudentAssistantImplementationPersistenceTarget target)
        => target == MoePartTimeStudentAssistantImplementationPersistenceTarget.Mssql
            ? ReportPersistenceTarget.Mssql
            : ReportPersistenceTarget.Json;

    private static MoePartTimeStudentAssistantImplementationValidationIssue ToStudentIssue(ValidationIssue issue)
        => new(issue.Code, issue.Message, issue.SourceRowNumber, issue.Field);

    private static MoePartTimeStudentAssistantImplementationImportOutcome FailedOutcome(MoePartTimeStudentAssistantImplementationValidationIssue issue)
        => new(
            Success: false,
            TableName: "MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION",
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
