using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.StatDefinition
{
    public class SirdAssistancesForStudentResourceDefinitionCollection : DefinitionCollection
    {
        public SirdAssistancesForStudentResourceDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath();
                if (File.Exists(jsonFilePath))
                {
                    LoadFromJson(jsonFilePath, "Current");
                }
                else
                {
                    LoadDefaultDefinitions();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"載入 JSON 定義失敗: {ex.Message}，使用預設定義。");
                LoadDefaultDefinitions();
            }
        }

        private string GetJsonFilePath()
        {
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string[] possiblePaths = new[]
            {
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "SirdAssistancesForStudentResource.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務類", "SirdAssistancesForStudentResource.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務類", "SirdAssistancesForStudentResource.json")
            };

            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath)) return fullPath;
            }
            return possiblePaths[0];
        }

        private void LoadDefaultDefinitions()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校自籌補助學生-生活助學金：","係指依教育部「大專校院弱勢學生助學計畫」及學校自訂弱勢學生生活助學金實施辦法（要點）等規定辦理，並得由學校安排弱勢學生生活服務學習，並給予生活助學金。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "學校自籌補助學生-緊急紓困助學金：","係指依教育部「大專校院弱勢學生助學計畫」規定辦理，亦即對於新貧、近貧或家庭發生急難之學生，由學校依學生困難實際狀況給予補助，惟不包括本部國民及學前教育署補助之「學產基金急難救助金」。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "學校自籌補助學生-校內住宿優惠：","係指依教育部「大專校院弱勢學生助學計畫」規定辦理，亦即提供低收入戶學生校內宿舍免費住宿，另提供中低收入戶學生校內宿舍優先住宿。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "學校自籌補助學生-工讀助學金：","係指依各校工讀助學金辦法辦理。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root, "學校自籌補助學生-研究生獎助學金：","係指依各校研究生獎助學金辦法辦理。"),
                new OpenDataDefinition().BuildRootNode(10, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「校10-2.配合大專校院弱勢學生助學計畫之其他助學措施」、【教育部技職司技專校院校務資料庫】之「表7-5 助學措施統計表」提供，並以每年10月提供前一學年度資料。" ),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root, "備註：","本表之各項金額數據以新臺幣「元」為統計單位。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}