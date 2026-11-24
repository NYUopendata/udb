using System.Text.Json;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.School;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.ReportImport.Cli.CommandLine;

public static class MoeTuitionAndMiscellaneousFeesExemptionCommand
{
    public const string Name = "moe-tuition-and-miscellaneous-fees-exemption";
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Contains("--help"))
        {
            output.WriteLine($"Usage: ipweb-import {Name} import --file <normalized.xlsx> --manifest <manifest.json> --source-profile ministry|schooldb [--target json|mssql] [--output <artifact.json>] [--format json] [--dry-run]");
            return 0;
        }

        if (args.Length < 2 || args[0] != Name || args[1] != "import")
        {
            error.WriteLine($"Expected {Name} import.");
            return 64;
        }

        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        for (var i = 2; i < args.Length; i++)
        {
            if (args[i] == "--dry-run")
            {
                values[args[i]] = "true";
                continue;
            }

            if (args[i] is not ("--file" or "--manifest" or "--target" or "--output" or "--format" or "--source-profile") || i + 1 >= args.Length || args[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                error.WriteLine("Unknown option or missing option value.");
                return 64;
            }

            values[args[i]] = args[++i];
        }

        if (values.GetValueOrDefault("--format", "json") != "json")
            return Fail("InvalidFormat", "Only json summary is supported.");
        var rawTarget = values.GetValueOrDefault("--target", "json");
        if (rawTarget is not ("json" or "mssql"))
            return Fail("InvalidPersistenceTarget", "Unknown persistence target.");
        if (values.ContainsKey("--dry-run") && rawTarget == "mssql")
            return Fail("DryRunTargetConflict", "Dry-run cannot write MSSQL.");
        var target = rawTarget == "mssql" ? ReportPersistenceTarget.Mssql : ReportPersistenceTarget.Json;
        if (!PersistenceTargetPolicy.TryValidate(target, out var policy))
            return Fail(policy.Code, policy.Message);
        if (!values.TryGetValue("--file", out var file) || string.IsNullOrWhiteSpace(file))
            return Fail("FileRequired", "Normalized workbook is required.");
        if (string.IsNullOrWhiteSpace(values.GetValueOrDefault("--manifest")))
            return Fail("InvalidSourceManifest", "Normalization manifest is required.");
        // 同一表冊有兩種格式不同的來源，必須明確指定（2026-11-24）。
        var sourceProfile = values.GetValueOrDefault("--source-profile");
        if (sourceProfile is not (MoeTuitionAndMiscellaneousFeesExemptionSourceProfile.Ministry or MoeTuitionAndMiscellaneousFeesExemptionSourceProfile.SchoolDb))
            return Fail("SourceProfileRequired", "--source-profile ministry|schooldb is required.");
        if (target == ReportPersistenceTarget.Json && string.IsNullOrWhiteSpace(values.GetValueOrDefault("--output")))
            return Fail("MissingOutputPath", "JSON requires an output path.");
        var connection = CliSettings.LoadDefault().GetConnectionString("Opendata");
        if (string.IsNullOrWhiteSpace(connection))
            return Fail("UniversityLookupUnavailable", "Opendata connection is required for readonly lookup.");
        var reportConnection = CliSettings.LoadDefault().GetConnectionString("Ulist");
        var query = new DapperMoeTuitionAndMiscellaneousFeesExemptionQueryService(new SqlConnectionFactory(connection), new SqlConnectionFactory(string.IsNullOrWhiteSpace(reportConnection) ? connection : reportConnection));
        IMoeTuitionAndMiscellaneousFeesExemptionPersistence persistence = target == ReportPersistenceTarget.Json ? new JsonMoeTuitionAndMiscellaneousFeesExemptionPersistence() : new SqlMoeTuitionAndMiscellaneousFeesExemptionPersistence(new SqlAccountingDbContextFactory(connection), new DapperSysSequenceService(), null, new IPWeb.ReportImport.Cli.Infrastructure.Batch.SqlReportBatchService(IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchCatalog.LoadDefault()));
        var request = new ImportRequest(file, values.GetValueOrDefault("--sheet"), target == ReportPersistenceTarget.Json, "json", values.GetValueOrDefault("--manifest"), target, values.GetValueOrDefault("--output"));
        var outcome = new MoeTuitionAndMiscellaneousFeesExemptionImporter(query, persistence, sourceProfile).Import(request);
        output.WriteLine(JsonSerializer.Serialize(outcome, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        return outcome.Success ? 0 : 2;
        int Fail(string code, string message)
        {
            var outcome = new MoeTuitionAndMiscellaneousFeesExemptionOutcome(false, 0, 0, [new(code, message, null, null)], [], null);
            output.WriteLine(JsonSerializer.Serialize(outcome, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
            return 2;
        }
    }
}
