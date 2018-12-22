using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Student.OpenData.PageParameter;
using IP_Web.ReportBase.PageParameter;
using IP_Web.Service.Student.OpenData.ToruCard;
using System.Web;

namespace IP_Web.Service.Student.OpenData
{
    public class StatSystemRegistrationRateService : FilterService<StatSystemRegistrationRateViewModel, OPENDATA_STAT_SYSTEM_REGISTRATION_RATE_STATISTICS_REPORT_VIEW, StatSystemRegistrationRate>, IStatSystemRegistrationRateService
    {
        public StatSystemRegistrationRateService()
            : this(new StatSystemRegistrationRate())
        {
        }

        public StatSystemRegistrationRateService(StatSystemRegistrationRate obj)
            : base(obj)
        { }

        //public override StatSystemRegistrationRateViewModel GetSingle(string pk)
        //{
        //    StatSystemRegistrationRateViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
        //    return model;
        //}

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、日間/進修：係指【日間部(學制)、進修部(學制)(含在職專班)】"
                                                      , "六、學制班別：係指【五專、二專、二年制大學(二技)、學士班(含四技)、碩士班、博士班、附設進院、附設進專】。"
                                                      , "七、當學年度各學制總量內核定新生招生名額(A)：係指經教育部總量內核定當學年度【各學制班別新生招生名額】，不包括各類外加名額。"
                                                      , "八、當學年度各學制新生保留入學資格人數(B) ： 係指當學年度應入學就讀新生，可能因服兵役或其他…等特殊情況向學校申請【保留入學資格者】，並以【各學制班別】呈現；惟學生若屬於前學年度申請保留入學資格者，則不採計。"
                                                      , "九、當學年度各學制總量內新生招生核定名額之實際註冊人數(C)："
                                                      , "1.	係指學校每年10月15日填報教育部總量內核定當學年度新生招生名額之【各學制班別完成實際註冊程序之人數】，包括完成註冊之新生休學人數，但不包括各類外加名額人數、退學學生、當學年度新生保留入學資格者及前學年度新生保留入學資格之復學者。"
                                                      , "2.	本表「實際註冊人數(C)」應≦「總量內核定當學年度新生招生名額(A)」，惟實際註冊人數若有經教育部核定「增額錄取」時，該校「實際註冊人數(C)」得>「總量內核定當學年度新生招生名額(A)」。"
                                                      , "十、當學年度各學制境外(新生)學生實際註冊人數（D）(107學年度新增)："
                                                      ,"1.	係指學校每年10月15日完成實際註冊之正式學籍之各學制班別【外國學生；僑生；港澳生；大陸地區學生】等境外(新生)學生人數："
                                                      ,"(1) 外國學生：係指符合「外國學生來臺就學辦法」入學並具正式學籍之外國學生。"
                                                      ,"(2) 僑生：係指符合「僑生回國就學及輔導辦法」入學並具正式學籍之僑生。"
                                                      ,"(3) 港澳生：係指依「香港澳門居民來臺就學辦法」入學並具正式學籍之港澳學生。"
                                                      ,"(4) 大陸地區來臺學生：係指依「大陸地區人民來臺就讀專科以上學校辦法」入學並具正式學籍之大陸地區學生。"
                                                      ,"2.	本欄資訊自107學年起新增公布「境外學生之實際註冊人數」，但不包括以「一般升學管道」就學之境外學生(外國學生、僑生、港澳生、大陸地區學生)，因其名額屬「總量內新生招生名額」者。"
                                                      , "十一、當學年度各學制新生註冊率(%)E=〔(C+D)/(A-B+D)〕*100％："
                                                      , "1.	本表106學年以前各學制班別新生註冊率：係指學校【各學制班別新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】。"
                                                      ,"2.	本表107學年起學制班別新生註冊率：係指學校【各學制班別新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數】。"
                                                      , "3. 若學校因「增額錄取」因素造成學校實際註冊人數高於核定招生名額，其註冊率超過100％者，將以100％呈現。"
                                                      , "十二、學制招生特色說明 ： 為使學生、家長同時瞭解學校各學制特色，將一併呈現學校各學制【招生特色說明】。"
                                                      , "十三、備註："
                                                      , "1.	本表104學年度前以【各校日間部各學制之系科所】為公開對象；105學年度起將調整為【各校各學制之系科所】及【各校各學制】為公開對象。"
                                                      , "2. 103學年度技專校院部分系科所開放高中生申請入學，系統分別計算2種註冊率，1為不含高中生申請入學，2僅含高中生申請入學；104學年度起將不再呈現僅含高中生申請入學之註冊率；105學年度技專校院增納「附設進修學院」及「附設進修專校」註冊情形。"
                                                      ,"3.	本表自107學年度起各學制班別新生註冊率納入實際註冊之境外新生人數進行統計計算。"
                                                      , "十四、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學24-1.大學各學制核定招生名額「總量內新生註冊率」統計表」、【教育部技職司技專校院校務資料庫】之「報表2-1-3-2技專校院各學制核定招生名額總量內新生註冊率統計表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、日間/進修：係指【日間部(學制)、進修部(學制)(含在職專班)】"
                                                      , "六、學制班別：係指【五專、二專、二年制大學(二技)、學士班(含四技)、碩士班、博士班、附設進院、附設進專】。"
                                                      , "七、當學年度各學制總量內核定新生招生名額(A)：係指經教育部總量內核定當學年度【各學制班別新生招生名額】，不包括各類外加名額。"
                                                      , "八、當學年度各學制新生保留入學資格人數(B) ： 係指當學年度應入學就讀新生，可能因服兵役或其他…等特殊情況向學校申請【保留入學資格者】，並以【各學制班別】呈現；惟學生若屬於前學年度申請保留入學資格者，則不採計。"
                                                      , "九、當學年度各學制總量內新生招生核定名額之實際註冊人數(C)："
                                                      , "1. 係指學校每年10月15日填報教育部總量內核定當學年度新生招生名額之【各學制班別完成實際註冊程序之人數】，包括完成註冊之新生休學人數，但不包括各類外加名額人數、退學學生、當學年度新生保留入學資格者及前學年度新生保留入學資格之復學者。"
                                                      , "2. 本表「實際註冊人數(C)」應≦「總量內核定106學年度新生招生名額(A)」，惟實際註冊人數若有經教育部核定「增額錄取」時，該校「實際註冊人數(C)」得>「總量內核定106學年度新生招生名額(A)」。"
                                                      , "十、當學年度各學制新生註冊率(%)D=〔(C+D)/(A-B+D)〕*100％："
                                                      , "1.	全校新生註冊率係指學校【全校新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數(D)／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數(D)】。"
                                                      , "2. 若學校因「增額錄取」因素造成學校實際註冊人數高於核定招生名額，其註冊率超過100％者，將以100％呈現。"
                                                      , "十一、學制招生特色說明 ： 為使學生、家長同時瞭解學校各學制特色，將一併呈現學校各學制【招生特色說明】。"
                                                      , "十二、備註："
                                                      , "1.	本表104學年度前以【各校日間部各學制之系科所】為公開對象；105學年度起將調整為【各校各學制之系科所】及【各校各學制】為公開對象。"
                                                      , "2. 103學年度技專校院部分系科所開放高中生申請入學，系統分別計算2種註冊率，1為不含高中生申請入學，2僅含高中生申請入學；104學年度起將不再呈現僅含高中生申請入學之註冊率；105學年度技專校院增納「附設進修學院」及「附設進修專校」註冊情形。"
                                                      ,"3.   自107學年度起，全校境外(新生)學生實際註冊人數納入計算。"
                                                      , "十三、資料來源：資料由【教育部統計處】提供，以每年10月15日為統計基準日。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "日間/進修", "學制班別", "當學年度各學制總量內核定新生招生名額(A)"
                    , "當學年度各學制新生保留入學資格人數(B)", "當學年度各學制總量內新生招生核定名額之實際註冊人數(C)","當學年度各學制境外(新生)學生實際註冊人數（D）","當學年度各學制新生註冊率(%)E=〔(C+D)/(A-B+D)〕*100％","各學制招生特色說明"};
                return sheet_header;
            }
            else
            {
                string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "日間/進修", "學制班別", "當學年度各學制總量內核定新生招生名額(A)"
                    , "當學年度各學制新生保留入學資格人數(B)", "當學年度各學制總量內新生招生核定名額之實際註冊人數(C)","當學年度各學制新生註冊率(%)D=〔C/(A-B)〕＊100％","各學制招生特色說明"};
                return sheet_header;
            }
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "DNS_NAME","HEIP_SYSTEM_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_10_COUNT", "D_8_COUNT", "D_9_COUNT" };
                return columnList;
            }
            else
            {
                string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "DNS_NAME","LEVEL_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
                return columnList;
            }
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "學12-2.新生註冊率-以「校(含學制班別)」統計";
        }

        private StatSystemRegistrationRateParameterRequest parameters;

        public override IEnumerable<StatSystemRegistrationRateViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<StatSystemRegistrationRateViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), (x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<StatSystemRegistrationRateParameterRequest>(Parameter);
                if (!string.IsNullOrEmpty(parameters.AuditStatus) && parameters.AuditStatus.Equals("Y"))
                {
                    try
                    {
                        if (HttpContext.Current.User.Identity.IsAuthenticated)
                            FilterData = base.GetAllbyMemory(string.Format("{0}-{1}", "Audit", ExportSheetFormName(true)), x => x.ACTIVE.Equals("N"));
                    }
                    catch (HttpException)
                    {
                    }
                }
                if (parameters.Year != null && parameters.Year.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    FilterData = FilterData.Where(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    FilterData = FilterData.Where(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.SORTING_CODE); ;
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<StatSystemRegistrationRateViewModel> FilterCard = FilterExecuting(Parameter);
            StatSystemRegistrationRateCardModel card = new StatSystemRegistrationRateCardModel();
            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                if (FilterCard.Select(x => new { x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card = (from filterdata in FilterCard
                            where filterdata.YEAR.Equals(FilterCard.Max(x => x.YEAR))
                            select new StatSystemRegistrationRateCardModel()
                            {
                                Year = filterdata.YEAR,
                                RegistrationRate = filterdata.D_8_COUNT,
                                Definition = "",
                            }).FirstOrDefault();
                    card.IsCombine = true;
                }
            }
            return card;
        }
    }
}