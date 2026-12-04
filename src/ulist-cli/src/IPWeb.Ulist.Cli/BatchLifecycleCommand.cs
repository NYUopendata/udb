using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
namespace IPWeb.Ulist.Cli;

public static class BatchLifecycleCommand
{
    public static async Task<int> RunAsync(string action,string[] args,TextWriter output)
    {
        Guid operation=Guid.Empty;
        try
        {
            var allowed=new[]{"--batch","--mode","--connection-env","--operation"};
            var options=new Dictionary<string,string>(StringComparer.Ordinal);
            for(var i=0;i<args.Length;i+=2)
                if(i+1>=args.Length || !allowed.Contains(args[i]) || !options.TryAdd(args[i],args[i+1]))throw new ArgumentException("InvalidArguments");
            foreach(var required in new[]{"--batch","--mode","--connection-env"})
                if(!options.ContainsKey(required))throw new ArgumentException("MissingBatchLifecycleArgument");
            if(options["--mode"] is not ("preview" or "commit"))throw new ArgumentException("InvalidBatchLifecycleMode");
            operation=options.TryGetValue("--operation",out var id)?Guid.ParseExact(id,"D"):Guid.NewGuid();
            var request=new BatchLifecycleRequest(options["--batch"],action,options["--mode"]=="commit",operation);
            request.Validate();
            var connection=Environment.GetEnvironmentVariable(options["--connection-env"]);
            if(string.IsNullOrWhiteSpace(connection))throw new ArgumentException("ConnectionEnvironmentMissing");
            var result=await new SqlBatchLifecycleStore(connection).ExecuteAsync(request);
            output.WriteLine(JsonSerializer.Serialize(result));return 0;
        }
        catch(ImportCommitUnknownException)
        {output.WriteLine(JsonSerializer.Serialize(new{Status="CommitOutcomeUnknown",Committed=(bool?)null,OperationId=operation}));return 4;}
        catch(ImportConflictException e)
        {output.WriteLine(JsonSerializer.Serialize(new{Status=e.Message,Committed=false,OperationId=operation}));return 6;}
        catch(Microsoft.Data.SqlClient.SqlException e)
        {output.WriteLine(JsonSerializer.Serialize(new{Status="BatchLifecycleDatabaseFailed",Committed=false,OperationId=operation,SqlErrorNumber=e.Number}));return 4;}
        catch(Exception e)when(e is ArgumentException or FormatException)
        {output.WriteLine(JsonSerializer.Serialize(new{Status="InvalidArguments",Committed=false}));return 3;}
        catch(Exception e)when(e is not OutOfMemoryException)
        {output.WriteLine(JsonSerializer.Serialize(new{Status="BatchLifecycleFailed",Committed=false,OperationId=operation}));return 4;}
    }
}
