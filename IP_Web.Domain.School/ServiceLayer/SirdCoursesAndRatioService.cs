using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class SirdCoursesAndRatioService : ReadOnlyReportService<SirdCoursesAndRatioViewModel, OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW>
        , ISirdCoursesAndRatioService
    {
        public SirdCoursesAndRatioService() : base(new SirdCoursesAndRatio())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  { " "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
                                                      , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "四、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "五、學校名稱：係指【學校校名】。"
                                                      , "六、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      ,"七、科目類別：係指學校每一學期課程【專業科目；通識科目；共同科目】等類型，其中："
                                                      ,"(1) 專業科目：係指學校各系所專業領域科目，包括實習課。"
                                                      ,"(2) 通識科目：係指學校各系所為培養學生基本素養之科目。"
                                                      ,"(3) 共同科目：係指學校為培養學生具備服務學習之精神所安排之服務、勞動課程。"
                                                      ,"八、必選修：係指學校每一學期課程【必修課；選修課】等類型。"
                                                      ,"九、每期課程開課數：係指學校每一期課程開課數。"
                                                      ,"十、課程數-上課人數達100至199人：係指學校每一學期開設之課程數中，該課程之實際上課人數達100至199人之課程數。"
                                                      ,"十一、課程數-上課人數達200人以上：係指學校每一學期開設之課程數中，該課程之實際上課人數達200人以上之課程數。"
                                                      ,"十二、資料來源：資料由【教育部高教司大學課程網】、【教育部技職司技專課程網】提供，每年3月及10月為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]   {FormName
            ,"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"學制班別(日間)"
                        ,"科目類別"
                        ,"必選修"
                        ,"每學期課程開課數"
                        ,"課程數-上課人數達100至199人"
                        ,"課程數-上課人數達200人以上"
                        };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME",
                        "HEIP_SYSTEM_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdCoursesAndRatioViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdCoursesAndRatioParameterRequest parameters = ParameterTranslate.Deserialize<SirdCoursesAndRatioParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.Semester != null && parameters.Semester.Length > 0)
                    AddCondition(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID).ThenBy(x => x.ISCED_ID).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        //public CardModel GetTourCard(string Card, string Parameter)
        //{
        //    IEnumerable<SirdCoursesAndRatioViewModel> FilterCard = FilterExecuting(Parameter, false);
        //    SirdCoursesAndRatioCardModel card = new SirdCoursesAndRatioCardModel();
        //    if (FilterCard.Count().Equals(0))
        //        card.HaveTargetData = true;
        //    else
        //    {
        //        int Year = FilterCard.Max(x => x.YEAR);
        //        FilterCard = FilterCard.Where(x => x.YEAR.Equals(Year));
        //        if (FilterCard.Select(x => new { x.UNIVERSITY_ID }).Distinct().Count() > 1)
        //            card.IsCombine = false;
        //        else
        //        {
        //            card = (from filterdata in FilterCard
        //                    group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY, } into TourCard
        //                    select new SirdCoursesAndRatioCardModel()
        //                    {
        //                        Year = TourCard.Key.YEAR,
        //                        CourseTotalCount = TourCard.Sum(x => x.D_7_COUNT),
        //                        Definition = "",
        //                    }).SingleOrDefault();
        //        }
        //        card.CurrentPeriod = Year.ToString();
        //    }
        //    return card;
        //}

        public CardModel BuildSampleData(IEnumerable<SirdCoursesAndRatioViewModel> source, string objectId)
        {
            SirdCoursesAndRatioCardModel card = new SirdCoursesAndRatioCardModel();
            //if (source.Count().Equals(0))
            card.HaveTargetData = true;
            card.UnitOfMeasurement = "人";
            return card;
        }
    }
}