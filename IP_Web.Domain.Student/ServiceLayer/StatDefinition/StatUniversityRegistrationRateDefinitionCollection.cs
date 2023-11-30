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
           
            List<IStatDefinition> current109DefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),

                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"當學年度全校總量內核定新生招生名額(A)：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"係指經教育部總量內核定當學年度【全校新生招生名額】，不包括各類外加名額及各類擴充名額。"),

                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root,"當學年度全校新生保留入學資格人數(B)：","係指當學年度應入學就讀新生，可能因服兵役或其他…等特殊情況向學校申請【保留入學資格者】，並以【全校】呈現；惟學生若屬於前學年度申請保留入學資格者，則不採計。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root,"當學年度全校總量內新生招生核定名額之實際註冊人數(C) ：","")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"1. 係指學校每年10月15日填報教育部總量內核定當學年度新生招生名額之【全校完成實際註冊程序之人數】，包括完成註冊之新生休學人數，但不包括各類外加名額人數、退學學生、當學年度新生保留入學資格者及前學年度新生保留入學資格之復學者。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"2. 本表「實際註冊人數(C)」應≦「總量內核定當學年度新生招生名額(A)」，惟實際註冊人數若有經教育部核定「增額錄取」時，該校「實際註冊人數(C)」得>「總量內核定當學年度新生招生名額(A)」。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"3. 109學年起實際註冊人數含各類擴充名額人數，109學年以擴充「資通訊領域系所」為主；110學年以擴充「半導體、AI、機械領域系所」為主。"),
                new OpenDataDefinition().BuildRootNode(15,DefinitionNodeType.Root,"當學年度全校境外(新生)學生實際註冊人數(D)(107學年度新增)：","")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"1. 係指學校當學年度依相關就學辦法來臺就學，且於每年10月15日完成實際註冊之正式學籍全校【外國學生；僑生；港澳生；大陸地區學生】境外(新生)學生人數。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"2. 本欄資訊自107學年起新增公布「境外學生之實際註冊人數」，但不包括以「一般升學管道」就學之境外學生(外國學生、僑生、港澳生、大陸地區學生)，因其名額屬「總量內新生招生名額」者。"),
                new OpenDataDefinition().BuildRootNode(19,DefinitionNodeType.Root,"當學年度全校新生註冊率(%)&E=〔(C+D)/(A-B+D)〕*100％：","")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"1. 106學年以前全校新生註冊率：係指學校【全校新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】。")
                .AddSubDefinition(21,DefinitionNodeType.Sub,"2. 107-108學年全校新生註冊率：係指學校【全校新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數(D)／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數(D)】。")
                .AddSubDefinition(22,DefinitionNodeType.Sub,"3.	109學年起全校新生註冊率：係指學校【全校新生實際註冊人數(含各類擴充，不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數(D)／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數(D)】。")
                .AddSubDefinition(23,DefinitionNodeType.Sub,"4.	各類擴充名額人數，109學年以擴充「資通訊領域系所」為主；110學年以擴充「半導體、AI、機械領域系所」為主。")
                .AddSubDefinition(24,DefinitionNodeType.Sub,"5.	若學校因「增額錄取」或「各類擴充」等因素造成學校實際註冊人數高於核定招生名額，其註冊率超過100％者，將以100％呈現。"),
                new OpenDataDefinition().BuildRootNode(25,DefinitionNodeType.Root,"當學年度全校招生特色說明：","為使學生、家長同時瞭解學校各學制特色，將一併呈現學校整體【招生特色說明】。"),
                new OpenDataDefinition().BuildRootNode(26,DefinitionNodeType.Root,"備註：","本表自107學年度起全校新生註冊率納入實際註冊之境外新生人數進行統計計算。"),
                new OpenDataDefinition().BuildRootNode(27,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學24-2.大學核定招生名額「總量內新生註冊率」統計表」、【教育部技職司技專校院校務資料庫】之「報表2-1-3-3技專校院招生名額總量內新生註冊率統計表」產出，並由【教育部統計處】提供，以每年10月15日為統計基準日。"),
            };
            
            AddVersion("Current", current109DefinitionList);



            List<IStatDefinition> testDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),

                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"當學年度全校總量內核定新生招生名額(A)：","")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"1.	係指經教育部總量內核定當學年度【全校新生招生名額】，不包括各類外加名額及各類擴充名額。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2.	本欄資訊自112學年度起一般大學博士班依「大學校院博士班考試入學名額流用試辦計畫」為「核定後流用博士班」名額。"),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root,"當學年度全校新生保留入學資格人數(B)：","係指當學年度應入學就讀新生，可能因服兵役或其他…等特殊情況向學校申請【保留入學資格者】，並以【全校】呈現；惟學生若屬於前學年度申請保留入學資格者，則不採計。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root,"當學年度全校總量內新生招生核定名額之實際註冊人數(C) ：","")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"1. 係指學校每年10月15日填報教育部總量內核定當學年度新生招生名額之【全校完成實際註冊程序之人數】，包括完成註冊之新生休學人數，但不包括各類外加名額人數、退學學生、當學年度新生保留入學資格者及前學年度新生保留入學資格之復學者。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"2. 本表「實際註冊人數(C)」應≦「總量內核定當學年度新生招生名額(A)」，惟實際註冊人數若有經教育部核定「增額錄取」時，該校「實際註冊人數(C)」得>「總量內核定當學年度新生招生名額(A)」。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"3. 109學年起實際註冊人數含各類擴充名額人數，109學年以擴充「資通訊領域系所」為主；110學年以擴充「半導體、AI、機械領域系所」為主。"),
                new OpenDataDefinition().BuildRootNode(15,DefinitionNodeType.Root,"當學年度全校境外(新生)學生實際註冊人數(D)(107學年度新增)：","")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"1. 係指學校當學年度依相關就學辦法來臺就學，且於每年10月15日完成實際註冊之正式學籍全校【外國學生；僑生；港澳生；大陸地區學生】境外(新生)學生人數。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"2. 本欄資訊自107學年起新增公布「境外學生之實際註冊人數」，但不包括以「一般升學管道」就學之境外學生(外國學生、僑生、港澳生、大陸地區學生)，因其名額屬「總量內新生招生名額」者。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"3.	本欄資訊自112學年起增納「重點產業領域擴大招收僑生港澳學生及外國學生實施計畫」之「國際專修部-華語先修生」。"),
                new OpenDataDefinition().BuildRootNode(19,DefinitionNodeType.Root,"當學年度全校新生註冊率(%)&E=〔(C+D)/(A-B+D)〕*100％：","")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"1. 106學年以前全校新生註冊率：係指學校【全校新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】。")
                .AddSubDefinition(21,DefinitionNodeType.Sub,"2. 107-108學年全校新生註冊率：係指學校【全校新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數(D)／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數(D)】。")
                .AddSubDefinition(22,DefinitionNodeType.Sub,"3.	109學年起全校新生註冊率：係指學校【全校新生實際註冊人數(含各類擴充，不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數(D)／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數(D)】。")
                .AddSubDefinition(23,DefinitionNodeType.Sub,"4.	各類擴充名額人數，109學年以擴充「資通訊領域系所」為主；110學年以擴充「半導體、AI、機械領域系所」為主。")
                .AddSubDefinition(24,DefinitionNodeType.Sub,"5.	若學校因「增額錄取」或「各類擴充」等因素造成學校實際註冊人數高於核定招生名額，其註冊率超過100％者，將以100％呈現。"),
                new OpenDataDefinition().BuildRootNode(25,DefinitionNodeType.Root,"當學年度全校招生特色說明：","為使學生、家長同時瞭解學校各學制特色，將一併呈現學校整體【招生特色說明】。"),
                new OpenDataDefinition().BuildRootNode(26,DefinitionNodeType.Root,"備註：","本表自107學年度起全校新生註冊率納入實際註冊之境外新生人數進行統計計算。"),
                new OpenDataDefinition().BuildRootNode(27,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學24-2.大學核定招生名額「總量內新生註冊率」統計表」、【教育部技職司技專校院校務資料庫】之「報表2-1-3-3技專校院招生名額總量內新生註冊率統計表」產出，並由【教育部統計處】提供，以每年10月15日為統計基準日。"),
            };

            AddVersion("Test", testDefinitionList);

        }
    }
}