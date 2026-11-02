using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
namespace IPWeb.Ulist.Cli;

public static class ExpertiseCommand
{
    public static async Task<int> RunAsync(string[] args,TextWriter output)
    {
        var committed=false;
        try
        {
            var allowed=new[]{"--year","--semester","--section","--source","--batch","--baseline-year","--baseline-semester","--baseline-section","--baseline-snapshot","--mode","--connection-env","--result-dir","--operation"};
            var options=new Dictionary<string,string>(StringComparer.Ordinal);
            for(var i=0;i<args.Length;i+=2)if(i+1>=args.Length || !allowed.Contains(args[i]) || !options.TryAdd(args[i],args[i+1]))throw new ArgumentException("InvalidArguments");
            foreach(var key in new[]{"--year","--section","--source","--batch","--baseline-year","--baseline-section","--mode","--connection-env","--result-dir"})
                if(!options.ContainsKey(key))throw new ArgumentException("MissingExpertiseArgument");
            var mode=options["--mode"];if(mode is not ("report" or "commit") || (mode=="report" && options.ContainsKey("--operation")))throw new ArgumentException("InvalidExpertiseMode");
            int Number(string key,string fallback)=>int.Parse(options.GetValueOrDefault(key,fallback),CultureInfo.InvariantCulture);
            var request=new ExpertiseRequest(new(Number("--year",""),Number("--semester","1"),options["--section"],options["--batch"]),options["--source"],
                Number("--baseline-year",""),Number("--baseline-semester","1"),options["--baseline-section"]);
            var expected=options.GetValueOrDefault("--baseline-snapshot");
            if(expected is not null && (expected.Length!=64 || expected.Any(c=>c is not (>= '0' and <= '9') and not (>= 'a' and <= 'f'))))throw new ArgumentException("ExpectedBaselineSha256");
            var destination=Path.GetFullPath(options["--result-dir"]);
            if(mode=="report" && (File.Exists(destination)||Directory.Exists(destination)))throw new ArgumentException("ResultDirectoryExists");
            var connection=Environment.GetEnvironmentVariable(options["--connection-env"]);
            if(string.IsNullOrWhiteSpace(connection))throw new ArgumentException("ConnectionEnvironmentMissing");
            var report=new ExpertiseReport();var store=new SqlExpertiseStore(connection);StoredExpertise? stored=null;
            if(options.TryGetValue("--operation",out var operation))stored=await store.FindAsync(operation,request)??throw new ArgumentException("ExpertiseOperationNotFound");
            if(stored is null)
            {
                var snapshot=await new SqlExpertiseQueryService(connection).ReadAsync(request);
                if(expected is not null && expected!=snapshot.BaselineHash)throw new ImportConflictException("PublishedBaselineHashMismatch");
                var plan=new ExpertisePlanner(new ImportStorageContract()).Build(snapshot,SqlExpertiseQueryService.RulesHash,DateTimeOffset.Now);
                if(mode=="report")
                {
                    var archive=await report.BuildAsync(plan,null,[]);
                    await report.PublishAsync(archive,Convert.ToHexStringLower(SHA256.HashData(archive)),destination);
                    output.WriteLine(JsonSerializer.Serialize(new {Status=plan.Issues.Count==0?"Compared":"ComparedWithIssues",Committed=false,plan.OperationId,
                        snapshot.CurrentHash,snapshot.BaselineHash,QcRows=plan.Candidates.Count,Issues=plan.Issues.Count}));
                    return plan.Issues.Count==0?0:2;
                }
                stored=await store.CommitAsync(plan,(receipt,map,ct)=>report.BuildAsync(plan,receipt,map,ct));
            }
            if(expected is not null && expected!=stored.Receipt.BaselineHash)throw new ImportConflictException("PublishedBaselineHashMismatch");
            committed=true;
            try{await report.PublishAsync(stored.ReportArchive,stored.ArchiveSha256,destination);}
            catch(Exception e)when(e is not OutOfMemoryException)
            {
                output.WriteLine(JsonSerializer.Serialize(new {Status="CommittedReportPending",Committed=true,stored.Receipt.OperationId,stored.ArchiveSha256}));return 5;
            }
            output.WriteLine(JsonSerializer.Serialize(new {Status=stored.AlreadyCommitted?"AlreadyCompared":stored.Receipt.Issues==0?"Committed":"CommittedWithIssues",Committed=true,
                stored.Receipt.OperationId,stored.Receipt.CurrentHash,stored.Receipt.BaselineHash,stored.Receipt.QcRows,stored.Receipt.Issues}));
            return stored.Receipt.Issues==0?0:2;
        }
        catch(ImportCommitUnknownException){output.WriteLine(JsonSerializer.Serialize(new {Status="CommitOutcomeUnknown",Committed=(bool?)null}));return 4;}
        catch(ImportConflictException e){output.WriteLine(JsonSerializer.Serialize(new {Status=e.Message,Committed=committed}));return 6;}
        catch(Exception e)when(e is ArgumentException or FormatException or InvalidOperationException or JsonException)
        {output.WriteLine(JsonSerializer.Serialize(new {Status="ExpertiseRejected",Committed=committed}));return 3;}
        catch(Exception e)when(e is not OutOfMemoryException)
        {output.WriteLine(JsonSerializer.Serialize(new {Status="ExpertiseFailed",Committed=committed}));return 4;}
    }
}
