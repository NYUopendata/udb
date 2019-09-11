using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using System.Web;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Teacher.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class SirdUniversityOutsideTeacherAndRateService : ReadOnlyReportService<SirdUniversityOutsideTeacherAndRateViewModel, OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_VIEW>
        , ISirdUniversityOutsideTeacherAndRateService
    {
        public SirdUniversityOutsideTeacherAndRateService() : base(new SirdUniversityOutsideTeacherAndRate())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items = {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、專任教師數(不含其他教師)：係指學校依「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師人數，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師，但不包括借調至他校或民間之專任教師及其他教師(軍訓教官、護理教師、運動教練)等。"
                                                      , "六、編制外專任教師數(不包括其他教師)：係指學校依相關規定「聘任」之編制外專任教師人數，包括專案教學人員、專業技術人員及專業技術教師等類教師，但不包括其他教師(軍訓教官、護理教師)，並按學校「聘任」之【教授；副教授；助理教授；講師(聘書職級)】職級呈現。"
                                                      , "七、編制外專任教師比率(%)：係指學校【編制外專任教師數(不包括其他教師)】占【專任教師數(不含其他教師)】之比率。"
                                                      , "八、資料來源：資料由【教育部高教司大學校院校務資料庫】之「教1. 專兼任教師明細表」、【教育部技職司技專校院校務資料庫】之「表1-1教師基本資料表」產出，並由【教育部高教司】、【教育部技職司】彙整提供，以每年10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName,"學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱"
                        , "專任教師數(不含其他教師)"
                        , "編制外(專案教師、專業技術人員、專業技術教師)專任教師數(不包括其他教師)-總數"
                        , "編制外(專案教師、專業技術人員、專業技術教師)專任教師數(不包括其他教師)-教授"
                        , "編制外(專案教師、專業技術人員、專業技術教師)專任教師數(不包括其他教師)-副教授"
                        , "編制外(專案教師、專業技術人員、專業技術教師)專任教師數(不包括其他教師)-助理教授"
                        , "編制外(專案教師、專業技術人員、專業技術教師)專任教師數(不包括其他教師)-講師"
                        , "編制外專任教師比率(%)"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        ,  "D_5_COUNT"
                        ,  "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
                        , "D_11_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdUniversityOutsideTeacherAndRateViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdUniversityOutsideTeacherAndRateParameterRequest parameters = ParameterTranslate.Deserialize<SirdUniversityOutsideTeacherAndRateParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                //if (parameters.Semester != null && parameters.Semester.Length > 0)
                //    AddCondition(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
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
            IEnumerable<SirdUniversityOutsideTeacherAndRateViewModel> FilterCard = FilterExecuting(Parameter, false);

            SirdUniversityOutsideTeacherAndRateCardModel card = new SirdUniversityOutsideTeacherAndRateCardModel();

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
                    card = (from filterdata in FilterCard
                            group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY } into TourCard
                            select new SirdUniversityOutsideTeacherAndRateCardModel()
                            {
                                Year = TourCard.Key.YEAR,
                                Ratio = TourCard.Sum(x => x.D_11_COUNT),
                                Definition = "",
                            }).OrderBy(x => x.Year).SingleOrDefault();
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
            }
            card.HaveStatData = true;
            card.UnitOfMeasurement = "%";
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<SirdUniversityOutsideTeacherAndRateViewModel> source)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
            {
                Year = m.Key.YEAR,
                ObjectId = m.Key.UNIVERSITY_KEY,
                Total = m.Sum(x => double.Parse(x.D_11_COUNT.ToString()))
            }).ToList().OrderBy(p => p.Total);
            return sumList;
        }
    }
}