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
    public class SirdCollegeGrandPeopleDefinitionCollection : DefinitionCollection
    {
        public SirdCollegeGrandPeopleDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "SirdCollegeGrandPeople.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "SirdCollegeGrandPeople.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "SirdCollegeGrandPeople.json")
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
            var currentDefinitionList = new List<IStatDefinition>
            {
               new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明"," "),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription ),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Sub,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Sub,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Sub,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Sub,"學院名稱：",OpenDataShardDefinition.CollegeDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Sub,"系所名稱：",OpenDataShardDefinition.DepartmentNameDescription),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Sub,"學制班別：",OpenDataShardDefinition.EduSystemDescription),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Sub,"學籍分組：","係指教育部核定各校依增設、調整系所班組審核作業規定並報部核定之學籍分組名稱。"),

                new OpenDataDefinition().BuildRootNode(9, DefinitionNodeType.Root, "畢業授予學位中文名稱/英文名稱：", "係指各系、所、學位學程授予畢業學生之【授予學位】之【中文、英文名稱(含英文簡稱)】。"),
                new OpenDataDefinition().BuildRootNode(10, DefinitionNodeType.Root, "畢業總人數：", "係指前一學年度之畢業學生【男、女】總人數，亦即畢業於學校之正式學籍本國學生(含原住民)、外國學生、大陸地區來臺就讀學生、僑生、港澳生等畢業生人數，包括「附設進修專校及附設進修學院」等二類學制班別之畢業生人數，但不包括國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院。"),

                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root,"備註：","")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"1.自111學年起公布前一學年度(110學年)停辦學校之本表資訊，請逕行下載檔案(如.xlsx/.ods/.csv檔)查詢；本表學校名稱之查詢清單，僅呈現存續學校名稱。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"2.本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。"),

                new OpenDataDefinition().BuildRootNode(14 , DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「學20-2.畢業授予學位之中英文名稱及人數」、【教育部技職司技專校院校務資料庫】之「表4-1畢業授予學位名稱及人數資料表」提供，並以每年10月統計前一學年度畢業生資訊。")
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}