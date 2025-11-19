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
    public class StatForeignGraduateStudent108DefinitionCollection : DefinitionCollection
    {
        public StatForeignGraduateStudent108DefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "StatForeignGraduateStudent108.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "StatForeignGraduateStudent108.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "StatForeignGraduateStudent108.json")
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
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"國家(地區)別(108.12新增)：","係指學生所屬之國家(地區)別之中文名稱。"),
                new OpenDataDefinition().BuildRootNode( new OpenDataDefinition{Seq=8, NodeType= DefinitionNodeType.Root, Title ="國家(地區)區域別(108.12新增)：", Content ="係指學生所屬之國家(地區)區域別，包括【東協；南亞；大陸地區；港澳；其他亞洲地區；北美洲；中南美洲；歐洲；非洲】之國家，詳細國家之區域別，請參閱/link/", AttachedName ="附件", AttachedLink=OpenDataShardDefinition.NactionListPdf }),
                //new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"國家(地區)區域別(108.12新增)：","係指學生所屬之國家(地區)區域別，包括【東協；南亞；大陸地區；港澳；其他亞洲地區；北美洲；中南美洲；歐洲；非洲】之國家，詳細國家之區域別，請參閱後附表。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"畢業境外生總人數：","係指前一學年度畢業之「外國學生」、「僑生」、「港澳生」及「大陸地區來臺學位生」【男、女】人數(不含境外專班之外國畢業生)。"),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root,"畢業外國學生：","係指前一學年度畢業之外國學生【男、女】人數(不含境外專班之外國畢業生)。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root,"畢業僑生：","係指前一學年度畢業之僑生【男、女】人數。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"畢業港澳生：","係指前一學年度畢業之港澳生【男、女】人數。"),
                new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root,"畢業大陸地區來臺學位生：","係指前一學年度畢業之大陸地區來臺學位生【男、女】人數。"),

                new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root,"備註：","自111學年起公布前一學年度(110學年)停辦學校之本表資訊，請逕行下載檔案(如.xlsx/.ods/.csv檔)查詢；本表學校名稱之查詢清單，僅呈現存續學校名稱。"),

                new OpenDataDefinition().BuildRootNode(14,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}