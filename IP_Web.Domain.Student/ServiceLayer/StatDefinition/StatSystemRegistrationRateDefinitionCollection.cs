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

        protected IStatDefinition StatisticsDescription => new OpenDataDefinition().BuildRootNode(0, DefinitionNodeType.Root, "統計說明", "");

        protected IStatDefinition AcademicYear => new OpenDataDefinition().BuildRootNode(10, DefinitionNodeType.Root, "學年度：", OpenDataShardDefinition.AcademicYearDescription);

        protected IStatDefinition BuildType => new OpenDataDefinition().BuildRootNode(20, DefinitionNodeType.Root, "設立別：", OpenDataShardDefinition.BuildTypeDescription);

        protected IStatDefinition UniversityType => new OpenDataDefinition().BuildRootNode(30, DefinitionNodeType.Root, "學校類別：", OpenDataShardDefinition.UniversityTypeDescription);

        protected IStatDefinition UniversityName => new OpenDataDefinition().BuildRootNode(40, DefinitionNodeType.Root, "學校名稱：", OpenDataShardDefinition.UniversityNameDescription);

        protected IStatDefinition Dns => new OpenDataDefinition().BuildRootNode(50, DefinitionNodeType.Root, "日間/進修：", "係指【日間部(學制)、進修部(學制)(含在職專班)】");

        protected IStatDefinition EduSystem => new OpenDataDefinition().BuildRootNode(60, DefinitionNodeType.Root, "學制班別：", "係指【五專、二專、二年制大學(二技)、學士班(含四技)、碩士班、博士班、附設進院、附設進專】。");
        protected IStatDefinition NewStudentRegistrationQuota => new OpenDataDefinition().BuildRootNode(70, DefinitionNodeType.Root, "當學年度各學制總量內核定新生招生名額(A)：", "")
                .AddSubDefinition(71, DefinitionNodeType.Sub, "1.	係指經教育部總量內核定當學年度【各學制班別新生招生名額】，不包括各類外加名額及各類擴充名額。")
                .AddSubDefinition(72, DefinitionNodeType.Sub, "2.	本欄資訊自112學年度起一般大學博士班依「大學校院博士班考試入學名額流用試辦計畫」為「核定後流用博士班」名額。");
        protected IStatDefinition ReservedRegistrationQuota => new OpenDataDefinition().BuildRootNode(80, DefinitionNodeType.Root, "當學年度各學制新生保留入學資格人數(B)：", "係指當學年度應入學就讀新生，可能因服兵役或其他…等特殊情況向學校申請【保留入學資格者】，並以【各學制班別】呈現；惟學生若屬於前學年度申請保留入學資格者，則不採計。");

        protected IStatDefinition NewStudentActualRegistrationQuota => new OpenDataDefinition().BuildRootNode(90, DefinitionNodeType.Root, "當學年度各學制總量內新生招生核定名額之實際註冊人數(C) ：", "")
                .AddSubDefinition(100, DefinitionNodeType.Sub, "1. 係指學校每年10月15日填報教育部總量內核定當學年度新生招生名額之【各學制班別完成實際註冊程序之人數】，包括完成註冊之新生休學人數，但不包括各類外加名額人數、退學學生、當學年度新生保留入學資格者及前學年度新生保留入學資格之復學者。")
                .AddSubDefinition(110, DefinitionNodeType.Sub, "2. 本表「實際註冊人數(C)」應≦「總量內核定當學年度新生招生名額(A)」，惟實際註冊人數若有經教育部核定「增額錄取」時，該校「實際註冊人數(C)」得>「總量內核定當學年度新生招生名額(A)」。")
                .AddSubDefinition(110, DefinitionNodeType.Sub, "3.	109學年起實際註冊人數含各類擴充名額人數，109學年以擴充「資通訊領域系所」為主；110學年以擴充「半導體、AI、機械領域系所」為主。");

        protected IStatDefinition ForeignRegisterQuota => new OpenDataDefinition().BuildRootNode(120, DefinitionNodeType.Root, "當學年度各學制境外(新生)學生實際註冊人數(D)(107學年度新增)：", "")
                .AddSubDefinition(130, DefinitionNodeType.Sub, "1.係指學校每年10月15日完成實際註冊之正式學籍之各學制班別【外國學生；僑生；港澳生；大陸地區學生】等境外(新生)學生人數：")
                .AddSubDefinition(140, DefinitionNodeType.Sub, "(1) 外國學生：係指符合「外國學生來臺就學辦法」入學並具正式學籍之外國學生。")
                .AddSubDefinition(150, DefinitionNodeType.Sub, "(2) 僑生：係指符合「僑生回國就學及輔導辦法」入學並具正式學籍之僑生。")
                .AddSubDefinition(160, DefinitionNodeType.Sub, "(3) 港澳生：係指依「香港澳門居民來臺就學辦法」入學並具正式學籍之港澳學生。")
                .AddSubDefinition(170, DefinitionNodeType.Sub, "(4) 大陸地區來臺學生：係指依「大陸地區人民來臺就讀專科以上學校辦法」入學並具正式學籍之大陸地區學生。")
                .AddSubDefinition(180, DefinitionNodeType.Sub, "2.	本欄資訊自107學年起新增公布「境外學生之實際註冊人數」，但不包括以「一般升學管道」就學之境外學生(外國學生、僑生、港澳生、大陸地區學生)，因其名額屬「總量內新生招生名額」者。")
                .AddSubDefinition(180, DefinitionNodeType.Sub, "3.	本欄資訊自112學年起增納「重點產業領域擴大招收僑生港澳學生及外國學生實施計畫」之「國際專修部-華語先修生」。");

        protected IStatDefinition NewStudentRegistrationRate => new OpenDataDefinition().BuildRootNode(190, DefinitionNodeType.Root, "當學年度各學制新生註冊率(%)&E=〔(C+D)/(A-B+D)〕*100％：", "")
                .AddSubDefinition(200, DefinitionNodeType.Sub, "1.	本表 106 學年以前各學制班別新生註冊率：係指學校【各學制班別新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】。")
                .AddSubDefinition(210, DefinitionNodeType.Sub, "2.	107-108 學年各學制班別新生註冊率：係指學校【各學制班別新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者) + 境外生實際註冊人數／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數】。")
                .AddSubDefinition(220, DefinitionNodeType.Sub, "3.	109 學年起各學制新生註冊率：係指學校【各學制新生實際註冊人數(含各類擴充，不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數(D)／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數(D)】。")
                .AddSubDefinition(220, DefinitionNodeType.Sub, "4.	各類擴充名額人數，109學年以擴充「資通訊領域系所」為主；110學年以擴充「半導體、AI、機械領域系所」為主。")
                .AddSubDefinition(220, DefinitionNodeType.Sub, "5.	若學校因「增額錄取」或「各類擴充」等因素造成學校實際註冊人數高於核定招生名額，其註冊率超過 100％者，將以 100％呈現。");

        protected IStatDefinition Feature => new OpenDataDefinition().BuildRootNode(230, DefinitionNodeType.Root, "當年度各學制招生特色說明：", "為使學生、家長同時瞭解學校各學制特色，將一併呈現學校各學制【招生特色說明】。");

        protected IStatDefinition Comment => new OpenDataDefinition().BuildRootNode(240, DefinitionNodeType.Root, "備註：", "")
                .AddSubDefinition(250, DefinitionNodeType.Sub, "1.	本表 104 學年度前以【各校日間部各學制之系科所】為公開對象；105 學年度起將調整為【各校各學制之系科所】及【各校各學制】為公開對象。")
                .AddSubDefinition(260, DefinitionNodeType.Sub, "2.	103 學年度技專校院部分系科所開放高中生申請入學，系統分別計算 2 種註冊率，1 為不含高中生申請入學，2 僅含高中生申請入學；104 學年度起將不再呈現僅含高中生申請入學之註冊率；105 學年度技專校院增納「附設進修學院」及「附設進修專校」註冊情形。")
                .AddSubDefinition(270, DefinitionNodeType.Sub, "3.	本表自 107 學年度起各學制班別新生註冊率納入實際註冊之境外新生人數進行統計計算。")
                .AddSubDefinition(280, DefinitionNodeType.Sub, "4.	108/11/8「專科學校夜間部設立辦法」修正為「專科學校進修部設立變更停辦辦法」，依規定本部核定所設之專科進修學校及夜間部轉型為進修部，故自109學年度起無「附設進專」學制資料。");

        protected IStatDefinition Resource => new OpenDataDefinition().BuildRootNode(290, DefinitionNodeType.Root, "資料來源 ：", "資料由【教育部高教司大學校院校務資料庫】之「學24-1.大學各學制核定招生名額「總量內新生註冊率」統計表」、【教育部技職司技專校院校務資料庫】之「報表2-1-3-2技專校院各學制核定招生名額總量內新生註冊率統計表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。");

        public StatSystemRegistrationRateDefinitionCollection()
        {
            AddVersion("Current", CreateTestVersionDefinition);
        }

        private List<IStatDefinition> CreateCurrentVersionDefinition=>  new List<IStatDefinition>
            {
                StatisticsDescription,
                AcademicYear,
                BuildType,
                UniversityType,
                UniversityName,
                Dns,
                EduSystem,
                NewStudentRegistrationQuota,
                ReservedRegistrationQuota,
                NewStudentActualRegistrationQuota,
                ForeignRegisterQuota,
                NewStudentRegistrationRate,
                Feature,
                Comment,
                Resource,
            };

        protected IStatDefinition TestNewStudentRegisterQuota
        {
            get
            {
                NewStudentRegistrationQuota.Content = "係指經教育部總量內核定當學年度【各學制班別新生招生名額】，不包括各類外加名額及各類擴充名額。";
                return NewStudentRegistrationQuota;
            }
        }

        protected IStatDefinition TestNewStudentActualRegisterQuota => NewStudentActualRegistrationQuota;
          

        protected IStatDefinition TestNewStudentRegistrationRate => new OpenDataDefinition().BuildRootNode(190, DefinitionNodeType.Root, "當學年度各學制新生註冊率(%)&E=〔(C+D)/(A-B+D)〕*100％：", "")
               .AddSubDefinition(200, DefinitionNodeType.Sub, "1.	本表106學年以前各學制班別新生註冊率：係指學校【各學制班別新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】。")
               .AddSubDefinition(210, DefinitionNodeType.Sub, "2.	107-108學年各學制班別新生註冊率：係指學校【各學制班別新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數】。")
               .AddSubDefinition(220, DefinitionNodeType.Sub, "3.	109學年起各學制新生註冊率：係指學校【各學制新生實際註冊人數(含各類擴充，不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數(D)／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數(D)】。")
               .AddSubDefinition(221, DefinitionNodeType.Sub, "4.	各類擴充名額人數，109學年以擴充「資通訊領域系所」為主；110學年以擴充「半導體、AI、機械領域系所」為主。")
               .AddSubDefinition(221, DefinitionNodeType.Sub, "5.	若學校因「增額錄取」或「各類擴充」等因素造成學校實際註冊人數高於核定招生名額，其註冊率超過100％者，將以100％呈現。");

        private List<IStatDefinition> CreateTestVersionDefinition=> new List<IStatDefinition>()
            {
                StatisticsDescription,
                AcademicYear,
                BuildType,
                UniversityType,
                UniversityName,
                Dns,
                EduSystem,
                TestNewStudentRegisterQuota,
                ReservedRegistrationQuota,
                TestNewStudentActualRegisterQuota,
                ForeignRegisterQuota,
                TestNewStudentRegistrationRate,
                Feature,
                Comment,
                Resource
            };
    }
}