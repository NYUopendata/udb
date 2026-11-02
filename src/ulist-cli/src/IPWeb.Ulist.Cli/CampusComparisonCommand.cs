using System.Security.Cryptography;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
namespace IPWeb.Ulist.Cli;

public static class CampusComparisonCommand
{
    public static async Task<int> RunAsync(string[] args, TextWriter output)
    {
        try
        {
            var options = new Dictionary<string, string>(StringComparer.Ordinal);
            var allowed = new[] { "--input", "--config", "--report", "--baseline-year", "--baseline-semester", "--skip-campus-schools" };
            for (var i = 0; i < args.Length; i += 2)
            {
                if (i + 1 == args.Length || !allowed.Contains(args[i]) || !options.TryAdd(args[i], args[i + 1]))
                    throw new ArgumentException("InvalidArguments");
            }
            if (!options.ContainsKey("--input") || !options.ContainsKey("--config") || !options.ContainsKey("--report"))
                throw new ArgumentException("RequiredCampusArguments");
            int? Parse(string key) => options.TryGetValue(key, out var value) ? int.Parse(value, System.Globalization.CultureInfo.InvariantCulture) : null;
            var scope = new CampusQueryScope(Parse("--baseline-year"), Parse("--baseline-semester"));
            var skippedSchools = new List<CampusSchoolKey>();
            if (options.TryGetValue("--skip-campus-schools", out var skipList))
            {
                foreach (var item in skipList.Split(','))
                {
                    var parts = item.Split(':');
                    if (parts.Length != 2 || parts[0] is not ("HEDB" or "TVEDB") || string.IsNullOrWhiteSpace(parts[1]))
                        throw new ArgumentException("InvalidCampusSkipScope");
                    skippedSchools.Add(new(parts[0], parts[1]));
                }
            }
            var input = Path.GetFullPath(options["--input"]);
            var report = Path.GetFullPath(options["--report"]);
            if (File.Exists(report)) throw new IOException("ReportExists");
            static string Hash(string path) { using var file = File.OpenRead(path); return Convert.ToHexStringLower(SHA256.HashData(file)); }
            var before = Hash(input);
            var rows = new StandardCampusReader().Read(input);
            using var xml = XmlReader.Create(options["--config"], new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            var config = XDocument.Load(xml);
            var connection = config.Descendants("connectionStrings").Elements("add").Single(e => (string?)e.Attribute("name") == "IP_Conn")
                .Attribute("connectionString")?.Value ?? throw new InvalidDataException("MissingIPConnection");
            var comparison = await new CompareCampusDeliveryService(new SqlCampusQueryService(connection)).ExecuteAsync(rows, scope,
                skippedSchools: skippedSchools);
            if (Hash(input) != before) throw new InvalidDataException("InputChangedDuringRead");
            var unresolved = comparison.Rows.Count(r => r.Status == "Unresolved");
            var skipped = comparison.Rows.Count(r => r.Status == "SkippedDataIssue");
            var payload = new { Status = unresolved > 0 ? "ComparedWithIssues" : skipped > 0 ? "ComparedWithSkips" : "Compared", Committed = false,
                Operation = "CampusComparisonOnly", SourceSha256 = before, comparison.Baseline,
                comparison.SkippedSchools, Skipped = skipped,
                Rows = comparison.Rows, Filled = comparison.Rows.Count(r => r.Status == "Filled"),
                DerivedNonDelivery = comparison.Rows.Count(r => r.Status == "DerivedNonDelivery"),
                Unresolved = unresolved };
            Directory.CreateDirectory(Path.GetDirectoryName(report)!);
            var create = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write };
            if (!OperatingSystem.IsWindows()) create.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            var temporaryReport = Path.Combine(Path.GetDirectoryName(report)!, ".campus-" + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                await using (var stream = new FileStream(temporaryReport, create))
                    await JsonSerializer.SerializeAsync(stream, payload, new JsonSerializerOptions { WriteIndented = true });
                File.Move(temporaryReport, report, overwrite: false);
            }
            finally
            {
                if (File.Exists(temporaryReport)) File.Delete(temporaryReport);
            }
            output.WriteLine(JsonSerializer.Serialize(new { payload.Status, payload.Committed, payload.Operation,
                comparison.Baseline.Year, comparison.Baseline.Semester, comparison.Baseline.Section, Count = comparison.Rows.Count,
                payload.Filled, payload.DerivedNonDelivery, payload.Unresolved, payload.Skipped }));
            return unresolved == 0 ? 0 : 2;
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            // Configuration and server exceptions may contain credentials or endpoint details.
            output.WriteLine(JsonSerializer.Serialize(new { Status = "CampusComparisonFailed", Committed = false }));
            return 3;
        }
    }
}
