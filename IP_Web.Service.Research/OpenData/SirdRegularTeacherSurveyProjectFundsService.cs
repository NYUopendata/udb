using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Research.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.PageParameter;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Research.OpenData.Interface;
using IP_Web.Service.Research.OpenData.PageParameter;
using IP_Web.Service.Research.OpenData.ViewModel;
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
    public class SirdRegularTeacherSurveyProjectFundsService : FilterService<SirdRegularTeacherSurveyProjectFundsViewModel, OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW, SirdRegularTeacherSurveyProjectFunds>, ISirdRegularTeacherSurveyProjectFundsService
    {
        public SirdRegularTeacherSurveyProjectFundsService()
            : this(new SirdRegularTeacherSurveyProjectFunds())
        {
        }

        public SirdRegularTeacherSurveyProjectFundsService(SirdRegularTeacherSurveyProjectFunds obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items =  {" "
                                                    , "統計說明"
                                                    , "一、年度[歷史資料]：係指【年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、專任教師數："
                                                    ,"1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師數，包括任教中、帶職帶薪、留職停薪及借調到政府單位、學校聘任之境內、外之專任教師，但不包括借調至他校或民間以及僅授課於「附設進修學院及附設進修專校」之專任教師。"
                                                    ,"2.  專任教師數以每年10月15日為資料統計基準日。例：學校承接「學術研究」計畫經費為105年度者，其專任教師數以當年度10月15日之資料統計數據呈現。"
                                                    , "六、學術研究計畫經費-政府部門：係指學校辦理學術研究計畫之經費來源為中央政府或地方政府資助，政府部門包含由行政院科技部所訂定之「中華民國科技機構名錄」之總統府及行政院各部會所屬科技機構部分，例如：中央研究院、教育部、經濟部、農委會、科技部…等。計畫經費細分調查各部會資助金額，其中包括教育部、科技部、經濟部、勞動部、農委會及其他。"
                                                    ,"七、學術研究計畫經費-企業資助：係指學校辦理學術研究計畫之經費來源為企業部門資助，企業部門包括國營與民營企業。"
                                                    ,"八、學術研究計畫經費-其他單位資助：係指學校辦理學術研究計畫之經費來源為其他大專校院及其附設醫院和育成中心、法人機構、學會、專業學術團體及其他非營利機構、國外機構等資助，例如：財團法人工業技術研究院、各級醫療院所、農會、漁會、信用合作社等。"
                                                    ,"九、學術研究計畫經費-學校自籌 ：	係指學校辦理學術研究計畫之經費來源為學校自籌經費，亦即學校自行提撥辦理經費，非向校外其他單位申請之經費。"
                                                    ,"十、專任教師每師平均-承接政府、企業及其他部門資助學術研究計畫經費：	係指學校獲【政府部門、企業部門及其他單位資助「學術研究計畫」總經費】除以【全校專任教師數】。"
                                                    ,"十一、專任教師每師平均-承接學校自籌補助學術研究計畫經費  ：  係指學校【自籌「學術研究計畫」總經費】除以【全校專任教師數】。"
                                                    ,"十二、資料來源：資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】之「研4.學校學術研究計畫成效表」、【教育部技職司技專校院校務資料庫】之「表1-8.教師承接政府部門計畫案、產學計畫案及技術服務案資料表」、「表6-2.非由教師承接之產學合作資料表」提供，並以每年3月統計前一年度資料為主，其中專任教師數以前一年度10月15日為資料統計基準日。"
                                                    ,"十三、備註：本表之各項金額數據以新臺幣「元」為統計單位。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items =  {" "
                                                    , "統計說明"
                                                    , "一、年度[歷史資料]：係指【年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、專任教師數："
                                                    ,"1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師數，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師，但不包括借調至他校或民間之專任教師。"
                                                    ,"2.  專任教師數以每年10月15日為資料統計基準日。例：學校承接「學術研究」計畫經費為105年度者，其專任教師數以當年度10月15日之資料統計數據呈現。"
                                                    , "六、學術研究計畫經費-政府部門：係指學校辦理學術研究計畫之經費來源為中央政府或地方政府資助，政府部門包含由行政院科技部所訂定之「中華民國科技機構名錄」之總統府及行政院各部會所屬科技機構部分，例如：中央研究院、教育部、經濟部、農委會、科技部…等。計畫經費細分調查各部會資助金額，其中包括教育部、科技部、經濟部、勞動部、農委會及其他。"
                                                    ,"七、學術研究計畫經費-企業資助：係指學校辦理學術研究計畫之經費來源為企業部門資助，企業部門包括國營與民營企業。"
                                                    ,"八、學術研究計畫經費-其他單位資助：係指學校辦理學術研究計畫之經費來源為其他大專校院及其附設醫院和育成中心、法人機構、學會、專業學術團體及其他非營利機構、國外機構等資助，例如：財團法人工業技術研究院、各級醫療院所、農會、漁會、信用合作社等。"
                                                    ,"九、學術研究計畫經費-學校自籌 ：	係指學校辦理學術研究計畫之經費來源為學校自籌經費，亦即學校自行提撥辦理經費，非向校外其他單位申請之經費。"
                                                    ,"十、專任教師每師平均-承接政府、企業及其他部門資助學術研究計畫經費：	係指學校獲【政府部門、企業部門及其他單位資助「學術研究計畫」總經費】除以【全校專任教師數】。"
                                                    ,"十一、專任教師每師平均-承接學校自籌補助學術研究計畫經費  ：  係指學校【自籌「學術研究計畫」總經費】除以【全校專任教師數】。"
                                                    ,"十二、資料來源：	資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，並以每年3月統計前一年度資料為主，其中專任教師數以前一年度10月15日為資料統計基準日。"
                                                    ,"十三、備註：本表之各項金額數據以新臺幣「元」為統計單位。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "專任教師數", "學校承接「學術研究」計畫經費(單位：元)-小計", "學校承接「學術研究」計畫經費(單位：元)-政府部門資助"
                    , "學校承接「學術研究」計畫經費(單位：元)-企業部門資助", "學校承接「學術研究」計畫經費(單位：元)-其他單位資助","學校承接「學術研究」計畫經費(單位：元)-學校自籌經費","專任教師每師平均-承接政府、企業及其他部門資助學術研究計畫經費(單位：元)","專任教師每師平均-承接學校自籌補助學術研究計畫經費(單位：元)" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE", "UNIVERSITY_TYPE", "UNIVERSITY_ID", "UNIVERSITY_NAME", "Teacher_Count", "Detials_Total", "Gov_Total", "Ent_Total", "Other_Total", "Sch_Dollar", "Geo_Each_Teacher", "S_Each_Teacher" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "研5.專任教師獲資助「學術研究」計畫經費及其每師平均承接金額-以「校」統計";
        }

        public override IEnumerable<SirdRegularTeacherSurveyProjectFundsViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdRegularTeacherSurveyProjectFundsViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdRegularTeacherSurveyProjectFundsParameterRequest parameters =
              ParameterTranslate.Deserialize<SirdRegularTeacherSurveyProjectFundsParameterRequest>(Parameter);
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
            throw new NotImplementedException();
        }
    }
}