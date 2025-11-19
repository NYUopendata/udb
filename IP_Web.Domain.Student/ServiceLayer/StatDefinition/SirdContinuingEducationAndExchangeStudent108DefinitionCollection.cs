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
    public class SirdContinuingEducationAndExchangeStudent108DefinitionCollection : DefinitionCollection
    {
        public SirdContinuingEducationAndExchangeStudent108DefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "SirdContinuingEducationAndExchangeStudent108.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "SirdContinuingEducationAndExchangeStudent108.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "SirdContinuingEducationAndExchangeStudent108.json")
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程】之名稱。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"學制班別(日間)：","係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"進修交流國家(地區)別：","係指本國學生出國進修、交流之國家(地區) 別之中文名稱。"),
                new OpenDataDefinition().BuildRootNode( new OpenDataDefinition{ Seq=8, NodeType= DefinitionNodeType.Root, Title="進修交流國家(地區)區域別：",Content="係指本國學生出國進修、交流之【對方學校(機構)之國家區域別】，包括【東協；南亞；大陸地區；港澳；其他亞洲地區；北美洲；中南美洲；歐洲；非洲】之國家。詳細國家之區域別，請參閱/link/", AttachedName="附件。",AttachedLink =OpenDataShardDefinition.NactionListPdf }),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"本國學生出國進修交流「至少1學期(修讀學分)」以上者及「未滿1學期(修讀學分)」者：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"本國學生出國進修、交流情形，亦即學生若獲得「行政院科技部補助博士生赴國外研究補助」、「跨國產學合作交流及專業人才培訓計畫補助」、「學海飛颺」、「學海惜珠」或其他計畫經費補助出國進修、交流(包括科學)研習營隊，不包括出國參與競賽交流、進行實習、雙聯學制或海外志工及雙聯學制學生。")
                .AddSelectedSubDefinition("本國學生出國進修交流「至少1學期(修讀學分)」以上者及「未滿1學期(修讀學分)」者：-10",11,DefinitionNodeType.Root,"(1)本國學生出國進修、交流「至少1學期(修讀學分)」以上者：係指學校「日間學制」學生出國進修交流至少1學期以上(包括1學期者)，且修讀學分之【男、女】學生人數。")
                .AddSelectedSubDefinition("本國學生出國進修交流「至少1學期(修讀學分)」以上者及「未滿1學期(修讀學分)」者：-10",12,DefinitionNodeType.Root,"(2)本國學生出國進修、交流「未滿1學期(修讀學分)」者：係指學校「日間學制」學生出國進修交流未滿1學期，且修讀學分之【男、女】學生人數。"),
                new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學8.本國學生出國進修、交流」、【教育部技職司技專校院校務資料庫】之「表4-14 本國學生出國進修、交流人數統計表」提供，每年3月及10月統計前一學期資料。"),
            };
            AddVersion("Current", currentDefinitionList);

        }
    }
}