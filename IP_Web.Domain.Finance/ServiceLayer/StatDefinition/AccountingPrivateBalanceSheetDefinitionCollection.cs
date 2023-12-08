using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.StatDefinition
{
    public class AccountingPrivateBalanceSheetDefinitionCollection : DefinitionCollection
    {
        public AccountingPrivateBalanceSheetDefinitionCollection()
        {
           
            List<IStatDefinition> ver109DefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【私立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"負債金額：","係指【負債金額】，亦即負債總額扣除應付代管資產。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "總資產金額：","係指【總資產金額】，亦即資產總額扣除代管資產淨額。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "負債占總資產比率(%)：","")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"1. 負債占總資產比率＝（負債總額-應付代管資產）／（資產總額－代管資產淨額）")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2. 說明：")
                .AddSelectedSubDefinition("負債占總資產比率(%)：-9",10,DefinitionNodeType.Sub,"(1) 負債占總資產比率是表示負債總額在資產總額中的比重，是測度學校總資產中由債權人提供資金比率的大小。其比率愈高，學校的財務結構愈不安全，因此其比率愈小愈好。")
                .AddSelectedSubDefinition("負債占總資產比率(%)：-9",11,DefinitionNodeType.Sub,"(2) 因代管資產非屬學校財產，應付代管資產非屬學校負債，故予以扣除。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root, "備註：","")
               
                 .AddSubDefinition(13,DefinitionNodeType.Sub,"1. 本表細數之和與總數或略有出入，係四捨五入關係，其餘各表同。")
                 .AddSubDefinition(14,DefinitionNodeType.Sub,"2. 本表之各項金額數據以新臺幣「千元」為統計單位。")
                 .AddSubDefinition(15,DefinitionNodeType.Sub,"3. 110學年度資料不含已停辦學校：高美醫護管理專科學校、亞太學校財團法人亞太創意技術學院、南榮學校財團法人南榮科技大學、稻江科技暨管理學院、臺灣觀光學院等5校及110學年度決算尚未報送本部備查學校：和春技術學院1校。"),

                new OpenDataDefinition().BuildRootNode(16, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };
           
            AddVersion("Current", ver109DefinitionList);



            List<IStatDefinition> ver109testDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【私立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"負債金額：","係指【負債金額】，亦即負債總額扣除應付代管資產。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "總資產金額：","係指【總資產金額】，亦即資產總額扣除代管資產淨額。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "負債占總資產比率(%)：","")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"1. 負債占總資產比率＝（負債總額-應付代管資產）／（資產總額－代管資產淨額）")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2. 說明：")
                .AddSelectedSubDefinition("負債占總資產比率(%)：-9",10,DefinitionNodeType.Sub,"(1) 負債占總資產比率是表示負債總額在資產總額中的比重，是測度學校總資產中由債權人提供資金比率的大小。其比率愈高，學校的財務結構愈不安全；比率愈小愈穩健")
                .AddSelectedSubDefinition("負債占總資產比率(%)：-9",11,DefinitionNodeType.Sub,"(2) 因代管資產非屬學校財產，應付代管資產非屬學校負債，故予以扣除。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root, "備註：","")

                 .AddSubDefinition(13,DefinitionNodeType.Sub,"1. 本表細數之和與總數或略有出入，係四捨五入關係。")
                 .AddSubDefinition(14,DefinitionNodeType.Sub,"2. 本表之各項金額數據以新臺幣「千元」為統計單位。")
                 .AddSubDefinition(15,DefinitionNodeType.Sub,"3. 111學年度資料不含已停辦學校：高美醫護管理專科學校、亞太學校財團法人亞太創意技術學院、南榮科技大學、臺灣觀光學院、稻江科技暨管理學院、蘭陽技術學院、和春技術學院等7校及111學年度決算尚未報送本部備查學校：明道大學1校。"),

                new OpenDataDefinition().BuildRootNode(16, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };

            AddVersion("Test", ver109testDefinitionList);
        }
    }
}