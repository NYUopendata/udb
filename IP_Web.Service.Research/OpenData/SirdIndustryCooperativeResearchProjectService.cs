using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Research.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.PageParameter;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Research.OpenData.Interface;
using IP_Web.Service.Research.OpenData.PageParameter;
using IP_Web.Service.Research.OpenData.ToruCard;
using IP_Web.Service.Research.OpenData.ViewModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.Service.Research.OpenData
{
    public class SirdIndustryCooperativeResearchProjectService : FilterService<SirdIndustryCooperativeResearchProjectViewModel, OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW, SirdIndustryCooperativeResearchProject>, ISirdIndustryCooperativeResearchProjectReportViewService
    {
        public SirdIndustryCooperativeResearchProjectService()
            : this(new SirdIndustryCooperativeResearchProject())
        {
        }

        public SirdIndustryCooperativeResearchProjectService(SirdIndustryCooperativeResearchProject obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、年度：係指【年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、專任教師數："
                                                      , "1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師數，包括任教中、帶職帶薪、留職停薪及借調到政府單位、學校聘任之境內、外之專任教師，但不包括借調至他校或民間以及僅授課於「附設進修學院及附設進修專校」之專任教師。"
                                                      , "2.	專任教師數以每年10月15日為資料統計基準日。例：學校承接「產學合作」計畫經費為105年度者，其專任教師數以當年度10月15日之資料統計數據呈現。"
                                                      , "六、承接產學合作計畫經費-政府部門資助 ： 1.  政府部門資助產學合作計畫：係指學校承接產學計畫之經費來源為中央政府或地方政府，政府部門包含由行政院科技部所訂定之「中華民國科技機構名錄」之總統府及行政院各部會所屬科技機構部分，例如：中央研究院、教育部、經濟部、農委會、科技部…等，且計畫屬性須符合下列2項條件其中之一，即為政府部門產學合作計畫。"
                                                      , "(1) 該計畫有業界參與且實際進行產業技術(包含服務、經營模式創新等廣義的技術類型)的研發工作。"
                                                      , "(2) 該計畫無業界參與，為學校提供政府機關所需之技術或服務，該項技術或服務須有專業知識隱含其中，並具有直接促進各類產業發展之效應，為一般社會大眾無法提供之專業技術或服務(此處將政府機關視為業界，提供其所需之技術或服務)。"
                                                      , "(3) 上述所稱業界，係指依法設立之公民營企業、法人機構(財團法人、社團法人)、學會、專業學術團體、其他非營利機構及國外機構等。"
                                                      , "2.  經費：係指為每年3月統計學校前一年度承接政府部門資助之計畫經費。"
                                                      , "七、承接產學合作計畫經費-企業部門資助 ："
                                                      , "1.  企業部門資助產學合作計畫：係指學校承接產學合作計畫之經費由企業部門資助，包括國營與民營企業。"
                                                      , "2.  產學合作計畫係指學校為促進各類產業發展與廠商合作各類研究發展及其應用，包括專題研究、物質交換、檢測檢驗、技術服務、諮詢顧問等。"
                                                      , "3.  經費：係指為每年3月統計學校前一年度承接企業部門資助之計畫經費。"
                                                      , "八、承接產學合作計畫經費-其他單位資助經費："
                                                      , "1.  其他單位資助產學合作計畫：係指學校承接產學合作計畫之經費由其他單位資助，包括其他大專校院及其附設醫院和育成中心、法人機構、學會、專業學術團體及其他非營利機構、國外機構等承接計畫，例如：財團法人工業技術研究院、各級醫療院所、農會、漁會、信用合作社等。"
                                                      , "2.  產學合作計畫係指學校為促進各類產業發展與廠商合作各類研究發展及其應用，包括專題研究、物質交換、檢測檢驗、技術服務、諮詢顧問等。"
                                                      , "3.  經費：係指為每年3月統計學校前一年度承接其他單位資助之計畫經費。"
                                                      , "九、專任教師每師平均承接「產學合作」計畫經費 ：   係指學校承接【政府部門、企業部門及其他單位資助「產學合作計畫」總經費】除以【全校專任教師數】。"
                                                      , "十、資料來源：資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】之「研9.學校承接產學計畫經費表」、【教育部技職司技專校院校務資料庫】之「表14-1學校承接產學計畫經費與全校總經費資料表」提供，並以每年3月統計前一年度資料為主，其中專任教師數以前一年度10月15日為資料統計基準日。"
                                                      ,"十一、備註：本表之各項金額數據以新臺幣「元」為統計單位。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、年度：係指【年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、專任教師數："
                                                      , "1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師數，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師，但不包括借調至他校或民間之專任教師。"
                                                      , "2.  專任教師數以每年10月15日為資料統計基準日。例：學校承接「產學合作」計畫經費為105年度者，其專任教師數以當年度10月15日之資料統計數據呈現。"
                                                      , "六、承接產學合作計畫經費-政府部門資助 ： 1.  政府部門資助產學合作計畫：係指學校承接產學計畫之經費來源為中央政府或地方政府，政府部門包含由行政院科技部所訂定之「中華民國科技機構名錄」之總統府及行政院各部會所屬科技機構部分，例如：中央研究院、教育部、經濟部、農委會、科技部…等，且計畫屬性須符合下列2項條件其中之一，即為政府部門產學合作計畫。"
                                                      , "(1) 該計畫有業界參與且實際進行產業技術(包含服務、經營模式創新等廣義的技術類型)的研發工作。"
                                                      , "(2) 該計畫無業界參與，為學校提供政府機關所需之技術或服務，該項技術或服務須有專業知識隱含其中，並具有直接促進各類產業發展之效應，為一般社會大眾無法提供之專業技術或服務(此處將政府機關視為業界，提供其所需之技術或服務)。"
                                                      , "(3) 上述所稱業界，係指依法設立之公民營企業、法人機構(財團法人、社團法人)、學會、專業學術團體、其他非營利機構及國外機構等。"
                                                      , "2.  經費：係指為每年3月統計學校前一年度承接政府部門資助之計畫經費。"
                                                      , "七、承接產學合作計畫經費-企業部門資助 ："
                                                      , "1.  企業部門資助產學合作計畫：係指學校承接產學合作計畫之經費由企業部門資助，包括國營與民營企業。"
                                                      , "2.  產學合作計畫係指學校為促進各類產業發展與廠商合作各類研究發展及其應用，包括專題研究、物質交換、檢測檢驗、技術服務、諮詢顧問等。"
                                                      , "3.  經費：係指為每年3月統計學校前一年度承接企業部門資助之計畫經費。"
                                                      , "八、承接產學合作計畫經費-其他單位資助經費："
                                                      , "1.  其他單位資助產學合作計畫：係指學校承接產學合作計畫之經費由其他單位資助，包括其他大專校院及其附設醫院和育成中心、法人機構、學會、專業學術團體及其他非營利機構、國外機構等承接計畫，例如：財團法人工業技術研究院、各級醫療院所、農會、漁會、信用合作社等。"
                                                      , "2.  產學合作計畫係指學校為促進各類產業發展與廠商合作各類研究發展及其應用，包括專題研究、物質交換、檢測檢驗、技術服務、諮詢顧問等。"
                                                      , "3.  經費：係指為每年3月統計學校前一年度承接其他單位資助之計畫經費。"
                                                      , "九、專任教師每師平均承接「產學合作」計畫經費 ：   係指學校承接【政府部門、企業部門及其他單位資助「產學合作計畫」總經費】除以【全校專任教師數】。"
                                                      , "十、資料來源：	資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】之「研9.學校承接產學計畫經費表」、【教育部技職司技專校院校務資料庫】之「表14-1學校承接產學計畫經費與全校總經費資料表」提供，並以每年3月統計前一年度資料為主，其中專任教師數以前一年度10月15日為資料統計基準日。"
                                                      ,"十一、備註：本表之各項金額數據以新臺幣「元」為統計單位。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "專任教師數", "學校承接產學合作計畫經費小計", "政府部門資助"
                    , "企業部門資助", "其他單位資助","專任教師每師平均承接產學合作計畫經費" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "研2.學校承接各單位資助「產學合作」計畫經費及其每師平均承接金額-以「校」統計";
        }

        private SirdIndustryCooperativeResearchProjectParameterRequest parameters;

        public override IEnumerable<SirdIndustryCooperativeResearchProjectViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdIndustryCooperativeResearchProjectViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<SirdIndustryCooperativeResearchProjectParameterRequest>(Parameter);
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
            IEnumerable<SirdIndustryCooperativeResearchProjectViewModel> FilterCard = FilterExecuting(Parameter);
            SirdIndustryCooperativeResearchProjectCardModel card = new SirdIndustryCooperativeResearchProjectCardModel();
            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                if (FilterCard.Select(x => new { x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card = (from filterdata in FilterCard
                            group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY, } into TourCard
                            select new SirdIndustryCooperativeResearchProjectCardModel()
                            {
                                Year = TourCard.Key.YEAR,
                                Total = TourCard.Sum(x => x.D_6_COUNT),
                                Definition = "",
                            }).SingleOrDefault();
                    card.IsCombine = true;
                }
            }
            return card;
        }
    }
}