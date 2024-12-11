using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class StatOutlandStudentDefinitionCollection : DefinitionCollection
    {
        public StatOutlandStudentDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程】之名稱。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"學制班別(日間)：","係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"境外學位生數：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1.	本表境外學位生數：包括學校【外國學生、僑生、港澳生、大陸地區來臺學位生數】之【男、女】加總，不含境外專班之外國學生及國立臺灣師範大學僑生先修部人數。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2.	外國學生(不含境外專班之外國學生)：")
                .AddSelectedSubDefinition("境外學位生數：-10",11,DefinitionNodeType.Sub,"(1)	外國學生：係指未具僑生身分，依「外國學生來臺就學辦法」或依國內一般升學管道入學，並具正式學籍之外國學生。")
                .AddSelectedSubDefinition("境外學位生數：-10",12,DefinitionNodeType.Sub,"(2) 雙聯學制外國學生係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第6條修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"3.	僑生：係指符合「僑生回國就學及輔導辦法」或依國內一般升學管道入學，並具正式學籍之僑生，不包括國立臺灣師範大學僑生先修部人數。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"4.	港澳生：係指依「香港澳門居民來臺就學辦法」或依國內一般升學管道入學，並具正式學籍之港澳學生，不包括國立臺灣師範大學僑生先修部人數。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"5.	大陸地區來臺學位生：係指依「大陸地區人民來臺就讀專科以上學校辦法」入學並具正式學籍之大陸地區學生。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"6.	本表113學年度外國學生、僑生、港澳生包括國際專修部之學位先修生。")
                ,
                new OpenDataDefinition().BuildRootNode(17,DefinitionNodeType.Root,"境外學位生數之在學比率(%)：","係指學校【日間學制境外學生人數】占【日間學制在學學生數】之比率。"),
                new OpenDataDefinition().BuildRootNode(18,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}