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
    public class StatForeignStudentDefinitionCollection : DefinitionCollection
    {
        public StatForeignStudentDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "StatForeignStudent.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "StatForeignStudent.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "StatForeignStudent.json")
            };

            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath))
                {
                    return fullPath;
                }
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
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"學制班別(日間)：","係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"外國學生：","")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"本表外國學生數包含外籍生及雙聯學制之外國學生【男、女】數(不含境外專班之外國學生)：")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1.	外國學生：係指未具僑生身分，依「外國學生來臺就學辦法」或依國內一般升學管道入學，並具正式學籍之外國學生。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2.	雙聯學制：係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第6條修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"3.	本表113學年度外國學生包括國際專修部之學位先修生。")
                ,
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"外國學生數之在學比率(%)：","係指學校【日間學制外國學生人數】占【日間學制在學學生數】之比率。"),
                new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}