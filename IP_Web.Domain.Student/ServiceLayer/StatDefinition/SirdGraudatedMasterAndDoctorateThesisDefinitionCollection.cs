using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class SirdGraudatedMasterAndDoctorateThesisDefinitionCollection : DefinitionCollection
    {
        public SirdGraudatedMasterAndDoctorateThesisDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "SirdGraudatedMasterAndDoctorateThesis.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "SirdGraudatedMasterAndDoctorateThesis.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "SirdGraudatedMasterAndDoctorateThesis.json")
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
            var currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明"," "),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription ),
                new OpenDataDefinition().BuildRootNode(20,DefinitionNodeType.Sub,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(30,DefinitionNodeType.Sub,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(40,DefinitionNodeType.Sub,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(50,DefinitionNodeType.Sub,"學院名稱：",OpenDataShardDefinition.CollegeDescription),
                new OpenDataDefinition().BuildRootNode(60,DefinitionNodeType.Sub,"系所名稱：",OpenDataShardDefinition.DepartmentNameDescription),
                new OpenDataDefinition().BuildRootNode(70,DefinitionNodeType.Sub,"學制班別：","係指【碩士班(日間)、碩士在職專班、博士班】等學制班別。"),
                new OpenDataDefinition().BuildRootNode(80,DefinitionNodeType.Sub,"學籍分組：","係指教育部核定各校依增設、調整系所班組審核作業規定並報部核定之學籍分組名稱。"),

                new OpenDataDefinition().BuildRootNode(90, DefinitionNodeType.Root, "畢業總人數：", "係指前一學年度之【碩士班(日間)、碩士在職專班、博士班】畢業學生總人數。"),
                new OpenDataDefinition().BuildRootNode(100, DefinitionNodeType.Root, "畢業生修讀學術倫理教育課程人數：", "係指學校前一學年度「碩士、博士」畢業生，於畢業前已完成修讀學術倫理教育課程之人數。"),
                new OpenDataDefinition().BuildRootNode(110 , DefinitionNodeType.Root, "學位論文不公開件數：", "")
                    .AddSubDefinition(111,DefinitionNodeType.Sub,"1.	依「學位授予法」第16條規定，國家圖書館保存之博士、碩士論文、書面報告、技術報告或專業實務報告，應提供公眾於館內閱覽紙本，或透過獨立設備讀取電子資料檔，但涉及機密、專利事項或依法不得提供，並經學校認定者，得不予提供或於一定期間內不為提供。")
                    .AddSubDefinition(112,DefinitionNodeType.Sub,"2.	係指前一學年度碩士、博士學位論文經學校認定為涉及「機密、專利事項或依法不得提供」等資訊，故申請不對外公開之學位論文件數。"),
                new OpenDataDefinition().BuildRootNode(120, DefinitionNodeType.Root, "學位論文考試委員人次：", "")
                    .AddSubDefinition(121,DefinitionNodeType.Sub,"係指依「學位授予法」第8條及第10條規定，碩士學位或博士學位考試委員由校長遴聘，其考試委員資格【符合各學位考試委員職級之教師或院士；有博士學位且學術有成就；屬稀少或特殊性考試委員】，簡述如下：")
                    .AddSubDefinition(122,DefinitionNodeType.Sub,"1.	碩士學位考試委員應對碩士學位學生之研究領域有專門研究，並應具備(1)現任或曾任教授、副教授、助理教授；(2)中央研究院院士、現任或曾任中央研究院研究員、副研究員、助研究員；(3)獲有博士學位，且在學術上著有成就；(4)研究領域屬於稀少性、特殊性學科或屬專業實務，且在學術或專業上著有成就。」等資格者。")
                    .AddSubDefinition(123,DefinitionNodeType.Sub,"2.	博士學位考試委員應對博士學位候選人之研究領域有專門研究，並具備(1)現任或曾任教授、副教授；(2)中央研究院院士、現任或曾任中央研究院研究員、副研究員；(3)獲有博士學位，且在學術上著有成就；(4)研究領域屬於稀少性或特殊性學科，且在學術或專業上著有成就。」等資格者。")
                    .AddSubDefinition(124,DefinitionNodeType.Sub,"3.	另碩士學位、博士學位考試委員，若屬於「(3)獲有博士學位，且在學術上著有成就；(4)研究領域屬於稀少性或特殊性學科，且在學術或專業上著有成就。」者，其遴聘資格認定基準，由辦理學位授予之各系、所、院務會議或學位學程事務會議定之。"),
                new OpenDataDefinition().BuildRootNode(125 , DefinitionNodeType.Root, "備註：", "本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。"),
                new OpenDataDefinition().BuildRootNode(130 , DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「學20-3.畢業碩、博士學位論文資料」、【教育部技職司技專校院校務資料庫】之「表4-1-6畢業碩、博士學位論文資料統計表」提供，並以每年10月統計前一學年度畢業生資訊。")
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}