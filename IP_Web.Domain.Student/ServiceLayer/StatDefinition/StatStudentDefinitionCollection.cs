using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class StatStudentDefinitionCollection : DefinitionCollection
    {
        public StatStudentDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Sub,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程】之名稱。"),
                new OpenDataDefinition()
                .BuildRootNode(6, DefinitionNodeType.Root, "學制班別：", "")
                .AddSubDefinition(7, DefinitionNodeType.Sub, "1.	係指【二專(日間)、二專(進修)、五專(含七)、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。")
                .AddSubDefinition(8, DefinitionNodeType.Sub, "2.	本表「五專(含七)」包括五專及七年一貫制，其中「七年一貫」係指：")
                .AddSelectedSubDefinition("學制班別：-8", 9, DefinitionNodeType.Sub, "(1)	藝術大學藝術類科「七年一貫」學制之前3年(後四年歸屬為「大學四年制」)。")
                .AddSelectedSubDefinition("學制班別：-8", 10, DefinitionNodeType.Sub, "(2)	技專校院「七年一貫」學制之前5年(後二年歸屬為「二技」)。"),
                new OpenDataDefinition()
                .BuildRootNode(11, DefinitionNodeType.Root, "在學學生數：", "")
                .AddSubDefinition(12, DefinitionNodeType.Sub, "1.	係指學校當學年度(10月15日)具備正式學籍之在學學生【男、女】總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。")
                .AddSubDefinition( new OpenDataDefinition{Seq = 13, NodeType = DefinitionNodeType.Sub, Content = "2.	本表106學年度在學學生數不包括「附設進修專校及附設進修學院」人數，自107學年度起將增列「附設進修專校及附設進修學院」等二類學制班別之在學學生人數(不包括國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院)。若須查詢請點選",AttachedName="此處瀏覽。",AttachedLink="http://stats.moe.gov.tw/files/ebook/higher/106/106_highera-temp.ods" })
                .AddSubDefinition(14, DefinitionNodeType.Sub, "3.	108/11/8「專科學校夜間部設立辦法」修正為「專科學校進修部設立變更停辦辦法」，依規定本部核定所設之專科進修學校及夜間部轉型為進修部，故自109學年度起無「附設進專」學制資料。")
                ,
                new OpenDataDefinition()
                   .BuildRootNode(14, DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「學1.正式學籍在學學生人數統計表」、【教育部技職司技專校院校務資料庫】之「表4-2 各年級實際在學學生人數」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。")
            };
            AddVersion("Current", currentDefinitionList);
        }

        public List<IStatDefinition> temp()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Sub,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程】之名稱。"),
                new OpenDataDefinition()
                .BuildRootNode(6, DefinitionNodeType.Root, "學制班別：", "")
                .AddSubDefinition(7, DefinitionNodeType.Sub, "1.	係指【二專(日間)、二專(進修)、五專(含七)、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。")
                .AddSubDefinition(8, DefinitionNodeType.Sub, "2.	本表「五專(含七)」包括五專及七年一貫制，其中「七年一貫」係指：")
                .AddSelectedSubDefinition("學制班別：-8", 9, DefinitionNodeType.Sub, "(1)	藝術大學藝術類科「七年一貫」學制之前3年(後四年歸屬為「大學四年制」)。")
                .AddSelectedSubDefinition("學制班別：-8", 10, DefinitionNodeType.Sub, "(2)	技專校院「七年一貫」學制之前5年(後二年歸屬為「二技」)。"),
                new OpenDataDefinition()
                .BuildRootNode(11, DefinitionNodeType.Root, "在學學生數：", "")
                .AddSubDefinition(12, DefinitionNodeType.Sub, "1.	係指學校當學年度(10月15日)具備正式學籍之在學學生【男、女】總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。")
                .AddSubDefinition( new OpenDataDefinition{Seq = 13, NodeType = DefinitionNodeType.Sub, Content = "2.	本表106學年度在學學生數不包括「附設進修專校及附設進修學院」人數，自107學年度起將增列「附設進修專校及附設進修學院」等二類學制班別之在學學生人數(不含國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院)。若須查詢請點選",AttachedName="此處瀏覽。",AttachedLink="http://stats.moe.gov.tw/files/ebook/higher/106/106_highera-temp.xls" }),
                new OpenDataDefinition()
                   .BuildRootNode(14, DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「學1.正式學籍在學學生人數統計表」、【教育部技職司技專校院校務資料庫】之「表4-2 各年級實際在學學生人數」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。")
            };
            return currentDefinitionList;
        }
    }
}