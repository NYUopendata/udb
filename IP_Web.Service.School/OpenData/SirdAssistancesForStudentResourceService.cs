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
    public class SirdAssistancesForStudentResourceService : FilterService<SirdAssistancesForStudentResourceViewModel, OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW, SirdAssistancesForStudentResource>, ISirdAssistancesForStudentResourceService
    {
        public SirdAssistancesForStudentResourceService()
            : this(new SirdAssistancesForStudentResource())
        {
        }

        public SirdAssistancesForStudentResourceService(SirdAssistancesForStudentResource obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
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
            else
            {
                string[] arStats_Items =   {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、學校自籌補助學生-生活助學金：係指依教育部「大專校院弱勢學生助學計畫」及學校自訂弱勢學生生活助學金實施辦法（要點）等規定辦理，並得由學校安排弱勢學生生活服務學習，並給予生活助學金。"
                                                      , "四、學校自籌補助學生-緊急紓困助學金：係指依教育部「大專校院弱勢學生助學計畫」規定辦理，亦即對於新貧、近貧或家庭發生急難之學生，由學校依學生困難實際狀況給予補助，惟不包括本部國民及學前教育署補助之「學產基金急難救助金」。"
                                                      , "七、學校自籌補助學生-住宿優惠：係指依教育部「大專校院弱勢學生助學計畫」規定辦理，亦即提供低收入戶學生校內宿舍免費住宿，另提供中低收入戶學生校內宿舍優先住宿。"
                                                      , "八、學校自籌補助學生-工讀助學金：係指依各校工讀助學金辦法辦理。"
                                                      , "九、學校自籌補助學生-研究生獎助學金：係指依各校研究生獎助學金辦法辦理。"
                                                      , "十、備註：本表之各項金額數據以新臺幣「元」為統計單位。"
                                                      , "十一、資料來源 ：資料由【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，並以每年10月提供前一學年度資料。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "生活助學金", "緊急紓困助學金", "住宿優惠"
                    , "工讀助學金", "研究生獎助學金" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "校11.學校以「自籌經費」提供學生之助學金額-以「校」統計";
        }

        private SirdAssistancesForStudentResourceParameterRequest parameters;

        public override IEnumerable<SirdAssistancesForStudentResourceViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdAssistancesForStudentResourceViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<SirdAssistancesForStudentResourceParameterRequest>(Parameter);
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
            IEnumerable<SirdAssistancesForStudentResourceViewModel> FilterCard = FilterExecuting(Parameter);
            SirdAssistancesForStudentResourceCardModel card = new SirdAssistancesForStudentResourceCardModel();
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
                            select new SirdAssistancesForStudentResourceCardModel()
                            {
                                Year = TourCard.Key.YEAR,
                                Total = TourCard.Sum(x => x.D_5_COUNT) + TourCard.Sum(x => x.D_6_COUNT)
                             + TourCard.Sum(x => x.D_7_COUNT) + TourCard.Sum(x => x.D_8_COUNT) + TourCard.Sum(x => x.D_9_COUNT),
                                Definition = "",
                            }).SingleOrDefault();
                    card.IsCombine = true;
                }
            }
            return card;
        }
    }
}