using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class StatUniversityRegistrationRateDefinitionCollection : DefinitionCollection
    {
        public StatUniversityRegistrationRateDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
  new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"當學年度全校總量內核定新生招生名額(A)：","係指經教育部總量內核定當學年度【全校新生招生名額】，不包括各類外加名額。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"當學年度全校新生保留入學資格人數(B)：","係指當學年度應入學就讀新生，可能因服兵役或其他…等特殊情況向學校申請【保留入學資格者】，並以【全校】呈現；惟學生若屬於前學年度申請保留入學資格者，則不採計。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"當學年度全校總量內新生招生核定名額之實際註冊人數(C) ：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"1. 係指學校每年10月15日填報教育部總量內核定當學年度新生招生名額之【全校完成實際註冊程序之人數】，包括完成註冊之新生休學人數，但不包括各類外加名額人數、退學學生、當學年度新生保留入學資格者及前學年度新生保留入學資格之復學者。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"2. 本表「實際註冊人數(C)」應≦「總量內核定當學年度新生招生名額(A)」，惟實際註冊人數若有經教育部核定「增額錄取」時，該校「實際註冊人數(C)」得>「總量內核定當學年度新生招生名額(A)」。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"當學年度全校境外(新生)學生實際註冊人數(D)(107學年度新增)：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1. 係指學校當學年度依相關就學辦法來臺就學，且於每年10月15日完成實際註冊之正式學籍全校【外國學生；僑生；港澳生；大陸地區學生】境外(新生)學生人數。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"2. 本欄資訊自107學年起新增公布「境外學生之實際註冊人數」，但不包括以「一般升學管道」就學之境外學生(外國學生、僑生、港澳生、大陸地區學生)，因其名額屬「總量內新生招生名額」者。"),
                new OpenDataDefinition().BuildRootNode(15,DefinitionNodeType.Root,"當學年度全校新生註冊率(%)&E=〔(C+D)/(A-B+D)〕*100％：","")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"1. 106學年以前全校新生註冊率：係指學校【全校新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"2. 107學年起全校新生註冊率：係指學校【全校新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數(D)／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數(D)】。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"3. 若學校因「增額錄取」因素造成學校實際註冊人數高於核定招生名額，其註冊率超過100％者，將以100％呈現。"),
                new OpenDataDefinition().BuildRootNode(19,DefinitionNodeType.Root,"當學年度全校招生特色說明：","為使學生、家長同時瞭解學校各學制特色，將一併呈現學校整體【招生特色說明】。"),
                new OpenDataDefinition().BuildRootNode(20,DefinitionNodeType.Root,"備註：","本表自107學年度起全校新生註冊率納入實際註冊之境外新生人數進行統計計算。"),
                new OpenDataDefinition().BuildRootNode(21,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學24-2.大學核定招生名額「總量內新生註冊率」統計表」、【教育部技職司技專校院校務資料庫】之「報表2-1-3-3技專校院招生名額總量內新生註冊率統計表」產出，並由【教育部統計處】提供，以每年10月15日為統計基準日。"),
            };
            List<IStatDefinition> current109DefinitionList = new List<IStatDefinition>
            {
  new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"當學年度全校總量內核定新生招生名額(A)：","係指經教育部總量內核定當學年度【全校新生招生名額】，不包括各類外加名額及各類擴充名額。。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"當學年度全校新生保留入學資格人數(B)：","係指當學年度應入學就讀新生，可能因服兵役或其他…等特殊情況向學校申請【保留入學資格者】，並以【全校】呈現；惟學生若屬於前學年度申請保留入學資格者，則不採計。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"當學年度全校總量內新生招生核定名額之實際註冊人數(C) ：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"1. 係指學校每年10月15日填報教育部總量內核定當學年度新生招生名額之【全校完成實際註冊程序之人數】，包括完成註冊之新生休學人數，但不包括各類外加名額人數、退學學生、當學年度新生保留入學資格者及前學年度新生保留入學資格之復學者。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"2. 本表「實際註冊人數(C)」應≦「總量內核定當學年度新生招生名額(A)」，惟實際註冊人數若有經教育部核定「增額錄取」時，該校「實際註冊人數(C)」得>「總量內核定當學年度新生招生名額(A)」。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"3.	109學年實際註冊人數含資通訊擴充名額之實際註冊人數。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"當學年度全校境外(新生)學生實際註冊人數(D)(107學年度新增)：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1. 係指學校當學年度依相關就學辦法來臺就學，且於每年10月15日完成實際註冊之正式學籍全校【外國學生；僑生；港澳生；大陸地區學生】境外(新生)學生人數。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"2. 本欄資訊自107學年起新增公布「境外學生之實際註冊人數」，但不包括以「一般升學管道」就學之境外學生(外國學生、僑生、港澳生、大陸地區學生)，因其名額屬「總量內新生招生名額」者。"),
                new OpenDataDefinition().BuildRootNode(15,DefinitionNodeType.Root,"當學年度全校新生註冊率(%)&E=〔(C+D)/(A-B+D)〕*100％：","")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"1. 106學年以前全校新生註冊率：係指學校【全校新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"2. 107-108學年全校新生註冊率：係指學校【全校新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數(D)／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數(D)】。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"3.	109學年全校新生註冊率：係指學校【全校新生實際註冊人數(含資通訊擴充，不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數(D)／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數(D)】。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"4. 若學校因「增額錄取」或「資通訊擴充」等因素造成學校實際註冊人數高於核定招生名額，其註冊率超過100％者，將以100％呈現。"),
                new OpenDataDefinition().BuildRootNode(19,DefinitionNodeType.Root,"當學年度全校招生特色說明：","為使學生、家長同時瞭解學校各學制特色，將一併呈現學校整體【招生特色說明】。"),
                new OpenDataDefinition().BuildRootNode(20,DefinitionNodeType.Root,"備註：","本表自107學年度起全校新生註冊率納入實際註冊之境外新生人數進行統計計算。"),
                new OpenDataDefinition().BuildRootNode(21,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學24-2.大學核定招生名額「總量內新生註冊率」統計表」、【教育部技職司技專校院校務資料庫】之「報表2-1-3-3技專校院招生名額總量內新生註冊率統計表」產出，並由【教育部統計處】提供，以每年10月15日為統計基準日。"),
            };
            AddVersion("Current", currentDefinitionList);
            AddVersion("Test", current109DefinitionList);
        }
    }
}