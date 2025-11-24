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
    public class StatLibaryDefinitionCollection : DefinitionCollection
    {
        public StatLibaryDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "StatLibary.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務類", "StatLibary.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務類", "StatLibary.json")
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

                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"紙本圖書收藏冊數(冊)：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1. 紙本圖書收藏冊數：係指圖書收藏冊數區分為【中文紙本圖書；外文紙本圖書】，並分別列計，惟不包括未編目管理之圖書。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2. 地圖書籍、期刊合訂本，若已視為紙本圖書編目者，則可認列為紙本圖書，但隨書籍附贈之光碟片屬於紙本圖書之一部分，不另分計。"),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "期刊合訂本(未以紙本圖書編目) (冊)：","期刊合訂本：係指學校未以紙本圖書編目(未列入紙本圖書)之期刊合訂本的冊數(期刊合訂本)。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"電子資料可使用量 ：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"1. 係指學校【線上資料庫、光碟及其他類型資料庫、電子期刊、電子書】等電子資料之可使用量，包含學校自購、自行建置及可免費使用之種類數量。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2. 電子期刊係指電子資源中純為電子期刊者，若線上及光碟資料庫中，亦包括部分電子期刊者，亦可再計列。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"3. 電子書係指類似紙本書籍形式之數位化文獻，其文本可以搜尋，包括電子化學位論文。"),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "視聽資料(件)：","係指學校非書之視聽資料，包括幻燈片、鐳射唱片、錄影帶、錄音帶、影碟等。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root, "現期書報(種)：","係指學校現期書報之【報紙；期刊】等；【報紙、期刊】以「紙本」列計，不包括「電子報、電子期刊」。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root, "圖書館服務(人次)：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"1. 係指學校【圖書閱覽座位數；借書(含視聽資料及其他館藏)人次；圖書(含視聽資料及其他館藏)借閱冊數；線上及光碟資料庫(含電子書及電子期刊)檢索人次】等類別。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"(1) 圖書閱覽座位數：係指學校圖書館可供使用之閱覽座位數。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"(2) 借閱人次：每年10月蒐集「前一學年度」圖書外借及館內借閱有辦理登記紀錄之人次(含紙本圖書及非書資料)。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"(3) 借閱冊次：每年10月蒐集「前一學年度」圖書外借及館內借閱有辦理登記紀錄之冊次(含紙本圖書及非書資料)。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"(4) 線上及光碟資料庫檢索人次：每年10月蒐集「前一學年度」檢索線上資料庫及光碟資料庫(含電子書及電子期刊)人次。"),
                new OpenDataDefinition().BuildRootNode(12, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「校6.學校圖書收藏冊數、非書資料及現期書報」、「校7.圖書館服務及館際合作情形」、【教育部技職司技專校院校務資料庫】之「表5-1 學校各類圖書資料分布資料表」產出，並由【教育部統計處】提供，動態資料以上學年度資料為基準，靜態資料以每年10月15日之資料為統計基準日。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}