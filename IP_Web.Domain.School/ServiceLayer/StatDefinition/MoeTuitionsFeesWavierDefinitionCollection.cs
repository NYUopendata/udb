using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.StatDefinition
{
    public class MoeTuitionsFeesWavierDefinitionCollection : DefinitionCollection
    {
        public MoeTuitionsFeesWavierDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "學雜費減免人數：","係指學校各類就學優待減免學雜費補助對象，包括【低收入戶學生、中低收入戶學生、身心障礙學生及身心障礙人士子女、特殊境遇家庭之子女及原住民學生】等分類。"),
                new OpenDataDefinition().BuildRootNode(7, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司】、【教育部技職司】提供，並以每年10月提供前一學年度資料。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}