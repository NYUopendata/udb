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
    public class SirdGraduateEarnDefinitionCollection : DefinitionCollection
    {
        public SirdGraduateEarnDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "SirdGraduateEarn.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務類", "SirdGraduateEarn.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務類", "SirdGraduateEarn.json")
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "系所名稱：",OpenDataShardDefinition.DepartmentNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "學制班別(日間)：","係指本國籍日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "畢業專業學分數：","係指系所規劃新生於入學時，應修習畢業之【專業必修；專業選修】學分數，惟不包括「畢業通識/共同學分數」及「實習學分」及「畢業實習學分數」等。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"畢業通識/共同學分數：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1. 係指系所規劃新生於入學時，應修【畢業通識/共同(包括軍訓、體育、勞作教育等)】之必、選修學分數。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2. 若學校系所未將「通識/共同學分數」之選修科目列為畢業條件者，則以0列計。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root, "畢業實習學分數：","係指系所規劃新生於入學時，應修【畢業實習學分數】，包括校內、校外之必修學分。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root, "畢業其他畢業學分數：","係指包括「自由選修」等其他無法歸類之畢業學分數。"),
                new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root, "畢業總學分數：","係指系所規劃新生於入學時之畢業總學分數。"),
                new OpenDataDefinition().BuildRootNode(14,DefinitionNodeType.Root, "備註：","本表不呈現已停招之系所資訊。"),
                new OpenDataDefinition().BuildRootNode(15, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「校15.畢業學分結構」、【教育部技職司技專校院校務資料庫】之「表3-1 新生入學的畢業學分結構統計表」提供，以每年10月15日為統計基準日。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}