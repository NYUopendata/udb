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
    public class AccountingBalanceSheetDefinitionCollection : DefinitionCollection
    {
        public AccountingBalanceSheetDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath("AccountingBalanceSheet");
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
            string academicYear = ConfigurationManager.AppSettings["CurrentAcademicYear"] ?? "113";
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
            List<IStatDefinition> ver109DefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"年度：","係指【年度】為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【國立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityFinancialTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"負債金額：","係指【負債金額】，亦即負債總額。112年度以前：負債總額扣除應付代管資產。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "總資產金額：","係指【總資產金額】，亦即資產總額。112年度以前：資產總額扣除代管資產淨額。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "負債占總資產比率(%)：","")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"1.112年度以前負債占總資產比率＝（負債總額－應付代管資產）／（資產總額－代管資產淨額）")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2.113年度起負債占總資產比率＝負債總額／資產總額（依行政院主計總處112年5月29日主會金字第1120500552C號函修正作業基金採企業會計準則適用平衡表科目，爰配合修正。）")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"3.說明：負債占總資產比率是表示負債總額在資產總額中的比重，是測度學校總資產中由債權人提供資金比率的大小。其比率愈高，學校的財務結構愈不安全；比率愈小愈穩健。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1.國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"2.國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學於107年2月1日合併為國立高雄科技大學。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"3.國立陽明大學及國立交通大學於110年2月1日合併為國立陽明交通大學。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"4.本表以新臺幣「千元」及「%」為統計單位。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"5.本表之各項數據皆含附設實驗國民小學及國家重點領域研究學院。另本表不包括臺北市立大學資訊。"),
                new OpenDataDefinition().BuildRootNode(18, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };

            AddVersion("Current", ver109DefinitionList);
        }
    }
}