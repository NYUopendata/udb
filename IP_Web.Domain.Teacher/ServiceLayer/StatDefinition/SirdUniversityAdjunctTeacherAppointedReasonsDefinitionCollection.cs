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
    public class SirdUniversityAdjunctTeacherAppointedReasonsDefinitionCollection : DefinitionCollection
    {
        public SirdUniversityAdjunctTeacherAppointedReasonsDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityAdjunctTeacherAppointedReasons.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityAdjunctTeacherAppointedReasons.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityAdjunctTeacherAppointedReasons.json")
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
               new OpenDataDefinition().BuildRootNode(19, DefinitionNodeType.Root,"前一學期兼任教師聘任人數(A)：","係指前一學期之【具本職兼任教師、未具本職兼任教師】人數。" ),
                new OpenDataDefinition().BuildRootNode(20,DefinitionNodeType.Root,"當學期兼任教師聘任人數：","")
                .AddSubDefinition(21,DefinitionNodeType.Sub,"係指當學期之【具本職兼任教師、未具本職兼任教師】人數。")
                .AddSubDefinition(22,DefinitionNodeType.Sub,"1.	再聘(B)：係指前一學期兼任教師至當學期學校仍持續聘任於原聘任系所，或從原聘任系所轉至另一系所者。")
                .AddSubDefinition(23,DefinitionNodeType.Sub,"2.	新聘(C)：係指當學期兼任教師非連續聘任者，或專任教師依教師聘任辦法轉為兼任教師者。")
                .AddSubDefinition(24,DefinitionNodeType.Sub,"3.	小計(D=B+C)：係指學校當學期【再聘；新聘】兼任教師之小計。")
                 .AddSubDefinition(24,DefinitionNodeType.Sub,"4.	不予再聘(E=A-B)：係指前一學期為學校聘任之兼任教師，至當學期不予再聘者。"),
                new OpenDataDefinition().BuildRootNode(26, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「教4.兼任教師聘任情形」、【教育部技職司技專校院校務資料庫】之「表 1-1-1.技專校院兼任教師聘任情形統計表」產出，並由【教育部人事處】、【教育部高教司】、【教育部技職司】彙整提供，並以每年10月15日為統計基準日。" ),
                
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}