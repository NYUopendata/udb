using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Cli.Evaluation;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Evaluation;

namespace IPWeb.AccountingImport.Cli.CommandLine;

public static class InstitutionalEvaluationCommand
{
    private const string TableName = "SIRD_INSTITUTIONAL_EVALUATION";
    private static readonly HashSet<string> SupportedOptions = new(StringComparer.OrdinalIgnoreCase)
    {
        "--file", "--sheet", "--profile", "--target", "--output", "--format", "--dry-run",
    };
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Length == 0 || args.Contains("--help", StringComparer.OrdinalIgnoreCase))
        {
            output.WriteLine("Usage: ipweb-import institutional-evaluation import --file <ImportExcel.xlsx> [--sheet 校務評鑑] [--profile hedb-cycle3-114h2|tvedb-cycle2-1150626] [--target json|mssql] [--output <artifact.json>] [--format json]");
            output.WriteLine("       Expected headers: 週期, 起, 迄, 學校代碼, 學校名稱, 項目, 值. Default profile: hedb-cycle3-114h2.");
            return 0;
        }
        if (args.Length < 2 || args[0] != "institutional-evaluation" || args[1] != "import")
        {
            error.WriteLine("Unsupported command. Use: institutional-evaluation import --file <ImportExcel.xlsx>");
            return 64;
        }

        var values = ParseOptions(args.Skip(2).ToArray());
        if (values.Keys.FirstOrDefault(option => !SupportedOptions.Contains(option)) is { } unsupportedOption)
        {
            error.WriteLine($"Unsupported option: {unsupportedOption}.");
            return 64;
        }
        if (!values.TryGetValue("--file", out var filePath) || string.IsNullOrWhiteSpace(filePath))
        {
            error.WriteLine("Missing required option: --file <ImportExcel.xlsx>");
            return 64;
        }
        if (!string.Equals(values.GetValueOrDefault("--format", "json"), "json", StringComparison.OrdinalIgnoreCase))
        {
            error.WriteLine("Only --format json is supported.");
            return 64;
        }
        if (!TryParseProfile(
                values.GetValueOrDefault("--profile"),
                values.ContainsKey("--profile"),
                out var profile,
                out var profileIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(profileIssue), JsonOptions));
            return 2;
        }
        if (!TryParseTarget(values, out var target, out var targetIssue) ||
            !TryValidateTarget(target, out targetIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(targetIssue), JsonOptions));
            return 2;
        }
        if (target == InstitutionalEvaluationPersistenceTarget.Json && string.IsNullOrWhiteSpace(values.GetValueOrDefault("--output")))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(new InstitutionalEvaluationValidationIssue(
                "MissingOutputPath", "--output is required when --target json is used.", null, null)), JsonOptions));
            return 2;
        }
        if (!TryCreateUniversityResolver(out var resolver, out var resolverIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(resolverIssue!), JsonOptions));
            return 2;
        }
        if (!TryCreatePersistence(target, out var persistence, out var persistenceIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(persistenceIssue!), JsonOptions));
            return 2;
        }

        var outcome = InstitutionalEvaluationImporter.CreateDefault(persistence, resolver).Import(
            new InstitutionalEvaluationImportRequest(filePath, values.GetValueOrDefault("--sheet"),
                target == InstitutionalEvaluationPersistenceTarget.Json, "json", target, values.GetValueOrDefault("--output"), profile));
        output.WriteLine(JsonSerializer.Serialize(outcome, JsonOptions));
        return outcome.Success ? 0 : 2;
    }

    private static bool TryParseProfile(
        string? rawProfile,
        bool wasSpecified,
        out InstitutionalEvaluationImportProfile profile,
        out InstitutionalEvaluationValidationIssue issue)
    {
        if (!wasSpecified)
        {
            profile = InstitutionalEvaluationImportProfile.HedbCycle3_114H2;
            issue = default!;
            return true;
        }
        if (string.Equals(rawProfile, "hedb-cycle3-114h2", StringComparison.OrdinalIgnoreCase))
        {
            profile = InstitutionalEvaluationImportProfile.HedbCycle3_114H2;
            issue = default!;
            return true;
        }
        if (string.Equals(rawProfile, "tvedb-cycle2-1150626", StringComparison.OrdinalIgnoreCase))
        {
            profile = InstitutionalEvaluationImportProfile.TvedbCycle2_1150626;
            issue = default!;
            return true;
        }

        profile = InstitutionalEvaluationImportProfile.HedbCycle3_114H2;
        issue = new(
            "InvalidInstitutionalEvaluationProfile",
            string.IsNullOrWhiteSpace(rawProfile)
                ? "--profile requires a value."
                : $"Unsupported institutional evaluation profile '{rawProfile}'.",
            null,
            null);
        return false;
    }

    private static bool TryParseTarget(IReadOnlyDictionary<string, string?> values, out InstitutionalEvaluationPersistenceTarget target, out InstitutionalEvaluationValidationIssue issue)
    {
        var rawTarget = values.GetValueOrDefault("--target");
        if (values.ContainsKey("--dry-run"))
        {
            if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
            {
                target = InstitutionalEvaluationPersistenceTarget.Json;
                issue = new("DryRunTargetConflict", "--dry-run cannot be combined with --target mssql.", null, null);
                return false;
            }
            target = InstitutionalEvaluationPersistenceTarget.Json;
            issue = default!;
            return true;
        }
        if (string.IsNullOrWhiteSpace(rawTarget) || string.Equals(rawTarget, "json", StringComparison.OrdinalIgnoreCase))
        {
            target = InstitutionalEvaluationPersistenceTarget.Json;
            issue = default!;
            return true;
        }
        if (string.Equals(rawTarget, "mssql", StringComparison.OrdinalIgnoreCase))
        {
            target = InstitutionalEvaluationPersistenceTarget.Mssql;
            issue = default!;
            return true;
        }
        target = InstitutionalEvaluationPersistenceTarget.Json;
        issue = new("InvalidPersistenceTarget", $"Unsupported persistence target '{rawTarget}'.", null, null);
        return false;
    }

    private static bool TryValidateTarget(InstitutionalEvaluationPersistenceTarget target, out InstitutionalEvaluationValidationIssue issue)
    {
        var settings = CliSettings.LoadDefault();
        if (settings.IsTargetAllowed(target.ToString()))
        {
            issue = default!;
            return true;
        }
        issue = new("PersistenceTargetNotAllowed", $"The active environment '{settings.EnvironmentName}' does not allow --target {target.ToString().ToLowerInvariant()}.", null, null);
        return false;
    }

    private static bool TryCreatePersistence(InstitutionalEvaluationPersistenceTarget target, out IInstitutionalEvaluationPersistence persistence, out InstitutionalEvaluationValidationIssue? issue)
    {
        if (target == InstitutionalEvaluationPersistenceTarget.Json)
        {
            persistence = new JsonInstitutionalEvaluationPersistence();
            issue = null;
            return true;
        }
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            persistence = new JsonInstitutionalEvaluationPersistence();
            issue = new("PersistenceUnavailable", "ConnectionStrings:Opendata is required when --target mssql is used.", null, null);
            return false;
        }
        persistence = new SqlInstitutionalEvaluationPersistence(new SqlAccountingDbContextFactory(connectionString), new DapperSysSequenceService());
        issue = null;
        return true;
    }

    private static bool TryCreateUniversityResolver(out IInstitutionalEvaluationUniversityKeyResolver resolver, out InstitutionalEvaluationValidationIssue? issue)
    {
        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            resolver = default!;
            issue = new("UniversityLookupUnavailable", "ConnectionStrings:Opendata is required for university lookup.", null, null);
            return false;
        }
        try
        {
            resolver = new InstitutionalEvaluationUniversityKeyResolver(
                new DapperUniversityQueryService(new SqlConnectionFactory(connectionString)));
            issue = null;
            return true;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            resolver = default!;
            issue = new("UniversityLookupUnavailable", ex.Message, null, null);
            return false;
        }
    }

    private static InstitutionalEvaluationImportOutcome FailedOutcome(InstitutionalEvaluationValidationIssue issue)
        => new(false, TableName, 0, 0, [], [issue], null);

    private static Dictionary<string, string?> ParseOptions(string[] args)
    {
        var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < args.Length; i++)
        {
            var current = args[i];
            if (current == "--dry-run") { values[current] = "true"; continue; }
            if (!current.StartsWith("--", StringComparison.Ordinal)) { continue; }
            values[current] = i + 1 >= args.Length || args[i + 1].StartsWith("--", StringComparison.Ordinal) ? null : args[++i];
        }
        return values;
    }
}
