using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.StatDefinition
{
    public class SirdIRWebsiteListDefinitionCollection : DefinitionCollection
    {
        public SirdIRWebsiteListDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "課程資訊公開網址：","係指學校【課程資訊公開】之網址。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "採購案件公告網址：","係指學校【採購案件公告】之網址。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "校務暨財務公開專區：","係指學校【校務暨財務資訊公開】之網址。"),
                new OpenDataDefinition().BuildRootNode(8, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「校26.學校課程、採購及校務資訊公開網址」、【教育部技職司技專校院校務資料庫】之「表13-1.學校基本資料表」提供，以每年10月15日為統計基準日。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}