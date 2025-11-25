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
    public class SirdJointDualTransnationalDegree108DefinitionCollection : DefinitionCollection
    {
        public SirdJointDualTransnationalDegree108DefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "SirdJointDualTransnationalDegree108.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "SirdJointDualTransnationalDegree108.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "SirdJointDualTransnationalDegree108.json")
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
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
                //new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription) ,
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"合作學校國家(地區)別：","係指學校辦理國際及兩岸學術交流之【合作學校國家(地區)別】之中文名稱。"),
                new OpenDataDefinition().BuildRootNode(new OpenDataDefinition{Seq = 6,  NodeType=DefinitionNodeType.Root, Title="合作學校國家(地區)區域別：", Content="係指學校辦理國際及兩岸學術交流之【合作學校國家(地區)區域別】，包括【東協；南亞；大陸地區；港澳；其他亞洲地區；北美洲；中南美洲；歐洲；非洲】等。詳細國家之區域別，請參閱後/link/", AttachedName="附件。" ,AttachedLink =OpenDataShardDefinition.NactionListPdf}),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"與國外及兩岸大學建立姊妹校數(109.02新增)：","係指學校與國外及兩岸大學簽訂締結姊妹校協議書，進行交流合作或學術研究之外國學校數。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"建立跨國學位合作(雙聯學制)學校數：","係指統計期間內仍有合約效益之學校與國外及兩岸大學「建立跨國學位合作(雙聯學制) 」之外國學校數。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"與國外及兩岸學校進行學術合作交流計畫之件數(109.02新增)：","係指學校與國外及兩岸學校進行學術合作交流計畫之件數。"),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root, "備註：", "本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「研8.學校、研究學院辦理國際及兩岸學術交流活動」、【教育部技職司技專校院校務資料庫】之「表4-12 雙聯學制學生人數統計表、表6-3 學校辦理國內及國際合作與交流資料表」提供，每年10月統計前一學年度資料。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}