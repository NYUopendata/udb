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
    public class SirdUniversityPaymentOfAcademicDefinitionCollection : DefinitionCollection
    {
        public SirdUniversityPaymentOfAcademicDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityPaymentOfAcademic.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityPaymentOfAcademic.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityPaymentOfAcademic.json")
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
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeByPrivateDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"調整學術研究加給情形-是否調整：","係指學校前一學期內【是(包括配合軍公教員工待遇調整者)；否】有調整編制內專任教師學術研究加給。"),

                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"調整學術研究加給情形-支給數額調整情形：","")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"1.	係指學校「調整」編制內專任教師之學術研究加給數額之情形，其調整情形為【調高；調低】（按：有1人調低，本欄即呈現為調低）。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2.	如學術研究加給無調整，本欄以「-」呈現。"),

                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root,"調整學術研究加給情形-經與教師協議，並納入聘約：","")

                .AddSubDefinition(11,DefinitionNodeType.Sub,"1.  111學年度第1學期以前：")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"(1)全部同意：全部教師皆已同意且納入聘約。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"(2)部分同意：僅有部分教師已同意且納入聘約。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"(3)全部不同意：全部教師皆不同意。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"(4)如學術研究加給無調整，本欄以「-」呈現。")
                
                .AddSubDefinition(16,DefinitionNodeType.Sub,"2.	111學年度第2學期起調整為：")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"(1)全部完成：全部教師皆已完成協議且納入聘約。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"(2)部分完成：僅有部分教師完成協議且納入聘約。")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"(3)全部未完成：全部教師皆未完成協議。")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"(4)如學術研究加給無調整，本欄以「-」呈現。"),

                new OpenDataDefinition().BuildRootNode(21, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「教6. 私立大專校院編制內專任教師待遇標準」、【教育部技職司技專校院校務資料庫】之「表1-20私立大專校院編制內專任教師待遇標準」產出，並由【教育部人事處】彙整提供，以每年3月及10月為統計當學期資料。" ),
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}