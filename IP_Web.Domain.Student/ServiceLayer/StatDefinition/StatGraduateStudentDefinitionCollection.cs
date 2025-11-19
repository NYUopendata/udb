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
    public class StatGraduateStudentDefinitionCollection : DefinitionCollection
    {
        public StatGraduateStudentDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "StatGraduateStudent.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "StatGraduateStudent.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "StatGraduateStudent.json")
            };

            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath))
                {
                    return fullPath;
                }
            }

            return possiblePaths[0];
        }

        private void LoadDefaultDefinitions()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程】之名稱。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"學制班別：","係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"畢業生數：","")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"1.	係指前一學年度之畢業學生【男、女】總人數，亦即畢業於學校之正式學籍本國學生(含原住民)、外國學生、大陸地區來臺就讀學生、僑生、港澳生等畢業生人數。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2.	本表105學年度畢業生數不包括「附設進修專校及附設進修學院」人數，惟自106學年度起將增列「附設進修專校及附設進修學院」等二類學制班別之畢業生人數(不包括國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院)。"),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root,"畢業生取得輔系資格人數(107.12公布)：","係指畢業生依據學校修讀輔系辦法等相關教務章則規定，完成修讀輔系資格條件，並於學位證書加註輔系名稱(資格)之男、女生人數。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root,"畢業生取得雙主修資格人數(107.12公布)：","係指畢業生依據學校修讀雙主修辦法等相關教務章則規定，完成修讀雙主修資格條件，並於學位證書加註雙主修名稱(資格)之男、女生人數。"),

                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"備註 ：","自111學年起公布前一學年度(110學年)停辦學校之本表資訊，請逕行下載檔案(如.xlsx/.ods/.csv檔)查詢；本表學校名稱之查詢清單，僅呈現存續學校名稱。"),

                new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學20-1.畢業總學生人數」、【教育部技職司技專校院校務資料庫】之「表4-1 畢業授予學位名稱及人數資料表」、「表4-1-4 畢業學生取得輔系/雙主修資格資料統計表」產出，並由【教育部統計處】彙整提供，並以每年10月統計前一學年度畢業生資訊。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}