using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.StatDefinition
{
    public class MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection : DefinitionCollection
    {
        public MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "教師類別：","係指學校聘任編制外專任教師之【專案教學人員；專業技術人員；專業技術教師】等教師類別。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"編制外專任教師支給數額情形：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.編制外專任教師支給數額之平均支給數額：係指學校聘任「編制外」【專案教學人員；專業技術人員；專業技術教師】之各聘任職級之【教授；副教授；助理教授；講師(聘書職級)】之月支數額：")
                .AddSelectedSubDefinition("編制外專任教師支給數額情形：-7",8,DefinitionNodeType.Sub,"(1)	以「本薪及學術研究加給」組成方式：本薪及學術研究加給(實際支給總額除以支給人數)之合計月支數額。")
                .AddSelectedSubDefinition("編制外專任教師支給數額情形：-7",9,DefinitionNodeType.Sub,"(2)	以「定額」方式：實際支給總額除以支給人數。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2.與公立學校支給數額相較之比率：係指學校編制外各職級教師【平均支給數額】占【公立學校支給數額】之比率，計算後之數值超過100％者，將以100呈現，其中「公立學校」支給數額，簡述如下：")
                .AddSelectedSubDefinition("編制外專任教師支給數額情形：-10",11,DefinitionNodeType.Sub,"(1)	係依公立大專校院編制內各職級教師【教授；副教授；助理教授；講師(聘書職級)】本薪最低一級及學術研究加給之合計月支數額為基準。")
                .AddSelectedSubDefinition("編制外專任教師支給數額情形：-10",12,DefinitionNodeType.Sub,"(2)	依教育部107年2月1日臺教人(四)字第1070018216號函轉行政院核定之各職級教師本薪及學術研究加給支給標準：教授100,165元；副教授80,670元；助理教授70,780元；講師58,135元。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"3.	本表不包括支給下列人員之薪資情形：公立學校教職員退休再任有給職務且支領薪資低於法定基本工資、客座講座教授、依科技部補助計畫及支給標準聘任人員或其他非屬一般薪資範圍(如生活津貼)。"),
                new OpenDataDefinition().BuildRootNode(14, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部人事處】、【教育部高教司】、【教育部技職司】提供，並以每年10月15日為統計基準日。" ),
                new OpenDataDefinition().BuildRootNode(13, DefinitionNodeType.Root,"備註 ：",OpenDataShardDefinition.RemarksCurrency ),

            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}