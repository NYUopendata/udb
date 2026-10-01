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

public static class StudbSuspensionCommand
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
            output.WriteLine("Usage: ipweb-import student-studb-suspension-status import --file <normalized.xlsx> --year <original-year> [--sheet <name>] [--target json|mssql] [--output <artifact.json>] [--university-lookup legacy|dapper]");
            return 0;
        }

        if (args.Length < 2 || args[0] != "student-studb-suspension-status" || args[1] != "import")
        {
            error.WriteLine("Unsupported command. Use: student-studb-suspension-status import --file <xlsx>");
            return 64;
        }

        var values = ParseOptions(args.Skip(2).ToArray());
        if (!values.TryGetValue("--file", out var file) || string.IsNullOrWhiteSpace(file))
        { error.WriteLine("--file is required."); return 64; }
        if (!int.TryParse(values.GetValueOrDefault("--year"), out var year) || year<=0)
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new("InvalidYear", "Explicit positive --year is required; source113 tracks into114.", null, "Year")), JsonOptions));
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

        if (!PersistenceTargetPolicy.TryValidate(target, out var targetPolicyIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(targetPolicyIssue), JsonOptions));
            return 2;
        }

        if (target == ReportPersistenceTarget.Json && string.IsNullOrWhiteSpace(values.GetValueOrDefault("--output")))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new(
                "MissingOutputPath",
                "--output is required when --target json is used.",
                null,
                null)), JsonOptions));
            return 2;
        }

        var request = new StudbSuspensionImportRequest(file, values.GetValueOrDefault("--sheet"), year, target, values.GetValueOrDefault("--output"));

        if (!TryCreateReferenceResolvers(
                values.GetValueOrDefault("--university-lookup", "legacy"),
                out var universityResolver,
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

        var importer = new StudbSuspensionImporter(new OpenXmlWorksheetReader(), universityResolver, educationSystemResolver, persistence);
        var outcome = importer.Import(request);
        output.WriteLine(JsonSerializer.Serialize(outcome, JsonOptions));
        return outcome.Success ? 0 : 2;
    }

    private static bool TryParseTarget(
        IReadOnlyDictionary<string, string?> values,
        out ReportPersistenceTarget target,
        out ValidationIssue issue)
    {
        var rawTarget = values.GetValueOrDefault("--target");
        if (values.ContainsKey("--dry-run"))
        {
            if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
            {
                target = ReportPersistenceTarget.Json;
                issue = new("DryRunTargetConflict", "--dry-run cannot be combined with --target mssql.", null, null);
                return false;
            }

            target = ReportPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.IsNullOrWhiteSpace(rawTarget) || string.Equals(rawTarget, "json", StringComparison.OrdinalIgnoreCase))
        {
            target = ReportPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
        {
            target = ReportPersistenceTarget.Mssql;
            issue = default!;
            return true;
        }

        target = ReportPersistenceTarget.Json;
        issue = new("InvalidPersistenceTarget", $"Unsupported persistence target '{rawTarget}'.", null, null);
        return false;
    }

    private static bool TryCreatePersistence(
        ReportPersistenceTarget target,
        out IStudbSuspensionPersistence persistence,
        out ValidationIssue issue)
    {
        if (target == ReportPersistenceTarget.Json)
        {
            persistence = new JsonStudbSuspensionPersistence();
            issue = default!;
            return true;
        }

        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            persistence = new JsonStudbSuspensionPersistence();
            issue = new("PersistenceUnavailable", "ConnectionStrings:Opendata is required when --target mssql is used.", null, null);
            return false;
        }

        persistence = new SqlStudbSuspensionPersistence(
            new SqlAccountingDbContextFactory(connectionString),
            new DapperSysSequenceService());
        issue = default!;
        return true;
    }

    private static bool TryCreateReferenceResolvers(
        string? lookupMode,
        out IUniversityKeyResolver universityResolver,
        out IStudbSuspensionReferenceQueryService educationSystemResolver,
        out ValidationIssue issue)
    {
        var mode = lookupMode ?? "legacy";
        if (!string.Equals(mode, "legacy", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase))
        {
            universityResolver = default!;
            educationSystemResolver = default!;
            issue = new("InvalidUniversityLookupMode", $"Unsupported university lookup mode '{mode}'.", null, null);
            return false;
        }

        var settings = CliSettings.LoadDefault();
        var opendataConnectionString = settings.GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(opendataConnectionString))
        {
            universityResolver = default!;
            educationSystemResolver = default!;
            issue = new("ReferenceLookupUnavailable", "ConnectionStrings:Opendata is required for legacy university lookup.", null, null);
            return false;
        }

        var universityConnectionFactory = new SqlConnectionFactory(opendataConnectionString);
        var educationConnectionString = settings.GetConnectionString("Ulist");
        if (string.IsNullOrWhiteSpace(educationConnectionString))
        {
            educationConnectionString = opendataConnectionString;
        }

        var educationConnectionFactory = new SqlConnectionFactory(educationConnectionString);
        universityResolver = new LegacyUniversityKeyResolver(
            new DapperUniversityQueryService(universityConnectionFactory),
            string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase) ? "Dapper" : "Legacy");
        educationSystemResolver = new DapperStudbSuspensionReferenceQueryService(educationConnectionFactory);
        issue = default!;
        return true;
    }

    private static StudbSuspensionImportOutcome FailedOutcome(ValidationIssue issue)
        => new(
            Success: false,
            TableName: "STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT",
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
