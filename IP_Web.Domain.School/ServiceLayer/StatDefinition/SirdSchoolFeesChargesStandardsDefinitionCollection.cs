using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.StatDefinition
{
    public class SirdSchoolFeesChargesStandardsDefinitionCollection : DefinitionCollection
    {
        public SirdSchoolFeesChargesStandardsDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "系所名稱：",OpenDataShardDefinition.DepartmentNameDescription),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "學制班別(日間)：","係指本國籍日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"學費收費基準：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1. 學校依據大學法、私立學校法及專科以上學校學雜費收取辦法規定向學生收取【學費；雜費】等費用。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2. 係指學校向日間學士班以下之「本國籍學生」收取【學費】收費基準；「學費」係指與教學活動直接相關，用以支付學校教學、訓輔、研究、人事所需之費用，不包括境外學生之學費收費基準。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root, "雜費收費基準：","係指學校向日間學士班以下之「本國籍學生」收取【雜費】之收費基準；「雜費」指與教學活動間接相關，用以支付學校行政、業務、實驗、基本設備使用所需之費用，不包括境外學生之雜費收費基準。"),
                new OpenDataDefinition().BuildRootNode(12, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「校24.日間學制學士班以下學費、雜費收費基準-以「系(所)」統計」、【教育部技職司技專校院校務資料庫】之「表13-8.學校學制資料表」提供，以每年10月15日為統計基準日。" ),
                new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"1. 各校詳細收費標準，依各校通知單資訊辦理。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"2.	本表之各項金額數據以新臺幣「元」為統計單位。"),
            };
            AddVersion("Current", currentDefinitionList);

            List<IStatDefinition> testDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "系所名稱：",OpenDataShardDefinition.DepartmentNameDescription),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "學制班別(日間)：","係指本國籍日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"學費收費基準：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1. 學校依據大學法、私立學校法及專科以上學校學雜費收取辦法規定向學生收取【學費；雜費】等費用。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2. 係指學校向日間學士班以下之「本國籍學生」收取【學費】收費基準；「學費」係指與教學活動直接相關，用以支付學校教學、訓輔、研究、人事所需之費用，不包括境外學生之學費收費基準。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root, "雜費收費基準：","係指學校向日間學士班以下之「本國籍學生」收取【雜費】之收費基準；「雜費」指與教學活動間接相關，用以支付學校行政、業務、實驗、基本設備使用所需之費用，不包括境外學生之雜費收費基準。"),
                new OpenDataDefinition().BuildRootNode(12, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「校24.日間學制學士班以下學費、雜費收費基準」、【教育部技職司技專校院校務資料庫】之「表13-8.學校學制資料表」提供，以每年10月15日為統計基準日。" ),
                new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"1. 各校詳細收費標準，依各校通知單資訊辦理。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"2.	本表之各項金額數據以新臺幣「元」為統計單位。"),
            };
            AddVersion("Test", testDefinitionList);
        }
    }
}