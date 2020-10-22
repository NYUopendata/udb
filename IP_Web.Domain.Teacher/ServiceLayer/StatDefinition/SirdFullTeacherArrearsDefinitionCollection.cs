using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.StatDefinition
{
    public class SirdFullTeacherArrearsDefinitionCollection : DefinitionCollection
    {
        public SirdFullTeacherArrearsDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0, DefinitionNodeType.Root, "統計說明", ""),
                new OpenDataDefinition().BuildRootNode(1, DefinitionNodeType.Root, "學年度", OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2, DefinitionNodeType.Root, "設立別：", OpenDataShardDefinition.BuildTypeByPrivateDescription),
                new OpenDataDefinition().BuildRootNode(3, DefinitionNodeType.Root, "學校類別：", OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4, DefinitionNodeType.Root, "學校名稱：", OpenDataShardDefinition.UniversityNameDescription)
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}
