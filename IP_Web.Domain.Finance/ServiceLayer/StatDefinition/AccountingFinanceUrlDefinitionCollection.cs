using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.StatDefinition
{
    public class AccountingFinanceUrlDefinitionCollection : DefinitionCollection
    {
        public AccountingFinanceUrlDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"設立別：","係指【國立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityFinancialTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"財務報表公告網址：","係指學校財務報表公告網址。"),

                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(6,DefinitionNodeType.Sub,"1.國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學。")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"2.國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學於107年2月1日合併為國立高雄科技大學。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"3.國立陽明大學及國立交通大學於110年2月1日合併為國立陽明交通大學。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"4.本表不包括臺北市立大學資訊。"),


                new OpenDataDefinition().BuildRootNode(10, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}