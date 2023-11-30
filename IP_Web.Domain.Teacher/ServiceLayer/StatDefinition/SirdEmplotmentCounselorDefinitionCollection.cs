using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.StatDefinition
{
    public class SirdEmplotmentCounselorDefinitionCollection : DefinitionCollection
    {
        public SirdEmplotmentCounselorDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：","係指【學年度】為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"輔導人員數：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"輔導人員：係指學校聘任「具專業證照」之【專任；兼任】輔導人員(以「員額」統計)，其工作內容主要以輔助、引導、扶助、幫助學生為主，其中：")
                .AddSelectedSubDefinition("輔導人員數：-7",8,DefinitionNodeType.Sub,"(1) 輔導人員具專業證照：係指經國家考試合格，取得諮商輔導、心理及社工等相關專業證照者(例如心理師證照、社工師證照…等)。")
                .AddSelectedSubDefinition("輔導人員數：-7",9,DefinitionNodeType.Sub,"(2) 若為約聘僱之輔導人員其聘期連續達1年(含)以上，始得列計。")
                .AddSelectedSubDefinition("輔導人員數：-7",10,DefinitionNodeType.Sub,"(3) 校內專任教師擔任輔導工作者，認列為「兼任」輔導人員。")
                .AddSelectedSubDefinition("輔導人員數：-7",11,DefinitionNodeType.Sub,"(4) 若為班級導師或協助學生辦理就學貸款、學雜費減免等行政事務人員或軍訓教官，皆不列入統計。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"就業輔導人員數 ：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"就業輔導人員數：係指學校聘任「具專業證照」擔任就業輔導室(組)或生涯發展室(組)…等單位之就業輔導人員(以「員額」統計)，其中：")
                .AddSelectedSubDefinition("就業輔導人員數 ：-13",14,DefinitionNodeType.Sub,"(1) 就業輔導人員具專業證照：係指經國家考試合格，取得諮商輔導、心理及社工等相關專業證照者(例如就業輔導員乙級證照、心理師證照、社工師證照…等)。")
                .AddSelectedSubDefinition("就業輔導人員數 ：-13",15,DefinitionNodeType.Sub,"(2) 若為約聘僱之輔導人員其聘期連續達1年(含)以上，始得列計。")
                .AddSelectedSubDefinition("就業輔導人員數 ：-13",16,DefinitionNodeType.Sub,"(3) 校內專任教師擔任就業輔導相關工作，將認列為「兼任」就業輔導人員。")
                .AddSelectedSubDefinition("就業輔導人員數 ：-13",17,DefinitionNodeType.Sub,"(4) 學校軍訓教官、班級導師、工讀或臨時就業輔導人員，皆不列入統計。"),
                new OpenDataDefinition().BuildRootNode(18, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「職3.學生輔導人員統計表」、【教育部技職司技專校院校務資料庫】之「表7-2.學校學生輔導資料表」提供，每年3月及10月統計前一學期資料。" ),
            };
            AddVersion("Current", currentDefinitionList);

            List<IStatDefinition> testDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：","係指【學年度】為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"輔導人員數：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"輔導人員：係指學校聘任「具專業證照」之【專任、兼任】輔導人員(以「員額」統計)，其工作內容主要為協助發展性輔導、介入性輔導或處遇性輔導之三級輔導，其中：")
                .AddSelectedSubDefinition("輔導人員數：-7",8,DefinitionNodeType.Sub,"(1) 輔導人員具專業證照：係指經國家考試合格，取得諮商心理師、臨床心理師及社會工作師證書。")
                .AddSelectedSubDefinition("輔導人員數：-7",9,DefinitionNodeType.Sub,"(2) 若為約聘僱之輔導人員其聘期連續達1年(含)以上，始得列計。")
                .AddSelectedSubDefinition("輔導人員數：-7",10,DefinitionNodeType.Sub,"(3) 校內專任教師擔任輔導工作者，認列為「兼任」輔導人員。")
                .AddSelectedSubDefinition("輔導人員數：-7",11,DefinitionNodeType.Sub,"(4) 若為班級導師或協助學生辦理就學貸款、學雜費減免等行政事務人員或軍訓教官，皆不列入統計。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"就業輔導人員數 ：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"就業輔導人員數：係指學校聘任「具專業證照」擔任就業輔導室(組)或生涯發展室(組)…等單位之就業輔導人員(以「員額」統計)，其中：")
                .AddSelectedSubDefinition("就業輔導人員數 ：-13",14,DefinitionNodeType.Sub,"(1) 就業輔導人員具專業證照：係指經國家考試合格，取得諮商輔導、心理及社工等相關專業證照者(例如就業輔導員乙級證照、心理師證照、社工師證照…等)。")
                .AddSelectedSubDefinition("就業輔導人員數 ：-13",15,DefinitionNodeType.Sub,"(2) 若為約聘僱之輔導人員其聘期連續達1年(含)以上，始得列計。")
                .AddSelectedSubDefinition("就業輔導人員數 ：-13",16,DefinitionNodeType.Sub,"(3) 校內專任教師擔任就業輔導相關工作，將認列為「兼任」就業輔導人員。")
                .AddSelectedSubDefinition("就業輔導人員數 ：-13",17,DefinitionNodeType.Sub,"(4) 學校軍訓教官、班級導師、工讀或臨時就業輔導人員，皆不列入統計。"),
                new OpenDataDefinition().BuildRootNode(18, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「職3.學生輔導人員統計表」、【教育部技職司技專校院校務資料庫】之「表7-2 學校學生輔導資料表」提供，每年3月及10月統計前一學期資料。" ),
            };
            AddVersion("Test", testDefinitionList);
        }
    }
}