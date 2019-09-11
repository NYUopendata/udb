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
    public class SirdAssistancesForStudentService : ReadOnlyReportService<SirdAssistancesForStudentViewModel, OPENDATA_U_SIRD_ASSISTANCES_FOR_STUDENT_REPORT_VIEW>, ISirdAssistancesForStudentService
    {
        public SirdAssistancesForStudentService() : base(new SirdAssistancesForStudent())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、在學學生數：係指學校當學年度(10月15日)具備正式學籍之在學學生【男、女】總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"
                                                      , "六、獲弱勢學生助學計畫補助之受惠學生人數：係指依據「大專校院弱勢學生助學計畫」規定申請並獲補助之受惠學生【男、女】人數。"
                                                      , "七、每千名學生獲弱勢學生助學計畫補助之受惠學生人數比率(%)：係指【獲弱勢學生助學計畫補助之受惠學生人數】占【每千名全校在學學生人數】之比率。受惠學生人數比率 = 受惠學生人數/(全校在學學生人數/1000)，計算後之數值超過100％者，將以100呈現。"
                                                      , "八、資料來源：資料由【教育部統計處】、【教育部高教司】、【教育部技職司】提供，並以每年10月提供前一學年度資料。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName
                        ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        , "在學學生數-小計"
                        , "在學學生數-男"
                        , "在學學生數-女"
                        , "獲弱勢學生助學計畫補助之受惠學生人數-小計"
                        , "獲弱勢學生助學計畫補助之受惠學生人數-男"
                        , "獲弱勢學生助學計畫補助之受惠學生人數-女"
                        , "每千名學生獲弱勢學生助學計畫補助之受惠學生人數比率(%)"
                     };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                    , "TOTAL", "MALE", "FEMALE"
                    , "VULNERABLE_TOTAL", "VULNERABLE_MALE", "VULNERABLE_FEMALE"
                    , "VULNERABLE_FINANCIAL_AD_RATE" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdAssistancesForStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdAssistancesForStudentParameterRequest parameters = ParameterTranslate.Deserialize<SirdAssistancesForStudentParameterRequest>(Parameter);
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
            IEnumerable<SirdAssistancesForStudentViewModel> FilterCard = FilterExecuting(Parameter, false);
            SirdAssistancesForStudentCardModel card = new SirdAssistancesForStudentCardModel();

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
                    card.Year = FilterCard.FirstOrDefault().YEAR;
                    card.beneficiary = FilterCard.FirstOrDefault().VULNERABLE_TOTAL;
                    card.Ratio = FilterCard.FirstOrDefault().VULNERABLE_FINANCIAL_AD_RATE;
                    card.Definition = "";
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "人";
            }
            card.HaveStatData = true;
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<SirdAssistancesForStudentViewModel> source)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .Select(m => new OpenDataSampleData { Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, Total = m.Sum(x => x.VULNERABLE_TOTAL) })
                .ToList().OrderBy(p => p.Total);
            return sumList;
        }
    }
}