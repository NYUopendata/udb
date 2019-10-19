using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class StatStudentChinaDefinitionCollection : DefinitionCollection
    {
        public StatStudentChinaDefinitionCollection()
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
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"大陸地區來臺學位生：","係指依「大陸地區人民來臺就讀專科以上學校辦法」入學並具正式學籍之大陸地區學生【男、女】數。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"大陸地區來臺學位生數之在學比率(%)：","係指【日間學制大陸地區學位生人數】占【日間學制在學學生數】之比率。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部統計處】提供，以每年10月15日為統計基準日，大陸地區來臺學位生數由「大學校院招收大陸地區學生聯合招生委員會」產出。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}