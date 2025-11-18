using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    /// <summary>
    /// 使用 JSON 檔案載入定義的範例類別
    /// </summary>
    public class SirdCollegeGrandPeopleJsonDefinitionCollection : DefinitionCollection
    {
        public SirdCollegeGrandPeopleJsonDefinitionCollection()
        {
            // 方式 1: 從專案內的 JSON 檔案載入
            LoadDefinitionsFromJsonFile();

            // 方式 2: 如果需要測試版本，可以載入另一個 JSON 檔案
            // LoadDefinitionsFromJsonFile("Test");
        }

        /// <summary>
        /// 從 JSON 檔案載入定義
        /// </summary>
        /// <param name="version">版本名稱，預設為 "Current"</param>
        private void LoadDefinitionsFromJsonFile(string version = "Current")
        {
            try
            {
                // 取得當前專案的基底路徑
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                
                // JSON 檔案路徑（可依需求調整）
                string jsonFileName = version == "Test" 
                    ? "SirdCollegeGrandPeople-Test-Definitions.json" 
                    : "SirdCollegeGrandPeople-Definitions.json";
                
                string jsonFilePath = Path.Combine(baseDirectory, "Definitions", jsonFileName);

                // 如果檔案不存在，使用備用方式載入
                if (!File.Exists(jsonFilePath))
                {
                    // 嘗試從相對路徑載入
                    jsonFilePath = Path.Combine("..", "..", "Definitions", jsonFileName);
                }

                if (File.Exists(jsonFilePath))
                {
                    LoadFromJson(jsonFilePath, version);
                }
                else
                {
                    // 如果找不到 JSON 檔案，使用預設的硬編碼定義
                    LoadDefaultDefinitions(version);
                }
            }
            catch (Exception ex)
            {
                // 載入失敗時，使用預設定義
                Console.WriteLine($"載入 JSON 定義失敗: {ex.Message}，使用預設定義。");
                LoadDefaultDefinitions(version);
            }
        }

        /// <summary>
        /// 載入預設的硬編碼定義（作為備用方案）
        /// </summary>
        private void LoadDefaultDefinitions(string version = "Current")
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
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
                new OpenDataDefinition().BuildRootNode(11, DefinitionNodeType.Root, "備註：", "自111學年起公布前一學年度(110學年)停辦學校之本表資訊，請逕行下載檔案(如.xlsx/.ods/.csv檔)查詢；本表學校名稱之查詢清單，僅呈現存續學校名稱。"),
                new OpenDataDefinition().BuildRootNode(12 , DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「學20-2.畢業授予學位之中英文名稱及人數」、【教育部技職司技專校院校務資料庫】之「表4-1畢業授予學位名稱及人數資料表」提供，並以每年10月統計前一學年度畢業生資訊。")
            };
            AddVersion(version, currentDefinitionList);
        }
    }

    /// <summary>
    /// 純 JSON 載入的範例類別（不使用硬編碼備用）
    /// </summary>
    public class SirdCollegeGrandPeopleJsonOnlyDefinitionCollection : DefinitionCollection
    {
        public SirdCollegeGrandPeopleJsonOnlyDefinitionCollection(string jsonFilePath)
        {
            if (string.IsNullOrWhiteSpace(jsonFilePath))
                throw new ArgumentException("JSON 檔案路徑不能為空", nameof(jsonFilePath));

            // 直接從指定的 JSON 檔案載入
            LoadFromJson(jsonFilePath, "Current");
        }

        public SirdCollegeGrandPeopleJsonOnlyDefinitionCollection(string currentJsonPath, string testJsonPath)
        {
            // 載入 Current 版本
            if (!string.IsNullOrWhiteSpace(currentJsonPath) && File.Exists(currentJsonPath))
            {
                LoadFromJson(currentJsonPath, "Current");
            }

            // 載入 Test 版本
            if (!string.IsNullOrWhiteSpace(testJsonPath) && File.Exists(testJsonPath))
            {
                LoadFromJson(testJsonPath, "Test");
            }
        }
    }
}
