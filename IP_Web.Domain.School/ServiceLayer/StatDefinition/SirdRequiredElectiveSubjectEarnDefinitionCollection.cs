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
    public class SirdRequiredElectiveSubjectEarnDefinitionCollection : DefinitionCollection
    {
        public SirdRequiredElectiveSubjectEarnDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "SirdRequiredElectiveSubjectEarn.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務類", "SirdRequiredElectiveSubjectEarn.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務類", "SirdRequiredElectiveSubjectEarn.json")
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
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "系所名稱：",OpenDataShardDefinition.DepartmentNameDescription),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "學制班別(日間)：","係指本國籍日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"專業必修實際開設學分數：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1. 專業必修實際開設學分數：係指前一學期該學制實際開設之專業必修總學分數。若為暑期開課之學分，則以「實際授課(開課)學年度」列計。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2. 學期必修學分實際開設數中，若屬於合開之課程，將以「實際開設課程」之學制認列，如無法區分實際開設之學制，則規為「高年級」學分數。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"3. 若為學院共同必修之開課學分數或重補修課程，皆不列計入。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root, "專業選修實際開設學分數：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1. 專業選修實際開設學分數：係指前一學期該學制實際開設之專業選修總學分數。若為暑期開課之學分，則以「實際授課(開課)學年度」列計。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"2. 學期選修學分實際開設數中，若屬於合開之課程，將以「實際開設課程」之學制認列，如無法區分實際開設之學制，則規為「高年級」學分數。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"3. 若為學院共同選修之開課學分數或重補修課程，皆不列計入。"),
                new OpenDataDefinition().BuildRootNode(16, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「校14.系所專業必、選修實際開設學分數」、【教育部技職司技專校院校務資料庫】之「表3-5 實際開課結構統計表」提供，每年3月及10月統計前一學期資料。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}