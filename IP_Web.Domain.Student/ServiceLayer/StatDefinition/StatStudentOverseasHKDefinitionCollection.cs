using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class StatStudentOverseasHKDefinitionCollection : DefinitionCollection
    {
        public StatStudentOverseasHKDefinitionCollection()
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
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"僑生：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1.	係指符合「僑生回國就學及輔導辦法」或依國內一般升學管道入學，並具正式學籍之僑生【男、女】數，不包括國立臺灣師範大學僑生先修部人數。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2.	本表113學年度僑生包括國際專修部之學位先修生。"),

                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"港澳生：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1.	係指依「香港澳門居民來臺就學辦法」或依國內一般升學管道入學，並具正式學籍之港澳學生【男、女】數，不包括國立臺灣師範大學僑生先修部人數。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2.	本表113學年度僑生包括國際專修部之學位先修生。"),

                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"港澳生：","係指依「香港澳門居民來臺就學辦法」或依國內一般升學管道入學，並具正式學籍之港澳學生【男、女】數，不包括國際專修部之學位先修生及國立臺灣師範大學僑生先修部人數。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"僑生及港澳生數之在學比率(%)：","係指學校【日間學制僑生及港澳生人數】占【日間學制在學學生數】之比率。"),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}