using DefinitionExtensionMethods;
using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class SirdCollegeGrandPeopleDefinitionCollection : DefinitionCollection
    {
        public SirdCollegeGrandPeopleDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
               new OpenDataDefinition() { Seq = 0, NodeType = DefinitionNodeType.Root,Title = "統計說明", },
                new OpenDataDefinition() {Seq = 1, NodeType = DefinitionNodeType.Root, Title = "學年度[歷史資料]：", Content=OpenDataShardDefinition.AcademicYearDescription  },
                new OpenDataDefinition() { Seq = 2,NodeType = DefinitionNodeType.Root,Title = "設立別：",  Content=OpenDataShardDefinition.BuildTypeDescription },
                new OpenDataDefinition() { Seq = 3, NodeType = DefinitionNodeType.Root,Title = "學校類別：", Content=OpenDataShardDefinition.UniversityTypeDescription},
                new OpenDataDefinition() { Seq = 4, NodeType = DefinitionNodeType.Root,Title = "學校名稱：", Content=OpenDataShardDefinition.UniversityNameDescription },
                 new OpenDataDefinition() {  Seq = 5, NodeType = DefinitionNodeType.Root, Title = "學院：",Content =OpenDataShardDefinition.CollegeDescription },
                new OpenDataDefinition() { Seq = 6, NodeType = DefinitionNodeType.Root,Title = "系所名稱：",  Content = OpenDataShardDefinition.DepartmentNameDescription },
                new OpenDataDefinition() { Seq = 7, NodeType = DefinitionNodeType.Root,Title = "學制班別：",  Content = OpenDataShardDefinition.EduSystemDescription },
                new OpenDataDefinition() { Seq = 8, NodeType = DefinitionNodeType.Root,Title = "學籍分組：",  Content = "係指教育部核定各校依增設、調整系所班組審核作業規定並報部核定之學籍分組名稱。"},

                new OpenDataDefinition()
                   .BuildRootNode(14, DefinitionNodeType.Root, "學籍分組：", "係指教育部核定各校依增設、調整系所班組審核作業規定並報部核定之學籍分組名稱。"),
                new OpenDataDefinition()
                   .BuildRootNode(14, DefinitionNodeType.Root, "畢業授予學位中文名稱/英文名稱：", "係指各系、所、學位學程授予畢業學生之【授予學位】之【中文、英文名稱(含英文簡稱)】"),


                new OpenDataDefinition()
                .BuildRootNode(6, DefinitionNodeType.Root, "學制班別：", "")
                .AddSubDefinition(7, DefinitionNodeType.Sub, "1.	係指【二專(日間)、二專(進修)、五專(含七)、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。")
                .AddSubDefinition(8, DefinitionNodeType.Sub, "2.	本表「五專(含七)」包括五專及七年一貫制，其中「七年一貫」係指：")
                .AddSelectedSubDefinition("學制班別：-8", 9, DefinitionNodeType.Sub, "(1)	藝術大學藝術類科「七年一貫」學制之前3年(後四年歸屬為「大學四年制」)。")
                .AddSelectedSubDefinition("學制班別：-8", 10, DefinitionNodeType.Sub, "(2)	技專校院「七年一貫」學制之前5年(後二年歸屬為「二技」)。"),
                new OpenDataDefinition()
                .BuildRootNode(11, DefinitionNodeType.Root, "在學學生數：", "")
                .AddSubDefinition(12, DefinitionNodeType.Sub, "1.	係指學校當學年度(10月15日)具備正式學籍之在學學生【男、女】總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。")
                .AddSubDefinition(13, DefinitionNodeType.Sub, "2.	本表106學年度在學學生數不包括「附設進修專校及附設進修學院」人數，若須查詢請見網址：http://stats.moe.gov.tw/files/ebook/higher/106/106_highera-temp.xls。自107學年度起將增列「附設進修專校及附設進修學院」等二類學制班別之在學學生人數(不含國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院)。"),
                new OpenDataDefinition()
                   .BuildRootNode(14, DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「學1.正式學籍在學學生人數統計表」、【教育部技職司技專校院校務資料庫】之「表4-2 各年級實際在學學生人數」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。")
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}

       ,"九、：。"
        ,"十、畢業總人數：係指前一學年度之畢業學生【男、女】總人數，亦即畢業於學校之正式學籍本國學生(含原住民)、外國學生、大陸地區來臺就讀學生、僑生、港澳生等畢業生人數。"
        ,"十一、備註：不含國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院之數據。"
