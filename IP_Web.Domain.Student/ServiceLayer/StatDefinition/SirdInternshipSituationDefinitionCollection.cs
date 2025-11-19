using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class SirdInternshipSituationDefinitionCollection : DefinitionCollection
    {
        public SirdInternshipSituationDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "SirdInternshipSituation.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "SirdInternshipSituation.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "SirdInternshipSituation.json")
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
               new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明"," "),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription ),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Sub,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Sub,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Sub,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),

                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Sub,"系所名稱：",OpenDataShardDefinition.DepartmentNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Sub,"學制班別：",OpenDataShardDefinition.EduSystemDescription),

                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Sub,"寒假實習：","係指於【寒假期間】至校外或附屬機構從事實習之學生【男、女】人次及實習總時數。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Sub,"暑期實習：","係指於【暑假期間】至校外或附屬機構從事實習之學生【男、女】人次及實習總時數。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Sub,"全學期/單一學期：","係指【全學期/單一學期】所有學分(課程)均於校外或附屬機構從事實習之學生【男、女】人次及實習總時數。"),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Sub,"學期期間實習：","係指【學期期間】有部分學分在校外或附屬機構從事實習之學生【男、女】人次及實習總時數。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Sub,"全學年實習：","係指【全學年】所有學分(課程)均於校外或附屬機構從事實習之學生【男、女】人數及實習總時數。全學年包含「當學年(當學年上、下學期)」或「分學年(跨學年之上、下學期)」兩種。"),
                new OpenDataDefinition().BuildRootNode(12 , DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「學 10. 學生實習人數及時數」、【教育部技職司技專校院校務資料庫】之「表4-7-2 學生實習資料表」產出，並由【教育部高教司】、【教育部技職司】彙整提供，以每年10月15日為統計基準日。")
            }; 
            AddVersion("Current", currentDefinitionList);
        }
    }
}