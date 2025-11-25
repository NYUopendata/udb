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
    public class StatUniversityTeacherStudentRatioDefinitionCollection : DefinitionCollection
    {
        public StatUniversityTeacherStudentRatioDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "StatUniversityTeacherStudentRatio.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "StatUniversityTeacherStudentRatio.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "StatUniversityTeacherStudentRatio.json")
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
                new OpenDataDefinition() { Seq = 1, NodeType = DefinitionNodeType.Root, Title = "學年度：", Content=OpenDataShardDefinition.AcademicYearDescription  },
                new OpenDataDefinition() { Seq = 2,NodeType = DefinitionNodeType.Root,Title = "設立別：",  Content=OpenDataShardDefinition.BuildTypeDescription },
                new OpenDataDefinition() { Seq = 3, NodeType = DefinitionNodeType.Root,Title = "學校類別：", Content=OpenDataShardDefinition.UniversityTypeDescription},
                new OpenDataDefinition() { Seq = 4, NodeType = DefinitionNodeType.Root,Title = "學校名稱：", Content=OpenDataShardDefinition.UniversityNameDescription },
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"日間學制學生數 ：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.	學生數：係指資料包含資料標準日(10月15日)在學且有正式學籍之本國籍學生、僑生、外國籍學生與陸生在內；休退學、選讀生、學分班、交換生(非學位生)、保留入學資格或無學籍學生則不列入計算。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"2.	日間學制係指【二專(日間)、五專(含七)、學士班(日間)、碩士班(日間)、博士班】；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程，五專(含七)包含五專及七年一貫制。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"3.	本表「五專(含七)」包括五專及七年一貫制，其中「七年一貫」係指：")
                .AddSelectedSubDefinition("日間學制學生數 ：-9",10,DefinitionNodeType.Sub,"(1)	藝術大學藝術類科「七年一貫」學制之前3年(後四年歸屬為「大學四年制」)。")
                .AddSelectedSubDefinition("日間學制學生數 ：-9",11,DefinitionNodeType.Sub,"(2)	技專校院「七年一貫」學制之前5年(後二年歸屬為「二技」)。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"日間專任教師(含助教)： ","")
                 .AddSubDefinition(13,DefinitionNodeType.Sub,"1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「專科以上學校進用編制外專任教學人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師人數，包括任教中、帶職帶薪、留職停薪及借調到政府單位、學校聘任之境內、外之專任教師，但不包括借調至他校或民間之專任教師。")
                   .AddSubDefinition(14,DefinitionNodeType.Sub,"2.	日間學制專任教師數係指授課於日間學制【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】之專任教師人數；不包括僅授課於進修學制(含在職)【二專(進修)、學士班(進修)、碩士班(在職)、附設進院、附設進專】之專任教師。"),      
                 new OpenDataDefinition().BuildRootNode(15,DefinitionNodeType.Root,"日間生師比 ：","")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"1.	日間生師比＝【日間學制學生數】/【日間學制專任教師數】。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"2.	「福智學校財團法人福智佛教學院」經本部核定立案並於113學年度辦理春季班招生（第2學期/114年2月入學)，故本表無該校113學年度日間學制生師比資訊。"),
                new OpenDataDefinition() { Seq = 18, NodeType = DefinitionNodeType.Root,Title = "備註 ：", Content="本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。"},
                new OpenDataDefinition() { Seq = 19, NodeType = DefinitionNodeType.Root,Title = "資料來源 ：", Content="資料由【教育部高教司大學校院校務資料庫】之「教1.專兼任教師」、「學1.正式學籍在學學生人數」及【教育部技職司技專校院校務資料庫】之「表1-1 教師基本資料表」、「表4-2 各年級實際在學學生人數」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。" },
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}