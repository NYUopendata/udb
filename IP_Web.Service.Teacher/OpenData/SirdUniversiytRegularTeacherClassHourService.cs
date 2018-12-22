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
    public class SirdUniversiytRegularTeacherClassHourService : FilterService<SirdUniversiytRegularTeacherClassHourViewModel, OPENDATA_SIRD_UNIVERSITY_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW, SirdUniversiytRegularTeacherClassHour>, ISirdUniversiytRegularTeacherClassHourService
    {
        public SirdUniversiytRegularTeacherClassHourService()
            : this(new SirdUniversiytRegularTeacherClassHour())
        {
        }

        public SirdUniversiytRegularTeacherClassHourService(SirdUniversiytRegularTeacherClassHour obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items = {" "
                                                      , "一、統計說明"
                                                      , "二、學年度：係指【學年度】為篩選條件。"
                                                      , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "四、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "五、學校名稱：係指【學校校名】。"
                                                      , "六、單位名稱：係指【學校院、系、所、學位學程、行政單位部門、處、室、各中心】之名稱。"
                                                      , "七、專任教師平均每週授課時數："
                                                      , "1.	專任教師每週授課時數：係指學校專任教師實際授課時數，且其授課時數大於0小時者。"
                                                      , "2.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師人數，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師，但不包括借調至他校或民間以及僅授課於「附設進修學院及附設進修專校」之專任教師。"
                                                      , "3.	各職級專任教師數：係指學校依相關規定「聘任」之專任【教授、副教授、助理教授、講師、其他教師】等職級之人數，包括學校聘任之境內、外專任教師數。"
                                                      , "4.	其他教師：係指學校專任軍訓教官、護理教師、運動教練、86年3月21日前之助教、護理臨床指導教師及其他不具有教授、副教授、助理教授、講師等名義之教師。另資料自106學年起包括運動教練。"
                                                      , "5.	專任教師平均每週授課時數：係指學校各系(所)教師【各該職級每週授課時數加總】除以【各該職級之教師總人數】之平均。"
                                                      , "八、資料來源 ： 資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】之「教1.專兼任教師明細表」、【教育部技職司技專校院校務資料庫】之「表1-1.教師基本資料表、表3-5.實際開課結構統計表」提供，以每年10月15日為統計基準日。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items = {" "
                                                      , "一、統計說明"
                                                      , "二、學年度：係指【學年度】為篩選條件。"
                                                      , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "四、學校類別：係指【一般大學、技專校院】等。"
                                                      , "五、學校名稱：係指【學校校名】。"
                                                      , "六、單位名稱：係指【學校院、系、所、學位學程、行政單位部門、處、室、各中心】之名稱。"
                                                      , "七、專任教師平均每週授課時數："
                                                      , "1.	專任教師每週授課時數：係指學校專任教師實際授課時數，且其授課時數大於0小時者。"
                                                      , "2.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師人數，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師，但不包括借調至他校或民間之專任教師。"
                                                      , "3.	各職級專任教師數：係指學校依相關規定「聘任」之專任【教授、副教授、助理教授、講師、其他教師】等職級之人數。"
                                                      , "4.  其他教師：係指學校專任軍訓教官、護理教師、運動教練、86年3月21日前之助教、護理臨床指導教師及其他不具有教授、副教授、助理教授、講師等名義之教師。另資料自106學年起包括運動教練。"
                                                      , "5.  專任教師平均每週授課時數：係指學校各系(所)教師【各該職級每週授課時數加總】除以【各該職級之教師總人數】之平均。"
                                                      , "八、資料來源 ： 資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，以每年10月15日為統計基準日。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "專任教授平均每週授課時數"
                    , "專任副教授平均每週授課時數", "專任助理教授平均每週授課時數","專任講師平均每週授課時數", "專任其他教師平均每週授課時數" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "教4-2.專任教師每週授課時數-以「校」統計";
        }

        private SirdRegularTeacherClassHourParameterRequest parameters;

        public override IEnumerable<SirdUniversiytRegularTeacherClassHourViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdUniversiytRegularTeacherClassHourViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<SirdRegularTeacherClassHourParameterRequest>(Parameter);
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
            IEnumerable<SirdUniversiytRegularTeacherClassHourViewModel> FilterCard = FilterExecuting(Parameter);
            UniversityRegularTeacherClassHourCardModel card = new UniversityRegularTeacherClassHourCardModel();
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
                            select new UniversityRegularTeacherClassHourCardModel()
                            {
                                Year = filterdata.YEAR,
                                Professor = filterdata.D_5_COUNT,
                                AssociateProfessor = filterdata.D_6_COUNT,
                                AssistantProfessor = filterdata.D_7_COUNT,
                                Lecturer = filterdata.D_8_COUNT,
                                Other = filterdata.D_9_COUNT,
                                Definition = "",
                            }).SingleOrDefault();
                    card.IsCombine = true;
                }
            }
            return card;
        }
    }
}