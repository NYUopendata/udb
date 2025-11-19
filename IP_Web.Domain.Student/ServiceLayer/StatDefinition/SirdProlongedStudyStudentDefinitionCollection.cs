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
    public class SirdProlongedStudyStudentDefinitionCollection : DefinitionCollection
    {
        public SirdProlongedStudyStudentDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "SirdProlongedStudyStudent.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "SirdProlongedStudyStudent.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "SirdProlongedStudyStudent.json")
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
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程】之名稱。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"學制班別(日間)：","係指日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"性別：","係指學生性別【男、女】。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"申請延長修業年限因素之學生人數：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"1.	本表「申請延長修業年限之學生數」係指具正式學籍在學學生人數經學校依校內學則與相關教務章則規定核准得超過「一般修業期限」之延長修業年限主，將列計為延修生數。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"2.  學生申請延長修業之因素，包括：")
                .AddSelectedSubDefinition("申請延長修業年限因素之學生人數：-11",12,DefinitionNodeType.Sub,"(1) 因畢業學分未修滿因素，包括轉學生、轉系生、因休學而復學者。")
                .AddSelectedSubDefinition("申請延長修業年限因素之學生人數：-11",13,DefinitionNodeType.Sub,"(2) 因未通過畢業門檻(條件)因素：係指學生已修讀完畢業學分，但因畢業論文或畢業門檻之語文檢測或證照考試或實習或服務學習…等未完成，而申請延長修業年限。")
                .AddSelectedSubDefinition("申請延長修業年限因素之學生人數：-11",14,DefinitionNodeType.Sub,"(3) 因修讀雙主修因素：係指學生因修讀雙主修其他學系。")
                .AddSelectedSubDefinition("申請延長修業年限因素之學生人數：-11",15,DefinitionNodeType.Sub,"(4) 因修讀輔系因素：係指學生因修讀輔系其他學系。")
                .AddSelectedSubDefinition("申請延長修業年限因素之學生人數：-11",16,DefinitionNodeType.Sub,"(5) 因修讀跨校學位因素：係指學生因修讀國內跨校學位。")
                .AddSelectedSubDefinition("申請延長修業年限因素之學生人數：-11",17,DefinitionNodeType.Sub,"(6) 因出國學習因素：係指學生因出國當交換學生、交流訪問及雙聯學制等因素。")
                .AddSelectedSubDefinition("申請延長修業年限因素之學生人數：-11",18,DefinitionNodeType.Sub,"(7)	因修讀教育學程(學分學程)因素：係指學生因修讀教育學程或其他學分學程等因素。(107學年度增蒐)")
                .AddSelectedSubDefinition("申請延長修業年限因素之學生人數：-11",19,DefinitionNodeType.Sub,"(8) 其他因素：因病、因個人因素或非屬上述原因者歸之。"),
                new OpenDataDefinition().BuildRootNode(20,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學26.日間學制學士班(含副學士)學生延長修業年限」、【教育部技職司技專校院校務資料庫】之「表4-4-2 學生延長修業年限統計表」提供，並以每年10月15日為統計基準日。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}