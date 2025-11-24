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
    public class StatSchoolBuildingsAndAreaDefinitionCollection : DefinitionCollection
    {
        public StatSchoolBuildingsAndAreaDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "StatSchoolBuildingsAndArea.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務類", "StatSchoolBuildingsAndArea.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務類", "StatSchoolBuildingsAndArea.json")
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
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "縣市別：","係指宿舍位處之所屬縣市別。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "校舍總樓地板面積：","包括普通教室、特別教室、實習工場及實驗室、教師研究室、學生研究室、辦公室、會議室、禮堂、圖書館、體育館(含學生活動中心)、餐廳、學生宿舍、單身教職員宿舍、有眷教職員宿舍、其他等。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"校地面積總計：","")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"1. 係指【可使用校地、無法使用校地】面積，並以現有使用面積列計，包括租借入者，不包括租借出者。")
                .AddSelectedSubDefinition("校地面積總計：-8",9,DefinitionNodeType.Sub,"(1) 可使用校地：係指可使用校地之面積應等於校舍佔地面積(指建築物之地基)、運動場地(以露天者為限)、其他校地(花圃、空地、道路、未興建之空地，露天停車場等)之面積相加。")
                .AddSelectedSubDefinition("校地面積總計：-8",10,DefinitionNodeType.Sub,"(2) 無法使用校地：係指山坡地….等。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"2. 本表資料不包括學校附設醫院、農林畜牧作業組織(例如附設醫院、附設農場、附設林場)之場地及建築。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"3. 本統計以「平方公尺」為統計單位。"),
                new OpenDataDefinition().BuildRootNode(13, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「校2.校地校舍面積」、【教育部技職司技專校院校務資料庫】之「表8-5 校地校舍面積統計表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}