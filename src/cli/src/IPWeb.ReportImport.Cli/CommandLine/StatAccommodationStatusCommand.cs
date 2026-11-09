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

public static class StatAccommodationStatusCommand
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
            output.WriteLine("Usage: ipweb-import student-stat-accommodation-status import [--all-file <校8.normalized.xlsx> --all-manifest <manifest.json>] [--freshman-file <校9.normalized.xlsx> --freshman-manifest <manifest.json>] [--file <xlsx> --grade N|1 --sheet <name> --manifest <manifest.json>] --semester 1|2 [--target json|mssql] [--output <artifact.json>] [--format json] [--university-lookup legacy|dapper]");
            return 0;
        }

        if (args.Length < 2 || args[0] != "student-stat-accommodation-status" || args[1] != "import")
        {
            error.WriteLine("Unsupported command. Use: student-stat-accommodation-status import --file <xlsx>");
            return 64;
        }

        var values = ParseOptions(args.Skip(2).ToArray());
        var sources = new List<StatAccommodationStatusSourceFile>();
        // The report period must be explicit: silently defaulting to semester 1 could file second-semester data under the wrong period.
        var semester = values.GetValueOrDefault("--semester");
        if (semester is not ("1" or "2"))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new("SemesterRequired", "--semester 1|2 is required; the report semester is never defaulted.", null, "Semester")), JsonOptions));
            return 2;
        }
        if (values.TryGetValue("--all-file", out var all) && !string.IsNullOrWhiteSpace(all))
            sources.Add(new(all, "校8 ", "N", semester, values.GetValueOrDefault("--all-manifest")));
        if (values.TryGetValue("--freshman-file", out var freshmen) && !string.IsNullOrWhiteSpace(freshmen))
            sources.Add(new(freshmen, "校9", "1", semester, values.GetValueOrDefault("--freshman-manifest")));
        if (values.TryGetValue("--file", out var file) && !string.IsNullOrWhiteSpace(file))
        {
            var grade = values.GetValueOrDefault("--grade");
            if (sources.Count > 0 || grade is not ("N" or "1"))
            {
                output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new("InvalidSourceProfile", "--file requires --grade N|1 and cannot combine with profile file options.", null, "Grade")), JsonOptions));
                return 2;
            }
            sources.Add(new(file, values.GetValueOrDefault("--sheet"), grade, semester, values.GetValueOrDefault("--manifest")));
        }
        if (sources.Count == 0)
        {
            error.WriteLine("Provide --all-file, --freshman-file, or --file with --grade.");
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

        if (sources.Any(x => string.IsNullOrWhiteSpace(x.SourceManifestPath)))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new("InvalidNormalizedInput", "校8/9 require their own --all-manifest, --freshman-manifest or --manifest.", null, "SourceManifestPath")), JsonOptions));
            return 2;
        }

        var request = new StatAccommodationStatusImportRequest(sources, target, values.GetValueOrDefault("--output"));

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

        var importer = new StatAccommodationStatusImporter(new OpenXmlWorksheetReader(), universityResolver, reportMasterResolver, persistence);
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
        out IStatAccommodationStatusPersistence persistence,
        out ValidationIssue issue)
    {
        if (target == ReportPersistenceTarget.Json)
        {
            persistence = new JsonStatAccommodationStatusPersistence();
            issue = default!;
            return true;
        }

        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            persistence = new JsonStatAccommodationStatusPersistence();
            issue = new("PersistenceUnavailable", "ConnectionStrings:Opendata is required when --target mssql is used.", null, null);
            return false;
        }

        persistence = new SqlStatAccommodationStatusPersistence(
            new SqlAccountingDbContextFactory(connectionString),
            new DapperSysSequenceService());
        issue = default!;
        return true;
    }

    private static bool TryCreateReferenceResolvers(
        string? lookupMode,
        out IUniversityKeyResolver universityResolver,
        out IStatAccommodationStatusReferenceQueryService reportMasterResolver,
        out ValidationIssue issue)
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
        reportMasterResolver = new DapperStatAccommodationStatusReferenceQueryService(reportMasterConnectionFactory);
        issue = default!;
        return true;
    }

    private static StatAccommodationStatusImportOutcome FailedOutcome(ValidationIssue issue)
        => new(
            Success: false,
            TableName: "STAT_ACCOMMODATION_STATUS",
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
