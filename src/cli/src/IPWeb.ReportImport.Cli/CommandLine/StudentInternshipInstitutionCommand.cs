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

public static class StudentInternshipInstitutionCommand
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
            output.WriteLine("Usage: ipweb-import student-internship-institution import --file <xlsx> [--sheet 學21] [--target json|mssql] [--output <artifact.json>] [--format json] [--university-lookup legacy|dapper] [--source-profile institution-details-v1 --data-source HEDB --manifest <json> --config <json>]");
            return 0;
        }

        if (args.Length < 2 || args[0] != "student-internship-institution" || args[1] != "import")
        {
            error.WriteLine("Unsupported command. Use: student-internship-institution import --file <xlsx>");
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

        if (target == StudentInternshipInstitutionPersistenceTarget.Json &&
            string.IsNullOrWhiteSpace(values.GetValueOrDefault("--output")))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new(
                "MissingOutputPath",
                "--output is required when --target json is used.",
                null,
                null)), JsonOptions));
            return 2;
        }

        var request = new StudentInternshipInstitutionImportRequest(
            FilePath: filePath,
            SheetName: values.GetValueOrDefault("--sheet"),
            DryRun: target == StudentInternshipInstitutionPersistenceTarget.Json,
            OutputFormat: "json",
            Target: target,
            OutputPath: values.GetValueOrDefault("--output"),
            SourceProfile: values.GetValueOrDefault("--source-profile"),
            DataSource: values.GetValueOrDefault("--data-source"),
            SourceManifestPath: values.GetValueOrDefault("--manifest"),
            ConfigPath: values.GetValueOrDefault("--config"));

        if (!TryCreateReferenceResolvers(
                values.GetValueOrDefault("--university-lookup", "legacy"),
                out var universityResolver,
                out var eduSystemResolver,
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

        var importer = StudentInternshipInstitutionImporter.CreateDefault(persistence, universityResolver, eduSystemResolver);
        var outcome = importer.Import(request);
        output.WriteLine(JsonSerializer.Serialize(outcome, JsonOptions));
        return outcome.Success ? 0 : 2;
    }

    private static bool TryParseTarget(
        IReadOnlyDictionary<string, string?> values,
        out StudentInternshipInstitutionPersistenceTarget target,
        out StudentInternshipInstitutionValidationIssue issue)
    {
        var rawTarget = values.GetValueOrDefault("--target");
        if (values.ContainsKey("--dry-run"))
        {
            if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
            {
                target = StudentInternshipInstitutionPersistenceTarget.Json;
                issue = new("DryRunTargetConflict", "--dry-run cannot be combined with --target mssql.", null, null);
                return false;
            }

            target = StudentInternshipInstitutionPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.IsNullOrWhiteSpace(rawTarget) || string.Equals(rawTarget, "json", StringComparison.OrdinalIgnoreCase))
        {
            target = StudentInternshipInstitutionPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
        {
            target = StudentInternshipInstitutionPersistenceTarget.Mssql;
            issue = default!;
            return true;
        }

        target = StudentInternshipInstitutionPersistenceTarget.Json;
        issue = new("InvalidPersistenceTarget", $"Unsupported persistence target '{rawTarget}'.", null, null);
        return false;
    }

    private static bool TryCreatePersistence(
        StudentInternshipInstitutionPersistenceTarget target,
        out IStudentInternshipInstitutionPersistence persistence,
        out StudentInternshipInstitutionValidationIssue issue)
    {
        if (target == StudentInternshipInstitutionPersistenceTarget.Json)
        {
            persistence = new JsonStudentInternshipInstitutionPersistence();
            issue = default!;
            return true;
        }

        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            persistence = new JsonStudentInternshipInstitutionPersistence();
            issue = new("PersistenceUnavailable", "ConnectionStrings:Opendata is required when --target mssql is used.", null, null);
            return false;
        }

        persistence = new SqlStudentInternshipInstitutionPersistence(new SqlAccountingDbContextFactory(connectionString), null, new SqlReportBatchService(ReportBatchCatalog.LoadDefault()));
        issue = default!;
        return true;
    }

    private static bool TryCreateReferenceResolvers(
        string? lookupMode,
        out IUniversityKeyResolver universityResolver,
        out IEduSystemResolver eduSystemResolver,
        out StudentInternshipInstitutionValidationIssue issue)
    {
        var mode = lookupMode ?? "legacy";
        if (!string.Equals(mode, "legacy", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase))
        {
            universityResolver = default!;
            eduSystemResolver = default!;
            issue = new("InvalidUniversityLookupMode", $"Unsupported university lookup mode '{mode}'.", null, null);
            return false;
        }

        var settings = CliSettings.LoadDefault();
        var opendataConnectionString = settings.GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(opendataConnectionString))
        {
            universityResolver = default!;
            eduSystemResolver = default!;
            issue = new("ReferenceLookupUnavailable", "ConnectionStrings:Opendata is required for university and education system lookup.", null, null);
            return false;
        }

        var connectionFactory = new SqlConnectionFactory(opendataConnectionString);
        universityResolver = new LegacyUniversityKeyResolver(
            new DapperUniversityQueryService(connectionFactory),
            string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase) ? "Dapper" : "Legacy");
        eduSystemResolver = new DapperEduSystemResolver(connectionFactory);
        issue = default!;
        return true;
    }

    private static ReportPersistenceTarget ToAccountingTarget(StudentInternshipInstitutionPersistenceTarget target)
        => target == StudentInternshipInstitutionPersistenceTarget.Mssql
            ? ReportPersistenceTarget.Mssql
            : ReportPersistenceTarget.Json;

    private static StudentInternshipInstitutionValidationIssue ToStudentIssue(ValidationIssue issue)
        => new(issue.Code, issue.Message, issue.SourceRowNumber, issue.Field);

    private static StudentInternshipInstitutionImportOutcome FailedOutcome(StudentInternshipInstitutionValidationIssue issue)
        => new(
            Success: false,
            TableName: "SIRD_STUDENT_INTERNSHIP_INSTITUTION",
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
