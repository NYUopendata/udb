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
            output.WriteLine("一覽表獨立CLI。書冊需要外部GemBox授權與指定字型；資料庫驗收限隔離容器。");
            return 0;
        }
        if (!Commands.Contains(args[0], StringComparer.Ordinal))
        {
            output.WriteLine(JsonSerializer.Serialize(new CommandResult("InvalidArguments", "", "未知命令；使用--help查詢", false)));
            return 3;
        }
        if (args is [_, "--help"])
        {
            if (args[0] == "import")
            {
                output.WriteLine("ulist import --mode <validate|commit> --input <standard.xlsx> --manifest <manifest.json> --year <year> --semester <1|2> --section <first|second|third> --source <HEDB|TVEDB|all> --connection-env <name> --result-dir <directory> [--skip-campus-schools TVEDB:5009]");
                output.WriteLine("commit首次需新結果目錄；同批次重送恢復原報告。取代選定批次須明示--replace-batch <batch-id>，舊資料保留且不自動公開。");
                output.WriteLine("ulist import --compare-campuses-only --input <standard.xlsx> --config <Web.config> --report <new.json> [--baseline-year <year>] [--baseline-semester <1|2>] [--skip-campus-schools TVEDB:5009]");
                output.WriteLine("唯讀比對公函發送地；取最新年度的SECOND，缺少時不退回舊年度，沒有資料庫寫入。");
                return 0;
            }
            if (args[0] == "expertise-diff")
            {
                output.WriteLine("ulist expertise-diff --mode <report|commit> --year <year> --semester <1|2> --section <first|second|third> --source <HEDB|TVEDB|all> --batch <import-batch> --baseline-year <year> --baseline-semester <1|2> --baseline-section <first|second|third> --connection-env <name> --result-dir <directory> [--baseline-snapshot <sha256>] [--operation <committed-id>]");
                output.WriteLine("三路及WRONG獨立比較；不需Teacher Query。--operation恢復已提交報告，不重查基準或重寫QC。");
                return 0;
            }
            if (args[0] == "create-material-view")
            {
                output.WriteLine("ulist create-material-view --mode <preview|commit> --year <year> --semester <1|2> --section <first|second|third> --source <HEDB|TVEDB|all> --batch <import-batch> --connection-env <name> --result-dir <directory> [--snapshot <sha256>] [--replace-operation <old-id>] [--operation <committed-id>]");
                output.WriteLine("三路教師資料產製；保留未投影原因與歷史列。--replace-operation明示替換選定投影；--operation只恢復原報告。");
                return 0;
            }
            if (args[0] == "creat-book")
            {
                output.WriteLine("ulist creat-book --year <year> --semester <1|2> --section <first|second|third> --source <HEDB|TVEDB|all> --batch <import-batch> --connection-env <name> --output-dir <new-directory> [--layout <json>] [--universities-per-file <10>] [--license-env <ULIST_GEMBOX_LICENSE>] [--font-dir <directory>] [--snapshot <sha256>]");
                output.WriteLine("只讀一覽表基礎資料，10校一檔；缺授權／字型或任一檔失敗時不發布半套書冊。");
                return 0;
            }
            output.WriteLine($"ulist {args[0]} --year <year> --source <HEDB|TVEDB|all> --section <first|second|third>");
            output.WriteLine("此命令尚未實作。");
            return 0;
        }
        if (args.Length >= 2 && args[0] == "import" && args[1] == "--compare-campuses-only")
            return CampusComparisonCommand.RunAsync(args[2..], output).GetAwaiter().GetResult();
        if (args[0] == "import" && args.Contains("--mode", StringComparer.Ordinal))
            return ImportValidationCommand.RunAsync(args[1..], output).GetAwaiter().GetResult();
        if (args[0] == "expertise-diff") return ExpertiseCommand.RunAsync(args[1..], output).GetAwaiter().GetResult();
        if (args[0] == "create-material-view") return MaterialCommand.RunAsync(args[1..], output).GetAwaiter().GetResult();
        if (args[0] == "creat-book") return BookCommand.RunAsync(args[1..], output).GetAwaiter().GetResult();
        output.WriteLine(JsonSerializer.Serialize(new CommandResult("NotImplemented", args[0], "此命令尚未實作，未執行任何資料寫入", false)));
        return 4;
    }
}
