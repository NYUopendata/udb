using System.Text.Json;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.Cli;
internal static class LegacyPythonImportCommand
{
    public static async Task<int> RunAsync(string[] args,TextWriter output,CancellationToken ct)
    {
        if(args.Length==0||args is ["--help"])
        {output.WriteLine("ulist expertise-review import-python <report|commit> --help");return 0;}
        var action=args[0];
        string[] required=action switch
        {
            "report"=>["--artifact-dir","--manifest","--connection-env"],
            "commit"=>["--artifact-dir","--manifest","--manifest-hash","--report-hash","--actor","--connection-env"],
            _=>throw new ArgumentException()
        };
        if(args is [_,"--help"])
        {
            output.WriteLine("ulist expertise-review import-python "+action+" "+string.Join(" ",required.Select(k=>k+" <value>")));
            output.WriteLine("manifest為artifact-dir內相對路徑；只承接既有成果，零HTTP。commit須使用report回傳的兩個hash。");return 0;
        }
        var options=new Dictionary<string,string>(StringComparer.Ordinal);
        for(var i=1;i<args.Length;i++)
        {
            var key=args[i];if(!required.Contains(key)||i+1>=args.Length||string.IsNullOrWhiteSpace(args[i+1])||!options.TryAdd(key,args[++i]))throw new ArgumentException();
        }
        if(required.Any(k=>!options.ContainsKey(k)))throw new ArgumentException();
        foreach(var key in new[]{"--manifest-hash","--report-hash"})
            if(options.TryGetValue(key,out var hash)&&(hash.Length!=64||hash.Any(c=>c is not (>= '0' and <= '9' or >= 'a' and <= 'f'))))throw new ArgumentException();
        if(options.TryGetValue("--actor",out var actor)&&(actor.Length>12||actor!=actor.Trim()||actor.Any(char.IsControl)))throw new ArgumentException();
        var connection=Environment.GetEnvironmentVariable(options["--connection-env"]);
        if(string.IsNullOrWhiteSpace(connection)){output.WriteLine("{\"Status\":\"ConfigurationUnavailable\"}");return 3;}
        if(action=="report")
        {
            var report=await new SqlLegacyPythonImportReporter(options["--artifact-dir"],connection).ReportAsync(options["--manifest"],ct:ct);
            output.WriteLine(JsonSerializer.Serialize(new{Status="Reported",Report=report}));return report.Exceptions==0?0:2;
        }
        var receipt=await new SqlLegacyPythonImportCommitter(options["--artifact-dir"],connection).CommitAsync(options["--manifest"],
            options["--manifest-hash"],options["--report-hash"],actor!,ct);
        output.WriteLine(JsonSerializer.Serialize(new{Status="Imported",Receipt=receipt}));return receipt.Exceptions==0?0:2;
    }
}
