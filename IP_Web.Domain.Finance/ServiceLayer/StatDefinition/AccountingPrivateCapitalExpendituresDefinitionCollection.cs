using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.StatDefinition
{
    public class AccountingPrivateCapitalExpendituresDefinitionCollection : DefinitionCollection
    {
        public AccountingPrivateCapitalExpendituresDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"年度別",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"各項資本支出情形：","係指機械儀器及設備、圖書及博物、無形資產、土地及土地改良物、房屋及建築、其他動產及不動產及合計。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.本表之各項金額數據以新臺幣「千元」為統計單位。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"2.	105學年度決算尚未備查者：明道大學。106學年度決算尚未備查者：明道大學、亞太學校財團法人亞太創意技術學院。"),
                new OpenDataDefinition().BuildRootNode(9, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，以學校每年報送之決算資料為基礎公告。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}