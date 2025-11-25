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
    public class SirdAssistancesForStudentDefinitionCollection : DefinitionCollection
    {
        public SirdAssistancesForStudentDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "SirdAssistancesForStudent.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務類", "SirdAssistancesForStudent.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務類", "SirdAssistancesForStudent.json")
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
            var currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "在學學生數：","係指學校當學年度(10月15日)具備正式學籍之在學學生【男、女】總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "獲弱勢學生助學計畫補助之受惠學生人數：","係指依據「大專校院弱勢學生助學計畫」規定申請並獲補助之受惠學生【男、女】人數。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root, "每千名學生獲弱勢學生助學計畫補助之受惠學生人數比率(‰)：","係指【獲弱勢學生助學計畫補助之受惠學生人數】占【每千名全校在學學生人數】之比率。受惠學生人數比率 = 受惠學生人數/(全校在學學生人數/1000)，計算後之數值超過1000‰者，將以1000呈現。"),
                new OpenDataDefinition().BuildRootNode(12, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「校10-1.補助弱勢學生助學金」、【教育部技職司技專校院校務資料庫】之「表7-5助學措施統計表」產出，並由【教育部統計處】、【教育部高教司】、【教育部技職司】彙整提供，以每年10月統計前一年度資料為主。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}