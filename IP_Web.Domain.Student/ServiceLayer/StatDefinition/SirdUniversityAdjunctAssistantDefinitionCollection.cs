using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class SirdUniversityAdjunctAssistantDefinitionCollection : DefinitionCollection
    {
        public SirdUniversityAdjunctAssistantDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
               new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明"," "),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription ),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Sub,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Sub,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Sub,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Sub,"獎助生人數：","係指校內學生擔任【研究獎助生、附服務負擔助學生】等未具僱傭關係之各類獎助生人數。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Sub,"勞僱型學生兼任助理人數：","係指學校(雇主)依法投保勞工保險、全民健康保險及提撥勞退者，且具僱傭關係之【研究助理、教學助理、工讀生】等類別之勞僱型兼任助理。"),
                 
                new OpenDataDefinition().BuildRootNode(11 , DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「校19. 獎助生及勞僱型學生兼任助理人數及經費」、【教育部技職司技專校院校務資料庫】之「表7-7獎助生及勞僱型學生兼任助理人數及經費統計表」產出，並由【教育部高教司】、【教育部技職司】彙整提供，並以每年10月統計前一學年度資料。")
            }; 
            AddVersion("Current", currentDefinitionList);
        }
    }
}