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
using IP_Web.ReportBase.PageParameter;
using IP_Web.Service.Student.OpenData.PageParameter;
using IP_Web.Service.Student.OpenData.ToruCard;
using Newtonsoft.Json;
using System.Web;

namespace IP_Web.Service.Student.OpenData
{
    public class StatUniversityRegistrationRateService : FilterService<StatUniversityRegistrationRateViewModel, OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW, StatUniversityRegistrationRate>, IStatUniversityRegistrationRateService
    {
        public StatUniversityRegistrationRateService()
            : this(new StatUniversityRegistrationRate())
        {
        }

        public StatUniversityRegistrationRateService(StatUniversityRegistrationRate obj)
            : base(obj)
        { }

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
                                                      , "五、當學年度全校總量內核定新生招生名額(A)：係指經教育部總量內核定當學年度【全校新生招生名額】，不包括各類外加名額。"
                                                      , "六、當學年度全校新生保留入學資格人數(B)  ：係指當學年度應入學就讀新生，可能因服兵役或其他…等特殊情況向學校申請【保留入學資格者】，並以【全校】呈現；惟學生若屬於前學年度申請保留入學資格者，則不採計。"
                                                      , "七、當學年度全校總量內新生招生核定名額之實際註冊人數(C)： "
                                                      , "1.	係指學校每年10月15日填報教育部總量內核定當學年度新生招生名額之【全校完成實際註冊程序之人數】，包括完成註冊之新生休學人數，但不包括各類外加名額人數、退學學生、當學年度新生保留入學資格者及前學年度新生保留入學資格之復學者。"
                                                      , "2.	本表「實際註冊人數(C)」應≦「總量內核定當學年度新生招生名額(A)」，惟實際註冊人數若有經教育部核定「增額錄取」時，該校「實際註冊人數(C)」得>「總量內核定當學年度新生招生名額(A)」。"
                                                      , "八、當學年度全校境外(新生)學生實際註冊人數(D)(107學年度新增)："
                                                      ,"1.	係指學校當學年度依相關就學辦法來臺就學，且於每年10月15日完成實際註冊之正式學籍全校【外國學生；僑生；港澳生；大陸地區學生】境外(新生)學生人數。"
                                                      ,"2.	本欄資訊自107學年起新增公布「境外學生之實際註冊人數」，但不包括以「一般升學管道」就學之境外學生(外國學生、僑生、港澳生、大陸地區學生)，因其名額屬「總量內新生招生名額」者。"
                                                      , "九、當學年度全校新生註冊率(%)E=〔(C+D)/(A-B+D)〕*100％：	"
                                                      , "1.	106學年以前全校新生註冊率：係指學校【全校新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】。"
                                                      , "2.	107學年起全校新生註冊率：係指學校【全校新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數(D)／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數(D)】。"
                                                      ,"3.	若學校因「增額錄取」因素造成學校實際註冊人數高於核定招生名額，其註冊率超過100％者，將以100％呈現。"
                                                      ,"十、當學年度全校招生特色說明：為使學生、家長同時瞭解學校各學制特色，將一併呈現學校整體【招生特色說明】。"
                                                      , "十一、備註：本表自107學年度起全校新生註冊率納入實際註冊之境外新生人數進行統計計算。"
                                                      , "十二、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學24-2.大學核定招生名額「總量內新生註冊率」統計表」、【教育部技職司技專校院校務資料庫】之「報表2-1-3-3技專校院招生名額總量內新生註冊率統計表」產出，並由【教育部統計處】提供，以每年10月15日為統計基準日。"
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
                                                      , "五、當學年度全校總量內核定新生招生名額(A)：係指經教育部總量內核定當學年度【全校新生招生名額】，不包括各類外加名額。"
                                                      , "六、當學年度全校新生保留入學資格人數(B)  ：係指當學年度應入學就讀新生，可能因服兵役或其他…等特殊情況向學校申請【保留入學資格者】，並以【全校】呈現；惟學生若屬於前學年度申請保留入學資格者，則不採計。"
                                                      , "七、當學年度全校總量內新生招生核定名額之實際註冊人數(C)： "
                                                      , "1.  係指學校每年10月15日填報教育部總量內核定當學年度新生招生名額之【全校完成實際註冊程序之人數】，包括完成註冊之新生休學人數，但不包括各類外加名額人數、退學學生、當學年度新生保留入學資格者及前學年度新生保留入學資格之復學者。"
                                                      , "2.  本表「實際註冊人數(C)」應≦「總量內核定106學年度新生招生名額(A)」，惟實際註冊人數若有經教育部核定「增額錄取」時，該校「實際註冊人數(C)」得>「總量內核定106學年度新生招生名額(A)」。"
                                                      , "八、當學年度全校新生註冊率(%)D=〔C/(A-B)〕＊100％：	"
                                                      , "1.	全校新生註冊率係指學校【全校新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】。"
                                                      , "2.	若學校因「增額錄取」因素造成學校實際註冊人數高於核定招生名額，其註冊率超過100％者，將以100％呈現。"
                                                      , "九、當學年度全校招生特色說明：為使學生、家長同時瞭解學校各學制特色，將一併呈現學校整體【招生特色說明】。"
                                                      , "十、資料來源：資料由【教育部統計處】提供，以每年10月15日為統計基準日。"
                                                };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "當學年度全校總量內核定新生招生名額(A)"
                    , "當學年度全校新生保留入學資格人數(B)", "當學年度全校總量內新生招生核定名額之實際註冊人數(C)","當學年度全校境外(新生)學生實際註冊人數（D）全校境外(新生)學生實際註冊人數(D)(107學年度新增)","當學年度全校新生註冊率(％)E=〔(C+D)/(A-B+D)〕*100％","全校招生特色說明" };
                return sheet_header;
            }
            else
            {
                string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "當學年度全校總量內核定新生招生名額(A)"
                    , "當學年度全校新生保留入學資格人數(B)", "當學年度全校總量內新生招生核定名額之實際註冊人數(C)","當學年度全校新生註冊率(%)D=〔C/(A-B)〕＊100％","全校招生特色說明" };
                return sheet_header;
            }
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] columnList = {"YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_10_COUNT", "D_8_COUNT", "D_9_COUNT" };
                return columnList;
            }
            else
            {
                string[] columnList = {"YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
                return columnList;
            }
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "學12-3.新生註冊率-以「校」統計";
        }

        private StatUniversityRegistrationRateParameterRequest parameters;

        public override IEnumerable<StatUniversityRegistrationRateViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<StatUniversityRegistrationRateViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<StatUniversityRegistrationRateParameterRequest>(Parameter);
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
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<StatUniversityRegistrationRateViewModel> FilterCard = FilterExecuting(Parameter);
            StatUniversityRegistrationRateCardModel card = new StatUniversityRegistrationRateCardModel();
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
                            select new StatUniversityRegistrationRateCardModel()
                            {
                                Year = filterdata.YEAR,
                                RegistrationRate = filterdata.D_8_COUNT,
                                Definition = "",
                            }).SingleOrDefault();
                    card.IsCombine = true;
                }
            }
            return card;
        }
    }
}