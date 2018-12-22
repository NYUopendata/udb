using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData.Interface;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Teacher.PageParameter;
using IP_Web.ReportBase.PageParameter;
using Newtonsoft.Json;
using IP_Web.Service.Teacher.OpenData.ToruCard;
using System.Web;

namespace IP_Web.Service.Teacher.OpenData
{
    public class SirdEmplotmentCounselorService : FilterService<SirdEmplotmentCounselorViewModel, OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW, SirdEmplotmentCounselor>, ISirdEmplotmentCounselorService
    {
        public SirdEmplotmentCounselorService()
            : this(new SirdEmplotmentCounselor())
        {
        }

        public SirdEmplotmentCounselorService(SirdEmplotmentCounselor obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items = {" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
                                                      , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "四、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "五、學校名稱：係指【學校校名】。"
                                                      , "六、輔導人員數 ：	"
                                                      , "1.	輔導人員：係指學校聘任「具專業證照」之【專任；兼任】輔導人員(以「員額」統計)，其工作內容主要以輔助、引導、扶助、幫助學生為主，其中："
                                                      , "(1) 輔導人員具專業證照：係指經國家考試合格，取得諮商輔導、心理及社工等相關專業證照者(例如心理師證照、社工師證照…等)。"
                                                      , "(2) 若為約聘僱之輔導人員其聘期連續達1年(含)以上，始得列計。"
                                                      , "(3) 校內專任教師擔任輔導工作者，認列為「兼任」輔導人員。"
                                                      , "(4) 若為班級導師或協助學生辦理就學貸款、學雜費減免等行政事務人員或軍訓教官，皆不列入統計。"
                                                      , "七、就業輔導人員數 ："
                                                      , "1.  就業輔導人員數：係指學校聘任「具專業證照」擔任就業輔導室(組)或生涯發展室(組)…等單位之就業輔導人員(以「員額」統計)，其中："
                                                      , "(1) 就業輔導人員具專業證照：係指經國家考試合格，取得諮商輔導、心理及社工等相關專業證照者(例如就業輔導員乙級證照、心理師證照、社工師證照…等)。"
                                                      , "(2) 若為約聘僱之輔導人員其聘期連續達1年(含)以上，始得列計。"
                                                      , "(3) 校內專任教師擔任就業輔導相關工作，將認列為「兼任」就業輔導人員。"
                                                      , "(4) 學校軍訓教官、班級導師、工讀或臨時就業輔導人員，皆不列入統計。"
                                                      , "八、資料來源 ： 資料由【教育部高教司大學校院校務資料庫】之「職3.學生輔導人員統計表」、【教育部技職司技專校院校務資料庫】之「表7-2.學校學生輔導資料表」提供，每年3月及10月統計前一學期資料。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items = {" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
                                                      , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "四、學校類別：係指【一般大學、技專校院】等。"
                                                      , "五、學校名稱：係指【學校校名】。"
                                                      , "六、輔導人員數 ：	"
                                                      , "1.	輔導人員：係指學校聘任「具專業證照」之【專任；兼任】輔導人員(以「員額」統計)，其工作內容主要以輔助、引導、扶助、幫助學生為主，其中："
                                                      , "(1) 輔導人員具專業證照：係指經國家考試合格，取得諮商輔導、心理及社工等相關專業證照者(例如心理師證照、社工師證照…等)。"
                                                      , "(2) 若為約聘僱之輔導人員其聘期連續達1年(含)以上，始得列計。"
                                                      , "(3) 校內專任教師擔任輔導工作者，認列為「兼任」輔導人員。"
                                                      , "(4) 若為班級導師或協助學生辦理就學貸款、學雜費減免等行政事務人員或軍訓教官，皆不列入統計。"
                                                      , "七、就業輔導人員數 ："
                                                      , "1.  就業輔導人員數：係指學校聘任「具專業證照」擔任就業輔導室(組)或生涯發展室(組)…等單位之就業輔導人員(以「員額」統計)，其中："
                                                      , "(1) 就業輔導人員具專業證照：係指經國家考試合格，取得諮商輔導、心理及社工等相關專業證照者(例如就業輔導員乙級證照、心理師證照、社工師證照…等)。"
                                                      , "(2) 若為約聘僱之輔導人員其聘期連續達1年(含)以上，始得列計。"
                                                      , "(3) 校內專任教師擔任就業輔導相關工作，將認列為「兼任」就業輔導人員。"
                                                      , "(4) 學校軍訓教官、班級導師、工讀或臨時就業輔導人員，皆不列入統計。"
                                                      , "八、資料來源 ： 資料由【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，每年3月及10月統計前一學期資料。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header = { ExportSheetFormName(IsAuthenticated), "學年度", "學期", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "專任輔導人員數", "兼任輔導人員數", "專任就業輔導人員數", "兼任就業輔導人員數" };

            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "教8.專、兼任輔導人員數-以「校」統計";
        }

        private SirdEmplotmentCounselorParameterRequest parameters;

        public override IEnumerable<SirdEmplotmentCounselorViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdEmplotmentCounselorViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<SirdEmplotmentCounselorParameterRequest>(Parameter);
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
                if (parameters.Semester != null && parameters.Semester.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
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
            IEnumerable<SirdEmplotmentCounselorViewModel> FilterCard = FilterExecuting(Parameter);
            SirdEmplotmentCounselorCardModel card = new SirdEmplotmentCounselorCardModel();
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
                            group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY, } into TourCard
                            select new SirdEmplotmentCounselorCardModel()
                            {
                                Year = TourCard.Key.YEAR,
                                Total = TourCard.Sum(x => x.D_5_COUNT) + TourCard.Sum(x => x.D_6_COUNT),
                                JobTotal = TourCard.Sum(x => x.D_7_COUNT) + TourCard.Sum(x => x.D_8_COUNT),
                                Definition = "",
                            }).SingleOrDefault();
                    card.IsCombine = true;
                }
            }
            return card;
        }
    }
}