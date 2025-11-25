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
    public class StatPartTimeTeacherDefinitionCollection : DefinitionCollection
    {
        public StatPartTimeTeacherDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類", "StatPartTimeTeacher.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類", "StatPartTimeTeacher.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類", "StatPartTimeTeacher.json")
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
                new OpenDataDefinition() { Seq = 0, NodeType = DefinitionNodeType.Root,Title = "統計說明", },
                new OpenDataDefinition() {Seq = 1, NodeType = DefinitionNodeType.Root, Title = "學年度：", Content=OpenDataShardDefinition.AcademicYearDescription  },
                new OpenDataDefinition() { Seq = 2,NodeType = DefinitionNodeType.Root,Title = "設立別：",  Content=OpenDataShardDefinition.BuildTypeDescription },
                new OpenDataDefinition() { Seq = 3, NodeType = DefinitionNodeType.Root,Title = "學校類別：", Content=OpenDataShardDefinition.UniversityTypeDescription},
                new OpenDataDefinition() { Seq = 4, NodeType = DefinitionNodeType.Root,Title = "學校名稱：", Content=OpenDataShardDefinition.UniversityNameDescription },
                new OpenDataDefinition() { Seq = 5, NodeType = DefinitionNodeType.Root,Title = "單位名稱：", Content=OpenDataShardDefinition.UnitNameDescription },
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"兼任教師數 ：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.	兼任教師：係指學校依據「教師法」、「教育人員任用條例」及下列條件之一者，且依學校程序完成聘任之【男、女】兼任教師。")
                .AddSelectedSubDefinition("兼任教師數 ：-7",8,DefinitionNodeType.Sub,"(1)  公立大專院校：依「專科以上學校兼任教師聘任辦法」、「大學聘任專業技術人員擔任教學辦法」或「專科學校專業及技術教師遴聘辦法」進用之兼任教師、兼任專業技術人員或兼任專業及技術教師，且依學校程序完成聘任及具授課事實之兼任教師。")
                .AddSelectedSubDefinition("兼任教師數 ：-7",9,DefinitionNodeType.Sub,"(2) 私立大專院校：僅從事發給學分或授予學位之課程教學，且為「專科以上學校兼任教師聘任辦法」、「大學聘任專業技術人員擔任教學辦法」或「專科學校專業及技術教師遴聘辦法」所稱之兼任教師、兼任專業技術人員或兼任專業及技術教師。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2.	各職級兼任教師數：係指學校依相關規定「聘任」之兼任【教授、副教授、助理教授、講師、其他教師】等職級之【男、女】教師人數，包括學校聘任之境內、外兼任教師數。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"3.  其他教師：係指學校軍訓教官、護理教師、運動教練、86年3月21日前之助教、護理臨床指導教師及其他不具有教授、副教授、助理教授、講師等名義之教師。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"4.	本表資料不包括僅授課於「附設進修學院及附設進修專校」之兼任教師。"),
                new OpenDataDefinition() { Seq = 13, NodeType = DefinitionNodeType.Root,Title = "兼任助理教授以上人數：", Content="係指學校依相關規定聘任之兼任【教授、副教授、助理教授】之教師人數加總。"},
                new OpenDataDefinition() { Seq = 14, NodeType = DefinitionNodeType.Root,Title = "兼任講師以上人數 ：", Content="係指學校依相關規定聘任之兼任【教授、副教授、助理教授、講師】之教師人數加總。"},
                new OpenDataDefinition() { Seq = 14, NodeType = DefinitionNodeType.Root,Title = "備註 ：", Content="本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。"},
                new OpenDataDefinition() { Seq = 15, NodeType = DefinitionNodeType.Root,Title = "資料來源 ：", Content="資料由【教育部高教司大學校院校務資料庫】之「教1.專兼任教師」、【教育部技職司技專校院校務資料庫】之「表1-1 教師基本資料表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。" },
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}