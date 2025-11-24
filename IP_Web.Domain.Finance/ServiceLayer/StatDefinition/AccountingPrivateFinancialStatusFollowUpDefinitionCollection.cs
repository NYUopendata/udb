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
    public class AccountingPrivateFinancialStatusFollowUpDefinitionCollection : DefinitionCollection
    {
        public AccountingPrivateFinancialStatusFollowUpDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath("AccountingPrivateFinancialStatusFollowUp");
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
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【私立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"受查範圍(學年度)：","學校受查之財務狀況資料學年度，係於每年8月1日開始，至次年7月31日終了，並以年度開始日之中華民國紀元年次為其會計年度名稱。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "未發現重大異常情形：","本部對該校財務狀況抽查未發現重大異常，且未違反相關規定。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "須持續追蹤改善：","")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"1.	交易循環：依營運活動之交易類型加以區分。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2. 建議改進事項：違反相關規定或流程，該校須辦理改善。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"3.  更正事項：違反相關規定或流程，該校須進行事項之更正。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"4.  收回事項：違反相關規定或流程，該校須辦理款項之收回。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"5.  其他事項：違反相關規定或流程，該校須辦理非以上各項之情事。"),
                new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"1.	查核年度：係指本部辦理查核私立學校之中華民國紀元年。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"2.	本部持續追蹤改善結果說明：本部預計每半年定期更新後續追蹤改善結果。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"3.	本表資料為教育部委託會計師抽查私立各校財務狀況之結果。"),
                new OpenDataDefinition().BuildRootNode(17, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，以會計師每年抽查私立各校財務狀況之執行協議程序報告書為基礎，且以高等教育司、技術及職業教育司每年追蹤各私校就會計師抽查其財務狀況結果之改善情形為基礎公告。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}