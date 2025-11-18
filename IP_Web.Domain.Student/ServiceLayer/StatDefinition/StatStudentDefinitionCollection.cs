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
    public class StatStudentDefinitionCollection : DefinitionCollection
    {
        public StatStudentDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "StatStudent.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "StatStudent.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "StatStudent.json")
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Sub,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程】之名稱。"),
                new OpenDataDefinition()
                .BuildRootNode(6, DefinitionNodeType.Root, "學制班別：", "")
                .AddSubDefinition(7, DefinitionNodeType.Sub, "1.	係指【二專(日間)、二專(進修)、五專(含七)、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。")
                .AddSubDefinition(8, DefinitionNodeType.Sub, "2.	本表「五專(含七)」包括五專及七年一貫制，其中「七年一貫」係指：")
                .AddSelectedSubDefinition("學制班別：-8", 9, DefinitionNodeType.Sub, "(1)	藝術大學藝術類科「七年一貫」學制之前3年(後四年歸屬為「大學四年制」)。")
                .AddSelectedSubDefinition("學制班別：-8", 10, DefinitionNodeType.Sub, "(2)	技專校院「七年一貫」學制之前5年(後二年歸屬為「二技」)。"),
                new OpenDataDefinition()
                .BuildRootNode(11, DefinitionNodeType.Root, "在學學生數：", "")
                .AddSubDefinition(12, DefinitionNodeType.Sub, "1.	係指學校當學年度(10月15日)具備正式學籍之在學學生【男、女】總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。")
                .AddSubDefinition( new OpenDataDefinition{Seq = 13, NodeType = DefinitionNodeType.Sub, Content = "2.	本表106學年度在學學生數不包括「附設進修專校及附設進修學院」人數，自107學年度起將增列「附設進修專校及附設進修學院」等二類學制班別之在學學生人數(不包括國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院)。若須查詢請下載 https://stats.moe.gov.tw/files/ebook/higher/106/106_highera-temp.ods 參考。" })
                .AddSubDefinition(14, DefinitionNodeType.Sub, "3.	108/11/8「專科學校夜間部設立辦法」修正為「專科學校進修部設立變更停辦辦法」，依規定本部核定所設之專科進修學校及夜間部轉型為進修部，故自109學年度起無「附設進專」學制資料。")
                .AddSubDefinition(15, DefinitionNodeType.Sub, "4.	本表自113學年度起國際專修部之學位先修生計列學生數。")
                ,
                new OpenDataDefinition()
                   .BuildRootNode(16, DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「學1.正式學籍在學學生人數」、【教育部技職司技專校院校務資料庫】之「表4-2 各年級實際在學學生人數」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。")
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}