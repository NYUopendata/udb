using System.Text.Json;
using IPWeb.Ulist.Contracts;
namespace IPWeb.Ulist.Cli;

public static class CliHost
{
    private static readonly string[] Commands = ["import", "expertise-diff", "create-material-view", "creat-book"];
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Length == 0 || args is ["--help"] or ["-h"])
        {
            output.WriteLine("ulist <import|expertise-diff|create-material-view|creat-book> [options]");
            output.WriteLine("一覽表獨立CLI。各命令目前建置中；未完成的命令不會寫入資料庫。");
            return 0;
        }
        if (!Commands.Contains(args[0], StringComparer.Ordinal))
        {
            output.WriteLine(JsonSerializer.Serialize(new CommandResult("InvalidArguments", "", "未知命令；使用--help查詢", false)));
            return 3;
        }
        if (args is [_, "--help"])
        {
            output.WriteLine($"ulist {args[0]} --year <year> --source <HEDB|TVEDB|all> --section <first|second|third>");
            output.WriteLine("此命令尚未實作。");
            return 0;
        }
        output.WriteLine(JsonSerializer.Serialize(new CommandResult("NotImplemented", args[0], "此命令尚未實作，未執行任何資料寫入", false)));
        return 4;
    }
}
