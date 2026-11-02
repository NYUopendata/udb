using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
namespace IPWeb.Ulist.Cli;

public static class MaterialCommand
{
    public static async Task<int> RunAsync(string[] args,TextWriter output)
    {
        var committed=false;
        try
        {
            var allowed=new[]{"--year","--semester","--section","--source","--batch","--snapshot","--mode","--connection-env","--result-dir","--operation","--replace-operation"};
            var options=new Dictionary<string,string>(StringComparer.Ordinal);
            for(var i=0;i<args.Length;i+=2)if(i+1>=args.Length || !allowed.Contains(args[i]) || !options.TryAdd(args[i],args[i+1]))throw new ArgumentException("InvalidArguments");
            foreach(var key in new[]{"--year","--section","--source","--batch","--mode","--connection-env","--result-dir"})
                if(!options.ContainsKey(key))throw new ArgumentException("MissingMaterialArgument");
            var mode=options["--mode"];
            if(mode is not ("preview" or "commit") || (mode=="preview" && (options.ContainsKey("--operation") || options.ContainsKey("--replace-operation"))))throw new ArgumentException("InvalidMaterialMode");
            var request=new MaterialRequest(new(int.Parse(options["--year"],CultureInfo.InvariantCulture),int.Parse(options.GetValueOrDefault("--semester","1"),CultureInfo.InvariantCulture),options["--section"],options["--batch"]),options["--source"]);
            var expected=options.GetValueOrDefault("--snapshot");
            if(expected is not null && (expected.Length!=64 || expected.Any(c=>c is not (>= '0' and <= '9') and not (>= 'a' and <= 'f'))))throw new ArgumentException("ExpectedMaterialSha256");
            var destination=Path.GetFullPath(options["--result-dir"]);
            if(mode=="preview" && (File.Exists(destination)||Directory.Exists(destination)))throw new ArgumentException("ResultDirectoryExists");
            var connection=Environment.GetEnvironmentVariable(options["--connection-env"]);
            if(string.IsNullOrWhiteSpace(connection))throw new ArgumentException("ConnectionEnvironmentMissing");
            var report=new MaterialReport();var store=new SqlMaterialStore(connection);StoredMaterial? stored=null;
            if(options.TryGetValue("--operation",out var operation))stored=await store.FindAsync(operation,request)??throw new ArgumentException("MaterialOperationNotFound");
            if(stored is null)
            {
                var snapshot=await new SqlMaterialQueryService(connection).ReadAsync(request);
                if(expected is not null && expected!=snapshot.ContentHash)throw new ImportConflictException("MaterialSnapshotHashMismatch");
                var plan=new TeacherMaterialPlanner(new ImportStorageContract()).Build(snapshot,SqlMaterialQueryService.RulesHash,DateTimeOffset.Now);
                if(mode=="preview")
                {
                    var archive=await report.BuildAsync(plan,null,[]);await report.PublishAsync(archive,Convert.ToHexStringLower(SHA256.HashData(archive)),destination);
                    output.WriteLine(JsonSerializer.Serialize(new {Status=plan.Issues.Count==0?"Previewed":"PreviewedWithIssues",Committed=false,plan.OperationId,snapshot.ContentHash,QueryRows=plan.Candidates.Count,Issues=plan.Issues.Count}));
                    return plan.Issues.Count==0?0:2;
                }
                stored=await store.CommitAsync(plan,options.GetValueOrDefault("--replace-operation"),(receipt,map,ct)=>report.BuildAsync(plan,receipt,map,ct));
            }
            if(expected is not null && expected!=stored.Receipt.ContentHash)throw new ImportConflictException("MaterialSnapshotHashMismatch");
            committed=true;
            try{await report.PublishAsync(stored.ReportArchive,stored.ArchiveSha256,destination);}
            catch(Exception e)when(e is not OutOfMemoryException)
            {output.WriteLine(JsonSerializer.Serialize(new {Status="CommittedReportPending",Committed=true,stored.Receipt.OperationId,stored.ArchiveSha256}));return 5;}
            output.WriteLine(JsonSerializer.Serialize(new {Status=stored.AlreadyCommitted?"AlreadyMaterialized":stored.Receipt.Issues==0?"Committed":"CommittedWithIssues",Committed=true,
                stored.Receipt.OperationId,stored.Receipt.ContentHash,QueryRows=stored.Receipt.WrittenRows,stored.Receipt.Issues}));
            return stored.Receipt.Issues==0?0:2;
        }
        catch(ImportCommitUnknownException){output.WriteLine(JsonSerializer.Serialize(new {Status="CommitOutcomeUnknown",Committed=(bool?)null}));return 4;}
        catch(ImportConflictException e){output.WriteLine(JsonSerializer.Serialize(new {Status=e.Message,Committed=committed}));return 6;}
        catch(Microsoft.Data.SqlClient.SqlException e)
        {output.WriteLine(JsonSerializer.Serialize(new {Status="MaterialDatabaseFailed",Committed=committed,SqlErrorNumber=e.Number}));return 4;}
        catch(Exception e)when(e is ArgumentException or FormatException or InvalidOperationException or JsonException)
        {output.WriteLine(JsonSerializer.Serialize(new {Status="MaterialRejected",Committed=committed}));return 3;}
        catch(Exception e)when(e is not OutOfMemoryException)
        {output.WriteLine(JsonSerializer.Serialize(new {Status="MaterialFailed",Committed=committed}));return 4;}
    }
}
