using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.StatDefinition
{
    public class SirdCoursesAndRatioDefinitionCollection : DefinitionCollection
    {
        public SirdCoursesAndRatioDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription ),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "學制班別(日間)：","係指本國籍日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"科目類別：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"係指學校每一學期課程【專業科目；通識科目；共同科目】等類型，其中：")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"(1) 專業科目：係指學校各系所專業領域科目，包括實習課。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"(2) 通識科目：係指學校各系所為培養學生基本素養之科目。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"(3) 共同科目：係指學校為培養學生具備服務學習之精神所安排之服務、勞動課程。"),
                new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root, "必選修：","係指學校每一學期課程【必修課；選修課】等類型。"),
                new OpenDataDefinition().BuildRootNode(14,DefinitionNodeType.Root, "每期課程開課數：","係指學校每一期課程開課數。"),
                new OpenDataDefinition().BuildRootNode(15,DefinitionNodeType.Root, "課程數-上課人數達100至199人：","係指學校每一學期開設之課程數中，該課程之實際上課人數達100至199人之課程數。"),
                new OpenDataDefinition().BuildRootNode(16,DefinitionNodeType.Root, "課程數-上課人數達200人以上：","係指學校每一學期開設之課程數中，該課程之實際上課人數達200人以上之課程數。"),
                new OpenDataDefinition().BuildRootNode(17, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學課程網】、【教育部技職司技專課程網】提供，每年3月及10月為統計基準日。" ),
            };
            AddVersion("Current", currentDefinitionList);


            List<IStatDefinition> testDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription ),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "學制班別(日間)：","係指本國籍日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"科目類別：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"係指學校每一學期課程【專業科目；通識科目；共同科目】等類型，其中：")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"(1) 專業科目：係指學校各系所專業領域科目，包括實習課。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"(2) 通識科目：係指學校各系所為培養學生基本素養之科目。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"(3) 共同科目：係指學校為培養學生具備服務學習之精神所安排之服務、勞動課程。"),
                new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root, "必選修：","係指學校每一學期課程【必修課；選修課】等類型。"),
                new OpenDataDefinition().BuildRootNode(14,DefinitionNodeType.Root, "每期課程開課數：","係指學校每一期課程開課數。"),
                new OpenDataDefinition().BuildRootNode(15,DefinitionNodeType.Root, "課程數-上課人數達100至199人：","係指學校每一學期開設之課程數中，該課程之實際上課人數達100至199人之課程數。"),
                new OpenDataDefinition().BuildRootNode(16,DefinitionNodeType.Root, "課程數-上課人數達200人以上：","係指學校每一學期開設之課程數中，該課程之實際上課人數達200人以上之課程數。"),
                new OpenDataDefinition().BuildRootNode(17, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學課程網】、【教育部技職司技專課程網】提供，每年3月及10月為統計當學期資料。" ),
            };
            AddVersion("Test", testDefinitionList);
        }
    }
}