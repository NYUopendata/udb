using System.Globalization;
using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.Cli;

public static class PeriodCommand
{
    public static async Task<int> RunAsync(string[] args, TextWriter output)
    {
        if (args is ["--help"] or ["create", "--help"])
        {
            output.WriteLine("ulist period create --year <year> --connection-env <name> [--semester <0|1|2|all>] [--mode <preview|commit>] [--operator <id>]");
            output.WriteLine("預設preview、semester=all（0、1、2）、operator=Robot；commit僅補缺少期間，已存在則沿用，重跑不重複配號。");
            return 0;
        }
        try
        {
            if (args.Length == 0 || args[0] != "create") throw new ArgumentException();
            string[] allowed = ["--year", "--semester", "--mode", "--connection-env", "--operator"];
            var options = new Dictionary<string, string>(StringComparer.Ordinal);
            for (var i = 1; i < args.Length; i += 2)
                if (i + 1 >= args.Length || !allowed.Contains(args[i]) || !options.TryAdd(args[i], args[i + 1])) throw new ArgumentException();
            if (!options.ContainsKey("--year") || !options.ContainsKey("--connection-env")) throw new ArgumentException();
            var mode = options.GetValueOrDefault("--mode", "preview");
            if (mode is not ("preview" or "commit")) throw new ArgumentException();
            var semester = options.GetValueOrDefault("--semester", "all");
            if (semester is not ("all" or "0" or "1" or "2")) throw new ArgumentException();
            if (!int.TryParse(options["--year"], NumberStyles.None, CultureInfo.InvariantCulture, out var year)) throw new ArgumentException();
            var request = new PeriodCreateRequest(year, semester == "all" ? null : int.Parse(semester, CultureInfo.InvariantCulture),
                mode == "commit", options.GetValueOrDefault("--operator", "Robot"));
            request.Validate();
            var connection = Environment.GetEnvironmentVariable(options["--connection-env"]);
            if (string.IsNullOrWhiteSpace(connection))
            {
                output.WriteLine(JsonSerializer.Serialize(new { Status = "ConnectionEnvironmentMissing", Committed = false }));
                return 3;
            }
            var result = await new SqlPeriodStore(connection).CreateAsync(request);
            output.WriteLine(JsonSerializer.Serialize(result));
            return 0;
        }
        catch (PeriodCommitUnknownException)
        { output.WriteLine(JsonSerializer.Serialize(new { Status = "CommitOutcomeUnknown", Committed = (bool?)null })); return 4; }
        catch (PeriodConflictException e)
        { output.WriteLine(JsonSerializer.Serialize(new { Status = e.Message, Committed = false })); return 6; }
        catch (SqlException e)
        { output.WriteLine(JsonSerializer.Serialize(new { Status = "PeriodDatabaseFailed", Committed = false, SqlErrorNumber = e.Number })); return 4; }
        catch (ArgumentException)
        { output.WriteLine(JsonSerializer.Serialize(new { Status = "PeriodInvalidArguments", Committed = false })); return 3; }
        catch (Exception e) when (e is not OutOfMemoryException)
        { output.WriteLine(JsonSerializer.Serialize(new { Status = "PeriodFailed", Committed = false })); return 4; }
    }
}
