using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class StatAccommodationStatusService : ReadOnlyReportService<StatAccommodationStatusViewModel, OPENDATA_U_STAT_ACCOMMODATION_STATUS_REPORT_VIEW>, IStatAccommodationStatusService
    {
        public StatAccommodationStatusService() : base(new StatAccommodationStatus())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =   {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、縣市別：係指宿舍位處之所屬縣市別。"
                                                      , "六、一年級學生申請學校宿舍人數(A) ：係指具備正式學籍之一年級學生正式向學校提出【申請學校宿舍之人數】。"
                                                      , "七、一年級學生實際住宿情形-自有宿舍住宿人數(B)、學生租賃宿舍住宿人數(C) ："
                                                      , "1.	一年級學生實際住宿情形：係指學校一年級學生實際住學校【自有宿舍、租賃宿舍】之人數。"
                                                      , "2.	學校宿舍類別，包括【自有宿舍、租賃宿舍】等類："
                                                      , "(1)	學校自有宿舍：包括校內非BOT；校內BOT等類別，其中「校內BOT宿舍」係指依促參法規定學校委託民間興建營運之學生宿舍。"
                                                      , "(2)	學校租賃宿舍：係指學校向外機構承租宿舍(如學校向台糖、國泰建設、民間業主等承租建築提供給學生住宿)。"
                                                      , "八、一年級學生校外租屋人數(D) (107學年度新增)：係指一年級學生自行於校外租賃房屋之人數。"
                                                      , "九、學校提供一年級學生實際住宿之比率(%)E： "
                                                      ,"1.本表106學年度學校提供一年級學生實際住宿之比率(%)E：係指【一年級學生實際住宿人數(B+C)】除以【一年級學生申請學校宿舍人數(A)】。"
                                                      ,"2.本表107學年度學校提供一年級學生實際住宿之比率(%)E：係指【一年級學生實際住宿人數(B+C)】除以【一年級學生實際住宿人數(B+C)+一年級學生校外租屋人數(D)】。"
                                                      , "十、資料來源 ：  資料由【教育部高教司大學校院校務資料庫】之「校5.學校學生住宿狀況表」、【教育部技職司技專校院校務資料庫】之「表4-9-2學校學生住宿狀況資料表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]  {FormName
            ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "縣市別", "一年級學生申請學校宿舍人數(A)"
            , "自有宿舍住宿人數小計(B)", "自有宿舍住宿人數男", "自有宿舍住宿人數女"
            ,"學校租賃宿舍住宿人數小計(C)","學校租賃宿舍住宿人數男","學校租賃宿舍住宿人數女"
            ,"一年級學生校外租屋人數(107學年度新增)(D)","一年級學生校外租屋人數(107學年度新增)男","一年級學生校外租屋人數(107學年度新增)女"
            ,"學校提供一年級學生實際住宿之比率(%)E=(B+C)/（B+C+D）" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "COUNTY_NAME", "NUMBER_OF_APPLICANTS"
                    , "OWNERS_RESIDENCE", "OWNERS_RESIDENCE_MALE", "OWNERS_RESIDENCE_FEMALE"
                    , "RENT_RESIDENCE", "RENT_RESIDENCE_MALE", "RENT_RESIDENCE_FEMALE"
                    , "OUTSIDE_RESIDENCE", "OUTSIDE_RESIDENCE_MALE", "OUTSIDE_RESIDENCE_FEMALE"
                    , "RESIDENCE_PERCENT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatAccommodationStatusViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatAccommodationStatusParameterRequest parameters = ParameterTranslate.Deserialize<StatAccommodationStatusParameterRequest>(Parameter);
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
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<StatAccommodationStatusViewModel> FilterCard = FilterExecuting(Parameter, false);
            StatAccommodationStatusCardModel card = new StatAccommodationStatusCardModel();

            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                int Year = FilterCard.Max(x => x.YEAR);
                FilterCard = FilterCard.Where(x => x.YEAR.Equals(Year));
                if (FilterCard.Select(x => new { x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card.CardList = (from filterdata in FilterCard
                                     select new StatAccommodationStatusCardModel()
                                     {
                                         Year = filterdata.YEAR,
                                         CountyName = filterdata.COUNTY_NAME,
                                         AccommodationRate = filterdata.RESIDENCE_PERCENT,
                                         Definition = "",
                                     }).ToList<CardModel>();
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "%";
            }
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<StatAccommodationStatusViewModel> source)
        {
            throw new System.NotImplementedException();
        }
    }
}