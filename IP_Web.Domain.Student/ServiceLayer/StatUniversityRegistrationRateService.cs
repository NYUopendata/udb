using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using System.Web;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StatUniversityRegistrationRateService : ReadOnlyReportService<StatUniversityRegistrationRateViewModel, OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW>, IStatUniversityRegistrationRateService
    {
        public StatUniversityRegistrationRateService() : base(new StatUniversityRegistrationRate())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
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

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "當學年度全校總量內核定新生招生名額(A)"
                    , "當學年度全校新生保留入學資格人數(B)", "當學年度全校總量內新生招生核定名額之實際註冊人數(C)","當學年度全校境外(新生)學生實際註冊人數（D）全校境外(新生)學生實際註冊人數(D)(107學年度新增)","當學年度全校新生註冊率(％)E=〔(C+D)/(A-B+D)〕*100％","全校招生特色說明" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = {"YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_10_COUNT", "D_8_COUNT", "D_9_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatUniversityRegistrationRateViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatUniversityRegistrationRateParameterRequest parameters = ParameterTranslate.Deserialize<StatUniversityRegistrationRateParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<StatUniversityRegistrationRateViewModel> FilterCard = FilterExecuting(Parameter, false);
            StatUniversityRegistrationRateCardModel card = new StatUniversityRegistrationRateCardModel();
            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                int Year = FilterCard.Max(x => x.YEAR);
                decimal oldRegistrationRate = FilterCard.Where(x => x.YEAR.Equals(Year - 1)).FirstOrDefault().D_8_COUNT;
                FilterCard = FilterCard.Where(x => x.YEAR.Equals(Year));
                if (FilterCard.Select(x => new { x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card = (from filterdata in FilterCard
                            select new StatUniversityRegistrationRateCardModel()
                            {
                                Year = filterdata.YEAR,
                                RegistrationRate = filterdata.D_8_COUNT,
                                Definition = "",
                            }).SingleOrDefault();
                    if (oldRegistrationRate < 60 && card.RegistrationRate < 60)
                        card.TwoConsecutiveYearsNotReached = true;
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "%";
            }
            card.HaveStatData = true;
            return card;
        }

        public List<StatUniversityRegistrationRateViewModel> GetRegistationRate()
        {
            var RegistationRateList = GetAllbyMemory(ExportSheetFormName, x => x.ACTIVE.Equals("Y"));
            var CurrentRegistationRate = RegistationRateList.Where(x => x.YEAR.Equals(RegistationRateList.Max(y => y.YEAR))).OrderBy(x => x.UNIVERSITY_ID).ToList();
            return CurrentRegistationRate;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<StatUniversityRegistrationRateViewModel> source)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
            {
                Year = m.Key.YEAR,
                ObjectId = m.Key.UNIVERSITY_KEY,
                Total = m.Sum(x => double.Parse(x.D_8_COUNT.ToString()))
            }).ToList().OrderBy(p => p.Total);
            return sumList;
        }
    }
}