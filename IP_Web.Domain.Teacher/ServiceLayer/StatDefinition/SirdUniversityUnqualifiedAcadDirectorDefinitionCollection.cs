using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Configuration;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.StatDefinition
{
    public class SirdUniversityUnqualifiedAcadDirectorDefinitionCollection : DefinitionCollection
    {
        public SirdUniversityUnqualifiedAcadDirectorDefinitionCollection()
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
                Console.WriteLine("Loading JSON definition failed: {ex.Message}, using default definitions.");
                LoadDefaultDefinitions();
            }
        }

        private string GetJsonFilePath()
        {
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string[] possiblePaths = new[]
            {
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityUnqualifiedAcadDirector.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityUnqualifiedAcadDirector.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityUnqualifiedAcadDirector.json")
            };

            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath)) return fullPath;
            }
            return possiblePaths[0];
        }

        private void LoadDefaultDefinitions()
        { var currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "身分類別：","係指該名主管之身分為【學術(學院)主管、學術(系、所、學位學程)主管、學術(科)主管】等類別。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"學術主管不符合聘任資格且未改善之單位名稱：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1. 學院主管：係指學校該學院主管應具「教授(教師證書)」資格，若不符，即不符合大學法第13條規定職級聘任之單位名稱。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"2. 學系、所、學位學程主管：")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"(1)係指學校該系、所、學位學程主管應具「副教授(教師證書)」以上資格，若不符，即不符合大學法第13條規定職級聘任之單位名稱。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"(2)另藝術類、技術類科之系、所、學位學程主管應具「副教授級以上之專業技術人員資格(教師聘書)」，若不符，即不符合大學法第13條規定職級聘任之單位名稱。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"3. 學科主管：係指學校學科主管應具「助理教授(教師證書)」以上或「助理教授級以上之專業及技術教師(教師聘書)」資格，若不符，即不符合專科學校法第17條之單位名稱。"),
                new OpenDataDefinition().BuildRootNode(12 , DefinitionNodeType.Root, "備註：", "本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。"),
                new OpenDataDefinition().BuildRootNode(13, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「教1.專兼任教師」、「職2.校長、一級行政主管及學術主管」、「職2-1.學術主管之教師職級」【教育部技職司技專校院校務資料庫】之「表1-1 教師基本資料表」、「表13-9 校長、一級行政主管、學術主管及各類中心主管明細資料表」產出，並由【教育部高教司】、【教育部技職司】彙整提供，以每年10月15日為統計基準日。" ),
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}