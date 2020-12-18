using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.StatDefinition
{
    public class AccountingPrivateTuitionsFeesIncomeDefinitionCollection : DefinitionCollection
    {
        public AccountingPrivateTuitionsFeesIncomeDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【私立】大學校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學雜費收入：","係指學校【學雜費收入】，為私立學校決算「收支餘絀表」之「學雜費收入」。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"總收入：","係指學校【總收入】，為私立學校決算「收支餘絀表」之「各項收入(經常門) [不含財產交易賸餘]」+「現金收支概況表」之「出售資產現金收入(資本門)」。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "學雜費收入占總收入之比率(%)：","係指學校【學雜費收入占總收入比率】，係指學校收入來源中，仰賴學雜費收入之比率，其比率愈高，將顯示學校越容易受學生招生情形，影響學校整體收入。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "備註：","明道大學105至107學年度決算尚未備查。"),
                new OpenDataDefinition().BuildRootNode(11, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };
            List<IStatDefinition> ver109DefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【私立】大學校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學雜費收入：","係指學校【學雜費收入】，為私立學校決算「收支餘絀表」之「學雜費收入」。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"總收入：","係指學校【總收入】，為私立學校決算「收支餘絀表」之「各項收入(經常門) [不含財產交易賸餘]」+「現金收支概況表」之「出售資產現金收入(資本門)」。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "學雜費收入占總收入之比率(%)：","係指學校【學雜費收入占總收入比率】，係指學校收入來源中，仰賴學雜費收入之比率，其比率愈高，將顯示學校越容易受學生招生情形，影響學校整體收入。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "備註：","")
                 .AddSubDefinition(9,DefinitionNodeType.Sub,"1.  明道大學105至107學年度決算尚未備查。")
                 .AddSubDefinition(10,DefinitionNodeType.Sub,"2.本表細數之和與總數或略有出入，係四捨五入關係，其餘各表同。"),

                new OpenDataDefinition().BuildRootNode(11, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };
            AddVersion("Current", currentDefinitionList);
            AddVersion("Test", ver109DefinitionList);
        }
    }
}