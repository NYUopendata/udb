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
    public class SirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection : DefinitionCollection
    {
        public SirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityPartTimeTeacherEmploymentSituation.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityPartTimeTeacherEmploymentSituation.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityPartTimeTeacherEmploymentSituation.json")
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
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"兼任教師聘任情形：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.	兼任教師：係指符合「教師法」、「教育人員任用條例」、「專科以上學校兼任教師聘任辦法」、「大學聘任專業技術人員擔任教學辦法」、「專科學校專業及技術教師遴聘辦法」進用之兼任教師、兼任專業技術人員或兼任專業及技術教師，且依學校程序完成聘任及具授課事實之兼任教師。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"2.	不予再聘人數(A)：係指上一學期為學校聘任之兼任教師，至本學期不予再聘者。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"3.	再聘人數(B)：係指上一學期兼任教師至本學期仍持續聘任於原聘任系所或從原聘任系所轉至另一系所者。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"4.	新聘人數(C)：係指本學期兼任教師非連續聘任者或專任教師依教師聘任辦法轉為兼任教師者。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"5.	聘任總人數(D=B+C)：係指「兼任教師再聘人數(B)」與「兼任教師新聘人數(C)」之人數加總。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"6.	具本職：指依「專科以上學校兼任教師聘任辦法」第20條規定辦理，包含下列情形之一：")


                .AddSelectedSubDefinition("兼任教師聘任情形：-12",13,DefinitionNodeType.Sub,"    (1)具軍人保險身分者。")
                .AddSelectedSubDefinition("兼任教師聘任情形：-12",13,DefinitionNodeType.Sub,"    (2)具公教人員保險身分者。")
                .AddSelectedSubDefinition("兼任教師聘任情形：-12",13,DefinitionNodeType.Sub,"    (3)具農民健康保險身分者。")
                .AddSelectedSubDefinition("兼任教師聘任情形：-12",14,DefinitionNodeType.Sub,"    (4)具勞工保險身分之下列全部時間工作者：")

                .AddSelectedSubDefinition("兼任教師聘任情形：-12",15,DefinitionNodeType.Sub,"        A.以機關學校為投保單位：機關學校專任有給人員。")
                .AddSelectedSubDefinition("兼任教師聘任情形：-12",16,DefinitionNodeType.Sub,"        B.非以機關學校為投保單位：")

                .AddSelectedSubDefinition("兼任教師聘任情形：-12",17,DefinitionNodeType.Sub,"            a.公、民營事業、機構之全部時間受雇者。")
                .AddSelectedSubDefinition("兼任教師聘任情形：-12",18,DefinitionNodeType.Sub,"            b.雇主或自營業主。")
                .AddSelectedSubDefinition("兼任教師聘任情形：-12",19,DefinitionNodeType.Sub,"            c.專門職業及技術人員自行執業者。")

                .AddSelectedSubDefinition("兼任教師聘任情形：-12",20,DefinitionNodeType.Sub,"    (5)已依相關退休(職、伍)法規，支(兼)領退休(職、伍)給與人員。")
 
                .AddSubDefinition(12,DefinitionNodeType.Sub,"7.	未具本職：指不具前揭【具本職兼任教師】之任一款資格者，即屬之。"),

                new OpenDataDefinition().BuildRootNode(12, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「教4. 兼任教師聘任情形」、【教育部技職司技專校院校務資料庫】之「報表1-1-1技專校院兼任教師聘任情形統計表」產出，並由【教育部人事處】彙整提供，以每年10月15日為統計基準日。" ),
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}