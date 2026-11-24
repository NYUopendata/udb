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

public static class SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommand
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
            output.WriteLine("Usage: ipweb-import student-sird-college-grand-people-statistics-and-degree-info import --file <xlsx> [--sheet 學20-2(含停辦)] [--target json|mssql] [--output <artifact.json>] [--format json] [--university-lookup legacy|dapper] [--manifest <manifest.json>]");
            return 0;
        }

        if (args.Length < 2 ||
            args[0] != "student-sird-college-grand-people-statistics-and-degree-info" ||
            args[1] != "import")
        {
            error.WriteLine("Unsupported command. Use: student-sird-college-grand-people-statistics-and-degree-info import --file <xlsx>");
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

        if (target == SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json &&
            string.IsNullOrWhiteSpace(values.GetValueOrDefault("--output")))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new(
                "MissingOutputPath",
                "--output is required when --target json is used.",
                null,
                null)), JsonOptions));
            return 2;
        }

        var request = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest(
            FilePath: filePath,
            SheetName: values.GetValueOrDefault("--sheet"),
            DryRun: target == SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json,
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

        if (!TryCreateReferenceResolvers(out var eduSystemResolver, out var referenceIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(referenceIssue), JsonOptions));
            return 2;
        }

        if (!TryCreatePersistence(target, out var persistence, out var persistenceIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(persistenceIssue), JsonOptions));
            return 2;
        }

        var importer = SirdCollegeGrandPeopleStatisticsAndDegreeInfoImporter.CreateDefault(
            persistence,
            universityResolver,
            eduSystemResolver);
        var outcome = importer.Import(request);
        output.WriteLine(JsonSerializer.Serialize(outcome, JsonOptions));
        return outcome.Success ? 0 : 2;
    }

    private static bool TryParseTarget(
        IReadOnlyDictionary<string, string?> values,
        out SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget target,
        out SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue issue)
    {
        var rawTarget = values.GetValueOrDefault("--target");
        if (values.ContainsKey("--dry-run"))
        {
            if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
            {
                target = SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json;
                issue = new("DryRunTargetConflict", "--dry-run cannot be combined with --target mssql.", null, null);
                return false;
            }

            target = SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.IsNullOrWhiteSpace(rawTarget) || string.Equals(rawTarget, "json", StringComparison.OrdinalIgnoreCase))
        {
            target = SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
        {
            target = SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Mssql;
            issue = default!;
            return true;
        }

        target = SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json;
        issue = new("InvalidPersistenceTarget", $"Unsupported persistence target '{rawTarget}'.", null, null);
        return false;
    }

    private static bool TryCreatePersistence(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget target,
        out ISirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence persistence,
        out SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue issue)
    {
        if (target == SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json)
        {
            persistence = new JsonSirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence();
            issue = default!;
            return true;
        }

        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            persistence = new JsonSirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence();
            issue = new("PersistenceUnavailable", "ConnectionStrings:Opendata is required when --target mssql is used.", null, null);
            return false;
        }

        persistence = new SqlSirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence(
            new SqlAccountingDbContextFactory(connectionString), null, new SqlReportBatchService(ReportBatchCatalog.LoadDefault()));
        issue = default!;
        return true;
    }

    private static bool TryCreateUniversityResolver(
        string? lookupMode,
        out IUniversityKeyResolver universityResolver,
        out SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue issue)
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
        out ISirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver eduSystemResolver,
        out SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue issue)
    {
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            eduSystemResolver = default!;
            issue = new("ReferenceLookupUnavailable", "ConnectionStrings:Opendata is required for education system lookup.", null, null);
            return false;
        }

        var connectionFactory = new SqlConnectionFactory(connectionString);
        eduSystemResolver = new DapperSirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver(connectionFactory);
        issue = default!;
        return true;
    }

    private static ReportPersistenceTarget ToAccountingTarget(SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget target)
        => target == SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Mssql
            ? ReportPersistenceTarget.Mssql
            : ReportPersistenceTarget.Json;

    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue ToStudentIssue(ValidationIssue issue)
        => new(issue.Code, issue.Message, issue.SourceRowNumber, issue.Field);

    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome FailedOutcome(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue issue)
        => new(
            Success: false,
            TableName: "SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO",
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
