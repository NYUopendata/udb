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
                   .BuildRootNode(14, DefinitionNodeType.Root, "畢業授予學位中文名稱/英文名稱：", "係指各系、所、學位學程授予畢業學生之【授予學位】之【中文、英文名稱(含英文簡稱)】。"),
                new OpenDataDefinition()
                   .BuildRootNode(14, DefinitionNodeType.Root, "畢業總人數：", "係指前一學年度之畢業學生【男、女】總人數，亦即畢業於學校之正式學籍本國學生(含原住民)、外國學生、大陸地區來臺就讀學生、僑生、港澳生等畢業生人數。"),
                new OpenDataDefinition()
                   .BuildRootNode(14, DefinitionNodeType.Root, "備註：", "不含國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院之數據。"),


                         };
            AddVersion("Current", currentDefinitionList);
        }
    }
}
