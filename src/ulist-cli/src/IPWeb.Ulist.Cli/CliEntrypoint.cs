namespace IPWeb.Ulist.Cli;
public static class CliEntrypoint
{
    public static async Task<int> RunAsync(string[] args,TextWriter output,TextWriter error,CancellationToken ct=default)
    {
        if(args.Length>0&&args[0]=="expertise-review")return await ExpertiseReviewCommand.RunAsync(args[1..],output,error,ct);
        var code=CliHost.Run(args,output,error);
        if(args.Length==0||args is ["--help"] or ["-h"])output.WriteLine("ulist expertise-review <prepare|run|status|export|import-python> --help");
        return code;
    }
}
