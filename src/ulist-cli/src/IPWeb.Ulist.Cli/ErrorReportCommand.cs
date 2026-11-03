using System.Globalization;
using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
namespace IPWeb.Ulist.Cli;

public static class ErrorReportCommand
{
    public static async Task<int> RunAsync(string[] args, TextWriter output)
    {
        try
        {
            string[] required = ["--year", "--semester", "--section", "--source", "--batch", "--input", "--manifest", "--connection-env", "--output-dir"];
            var options = new Dictionary<string, string>(StringComparer.Ordinal);
            for (var i = 0; i < args.Length; i += 2)
                if (i + 1 >= args.Length || !(required.Contains(args[i]) || args[i] == "--snapshot") || !options.TryAdd(args[i], args[i + 1]))
                    throw new ArgumentException("InvalidErrorReportArguments");
            if (required.Any(k => !options.ContainsKey(k))) throw new ArgumentException("MissingErrorReportArguments");
            var request = new ErrorReportRequest(new(int.Parse(options["--year"], CultureInfo.InvariantCulture), int.Parse(options["--semester"], CultureInfo.InvariantCulture), options["--section"], options["--batch"]), options["--source"]);
            var destination = Path.GetFullPath(options["--output-dir"]);
            if (File.Exists(destination) || Directory.Exists(destination)) throw new ArgumentException("ErrorReportOutputExists");
            var package = new StandardImportPackageReader().Read(options["--input"], options["--manifest"], request.Scope);
            var connection = Environment.GetEnvironmentVariable(options["--connection-env"]);
            if (string.IsNullOrWhiteSpace(connection)) throw new ArgumentException("ConnectionEnvironmentMissing");
            var snapshot = await new SqlErrorReportQueryService(connection).ReadAsync(request);
            if (options.TryGetValue("--snapshot", out var hash) && hash != snapshot.ContentHash) throw new ImportConflictException("ErrorReportSnapshotChanged");
            var plan = new ErrorReportPlanner().Build(snapshot, package);
            new ErrorReportArtifactWriter().Write(plan, destination);
            output.WriteLine(JsonSerializer.Serialize(new { Status = "Created", Committed = false, Files = plan.Files.Count, plan.SnapshotHash, plan.Issues, plan.RejectedSources, plan.FailedUrls }));
            return 0;
        }
        catch (ImportConflictException e) { output.WriteLine(JsonSerializer.Serialize(new { Status = e.Message, Committed = false })); return 6; }
        catch (Microsoft.Data.SqlClient.SqlException e) { output.WriteLine(JsonSerializer.Serialize(new { Status = "ErrorReportDatabaseFailed", Committed = false, SqlErrorNumber = e.Number })); return 4; }
        catch (ImportPackageException) { output.WriteLine(JsonSerializer.Serialize(new { Status = "ErrorReportPackageRejected", Committed = false })); return 3; }
        catch (ArgumentException e)
        {
            string[] safe = ["ErrorReportOutputExists", "ErrorReportPackageMismatch", "ErrorReportSourceMismatch", "ImportUrlInspectionMissing", "ImportUrlInspectionIncomplete", "ImportBatchNotFoundForScope", "ImportProviderMissing", "ErrorReportFileNameCollision"];
            output.WriteLine(JsonSerializer.Serialize(new { Status = safe.Contains(e.Message) ? e.Message : "ErrorReportRejected", Committed = false })); return 3;
        }
        catch (Exception e) when (e is FormatException or OverflowException) { output.WriteLine(JsonSerializer.Serialize(new { Status = "ErrorReportRejected", Committed = false })); return 3; }
        catch (Exception e) when (e is not OutOfMemoryException) { output.WriteLine(JsonSerializer.Serialize(new { Status = "ErrorReportFailed", Committed = false })); return 4; }
    }
}
