using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Configuration;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.StatDefinition
{
    public class StatForeignTeacherUniversityDefinitionCollection : DefinitionCollection
    {
        public StatForeignTeacherUniversityDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "StatForeignTeacherUniversity.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "StatForeignTeacherUniversity.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "StatForeignTeacherUniversity.json")
            };

            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath)) return fullPath;
            }
            return possiblePaths[0];
        }

        private void LoadDefaultDefinitions()
        { var currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition() { Seq = 0, NodeType = DefinitionNodeType.Root,Title = "統計說明", },
                new OpenDataDefinition() {Seq = 1, NodeType = DefinitionNodeType.Root, Title = "學年度：", Content=OpenDataShardDefinition.AcademicYearDescription  },
                new OpenDataDefinition() { Seq = 2,NodeType = DefinitionNodeType.Root,Title = "設立別：",  Content=OpenDataShardDefinition.BuildTypeDescription },
                new OpenDataDefinition() { Seq = 3, NodeType = DefinitionNodeType.Root,Title = "學校類別：", Content=OpenDataShardDefinition.UniversityTypeDescription},
                new OpenDataDefinition() { Seq = 4, NodeType = DefinitionNodeType.Root,Title = "學校名稱：", Content=OpenDataShardDefinition.UniversityNameDescription },
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"各職級外籍專任教師數 ：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、" +
                "「專科以上學校進用編制外專任教學人員實施原則」、「專科學校專業及技術教師遴聘辦法」、" +"「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」" +
                "、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師人數，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師，但不包括借調至他校或民間之專任教師。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"2.  外籍專任教師：係指經過正式人事提聘程序聘用者；並具有行政院勞動部之外國人聘僱許可證；若有中華民國國籍之雙重國籍身分教師，亦需有行政院勞動部之外國人聘僱許可證者，始計入外籍教師。" +
                "若外籍教師符合就業服務法第48條規定，與中華民國境內設有戶籍之國民結婚且獲居留者，則不論有無工作證均可計入。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"3. 各職級外籍專任教師數：係指學校依相關規定「聘任」之外籍專任【教授、副教授、助理教授、講師、其他教師】等職級之【男、女】人數。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"4.  其他教師：係指學校專任軍訓教官、護理教師、運動教練、86年3月21日前之助教、護理臨床指導教師及其他不具有教授、副教授、助理教授、講師等名義之教師。另資料自106學年起包括運動教練。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"5.	本表資料不包括學校聘任來自於大陸、香港、澳門等地區之專任境外教師及僅授課於「附設進修學院及附設進修專校」之專任境外教師。"),
                new OpenDataDefinition().BuildRootNode(12 , DefinitionNodeType.Root, "備註：", "本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。"),

                new OpenDataDefinition() { Seq = 13, NodeType = DefinitionNodeType.Root,Title = "資料來源 ：", Content="資料由【教育部高教司大學校院校務資料庫】之「教1.專兼任教師」、【教育部技職司技專校院校務資料庫】之「表1-1 教師基本資料表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。" },
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}