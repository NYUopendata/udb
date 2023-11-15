using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.StatDefinition
{
    public class SirdRegularAdjunctTeacherRatioDefinitionCollection : DefinitionCollection
    {
        public SirdRegularAdjunctTeacherRatioDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription ),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "全校課程數-專任教師授課數：","係指學校填報於「大學暨技專校院課程資源網」之專任教師、專兼任教師合授之【必修(含必選修)、選修】課程數。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "全校課程數-兼任教師授課數：","係指學校填報於「大學暨技專校院課程資源網」之兼任教師授課【必修(含必選修)、選修】課程數。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "全校課程數-由專任教師授課比率(%)：","係指以全校【由專任教師、專兼任教師合授授課之必修(含必選修)、選修課程數】占【全校全體教師必修(含必選修)、選修課程數】之比率。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root, "全校課程數-由兼任教師授課比率(%)：","係指以全校【由兼任教師授課之必修(含必選修)、選修課程數】占【全校全體教師必修(含必選修)、選修課程數】之比率。"),
              new OpenDataDefinition().BuildRootNode(10, DefinitionNodeType.Root,"資料來源 ：","資料由【大學暨技專校院課程資源網】提供，以每年3月及10月統計當學期資料。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}