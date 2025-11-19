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
    public class StatForeignGraduateStudentDefinitionCollection : DefinitionCollection
    {
        public StatForeignGraduateStudentDefinitionCollection()
        {
            try
            {
                // 從 JSON 檔案載入定義
                string jsonFilePath = GetJsonFilePath();
                
                if (File.Exists(jsonFilePath))
                {
                    LoadFromJson(jsonFilePath, "Current");
                }
                else
                {
                    // 如果 JSON 檔案不存在，使用預設的硬編碼定義
                    LoadDefaultDefinitions();
                }
            }
            catch (Exception ex)
            {
                // 發生錯誤時使用預設定義
                Console.WriteLine($"載入 JSON 定義失敗: {ex.Message}，使用預設定義。");
                LoadDefaultDefinitions();
            }
        }

        /// <summary>
        /// 取得 JSON 檔案路徑
        /// </summary>
        private string GetJsonFilePath()
        {
            // 從 AppSettings 或環境變數取得年度，預設為 113
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
            
            // 取得當前執行目錄
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            
            // 嘗試多個可能的路徑
            string[] possiblePaths = new[]
            {
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "StatForeignGraduateStudent.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "StatForeignGraduateStudent.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "StatForeignGraduateStudent.json")
            };

            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath))
                {
                    return fullPath;
                }
            }

            // 如果都找不到，返回第一個路徑（會在後續處理中使用預設定義）
            return possiblePaths[0];
        }

        /// <summary>
        /// 載入預設的硬編碼定義（作為備用方案）
        /// </summary>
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
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"學制班別(日間)：","係指【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"境外畢業生總人數：","係指前一學年度之「外國學生」、「僑生」、「港澳地區」及「大陸地區」之畢業【男、女】學生人數(不含境外專班之外國畢業生)。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"畢業外國學生：","係指前一學年度之外國學生畢業【男、女】學生人數(不含境外專班之外國畢業生)。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"畢業僑生：","係指前一學年度之僑生畢業【男、女】學生人數。"),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root,"畢業港澳地區學生：","係指前一學年度之港澳地區畢業【男、女】學生人數。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root,"畢業大陸地區學生：","係指前一學年度之大陸地區畢業【男、女】學生人數。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部統計處】彙整提供，以每年10月15日為統計基準日，其中畢業外國學生（含雙聯學制生）、畢業僑生、畢業港澳生資料由「全國大專校院境外生資料管理資訊系統」產出；畢業大陸地區來臺學位生數由「大學校院招收大陸地區學生聯合招生委員會」產出。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}