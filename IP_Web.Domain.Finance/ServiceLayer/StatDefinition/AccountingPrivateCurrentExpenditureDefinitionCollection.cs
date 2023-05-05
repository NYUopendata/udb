using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.StatDefinition
{
    public class AccountingPrivateCurrentExpenditureDefinitionCollection : DefinitionCollection
    {
        public AccountingPrivateCurrentExpenditureDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【私立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"各項經常支出情形：","")
                .AddSubDefinition(6,DefinitionNodeType.Sub,"1. 係指人事費支出(含退休撫卹+超額年金)、業務費(不含折舊及攤銷)、折舊及攤銷、獎學金支出、補助弱勢清寒學生之助學性支出、建築物及設備之維護費用、利息費用、(各項投資、基金及附屬機構損失)、其他校務支出及合計。")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"2. 業務費係學校處理一般事務所需之各項費用，包括行政及教學所需之文具、紙張、印刷、郵電、水電、運費、差旅費、租金、保險費、燃料、物品、公關、慶典福利、研究訓練、進修補助及各項雜支等屬之。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"3.	其他校務支出主要為學校試務費、財產交易短絀、雜項支出與董事會之出席及交通費等。自107學年度起配合「學校財團法人及所設私立學校會計制度之一致規定」修正，其他校務支出項下包含銷貨成本項目。"),
                new OpenDataDefinition().BuildRootNode(9, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，以學校每年報送之決算資料為基礎公告。" ),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root, "備註：","本表之各項金額數據以新臺幣「千元」為統計單位。"),
              
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "備註：","")
                 .AddSubDefinition(10,DefinitionNodeType.Sub,"1. 本表之各項金額數據以新臺幣「千元」為統計單位。")
                 .AddSubDefinition(12,DefinitionNodeType.Sub,"2. 110學年度資料不含已停辦學校：高美醫護管理專科學校、亞太學校財團法人亞太創意技術學院、南榮學校財團法人南榮科技大學、稻江科技暨管理學院、臺灣觀光學院等5校及110學年度決算尚未報送本部備查學校：和春技術學院1校。"),

            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}