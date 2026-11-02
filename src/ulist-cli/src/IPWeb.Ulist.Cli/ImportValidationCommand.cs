using System.Globalization;
using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;

namespace IPWeb.Ulist.Cli;

public static class ImportValidationCommand
{
    public static async Task<int> RunAsync(string[] args, TextWriter output)
    {
        try
        {
            var allowed = new[] { "--input", "--manifest", "--year", "--semester", "--source", "--section", "--batch", "--mode", "--connection-env", "--result-dir", "--baseline-year", "--baseline-semester", "--skip-campus-schools" };
            var options = new Dictionary<string, string>(StringComparer.Ordinal);
            for (var i = 0; i < args.Length; i += 2)
                if (i + 1 >= args.Length || !allowed.Contains(args[i]) || !options.TryAdd(args[i], args[i + 1])) throw new ArgumentException("InvalidArguments");
            foreach (var key in new[] { "--input", "--manifest", "--year", "--source", "--section", "--mode", "--connection-env", "--result-dir" })
                if (!options.ContainsKey(key)) throw new ArgumentException("MissingImportArgument");
            if (options["--mode"] != "validate")
            {
                output.WriteLine(JsonSerializer.Serialize(new { Status = "NotImplemented", Committed = false, Message = "完整寫入模式仍在建置中" }));
                return 4;
            }
            if (options["--source"] is not ("HEDB" or "TVEDB" or "all")) throw new ArgumentException("InvalidSource");
            using var manifest = JsonDocument.Parse(File.ReadAllBytes(options["--manifest"]));
            var batch = options.GetValueOrDefault("--batch", manifest.RootElement.GetProperty("batch_id").GetString()!);
            int Integer(string key, string fallback) => int.Parse(options.GetValueOrDefault(key, fallback), CultureInfo.InvariantCulture);
            var scope = new ImportScope(Integer("--year", ""), Integer("--semester", "1"), options["--section"], batch);
            var package = new StandardImportPackageReader().Read(options["--input"], options["--manifest"], scope);
            if (options["--source"] != "all" && package.Origins.Values.Any(o => o.Provider != options["--source"])) throw new ArgumentException("InputProviderScopeMismatch");
            var skips = new List<CampusSchoolKey>();
            if (options.TryGetValue("--skip-campus-schools", out var skipText))
                foreach (var part in skipText.Split(','))
                {
                    var pair = part.Split(':');
                    if (pair.Length != 2 || pair[0] is not ("HEDB" or "TVEDB") || string.IsNullOrWhiteSpace(pair[1])) throw new ArgumentException("InvalidSkipScope");
                    skips.Add(new(pair[0], pair[1]));
                }
            var destination = Path.GetFullPath(options["--result-dir"]);
            if (Directory.Exists(destination) || File.Exists(destination)) throw new ArgumentException("ResultDirectoryExists");
            var connection = Environment.GetEnvironmentVariable(options["--connection-env"]);
            if (string.IsNullOrEmpty(connection)) throw new ArgumentException("ConnectionEnvironmentMissing");
            var service = new PrepareImportService(new SqlImportReferenceQueryService(connection), new SqlCampusQueryService(connection), new ImportStorageContract());
            var prepared = await service.ExecuteAsync(package, DateTimeOffset.Now,
                new(options.ContainsKey("--baseline-year") ? Integer("--baseline-year", "") : null,
                    options.ContainsKey("--baseline-semester") ? Integer("--baseline-semester", "") : null), skips);
            new ImportResultWriter().WriteValidation(prepared, destination);
            output.WriteLine(JsonSerializer.Serialize(new { Status = prepared.Plan.Issues.Count == 0 ? "Validated" : "ValidatedWithIssues", Committed = false,
                Scope = scope, SourceRows = package.Origins.Count, Candidates = prepared.Plan.Candidates.Count, Issues = prepared.Plan.Issues.Count }));
            return prepared.Plan.Issues.Count == 0 ? 0 : 2;
        }
        catch (Exception e) when (e is ImportPackageException or ArgumentException or JsonException or FormatException or InvalidOperationException)
        {
            output.WriteLine(JsonSerializer.Serialize(new { Status = "ImportValidationRejected", Committed = false }));
            return 3;
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            output.WriteLine(JsonSerializer.Serialize(new { Status = "ImportValidationFailed", Committed = false }));
            return 4;
        }
    }
}
