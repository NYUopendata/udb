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
    public class SirdPrivateUniversityBackPayDefinitionCollection : DefinitionCollection
    {
        public SirdPrivateUniversityBackPayDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "SirdPrivateUniversityBackPay.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "SirdPrivateUniversityBackPay.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "SirdPrivateUniversityBackPay.json")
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

                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"是否積欠專任教師薪資情形：","")
                .AddSubDefinition(6,DefinitionNodeType.Sub,"1.	「薪資」係指本(年功)薪及學術研究加給，不包含其他加給及獎金。")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"2.	係指學校【是；否】有積欠專任教師薪資情形(包括薪資未全額支付)。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"3.	統計期間為每年2月1日至10月15日止。"),
  
                new OpenDataDefinition().BuildRootNode(9, DefinitionNodeType.Root,"開始積欠薪資時間 ：","係指學校開始積欠薪資時間，如無積欠專任教師薪資情形，本欄以「-」呈現。" ),
                new OpenDataDefinition().BuildRootNode(10, DefinitionNodeType.Root,"最後積欠薪資時間 ：","係指學校最後積欠薪資時間，如無積欠專任教師薪資情形，本欄以「-」呈現。。" ),
                new OpenDataDefinition().BuildRootNode(11, DefinitionNodeType.Root,"完成改善時間 ：","係指學校完成改善時間，如無積欠專任教師薪資情形，本欄以「-」呈現。" ),
                new OpenDataDefinition().BuildRootNode(12, DefinitionNodeType.Root,"欠薪理由 ：","係指學校欠薪理由，如無積欠專任教師薪資情形，本欄以「-」呈現。。" ),
                new OpenDataDefinition().BuildRootNode(13, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「教9. 私立大專校院專任教師積欠薪資情形調查」、【教育部技職司技專校院校務資料庫】之「表1-23專任教師積欠薪資情形調查表」產出，並由【教育部人事處】彙整提供，以每年10月15日為統計基準日。"),
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}