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
    public class SirdUniversityResearchBonusesAndTeacherSalariesDefinitionCollection : DefinitionCollection
    {
        public SirdUniversityResearchBonusesAndTeacherSalariesDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityResearchBonusesAndTeacherSalaries.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityResearchBonusesAndTeacherSalaries.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityResearchBonusesAndTeacherSalaries.json")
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
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeByPrivateDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"調整學術研究加給情形-是否調整：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.	係指學校【是；否】有調整編制內專任教師學術研究加給。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"2.	統計期間為每年2月1日至7月31日止。"),

                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"調整學術研究加給情形-支給數額調整情形：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"1. 係指學校「調整」編制內專任教師之學術研究加給數額之情形，其調整情形為【調高；調低】（按：有1人調低，本欄即呈現為調低）。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"2.	如學術研究加給無調整，本欄以「-」呈現。"),

                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"調整學術研究加給情形-經教師協議同意調整：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1.	全部同意：全部教師皆已同意且納入聘約。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"2.	部分同意：僅有部分教師已同意且納入聘約。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"3.	全部不同意：全部教師皆不同意。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"4.	如學術研究加給無調整，本欄以「-」呈現。"),

                new OpenDataDefinition().BuildRootNode(17,DefinitionNodeType.Root,"是否積欠專任教師薪資情形：","")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"1.	「薪資」係指本(年功)薪及學術研究加給，不包含其他加給及獎金。")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"2.	係指學校【是；否】有積欠專任教師薪資情形(包括薪資未全額支付)。")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"3.	統計期間為每年2月1日至10月15日止。"),

                new OpenDataDefinition().BuildRootNode(12, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「教6. 私立大專校院編制內專任教師待遇標準」、「教9. 私立大專校院專任教師積欠薪資情形調查」、【教育部技職司技專校院校務資料庫】之「表1-20私立大專校院編制內專任教師待遇標準」、「表1-23專任教師積欠薪資情形調查表」產出，並由【教育部人事處】彙整提供，以每年10月15日為統計基準日。" ),
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}