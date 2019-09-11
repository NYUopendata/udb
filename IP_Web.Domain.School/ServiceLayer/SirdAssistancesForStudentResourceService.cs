using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class SirdAssistancesForStudentResourceService : ReadOnlyReportService<SirdAssistancesForStudentResourceViewModel, OPENDATA_U_SIRD_SELF_RAISED_FUNDS_TO_PROVIDE_STUDENT_GRANTS_REPORT_VIEW>, ISirdAssistancesForStudentResourceService
    {
        public SirdAssistancesForStudentResourceService() : base(new SirdAssistancesForStudentResource())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =   {" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、學校自籌補助學生-生活助學金：係指依教育部「大專校院弱勢學生助學計畫」及學校自訂弱勢學生生活助學金實施辦法（要點）等規定辦理，並得由學校安排弱勢學生生活服務學習，並給予生活助學金。"
                                                      , "四、學校自籌補助學生-緊急紓困助學金：係指依教育部「大專校院弱勢學生助學計畫」規定辦理，亦即對於新貧、近貧或家庭發生急難之學生，由學校依學生困難實際狀況給予補助，惟不包括本部國民及學前教育署補助之「學產基金急難救助金」。"
                                                      , "七、學校自籌補助學生-住宿優惠：係指依教育部「大專校院弱勢學生助學計畫」規定辦理，亦即提供低收入戶學生校內宿舍免費住宿，另提供中低收入戶學生校內宿舍優先住宿。"
                                                      , "八、學校自籌補助學生-工讀助學金：係指依各校工讀助學金辦法辦理。"
                                                      , "九、學校自籌補助學生-研究生獎助學金：係指依各校研究生獎助學金辦法辦理。"
                                                      , "十、資料來源 ：資料由【教育部高教司大學校院校務資料庫】之「校10-2.配合大專校院弱勢學生助學計畫之其他助學措施統計表」、【教育部技職司技專校院校務資料庫】之「表7-5.助學措施統計表」提供，並以每年10月提供前一學年度資料。"
                                                      , "十一、備註：本表之各項金額數據以新臺幣「元」為統計單位。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]   {FormName
            ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "生活助學金", "緊急紓困助學金", "住宿優惠"
                    , "工讀助學金", "研究生獎助學金" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                    , "LIFE_SUPPORT", "EMERGENCY_RELIEF", "ACCOMMODATION_OFFER", "WORK_STUDY_GRANT", "GRADUATE" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdAssistancesForStudentResourceViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdAssistancesForStudentResourceParameterRequest parameters = ParameterTranslate.Deserialize<SirdAssistancesForStudentResourceParameterRequest>(Parameter);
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
            IEnumerable<SirdAssistancesForStudentResourceViewModel> FilterCard = FilterExecuting(Parameter, false);
            SirdAssistancesForStudentResourceCardModel card = new SirdAssistancesForStudentResourceCardModel();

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
                            group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY, } into TourCard
                            select new SirdAssistancesForStudentResourceCardModel()
                            {
                                Year = TourCard.Key.YEAR,
                                Total = TourCard.Sum(x => x.LIFE_SUPPORT) + TourCard.Sum(x => x.EMERGENCY_RELIEF)
                             + TourCard.Sum(x => x.ACCOMMODATION_OFFER) + TourCard.Sum(x => x.WORK_STUDY_GRANT) + TourCard.Sum(x => x.GRADUATE),
                                Definition = "",
                            }).SingleOrDefault();
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "元";
            }
            card.HaveStatData = true;
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<SirdAssistancesForStudentResourceViewModel> source)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
            {
                Year = m.Key.YEAR,
                ObjectId = m.Key.UNIVERSITY_KEY,
                Total = m.Sum(x => double.Parse((x.LIFE_SUPPORT + x.EMERGENCY_RELIEF + x.ACCOMMODATION_OFFER + x.WORK_STUDY_GRANT + x.GRADUATE).ToString()))
            }).ToList().OrderBy(p => p.Total);
            return sumList;
        }
    }
}