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
    public class SirdUniversityAdjunctTeacherNotRenewingReasonsDefinitionCollection : DefinitionCollection
    {
        public SirdUniversityAdjunctTeacherNotRenewingReasonsDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityAdjunctTeacherNotRenewingReasons.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityAdjunctTeacherNotRenewingReasons.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityAdjunctTeacherNotRenewingReasons.json")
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
               new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"兼任教師類別：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.	兼任教師【具本職】者，係依「專科以上學校兼任教師聘任辦法」規定，包含下列情形")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"(1)	具軍人保險被保險人身分者。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"(2)	具公教人員保險被保險人身分者。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"(3)	具農民健康保險被保險人身分者。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"(4)	具勞工保險身分之下列全部時間工作者：")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"A.	以機關學校為投保單位：機關學校專任有給人員。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"B.	非以機關學校為投保單位：")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"a.	公、民營事業、機構之全部時間受僱者。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"b.	雇主或自營業主。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"c.	專門職業及技術人員自行執業者。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"(5)	已依相關退休(職、伍)法規，支(兼)領退休(職、伍)給與人員。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"2.	兼任教師【未具本職】係指不具前揭【具本職兼任教師】之資格者。"),
               new OpenDataDefinition().BuildRootNode(19, DefinitionNodeType.Root,"兼任教師當學期不予再聘之理由人數：","係依不予續聘理由【僅規劃單一學期開課；課程調整無開課需求；兼任教師專業與課程不符；原開設課程改由專任教師授課；原開設課程改由其他兼任教師授課；轉任校內專任教師；轉任校內其他職務；無繼續任教意願；教學滿意度不佳；因學生選課人數未達開課標準；轉任其他單位專任職務；兼任教師本職機關未同意授課；未能配合課程安排時間；兼任教師個人健康因素；兼任教師個人生涯規劃；經學校聘任程序審議後，未通過聘任；死亡；其他因素】呈現其人數。" ),
               new OpenDataDefinition().BuildRootNode(26, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「教5. 兼任教師不予再聘理由」、【教育部技職司技專校院校務資料庫】之「表1-19 技專校院兼任教師不予再聘之理由統計表」產出，並由【教育部人事處】、【教育部高教司】、【教育部技職司】彙整提供，以每年3月及10月統計當學期資料。" ),
                          };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}