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
    public class AccountingTuitionsFeesIncomeDefinitionCollection : DefinitionCollection
    {
        public AccountingTuitionsFeesIncomeDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath("AccountingTuitionsFeesIncome");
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
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學雜費收入：","係指國立學校【學雜費收入】，其中不包括學雜費減免金額。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "總收入：","係指國立學校【業務總收入】，為學校收支餘絀決算表之「業務收入」與「業務外收入」之合計數。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "學雜費收入占總收入之比率(%)：","係指學校【學雜費收入占總收入比率】，係指學校收入來源中，仰賴學雜費收入之比率，其比率愈高，將顯示學校越容易受學生招生情形，影響學校整體收入。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1.國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2.國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學於107年2月1日合併為國立高雄科技大學。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"3.國立陽明大學及國立交通大學於110年2月1日合併為國立陽明交通大學。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"4.本表以新臺幣「千元」及「%」為統計單位。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"5.本表之各項數據皆含附設實驗國民小學及國家重點領域研究學院。另本表不包括臺北市立大學資訊。"),
                new OpenDataDefinition().BuildRootNode(14, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };

            AddVersion("Current", ver109DefinitionList);
        }
    }
}