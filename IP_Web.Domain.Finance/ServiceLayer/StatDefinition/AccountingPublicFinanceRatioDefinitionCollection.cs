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
    public class AccountingPublicFinanceRatioDefinitionCollection : DefinitionCollection
    {
        public AccountingPublicFinanceRatioDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath("AccountingPublicFinanceRatio");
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
            var currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"年度：","係指學校決算經費之【年度】，為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【國立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityFinancialTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：","係指【學校校名】。"),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學雜費收入占總收入比率(%)：","")
                .AddSubDefinition(6,DefinitionNodeType.Sub,"學雜費收入占總收入比率＝學雜費收入／總收入。（註1：學雜費收入無須扣除學雜費減免。)")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"說明：學校收入來源中，仰賴學雜費收入之比率，比率愈高顯示學校越易受學生招生情形，影響整體收入。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "負債占總資產比率(%)：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1.112年度以前負債占總資產比率＝（負債總額－應付代管資產）／（資產總額－代管資產淨額）")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2.113年度起負債占總資產比率＝負債總額／資產總額（依行政院主計總處112年5月29日主會金字第1120500552C號函修正作業基金採企業會計準則適用平衡表科目，爰配合修正。）")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"3.說明：負債占總資產比率是表示負債總額在資產總額中的比重，是測度學校總資產中由債權人提供資金比率的大小。其比率愈高，學校的財務結構愈不安全，因此其比率愈小愈好。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"速動比率(%)：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"速動比率＝（流動資產－存貨－預付款項）／流動負債")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"說明：分析學校流動負債由流動性較高之流動資產償還之能力，此指標比流動比率更能體現償還短期債務能力，該比率愈高，對短期債權人較有保障。"),
                new OpenDataDefinition().BuildRootNode(15,DefinitionNodeType.Root,"營運活動淨現金流量占流動負債比率(%)：","")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"營運活動淨現金占流動負債比率＝營運活動淨現金流量／流動負債")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"說明：現金是所有流動資產中流動性最高之科目，此比率是用於分析學校以營運業務產生現金賸餘償還流動負債之能力高低。" )
                .AddSubDefinition(18,DefinitionNodeType.Sub,"該數據如果為負數，顯示學校營運活動產生現金短絀，償還流動負債另需仰賴投資活動或融資活動現金挹注。" ),
                new OpenDataDefinition().BuildRootNode(18,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"1.本表以「%」為統計單位。")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"2.本表之各項財務比率分析皆含附設實驗國民小學及國家重點領域研究學院。另本表不包括臺北市立大學資訊。")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"3.國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學。")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"4.國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學為107年2月1日合併為國立高雄科技大學。")
                .AddSubDefinition(21,DefinitionNodeType.Sub,"5.國立陽明大學及國立交通大學於110年2月1日合併為國立陽明交通大學。"),
                new OpenDataDefinition().BuildRootNode(22, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}