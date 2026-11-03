using System.Text.Json;
using IPWeb.Ulist.Contracts;
namespace IPWeb.Ulist.Cli;

public static class CliHost
{
    private static readonly string[] Commands = ["import", "expertise-diff", "create-material-view", "creat-book", "export-errors", "remove", "approve", "period"];
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Length == 0 || args is ["--help"] or ["-h"])
        {
            output.WriteLine("ulist <import|expertise-diff|create-material-view|creat-book|export-errors|remove|approve|period> [options]");
            output.WriteLine("一覽表獨立CLI。書冊產出DOCX，保留版型指定字型；資料庫驗收限隔離容器。");
            return 0;
        }
        if (!Commands.Contains(args[0], StringComparer.Ordinal))
        {
            output.WriteLine(JsonSerializer.Serialize(new CommandResult("InvalidArguments", "", "未知命令；使用--help查詢", false)));
            return 3;
        }
        if (args[0] == "period") return PeriodCommand.RunAsync(args[1..], output).GetAwaiter().GetResult();
        if (args is [_, "--help"])
        {
            if (args[0] is "remove" or "approve")
            {
                output.WriteLine($"ulist {args[0]} --batch <import-batch> --mode <preview|commit> --connection-env <name> [--operation <guid>]");
                output.WriteLine("整批操作，年度及section由批次取得。preview唯讀；commit保存操作收據，可用同一--operation重試。");
                output.WriteLine(args[0]=="approve" ? "正常資料及目前選定教師整理資料ACTIVE N→Y；不變更WRONG、錯誤、QC及CHECK_STATUS。" : "移除批次及衍生資料；保留歷史收據／對照，批次外引用會拒絕刪除，已移除批次不得重新使用。");
                return 0;
            }
            if (args[0] == "import")
            {
                output.WriteLine("ulist import --mode <validate|commit> --input <standard.xlsx> --manifest <manifest.json> --year <year> --semester <1|2> --section <first|second|third> --source <HEDB|TVEDB|all> --connection-env <name> --result-dir <directory> [--skip-campus-schools TVEDB:5009]");
                output.WriteLine("commit首次需新結果目錄；同批次重送恢復原報告。取代選定批次須明示--replace-batch <batch-id>，舊資料保留且不自動公開。");
                output.WriteLine("commit可加--reuse-url-results <validate結果目錄>重用同輸入及規則的網址結果；--url-results-max-age-minutes <1..1440>預設60。失效時重新檢查，資料庫基準仍重查。");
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
            if (args[0] == "export-errors")
            {
                output.WriteLine("ulist export-errors --year <year> --semester <1|2> --section <first|second|third> --source <HEDB|TVEDB|all> --batch <import-batch> --input <standard.xlsx> --manifest <manifest.json> --connection-env <name> --output-dir <new-directory> [--snapshot <sha256>]");
                output.WriteLine("唯讀批次查詢；兩來源各產生分校、彙總、內部及補充報表。網址沿用匯入快照，不寄信、不寫QC；成功匯出回exit 0。");
                return 0;
            }
            if (args[0] == "creat-book")
            {
                output.WriteLine("ulist creat-book --year <year> --semester <1|2> --section <first|second|third> --source <HEDB|TVEDB|all> --batch <import-batch> --connection-env <name> --output-dir <new-directory> [--layout <json>] [--universities-per-file <10>] [--snapshot <sha256>]");
                output.WriteLine("只讀一覽表基礎資料，10校一檔；任一檔失敗時不發布半套書冊；產檔不代表已完成字型與逐頁渲染驗收。");
                return 0;
            }
        }
        if (args.Length >= 2 && args[0] == "import" && args[1] == "--compare-campuses-only")
            return CampusComparisonCommand.RunAsync(args[2..], output).GetAwaiter().GetResult();
        if (args[0] == "import")
            return ImportValidationCommand.RunAsync(args[1..], output).GetAwaiter().GetResult();
        if (args[0] == "expertise-diff") return ExpertiseCommand.RunAsync(args[1..], output).GetAwaiter().GetResult();
        if (args[0] == "create-material-view") return MaterialCommand.RunAsync(args[1..], output).GetAwaiter().GetResult();
        if (args[0] == "creat-book") return BookCommand.RunAsync(args[1..], output).GetAwaiter().GetResult();
        if (args[0] == "export-errors") return ErrorReportCommand.RunAsync(args[1..], output).GetAwaiter().GetResult();
        if (args[0] is "remove" or "approve") return BatchLifecycleCommand.RunAsync(args[0],args[1..],output).GetAwaiter().GetResult();
        throw new InvalidOperationException("KnownCommandDispatchMissing");
    }
}
