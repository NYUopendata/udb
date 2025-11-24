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
    public class StatStudentDormitoryDefinitionCollection : DefinitionCollection
    {
        public StatStudentDormitoryDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "StatStudentDormitory.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務類", "StatStudentDormitory.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務類", "StatStudentDormitory.json")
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
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "縣市別：","係指宿舍位處之所屬縣市別。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "申請學校宿舍人數(A)：","係指全體學生正式向學校提出【申請學校宿舍之人數】。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "學生實際住宿情形：","")
                //.AddSubDefinition(8,DefinitionNodeType.Root,"實際住宿學生人數-自有宿舍住宿人數(B)學生租賃宿舍住宿人數(C) ：")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"1. 學生實際住宿情形：係指學校提供全體學生實際住學校之人數。包括【自有宿舍住宿人數(B)、學生租賃宿舍住宿人數(C)】等。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2.學校宿舍類別，包括【自有宿舍、租賃宿舍】等類：")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"(1) 學校自有宿舍：包括校內非BOT；校內BOT等類別，其中「校內BOT宿舍」係指依促參法規定學校委託民間興建營運之學生宿舍。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"(2) 學校租賃宿舍：係指學校向外機構承租宿舍(如學校向台糖、國泰建設、民間業主等承租建築提供給學生住宿)。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root, "學生校外租屋人數(D)(107學年度新增)：","係指學生自行於校外租賃房屋之人數。"),
                new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root,"學校提供學生實際住宿之比率(%)E：","")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"1. 本表106學年度學校提供學生實際住宿之比率(%)E：係指【學生實際住宿人數(B+C)】除以【申請學校宿舍人數(A)】。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"2. 本表107學年度起學校提供學生實際住宿之比率(%)E：係指學校【學生實際住宿人數(B+C)】除以【學生實際住宿人數(B+C)+學生校外租屋人數(D)】。"),
                new OpenDataDefinition().BuildRootNode(16, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「校5.學校學生住宿狀況」、【教育部技職司技專校院校務資料庫】之「表4-9-2 學校學生住宿狀況資料表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}