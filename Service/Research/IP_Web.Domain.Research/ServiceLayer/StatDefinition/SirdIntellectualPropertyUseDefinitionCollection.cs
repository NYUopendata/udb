using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.StatDefinition
{
    public class SirdIntellectualPropertyUseDefinitionCollection : DefinitionCollection
    {
        public SirdIntellectualPropertyUseDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"年度[歷史資料]：","係指【年度】為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"智慧財產權衍生運用金額：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.	本表僅計算智慧財產之權利是屬於學校者，若屬教師個人者，不列入計算。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"2.	智慧財產權衍生運用金額：係指學校各種智慧財產權衍生運用收入之總和(包括須繳交科發基金類與不須繳交科發基金類)，包括但不限於簽約金、授權金、權利金、衍生利益金、股權(優先認定市場公開價值，其次為面值)及先期技轉金、技術移轉金（以合約生效日為基準）。")
                .AddSelectedSubDefinition("智慧財產權衍生運用金額：-8",9,DefinitionNodeType.Sub,"(1)	簽約金(Licensing fee)：或稱授權金、技術使用費、研發獎金或獎勵金等，亦即凡屬學校將研發成果移轉/授權讓與予外界使用，而獲取一次性收益(現金、證券)而言。合約生效日期落於統計期間，即可列入統計。")
                .AddSelectedSubDefinition("智慧財產權衍生運用金額：-8",10,DefinitionNodeType.Sub,"(2)	衍生利益金(Royalty)：或稱權利金，係指學校研發成果經有償移轉/授權後，被授權人據以運用於商品化後，按該產品銷售額依合約內容，每月、季或年支付學校之一定比例收益而言。衍生利益金收入的入帳日期落於統計期間，則可列入統計。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"3.	須繳交科發基金：")
                .AddSelectedSubDefinition("智慧財產權衍生運用金額：-11",12,DefinitionNodeType.Sub,"(1)	依據「政府科學技術研究發展成果歸屬及運用辦法」第10條，學校應將此類智慧財產權衍生運用收入(研發成果收入)之一定比例繳交資助計畫之政府機關。")
                .AddSelectedSubDefinition("智慧財產權衍生運用金額：-11",13,DefinitionNodeType.Sub,"(2)	本表蒐集學校繳交【科技部、經濟部、中研院、其他部會】之實際獲得智慧財產權衍生運用總金額(不須扣除繳交政府機關之金額)，不包括繳交科發基金(政府機關)之金額。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"4.	不須繳交科發基金：此類智慧財產權衍生運用收入(研發成果收入)不受「政府科學技術研究發展成果歸屬及運用辦法」約束，不須繳交科發基金。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"5.	不包括科技部發明專利之補助經費、發明專利之獎勵金、技術移轉獎勵金、績優技術移轉中心之獎助。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"6.	非以現金作為智慧財產移轉之回饋者，依會計上可認列金額或習慣為準。例如：")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"(1) 股票：先認定市場公開交易價格，其次為面值。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"(2) 土地：公告價格或專責機構(例如專業房地產仲介公司)認列價格。")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"(3) 產品：學校會計上認列價格或公開售價。"),
                //.AddSelectedSubDefinition("專利、新品質、授權件數：-16",17,DefinitionNodeType.Sub,"(1) 股票：先認定市場公開交易價格，其次為面值。")
                //.AddSelectedSubDefinition("專利、新品質、授權件數：-16",18,DefinitionNodeType.Sub,"(2) 土地：公告價格或專責機構(例如專業房地產仲介公司)認列價格。")
                //.AddSelectedSubDefinition("專利、新品質、授權件數：-16",19,DefinitionNodeType.Sub,"(3) 產品：學校會計上認列價格或公開售價。"),
                new OpenDataDefinition().BuildRootNode(20, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「研13.各種智慧財產權衍生運用總金額表」、【教育部技職司技專校院校務資料庫】之「表14-5.各種智慧財產權衍生運用總金額表」提供，並以每年3月統計前一年度資料為主。" ),
                new OpenDataDefinition().BuildRootNode(21, DefinitionNodeType.Root,"備註 ：","本表之各項金額數據以新臺幣「元」為統計單位。" ),
            };
            List<IStatDefinition> current109DefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"年度[歷史資料]：","係指【年度】為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"智慧財產權衍生運用金額：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.	本表僅計算智慧財產之權利是屬於學校者，若屬教師個人者，不列入計算。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"2.	智慧財產權衍生運用金額：係指學校各種智慧財產權衍生運用收入之總和(包括須繳交科發基金類與不須繳交科發基金類)。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"3.	須繳交科發基金：")
                .AddSelectedSubDefinition("智慧財產權衍生運用金額：-11",12,DefinitionNodeType.Sub,"(1)	依據「政府科學技術研究發展成果歸屬及運用辦法」第10條，學校應將此類智慧財產權衍生運用收入(研發成果收入)之一定比例繳交資助計畫之政府機關。")
                .AddSelectedSubDefinition("智慧財產權衍生運用金額：-11",13,DefinitionNodeType.Sub,"(2)	本表蒐集學校繳交【科技部、經濟部、中研院、其他部會】之實際獲得智慧財產權衍生運用總金額(不須扣除繳交政府機關之金額)，不包括繳交科發基金(政府機關)之金額。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"4.	不須繳交科發基金：此類智慧財產權衍生運用收入(研發成果收入)不受「政府科學技術研究發展成果歸屬及運用辦法」約束，不須繳交科發基金。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"5.	現金金額：必須可由合約或會計資料中稽核，不包括科技部發明專利之補助經費、發明專利之獎勵金、技術移轉獎勵金、績優技術移轉中心之獎助。"),
                //.AddSelectedSubDefinition("專利、新品質、授權件數：-16",17,DefinitionNodeType.Sub,"(1) 股票：先認定市場公開交易價格，其次為面值。")
                //.AddSelectedSubDefinition("專利、新品質、授權件數：-16",18,DefinitionNodeType.Sub,"(2) 土地：公告價格或專責機構(例如專業房地產仲介公司)認列價格。")
                //.AddSelectedSubDefinition("專利、新品質、授權件數：-16",19,DefinitionNodeType.Sub,"(3) 產品：學校會計上認列價格或公開售價。"),
                new OpenDataDefinition().BuildRootNode(20, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「研13.各種智慧財產權衍生運用總金額表」、【教育部技職司技專校院校務資料庫】之「表14-5.各種智慧財產權衍生運用總金額表」提供，並以每年3月統計前一年度資料為主。" ),
                new OpenDataDefinition().BuildRootNode(21, DefinitionNodeType.Root,"備註 ：","本表之各項金額數據以新臺幣「元」為統計單位。" ),
            };
            AddVersion("Current", currentDefinitionList);
            AddVersion("Test", current109DefinitionList);
        }
    }
}