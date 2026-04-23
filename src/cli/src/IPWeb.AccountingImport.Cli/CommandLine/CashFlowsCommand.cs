using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Configuration;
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
            output.WriteLine("Usage: ipweb-import cash-flows import --file <xlsx> [--sheet 財2-1] [--dry-run] [--format json] [--manifest <manifest.json>] [--university-lookup passthrough|dapper]");
            return 0;
        }

        if (args.Length < 2 || args[0] != "cash-flows" || args[1] != "import")
        {
            error.WriteLine("Unsupported command. Use: cash-flows import --file <xlsx>");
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
            error.WriteLine("Only --format json is supported by the prototype.");
            return 64;
        }

        var request = new ImportRequest(
            FilePath: filePath,
            SheetName: values.GetValueOrDefault("--sheet"),
            DryRun: true,
            OutputFormat: "json",
            SourceManifestPath: values.GetValueOrDefault("--manifest"));

        if (!TryCreateUniversityResolver(values.GetValueOrDefault("--university-lookup", "passthrough"), out var resolver, out var lookupIssue))
        {
            var failedOutcome = FailedOutcome(lookupIssue);
            output.WriteLine(JsonSerializer.Serialize(failedOutcome, JsonOptions));
            return 2;
        }

        var importer = CashFlowsImporter.CreateDefault(resolver);
        var outcome = importer.Import(request);
        output.WriteLine(JsonSerializer.Serialize(outcome, JsonOptions));
        return outcome.Success ? 0 : 2;
    }

    private static bool TryCreateUniversityResolver(string? lookupMode, out IUniversityKeyResolver resolver, out ValidationIssue issue)
    {
        var mode = lookupMode ?? "passthrough";
        if (string.Equals(mode, "passthrough", StringComparison.OrdinalIgnoreCase))
        {
            resolver = new PassthroughUniversityKeyResolver();
            issue = default!;
            return true;
        }

        if (!string.Equals(mode, "dapper", StringComparison.OrdinalIgnoreCase))
        {
            resolver = new PassthroughUniversityKeyResolver();
            issue = new("InvalidUniversityLookupMode", $"Unsupported university lookup mode '{mode}'.", null, null);
            return false;
        }

        var connectionString = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            resolver = new PassthroughUniversityKeyResolver();
            issue = new("UniversityLookupUnavailable", "ConnectionStrings:Opendata is required when --university-lookup dapper is used.", null, null);
            return false;
        }

        try
        {
            var query = new DapperUniversityQueryService(new SqlConnectionFactory(connectionString));
            resolver = new DapperUniversityKeyResolver(query.ListUniversities());
            issue = default!;
            return true;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            resolver = new PassthroughUniversityKeyResolver();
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
            WritePlan: null);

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
