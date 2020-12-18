using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.StatDefinition
{
    public class AccountingTuitionsFeesIncomeDefinitionCollection : DefinitionCollection
    {
        public AccountingTuitionsFeesIncomeDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"年度：","係指【年度】為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【國立】大學校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學雜費收入：","係指國立學校【學雜費收入】，其中不包括學雜費減免金額。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "總收入：","係指國立學校【業務總收入】，為學校收支餘絀決算表之「業務收入」與「業務外收入」之合計數。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "學雜費收入占總收入之比率(%)：","係指學校【學雜費收入占總收入比率】，係指學校收入來源中，仰賴學雜費收入之比率，其比率愈高，將顯示學校越容易受學生招生情形，影響學校整體收入。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1.  國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學，爰國立清華大學數據包括原國立新竹教育大學資料。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2.	國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學為107年2月1日合併為國立高雄科技大學，爰106年度數據仍以合併前情形分開列示。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"3.	國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學於107年2月1日合併為國立高雄科技大學，爰107年度國立高雄科技大學數據為3校合併後之數據。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"4.	本表之各項金額數據以新臺幣「千元」為統計單位。另本表不包括臺北市立大學資訊。"),
                
                new OpenDataDefinition().BuildRootNode(13, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),

            };
            List<IStatDefinition> ver109DefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"年度：","係指【年度】為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【國立】大學校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學雜費收入：","係指國立學校【學雜費收入】，其中不包括學雜費減免金額。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "總收入：","係指國立學校【業務總收入】，為學校收支餘絀決算表之「業務收入」與「業務外收入」之合計數。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "學雜費收入占總收入之比率(%)：","係指學校【學雜費收入占總收入比率】，係指學校收入來源中，仰賴學雜費收入之比率，其比率愈高，將顯示學校越容易受學生招生情形，影響學校整體收入。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1.  國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學，爰國立清華大學數據包括原國立新竹教育大學資料。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2.	國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學為107年2月1日合併為國立高雄科技大學，爰106年度數據仍以合併前情形分開列示。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"3.	國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學於107年2月1日合併為國立高雄科技大學，爰107年度國立高雄科技大學數據為3校合併後之數據。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"4.	本表之各項金額數據以新臺幣「千元」為統計單位。另本表不包括臺北市立大學資訊。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"5.	本表細數之和與總數或略有出入，係四捨五入關係，其餘各表同。"),
                new OpenDataDefinition().BuildRootNode(14, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),

            };
            AddVersion("Current", currentDefinitionList);
            AddVersion("Test", ver109DefinitionList);
        }
    }
}