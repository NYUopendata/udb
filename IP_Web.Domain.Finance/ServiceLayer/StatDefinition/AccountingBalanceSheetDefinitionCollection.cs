using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.StatDefinition
{
    public class AccountingBalanceSheetDefinitionCollection : DefinitionCollection
    {
        public AccountingBalanceSheetDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"年度：","係指【年度】為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【國立】大學校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"負債金額：","係指【負債金額】，亦即負債總額扣除應付代管資產。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "總資產金額：","係指【總資產金額】，亦即資產總額扣除代管資產淨額。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "負債占總資產比率(%)：","")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"1.  負債占總資產比率＝（負債總額-應付代管資產）／（資產總額－代管資產淨額）")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2.  說明：")
                .AddSelectedSubDefinition("負債占總資產比率(%)：-9",10,DefinitionNodeType.Sub,"(1) 負債占總資產比率是表示負債總額在資產總額中的比重，是測度學校總資產中由債權人提供資金比率的大小。其比率愈高，學校的財務結構愈不安全，因此其比率愈小愈好。")
                .AddSelectedSubDefinition("負債占總資產比率(%)：-9",11,DefinitionNodeType.Sub,"(2) 因代管資產非屬學校財產，應付代管資產非屬學校負債，故予以扣除。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1.  國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學，爰國立清華大學數據包括原國立新竹教育大學資料。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"2.	國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學為107年2月1日合併為國立高雄科技大學，爰106年度數據仍以合併前情形分開列示。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"3.	國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學於107年2月1日合併為國立高雄科技大學，爰107年度國立高雄科技大學數據為3校合併後之數據。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"4.	本表之各項金額數據以新臺幣「千元」為統計單位。另本表不包括臺北市立大學資訊。"),

                new OpenDataDefinition().BuildRootNode(17, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };
            List<IStatDefinition> ver109DefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"年度：","係指【年度】為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【國立】大學校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"負債金額：","係指【負債金額】，亦即負債總額扣除應付代管資產。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "總資產金額：","係指【總資產金額】，亦即資產總額扣除代管資產淨額。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "負債占總資產比率(%)：","")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"1.  負債占總資產比率＝（負債總額-應付代管資產）／（資產總額－代管資產淨額）")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2.  說明：")
                .AddSelectedSubDefinition("負債占總資產比率(%)：-9",10,DefinitionNodeType.Sub,"(1) 負債占總資產比率是表示負債總額在資產總額中的比重，是測度學校總資產中由債權人提供資金比率的大小。其比率愈高，學校的財務結構愈不安全，因此其比率愈小愈好。")
                .AddSelectedSubDefinition("負債占總資產比率(%)：-9",11,DefinitionNodeType.Sub,"(2) 因代管資產非屬學校財產，應付代管資產非屬學校負債，故予以扣除。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1.  國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學，爰國立清華大學數據包括原國立新竹教育大學資料。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"2.	國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學為107年2月1日合併為國立高雄科技大學，爰106年度數據仍以合併前情形分開列示。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"3.	國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學於107年2月1日合併為國立高雄科技大學，爰107年度國立高雄科技大學數據為3校合併後之數據。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"4.	本表之各項金額數據以新臺幣「千元」為統計單位。另本表不包括臺北市立大學資訊。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"5.	本表細數之和與總數或略有出入，係四捨五入關係，其餘各表同。"),
                new OpenDataDefinition().BuildRootNode(18, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };
            AddVersion("Current", currentDefinitionList);
            AddVersion("Test", ver109DefinitionList);
        }
    }
}