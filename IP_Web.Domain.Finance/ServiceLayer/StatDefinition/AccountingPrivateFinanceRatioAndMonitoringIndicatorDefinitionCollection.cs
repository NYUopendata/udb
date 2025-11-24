using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.StatDefinition
{
    public class AccountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection : DefinitionCollection
    {
        public AccountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath("AccountingPrivateFinanceRatioAndMonitoringIndicator");
                if (File.Exists(jsonFilePath))
                {
                    LoadFromJson(jsonFilePath);
                    return;
                }
            }
            catch (Exception)
            {
                // Fallback to default definitions if JSON loading fails
            }

            LoadDefaultDefinitions();
        }

        private string GetJsonFilePath(string fileName)
        {
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
            string[] possiblePaths = new string[]
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Static", "udata", "json", academicYear, "財務類", $"{fileName}.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "json", academicYear, "財務類", $"{fileName}.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, academicYear, "財務類", $"{fileName}.json")
            };

            foreach (string path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    return path;
                }
            }

            return possiblePaths[0];
        }

        private void LoadDefaultDefinitions()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【私立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學雜費收入變動率(%)：","")
                  .AddSubDefinition(6,DefinitionNodeType.Sub,"1.	指標公式：（本學年度學雜費收入-上學年度學雜費收入）/上學年度學雜費收入。")                   
                  .AddSubDefinition(7,DefinitionNodeType.Sub,"2.	指標定義說明：該比率是用來分析學校營運之主要收入來源變動情況。該數據如果為負數，顯示學校營運收入呈下滑現象，營運風險將上升。")
                  .AddSubDefinition(8,DefinitionNodeType.Sub,"3.  燈號依比值排序方式：高到低排序。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"現金餘絀變動率(%)：","")
                  .AddSubDefinition(10,DefinitionNodeType.Sub,"1.	指標公式：（本學年度扣減不動產前現金餘絀-上學年度扣減不動產前現金餘絀）/本學年度總收入。")
                  .AddSubDefinition(11,DefinitionNodeType.Sub," 1-1.107學年度起，指標公式：（本學年度扣減不動產支出前現金餘絀-上學年度扣減不動產支出前現金餘絀）/本學年度總收入。")
                  .AddSubDefinition(12,DefinitionNodeType.Sub,"2.	指標定義說明：該比率主要係評估學校支付經常性支出後結餘的現金儲蓄能力。比率愈高，表示學校現金儲蓄狀況較佳，可承受之財務風險程度相對較高。")
                  .AddSubDefinition(13,DefinitionNodeType.Sub,"3.  燈號依比值排序方式：高到低排序。"),
                new OpenDataDefinition().BuildRootNode(14,DefinitionNodeType.Root,"本期餘絀比率(%)：","")
                  .AddSubDefinition(15,DefinitionNodeType.Sub,"1.	指標公式：本期餘絀/總收入。")
                  .AddSubDefinition(16,DefinitionNodeType.Sub,"2.	指標定義說明：該比率主要係評估學校本期總體收益能力。比率愈高，表示學校財務狀況較佳，可承受之財務風險程度相對較高。")
                  .AddSubDefinition(17,DefinitionNodeType.Sub,"3.  燈號依比值排序方式：高到低排序。"),
                new OpenDataDefinition().BuildRootNode(18,DefinitionNodeType.Root,"現金流量比率(%)：","")
                  .AddSubDefinition(19,DefinitionNodeType.Sub,"1.	指標公式：（營運活動現金流量+附屬機構淨匯回數-購置動產、無形資產及其他資產現金支出）/流動負債。")
                  .AddSubDefinition(20,DefinitionNodeType.Sub,"2.	指標定義說明：該比率是用於分析學校以營運業務產生現金加上常態性附屬機構投資之淨匯回數及扣減以政府補助款收入支付之動產設備支出後，賸餘償還流動負債之能力高低。該數據如果為負數，顯示學校營運活動產生現金短絀，償還流動負債另需仰賴投資活動或籌資活動現金挹注。")
                  .AddSubDefinition(21,DefinitionNodeType.Sub,"3.  燈號依比值排序方式：高到低排序。"),
                new OpenDataDefinition().BuildRootNode(22,DefinitionNodeType.Root,"速動比率(%)：","")
                  .AddSubDefinition(23,DefinitionNodeType.Sub,"1.	指標公式：（流動資產-材料-預付款項）/流動負債。")
                  .AddSubDefinition(24,DefinitionNodeType.Sub,"1-1.107學年度起，指標公式：（流動資產－存貨－預付款項）/流動負債。")
                  .AddSubDefinition(25,DefinitionNodeType.Sub,"2.  指標定義說明：該比率係分析學校流動負債由流動性較高之流動資產償還之能力，此指標比流動比率更能體現償還短期債務能力，該比率愈高，對短期償債人較有保障。")
                  .AddSubDefinition(26,DefinitionNodeType.Sub,"3.  燈號依比值排序方式：高到低排序，惟比率超過200%則列橙燈以上表達。"),
                new OpenDataDefinition().BuildRootNode(27,DefinitionNodeType.Root,"可用資金比率(%)：","")
                  .AddSubDefinition(28,DefinitionNodeType.Sub,"1.	指標公式：(現金＋銀行存款)＋(流動金融資產＋應收款項)－(流動負債－預收款項＋存入保證金＋應付退休及離職金)/人事費總額（含退休撫卹及超額年金給付）。")
                  .AddSubDefinition(29,DefinitionNodeType.Sub,"2.	指標定義說明：該比率主要衡量私校短期可用資金與經常性人事費用的倍數關係，藉以測度私校人事費支出獲得保障的程度。指標倍數愈高，表示學校支付人事費的能力愈強，相對能承受的風險較高。")
                  .AddSubDefinition(30,DefinitionNodeType.Sub,"3.  燈號依比值排序方式：高到低排序。"),
                new OpenDataDefinition().BuildRootNode(31,DefinitionNodeType.Root,"負債權益比率(%)：","")
                  .AddSubDefinition(32,DefinitionNodeType.Sub,"1.	指標公式：總負債期末餘額/（累積餘絀+未指定用途權益基金）。")
                  .AddSubDefinition(33,DefinitionNodeType.Sub,"2.	指標定義說明：該比率主要衡量學校的長期償債能力，該比率愈高，表示債權人受保障程度越低，學校財務狀況較差，可承受之風險程度相對較低。")
                  .AddSubDefinition(34,DefinitionNodeType.Sub,"3.  燈號依比值排序方式：低到高排序。"),
                new OpenDataDefinition().BuildRootNode(35,DefinitionNodeType.Root,"舉債指數：","")
                  .AddSubDefinition(36,DefinitionNodeType.Sub,"1. 指標公式：（貨幣性負債-貨幣性資產）／扣減不動產支出前現金餘絀。")
                  .AddSubDefinition(37,DefinitionNodeType.Sub,"2.  指標定義說明：該指標僅作為評估學校融資之必要性與辦理相關作業之依據，避免學校過度舉債，致影響校務之運作及發展，不涉債務清償之保證效力。")
                  .AddSubDefinition(38,DefinitionNodeType.Sub,"3.  燈號依比值排序方式：不排序。")
                  .AddSubDefinition(39,DefinitionNodeType.Sub,"4.  (1)應於借款前，專案報本部核定後 始得辦理：Ｘ＞5、Ｘ＜0")
                  .AddSubDefinition(40,DefinitionNodeType.Sub,"  (2)應於借款後一個月內專案報本部備查：0＜Ｘ≦5")
                  .AddSubDefinition(41,DefinitionNodeType.Sub,"  (3)無須報本部核定或備查：X＝0。"),             
                new OpenDataDefinition().BuildRootNode(42,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(43,DefinitionNodeType.Sub,"指標燈號標準：")
                .AddSubDefinition(44,DefinitionNodeType.Sub,"●綠燈：指標比率數值位於前20百分位數者。")
                .AddSubDefinition(45,DefinitionNodeType.Sub,"●藍燈：指標比率數值介於20-40百分位數者。")
                .AddSubDefinition(46,DefinitionNodeType.Sub,"●黃燈：指標比率數值介於40-60百分位數者。")
                .AddSubDefinition(47,DefinitionNodeType.Sub,"●橙燈：指標比率數值介於60-80百分位數者。")
                .AddSubDefinition(48,DefinitionNodeType.Sub,"●紅燈：指標比率數值介於80-100百分位數者。"),
         
                new OpenDataDefinition().BuildRootNode(49, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}