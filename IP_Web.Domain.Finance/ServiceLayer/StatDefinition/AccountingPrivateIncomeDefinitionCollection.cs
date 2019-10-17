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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"各項收入情形：","係指國立學校【學雜費收入】，其中不包括學雜費減免金額。")
                .AddSubDefinition(6,DefinitionNodeType.Sub,"1. 係指學校之學雜費收入、推廣及產學收入、補助收入、受贈收入、利息收入、投資、基金及附屬機構收益及其他收入等分類及合計。")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"2. 其他收入係指主要為試務費收入、住宿費收入及財產交易賸餘等收入。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "學雜費收入占總收入之比率(%)：","係指學校【學雜費收入占總收入比率】，係指學校收入來源中，仰賴學雜費收入之比率，其比率愈高，將顯示學校越容易受學生招生情形，影響學校整體收入。"),
                new OpenDataDefinition().BuildRootNode(9, DefinitionNodeType.Root,"資料來源 ：","資料來源：資料由【教育部會計處】提供，以學校每年報送之決算資料為基礎公告。" ),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"1.本表之各項金額數據以新臺幣「千元」為統計單位。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"2.	105學年度決算尚未備查者：明道大學。106學年度決算尚未備查者：明道大學、亞太學校財團法人亞太創意技術學院。")
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}