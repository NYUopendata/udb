using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class SirdJointDualDegreeCase108DefinitionCollection : DefinitionCollection
    {
        public SirdJointDualDegreeCase108DefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription) ,
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程】之名稱。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"學制班別：","係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、不分學制】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                 new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"合作學校國家(地區)別：","係指學校辦理國際及兩岸學術交流【合作學校國別(地區)別】之中文名稱。"),
                new OpenDataDefinition().BuildRootNode( new OpenDataDefinition{Seq=9, NodeType= DefinitionNodeType.Root, Title ="合作學校國家(地區)區域別：", Content ="係指學校辦理國際及兩岸學術交流【合作學校國別(地區)區域別】，包括【東協；南亞；大陸地區；港澳；其他亞洲地區；北美洲；中南美洲；歐洲；非洲】之國家。詳細國家之區域別，請參閱/link/", AttachedName ="附件", AttachedLink=OpenDataShardDefinition.NactionListPdf }),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root,"雙聯合作案件數：","係指統計期間內仍有合約效益之學校與國外及兩岸大學「建立跨國學位合作(雙聯學制) 」之外國學校數。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學6.雙聯學制學生人數統計表」、【教育部技職司技專校院校務資料庫】之「表4-12.雙聯學制學生人數統計表」提供，每年3月及10月統計前一學期資料。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}