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
    public class StatLibaryBookInforMationFundingDefinitionCollection : DefinitionCollection
    {
        public StatLibaryBookInforMationFundingDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "StatLibaryBookInforMationFunding.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務類", "StatLibaryBookInforMationFunding.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務類", "StatLibaryBookInforMationFunding.json")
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
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"購買圖書經費：","")
                .AddSubDefinition(6,DefinitionNodeType.Sub,"1.	購買圖書經費：包括全校購買圖書、非書資料、期刊...等館藏或購置電子資料庫之費用，並含分配給各系所之購買圖書資料費；其中國立大學經費以「前一年度」決算數計，私立大學校院以「前一學年度」決算數計，故本表以歷史資料呈現。")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"2. 若學校教師因獲得某專案研究計畫經費，該經費所購置之圖書屬於計畫使用，非屬學校圖書財產且未列入學校圖書編目，故不可列計該圖書經費。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "學生數：","係指資料包含資料標準日(10月15日)在學且有學籍之本國籍學生、僑生、外國籍學生與陸生在內；休退學、選讀生、學分班、交換生(非學位生)、保留入學資格或無學籍學生則不列入計算。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root, "近3學年度購買圖書經費之平均：","係指學校【近3學年度購買圖書經費之平均】。"),
                new OpenDataDefinition().BuildRootNode(10, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「校8.購買圖書館藏資料費及捐贈圖書冊數」、【教育部技職司技專校院校務資料庫】之「表5-1 學校各類圖書資料分布資料表」產出，並由【教育部統計處】彙整提供，公立學校決算經費換算為「學年度」計。" ),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root, "備註：","本表之各項金額數據以新臺幣「元」為統計單位。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}