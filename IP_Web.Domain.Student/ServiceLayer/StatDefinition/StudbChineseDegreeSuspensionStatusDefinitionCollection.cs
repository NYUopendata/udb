using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Configuration;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class StudbChineseDegreeSuspensionStatusDefinitionCollection : DefinitionCollection
    {
        public StudbChineseDegreeSuspensionStatusDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "StudbChineseDegreeSuspensionStatus.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "StudbChineseDegreeSuspensionStatus.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "StudbChineseDegreeSuspensionStatus.json")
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription ),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Sub,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Sub,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Sub,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Sub,"學制班別(日間)：","係指日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Sub,"該學年度至學期底總休學人數：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1.	至學期底總休學人數：係指至學期底仍為「休學」之學生人數，亦即包含本學期內新增辦理休學人數及以前學期休學尚未復學之人數。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2.	本表無論全學年休學或僅休1個學期（亦即上學期或下學期休學）者，均列計入。"),
                new OpenDataDefinition().BuildRootNode(9, DefinitionNodeType.Root, "次學年度第1學期&原校在學：", "係指學校「該學年度至學期底總休學人數」(包含以前學年度休學者)為主體，勾稽該校「次學年度在學學生人數」後，其勾稽後狀態為：原校在學。"),
                new OpenDataDefinition().BuildRootNode(10, DefinitionNodeType.Root, "次學年度第1學期&他校在學：", "係指學校「該學年度至學期底總休學人數」(包含以前學年度休學者)為主體，勾稽他校「次學年度在學學生」後，其勾稽後狀態為：他校在學。"),
                new OpenDataDefinition().BuildRootNode(11, DefinitionNodeType.Root, "次學年度第1學期&未在學者：", "係指學生續休(於次學年度10月15日尚未復學或轉學者)、休學逾期被退學等，非屬原校在學、他校在學之狀況者，於次學年度第1學期之狀態列計為「未在學者」。"),
                new OpenDataDefinition().BuildRootNode(12, DefinitionNodeType.Root, "資料來源：", "資料由【大專校院學生基本資料庫】之「大專校院在學學生明細表」、「大專校院休學學生明細表」進行資訊勾稽與計算，並以每年10月15日為統計基準日。"),
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}