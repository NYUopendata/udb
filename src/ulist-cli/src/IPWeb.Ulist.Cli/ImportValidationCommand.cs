using System.Globalization;
using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;

namespace IPWeb.Ulist.Cli;

public static class ImportValidationCommand
{
    public static async Task<int> RunAsync(string[] args, TextWriter output)
    {
        var mode = "validate";
        try
        {
            var allowed = new[] { "--input", "--manifest", "--year", "--semester", "--source", "--section", "--batch", "--mode", "--connection-env", "--result-dir", "--baseline-year", "--baseline-semester", "--skip-campus-schools", "--replace-batch", "--reuse-url-results", "--url-results-max-age-minutes" };
            var options = new Dictionary<string, string>(StringComparer.Ordinal);
            for (var i = 0; i < args.Length; i += 2)
                if (i + 1 >= args.Length || !allowed.Contains(args[i]) || !options.TryAdd(args[i], args[i + 1])) throw new ArgumentException("InvalidArguments");
            foreach (var key in new[] { "--input", "--manifest", "--year", "--source", "--section", "--mode", "--connection-env", "--result-dir" })
                if (!options.ContainsKey(key)) throw new ArgumentException("MissingImportArgument");
            mode = options["--mode"];
            if (mode is not ("validate" or "commit")) throw new ArgumentException("InvalidImportMode");
            var reuseRequested = options.ContainsKey("--reuse-url-results");
            if ((reuseRequested && mode != "commit") || (!reuseRequested && options.ContainsKey("--url-results-max-age-minutes")))
                throw new ArgumentException("UrlReuseRequiresCommitAndValidationDirectory");
            var maxAgeMinutes = int.Parse(options.GetValueOrDefault("--url-results-max-age-minutes", "60"), CultureInfo.InvariantCulture);
            if (maxAgeMinutes is < 1 or > 1440) throw new ArgumentException("InvalidUrlResultsMaxAge");
            if (mode == "validate" && options.ContainsKey("--replace-batch")) throw new ArgumentException("ReplacementRequiresCommit");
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
            if (mode == "validate" && (Directory.Exists(destination) || File.Exists(destination))) throw new ArgumentException("ResultDirectoryExists");
            var connection = Environment.GetEnvironmentVariable(options["--connection-env"]);
            if (string.IsNullOrEmpty(connection)) throw new ArgumentException("ConnectionEnvironmentMissing");
            using var http = ImportHttpClientFactory.Create(connection, Environment.GetEnvironmentVariable("ULIST_CONTAINER_HTTP_TEST_PROXY"));
            var reuseReader = reuseRequested ? new ValidatedUrlInspectionReader(Path.GetFullPath(options["--reuse-url-results"]),
                TimeSpan.FromMinutes(maxAgeMinutes)) : null;
            var service = new PrepareImportService(new SqlImportReferenceQueryService(connection), new SqlCampusQueryService(connection),
                new ImportStorageContract(), new HttpUrlAccessibilityProbe(http), reuseReader is null ? null : reuseReader.Read);
            var baseline = new CampusQueryScope(options.ContainsKey("--baseline-year") ? Integer("--baseline-year", "") : null,
                options.ContainsKey("--baseline-semester") ? Integer("--baseline-semester", "") : null);
            if (mode == "commit")
            {
                var request = ImportCommitIdentity.Create(package, baseline, skips, options.GetValueOrDefault("--replace-batch"));
                var outcome = await new CommitImportService(new SqlImportBatchStore(connection), new CommittedImportReport()).ExecuteAsync(request,
                    ct => service.ExecuteAsync(package, DateTimeOffset.Now, baseline, skips, ct), destination);
                var receipt = outcome.Stored.Receipt;
                var status = !outcome.ReportPublished ? "CommittedReportPending" : outcome.Stored.AlreadyImported ? "AlreadyImported"
                    : receipt.IssueCount == 0 ? "Committed" : "CommittedWithIssues";
                output.WriteLine(JsonSerializer.Serialize(new { Status = status, Committed = true, receipt.Scope,
                    receipt.SourceRows, Issues = receipt.IssueCount, outcome.ReportPublished, outcome.Stored.ArchiveSha256 }));
                return !outcome.ReportPublished ? 5 : receipt.IssueCount == 0 ? 0 : 2;
            }
            var prepared = await service.ExecuteAsync(package, DateTimeOffset.Now, baseline, skips);
            new ImportResultWriter().WriteValidation(prepared, destination);
            output.WriteLine(JsonSerializer.Serialize(new { Status = prepared.Plan.Issues.Count == 0 ? "Validated" : "ValidatedWithIssues", Committed = false,
                Scope = scope, SourceRows = package.Origins.Count, Candidates = prepared.Plan.Candidates.Count, Issues = prepared.Plan.Issues.Count }));
            return prepared.Plan.Issues.Count == 0 ? 0 : 2;
        }
        catch (ImportCommitUnknownException)
        {
            output.WriteLine(JsonSerializer.Serialize(new { Status = "CommitOutcomeUnknown", Committed = (bool?)null }));
            return 4;
        }
        catch (ImportConflictException e)
        {
            output.WriteLine(JsonSerializer.Serialize(new { Status = e.Message, Committed = false }));
            return 6;
        }
        catch (Exception e) when (e is ImportPackageException or ArgumentException or JsonException or FormatException or InvalidOperationException)
        {
            output.WriteLine(JsonSerializer.Serialize(new { Status = mode == "validate" ? "ImportValidationRejected" : "ImportRejected", Committed = false }));
            return 3;
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            output.WriteLine(JsonSerializer.Serialize(new { Status = mode == "validate" ? "ImportValidationFailed" : "ImportFailed", Committed = false }));
            return 4;
        }
    }
}
