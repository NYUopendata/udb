using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.CommandLine;

public static class CashFlowsCommand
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
            output.WriteLine("Usage: ipweb-import cash-flows import --file <normalized.xlsx> [--sheet 財2-1] [--target json|mssql] [--output <artifact.json>] [--format json] [--manifest <manifest.json>] [--university-lookup legacy|dapper]");
            output.WriteLine("       --file must be a normalized workbook produced by the accounting Excel preprocessor.");
            return 0;
        }

        if (args.Length < 2 || args[0] != "cash-flows" || args[1] != "import")
        {
            error.WriteLine("Unsupported command. Use: cash-flows import --file <normalized.xlsx>");
            return 64;
        }

        var values = ParseOptions(args.Skip(2).ToArray());
        if (!values.TryGetValue("--file", out var filePath) || string.IsNullOrWhiteSpace(filePath))
        {
            error.WriteLine("Missing required option: --file <normalized.xlsx>");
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

        var request = new ImportRequest(
            FilePath: filePath,
            SheetName: values.GetValueOrDefault("--sheet"),
            DryRun: target == ReportPersistenceTarget.Json,
            OutputFormat: "json",
            SourceManifestPath: values.GetValueOrDefault("--manifest"),
            Target: target,
            OutputPath: values.GetValueOrDefault("--output"));

        if (!TryCreateUniversityResolver(values.GetValueOrDefault("--university-lookup", "legacy"), out var resolver, out var lookupIssue))
        {
            var failedOutcome = FailedOutcome(lookupIssue);
            output.WriteLine(JsonSerializer.Serialize(failedOutcome, JsonOptions));
            return 2;
        }

        if (!TryCreatePersistence(target, out var persistence, out var persistenceIssue))
        {
            output.WriteLine(JsonSerializer.Serialize(FailedOutcome(persistenceIssue), JsonOptions));
            return 2;
        }

        var importer = CashFlowsImporter.CreateDefault(persistence, resolver);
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

        if (string.IsNullOrWhiteSpace(rawTarget))
        {
            target = ReportPersistenceTarget.Json;
            issue = default!;
            return true;
        }

        if (string.Equals(rawTarget, "json", StringComparison.OrdinalIgnoreCase))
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
        out ICashFlowsPersistence persistence,
        out ValidationIssue issue)
    {
        if (target == ReportPersistenceTarget.Json)
        {
            persistence = new JsonCashFlowsPersistence();
            issue = default!;
            return true;
        }

        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            persistence = new JsonCashFlowsPersistence();
            issue = new("PersistenceUnavailable", "ConnectionStrings:Opendata is required when --target mssql is used.", null, null);
            return false;
        }

        persistence = new SqlCashFlowsPersistence(
            new SqlAccountingDbContextFactory(connectionString),
            new DapperSysSequenceService());
        issue = default!;
        return true;
    }

    private static bool TryCreateUniversityResolver(string? lookupMode, out IUniversityKeyResolver resolver, out ValidationIssue issue)
    {
        var mode = lookupMode ?? "legacy";
        if (!string.Equals(mode, "legacy", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase))
        {
            resolver = default!;
            issue = new("InvalidUniversityLookupMode", $"Unsupported university lookup mode '{mode}'.", null, null);
            return false;
        }

        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            resolver = default!;
            issue = new("UniversityLookupUnavailable", "ConnectionStrings:Opendata is required for legacy university lookup.", null, null);
            return false;
        }

        try
        {
            var query = new DapperUniversityQueryService(new SqlConnectionFactory(connectionString));
            resolver = new LegacyUniversityKeyResolver(
                query,
                string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase) ? "Dapper" : "Legacy");
            issue = default!;
            return true;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            resolver = default!;
            issue = new("UniversityLookupUnavailable", ex.Message, null, null);
            return false;
        }
    }

    private static ImportOutcome FailedOutcome(ValidationIssue issue)
        => new(
            Success: false,
            TableName: "ACCOUNTING_CASH_FLOWS_STATEMENT",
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
