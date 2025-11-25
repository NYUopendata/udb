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
    public class StatUniversityPartTimeTeacherHourlyFeeDefinitionCollection : DefinitionCollection
    {
        public StatUniversityPartTimeTeacherHourlyFeeDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "StatUniversityPartTimeTeacherHourlyFee.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "StatUniversityPartTimeTeacherHourlyFee.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "StatUniversityPartTimeTeacherHourlyFee.json")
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
                new OpenDataDefinition() { Seq = 2,NodeType = DefinitionNodeType.Root,Title = "設立別：",  Content=OpenDataShardDefinition.BuildTypeByPrivateDescription },
                new OpenDataDefinition() { Seq = 3, NodeType = DefinitionNodeType.Root,Title = "學校類別：", Content=OpenDataShardDefinition.UniversityTypeDescription},
                new OpenDataDefinition() { Seq = 4, NodeType = DefinitionNodeType.Root,Title = "學校名稱：", Content=OpenDataShardDefinition.UniversityNameDescription },
                  new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"授課時間 ：","")
                .AddSubDefinition(6,DefinitionNodeType.Sub,"1.	本表統計私立大專校院兼任教師授課鐘點費支給數額規定及金額，其中「兼任教師」係指符合「教師法」、「教育人員任用條例」及「專科以上學校兼任教師聘任辦法」、「大學聘任專業技術人員擔任教學辦法」或「專科學校專業及技術教師遴選辦法」所稱之兼任教師(一般教師、專業技術人員、專業技術教師)，且依學校程序完成聘任及具授課事實及從事發給學分或授予學位之課程教學之兼任教師。  ")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"2.	係指學校兼任教師授課時間為【日間、夜間】，其中「夜間」授課時間為下午6時以後。"),

                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"鐘點費支給數額適用日期及金額 ：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1.	現行支給數額規定開始適用之日期：係指學校現行兼任教師鐘點費支給數額規定「最近一次修正適用之日期」。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2.	鐘點費支給數額：係指私立大專校院兼任教師之各職級【教授、副教授、助理教授、講師(聘書職級)】之【鐘點費支給數額(元)】。"),
                new OpenDataDefinition() { Seq = 11, NodeType = DefinitionNodeType.Root,Title = "資料來源：", Content="資料由資料由【教育部高教司大學校院校務資料庫】之「教7. 私立大專校院兼任教師鐘點費」、【教育部技職司技專校院校務資料庫】之「表1-21私立大專校院兼任教師鐘點費」產出，並由【教育部高教司】、【教育部技職司】彙整提供，以每年10月15日為統計基準日。"},
                  new OpenDataDefinition() { Seq = 11, NodeType = DefinitionNodeType.Root,Title = "備註：", Content="本表之各項金額數據以新臺幣「元」為統計單位。"},
               };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}