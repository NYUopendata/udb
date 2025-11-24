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
    public class AccountingPublicFinancialStatusFollowUpDefinitionCollection : DefinitionCollection
    {
        public AccountingPublicFinancialStatusFollowUpDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath("AccountingPublicFinancialStatusFollowUp");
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"查核年度：","係指【查核年度】為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【國立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"受查範圍(年度)：","抽查國立大學校院年度預算執行情形與接受本部補助及委辦計畫經費運用情形，學校之財務狀況資料年度，係於每年1月1日開始，至12月31日終了，並以年度開始日之中華民國紀元年次為其會計年度名稱。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "未發現重大異常情形：","本部對該校財務狀況抽查未發現重大異常，且未違反相關規定。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "須持續追蹤改善：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1. 建議改進事項：違反相關規定或流程，該校須辦理改善。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2. 更正事項：違反相關規定或流程，該校須進行事項之更正。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"3. 收回事項：違反相關規定或流程，該校須辦理款項之收回。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"4. 其他事項：違反相關規定或流程，該校須辦理非以上各項之情事。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"1. 本部持續追蹤改善結果說明：本部預計每半年定期更新後續追蹤改善結果。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2. 本表不包括臺北市立大學資訊。"),
                new OpenDataDefinition().BuildRootNode(11, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，以會計處每年抽查之資料為基礎公告。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}