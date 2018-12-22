using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.School.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.PageParameter;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.School.OpenData.Interface;
using IP_Web.Service.School.OpenData.ToruCard;
using IP_Web.Service.School.OpenData.ViewModel;
using IP_Web.Service.School.OpenDataPageParameter;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.Service.School.OpenData
{
    public class StatAccommodationStatusService : FilterService<StatAccommodationStatusViewModel, OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW, StatAccommodationStatus>, IStatAccommodationStatusService
    {
        public StatAccommodationStatusService()
            : this(new StatAccommodationStatus())
        {
        }

        public StatAccommodationStatusService(StatAccommodationStatus obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items =   {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、縣市別：係指宿舍位處之所屬縣市別。"
                                                      , "六、一年級學生申請學校宿舍人數 ：係指具備正式學籍之一年級學生正式向學校提出【申請學校宿舍之人數】。"
                                                      , "七、一年級學生實際住宿情形 ："
                                                      , "1.	係指一年級學生實際住學校【自有宿舍、租賃宿舍】之人數。"
                                                      , "2.  宿舍類別，包括："
                                                      , "(1) 學校自有宿舍：包括校內非BOT；校內BOT等類別填報，其中「校內BOT宿舍」係指依促參法規定學校委託民間興建營運之學生宿舍。"
                                                      , "(2) 學校租賃宿舍：係指學校向外機構承租宿舍(如學校向台糖、國泰建設、民間業主等承租建築提供給學生住宿)。"
                                                      , "八、學校提供一年級學生實際住宿之比率(%) ： 學校提供一年級學生實際住宿之比率(D)係指【一年級學生實際住宿人數(B+C)】除以【一年級學生申請學校宿舍人數(A)】。"
                                                      , "九、資料來源 ：  資料由【教育部高教司大學校院校務資料庫】之「校3.學校自有學生宿舍表、校4.學校租用學生宿舍表、校5.學校學生住宿狀況表」、【教育部技職司技專校院校務資料庫】之「表4-9-1學校學生宿舍使用資料表、表4-9-2學校學生住宿狀況資料表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items =   {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、縣市別：係指宿舍位處之所屬縣市別。"
                                                      , "六、一年級學生申請學校宿舍人數 ：係指具備正式學籍之一年級學生正式向學校提出【申請學校宿舍之人數】。"
                                                      , "七、一年級學生實際住宿情形 ："
                                                      , "1. 係指學生實際住學校【自有宿舍、租賃宿舍】之人數。"
                                                      , "2.  宿舍類別，包括："
                                                      , "(1) 學校自有宿舍：包括校內非BOT；校內BOT等類別填報，其中「校內BOT宿舍」係指依促參法規定學校委託民間興建營運之學生宿舍。"
                                                      , "(2) 學校租賃宿舍：係指學校向外機構承租宿舍(如學校向台糖、國泰建設、民間業主等承租建築提供給學生住宿)。"
                                                      , "八、學校提供一年級學生住宿之比率 ： 學校提供一年級學生住宿之比率(D)係指【一年級學生實際住宿人數(B+C)】除以【一年級學生申請學校宿舍人數(A)】。"
                                                      , "九、資料來源 ：  資料由【教育部統計處】提供。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "縣市別", "一年級學生申請學校宿舍人數(A)", "自有宿舍住宿人數小計(B)"
                    , "自有宿舍住宿人數男", "自有宿舍住宿人數女","學校租賃宿舍住宿人數小計(C)","學校租賃宿舍住宿人數男","學校租賃宿舍住宿人數女","學校提供一年級學生住宿之比率(%)(D=(B+C)/A)" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "COUNTY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT", "D_12_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "校9.提供一年級學生住宿人數及其比率-以「校」統計";
        }

        private StatAccommodationStatusParameterRequest parameters;

        public override IEnumerable<StatAccommodationStatusViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<StatAccommodationStatusViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = JsonConvert.DeserializeObject<StatAccommodationStatusParameterRequest>(Parameter);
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
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<StatAccommodationStatusViewModel> FilterCard = FilterExecuting(Parameter);
            StatAccommodationStatusCardModel card = new StatAccommodationStatusCardModel();
            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                if (FilterCard.Select(x => new { x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card.CardList = (from filterdata in FilterCard
                                     where filterdata.YEAR.Equals(FilterCard.Max(x => x.YEAR))
                                     select new StatAccommodationStatusCardModel()
                                     {
                                         Year = filterdata.YEAR,
                                         CountyName = filterdata.COUNTY_NAME,
                                         AccommodationRate = filterdata.D_12_COUNT,
                                         Definition = "",
                                     }).ToList<CardModel>();
                    card.IsCombine = true;
                    card.IsEmpty = false;
                };
            }
            return card;
        }
    }
}