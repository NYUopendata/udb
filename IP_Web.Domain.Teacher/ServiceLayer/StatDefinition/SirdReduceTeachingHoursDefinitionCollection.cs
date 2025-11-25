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
    public class SirdReduceTeachingHoursDefinitionCollection : DefinitionCollection
    {
        public SirdReduceTeachingHoursDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "SirdReduceTeachingHours.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "SirdReduceTeachingHours.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "SirdReduceTeachingHours.json")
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
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程】之名稱。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "教師聘書職級：","係指依學校「聘任」之【教授、副教授、助理教授、講師】等職級呈現。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"實際授課時數低於規定職級基本授課之時數：","係指編制內專任教師實際授課時數低於規定職級基本授課之時數，其原因依據【兼任行政職或執行專案計畫；論文指導教授；教學、研究、服務績效卓著者；新進或擔任客、講座；課程安排因素；申請休假、進修或研究等；借調或合聘教師；其他】等類別呈現。"),
                new OpenDataDefinition().BuildRootNode(9 , DefinitionNodeType.Root, "備註：", "本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。"),
                new OpenDataDefinition().BuildRootNode(10, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「教12.專任教師實際授課時數低於規定職級之基本授課時數資料」、【教育部技職司技專校院校務資料庫】之「表3-5-3 專任教師減授時數調查表」產出，並由【教育部高教司】、【教育部技職司】彙整提供，以每年3月及10月統計當學期資料。" ),
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}