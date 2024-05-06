using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.StatDefinition
{
    public class AccountingPrivateIncomeDefinitionCollection : DefinitionCollection
    {
        public AccountingPrivateIncomeDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【私立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"各項收入情形：","")
                .AddSubDefinition(6,DefinitionNodeType.Sub,"1. 係指學校之學雜費收入、推廣及產學收入、補助收入、受贈收入、利息收入、投資、基金及附屬機構收益及其他收入等分類及合計。")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"2.	其他收入係指主要為試務費收入、住宿費收入及財產交易賸餘等收入。自107學年度起配合「學校財團法人及所設私立學校會計制度之一致規定」修正，其他收入項下包含銷貨收入項目。"),
                //new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "學雜費收入占總收入之比率(%)：","係指學校【學雜費收入占總收入比率】，係指學校收入來源中，仰賴學雜費收入之比率，其比率愈高，將顯示學校越容易受學生招生情形，影響學校整體收入。"),

                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(6,DefinitionNodeType.Sub,"1.	本表之各項金額數據以新臺幣「千元」為統計單位。")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"2.	111學年度資料不含已停辦學校：高美醫護管理專科學校、亞太學校財團法人亞太創意技術學院、臺灣觀光學院、稻江科技暨管理學院、蘭陽技術學院等5校、決算退還請其重報尚未備查之台灣首府大學、南榮科技大學2校，及111學年度決算尚未報送本部備查學校：和春技術學院、明道大學2校。"),
                new OpenDataDefinition().BuildRootNode(8, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，以學校每年報送之決算資料為基礎公告。" ),


                  };
            AddVersion("Current", currentDefinitionList);
        }
    }
}