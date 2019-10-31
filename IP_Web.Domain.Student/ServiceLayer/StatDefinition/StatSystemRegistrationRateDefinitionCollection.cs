using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class StatSystemRegistrationRateDefinitionCollection : DefinitionCollection
    {
        public StatSystemRegistrationRateDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
  new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"日間/進修：","係指【日間部(學制)、進修部(學制)(含在職專班)】"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"學制班別：","係指【五專、二專、二年制大學(二技)、學士班(含四技)、碩士班、博士班、附設進院、附設進專】。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"當學年度各學制總量內核定新生招生名額(A)：","係指經教育部總量內核定當學年度【各學制班別新生招生名額】，不包括各類外加名額。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"當學年度各學制新生保留入學資格人數(B)：","係指當學年度應入學就讀新生，可能因服兵役或其他…等特殊情況向學校申請【保留入學資格者】，並以【各學制班別】呈現；惟學生若屬於前學年度申請保留入學資格者，則不採計。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"當學年度各學制總量內新生招生核定名額之實際註冊人數(C) ：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"1. 係指學校每年10月15日填報教育部總量內核定當學年度新生招生名額之【各學制班別完成實際註冊程序之人數】，包括完成註冊之新生休學人數，但不包括各類外加名額人數、退學學生、當學年度新生保留入學資格者及前學年度新生保留入學資格之復學者。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"2. 本表「實際註冊人數(C)」應≦「總量內核定當學年度新生招生名額(A)」，惟實際註冊人數若有經教育部核定「增額錄取」時，該校「實際註冊人數(C)」得>「總量內核定當學年度新生招生名額(A)」。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"各學制境外(新生)學生實際註冊人數（D）(107學年度新增)：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1.係指學校每年10月15日完成實際註冊之正式學籍之各學制班別【外國學生；僑生；港澳生；大陸地區學生】等境外(新生)學生人數：")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"(1) 外國學生：係指符合「外國學生來臺就學辦法」入學並具正式學籍之外國學生。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"(2) 僑生：係指符合「僑生回國就學及輔導辦法」入學並具正式學籍之僑生。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"(3) 港澳生：係指依「香港澳門居民來臺就學辦法」入學並具正式學籍之港澳學生。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"(4) 大陸地區來臺學生：係指依「大陸地區人民來臺就讀專科以上學校辦法」入學並具正式學籍之大陸地區學生。")

                //.AddSelectedSubDefinition("1.係指學校每年10月15日完成實際註冊之正式學籍之各學制班別【外國學生；僑生；港澳生；大陸地區學生】等境外(新生)學生人數：-13",14,DefinitionNodeType.Sub,"(1) 外國學生：係指符合「外國學生來臺就學辦法」入學並具正式學籍之外國學生。")
                //.AddSelectedSubDefinition("1.係指學校每年10月15日完成實際註冊之正式學籍之各學制班別【外國學生；僑生；港澳生；大陸地區學生】等境外(新生)學生人數：-13",15,DefinitionNodeType.Sub,"(2) 僑生：係指符合「僑生回國就學及輔導辦法」入學並具正式學籍之僑生。")
                //.AddSelectedSubDefinition("1.係指學校每年10月15日完成實際註冊之正式學籍之各學制班別【外國學生；僑生；港澳生；大陸地區學生】等境外(新生)學生人數：-13",16,DefinitionNodeType.Sub,"(3) 港澳生：係指依「香港澳門居民來臺就學辦法」入學並具正式學籍之港澳學生。")
                //.AddSelectedSubDefinition("1.係指學校每年10月15日完成實際註冊之正式學籍之各學制班別【外國學生；僑生；港澳生；大陸地區學生】等境外(新生)學生人數：-13",17,DefinitionNodeType.Sub,"(4) 大陸地區來臺學生：係指依「大陸地區人民來臺就讀專科以上學校辦法」入學並具正式學籍之大陸地區學生。")
                
                .AddSubDefinition(18,DefinitionNodeType.Sub,"2.	本欄資訊自107學年起新增公布「境外學生之實際註冊人數」，但不包括以「一般升學管道」就學之境外學生(外國學生、僑生、港澳生、大陸地區學生)，因其名額屬「總量內新生招生名額」者。"),
                new OpenDataDefinition().BuildRootNode(19,DefinitionNodeType.Root,"當學年度各學制新生註冊率(%)&E=〔(C+D)/(A-B+D)〕*100％：","")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"1.	本表106學年以前各學制班別新生註冊率：係指學校【各學制班別新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】。")
                .AddSubDefinition(21,DefinitionNodeType.Sub,"2.	本表107學年起學制班別新生註冊率：係指學校【各學制班別新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數】。")
                .AddSubDefinition(22,DefinitionNodeType.Sub,"3. 若學校因「增額錄取」因素造成學校實際註冊人數高於核定招生名額，其註冊率超過100％者，將以100％呈現。"),
                new OpenDataDefinition().BuildRootNode(23,DefinitionNodeType.Root,"當學年度學制招生特色說明：","為使學生、家長同時瞭解學校各學制特色，將一併呈現學校各學制【招生特色說明】。"),
                new OpenDataDefinition().BuildRootNode(24,DefinitionNodeType.Root,"備註：","")
                .AddSubDefinition(25,DefinitionNodeType.Sub,"1.	本表104學年度前以【各校日間部各學制之系科所】為公開對象；105學年度起將調整為【各校各學制之系科所】及【各校各學制】為公開對象。")
                .AddSubDefinition(26,DefinitionNodeType.Sub,"2. 103學年度技專校院部分系科所開放高中生申請入學，系統分別計算2種註冊率，1為不含高中生申請入學，2僅含高中生申請入學；104學年度起將不再呈現僅含高中生申請入學之註冊率；105學年度技專校院增納「附設進修學院」及「附設進修專校」註冊情形。")
                .AddSubDefinition(27,DefinitionNodeType.Sub,"3.	本表自107學年度起各學制班別新生註冊率納入實際註冊之境外新生人數進行統計計算。"),
                new OpenDataDefinition().BuildRootNode(28,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學24-1.大學各學制核定招生名額「總量內新生註冊率」統計表」、【教育部技職司技專校院校務資料庫】之「報表2-1-3-2技專校院各學制核定招生名額總量內新生註冊率統計表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}