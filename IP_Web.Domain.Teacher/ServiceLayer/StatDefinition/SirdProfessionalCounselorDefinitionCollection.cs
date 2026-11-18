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
    public class SirdProfessionalCounselorDefinitionCollection : DefinitionCollection
    {
        public SirdProfessionalCounselorDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath();
                if (File.Exists(jsonFilePath))
                {
                    LoadFromJson(jsonFilePath);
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
            string academicYear = ConfigurationManager.AppSettings["CurrentAcademicYear"] ?? "113";
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string[] possiblePaths = new[]
            {
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "SirdProfessionalCounselor.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "SirdProfessionalCounselor.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "SirdProfessionalCounselor.json")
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：","係指【學年度】為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"專業輔導人員數：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"專業輔導人員應由學校依法進用具有臨床心理師、諮商心理師或社會工作師證書者擔任，負責介入性及處遇性輔導，並協助推動發展性輔導。")
                .AddSelectedSubDefinition("專業輔導人員數：-7",8,DefinitionNodeType.Sub,"(1) 僅限實際任職於學校輔導諮商等專責單位，並從事學生輔導工作之專業輔導人員，始得列計為專任專業輔導人員。")
                .AddSelectedSubDefinition("專業輔導人員數：-7",9,DefinitionNodeType.Sub,"(2) 學校應置專任專業輔導人員人數達3人以上者，其應置總人數之三分之一以下，得以兼任專業輔導人員累計執行介入性或處遇性輔導服務時數折抵。")
                .AddSelectedSubDefinition("專業輔導人員數：-7",10,DefinitionNodeType.Sub,"(3) 兼任專業輔導人員累計服務時數每達576小時，得折抵1名專任專業輔導人員；未滿576小時者不予列計，折抵人數採整數計算，不足1人者不得進位。"),
                new OpenDataDefinition().BuildRootNode(12, DefinitionNodeType.Root,"備註：","本表資訊自115學年度起首次公布。"),
                new OpenDataDefinition().BuildRootNode(18, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「職3-1. 專業輔導人員」、【教育部技職司技專校院校務資料庫】之「表7-2-1專業輔導人員資料表」提供，以每年10月15日為統計基準日。" ),
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}