using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Research.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.PageParameter;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.BaseInterface;

//using IP_Web.Service.BaseModel;
using IP_Web.Service.Research.OpenData;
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
    public class SirdIndustryCooperativeResearchProjectCaseService : FilterService<SirdIndustryCooperativeResearchProjectCaseViewModel, OPENDATA_R_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_CASE_REPORT_VIEW, SirdIndustryCooperativeResearchProjectCase>, ISirdIndustryCooperativeResearchProjectCaseService
    {
        public SirdIndustryCooperativeResearchProjectCaseService()
            : this(new SirdIndustryCooperativeResearchProjectCase())
        {
        }

        public SirdIndustryCooperativeResearchProjectCaseService(SirdIndustryCooperativeResearchProjectCase obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items = { " "
                                                      , "統計說明"
                                                      , "一、年度[歷史資料]：係指【年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、政府部門：係指學校承接計畫來自政府部門，而政府部門包括中央政府或地方政府，並包含由行政院科技部所訂定之中華民國科技機構名錄之總統府及行政院各部會所屬科技機構，例如：中央研究院、教育部、科技部…等。承接產學合作計畫來自於政府部門的案件數，不包含政府產學合作基礎/環境建構之補助計畫。"
                                                      , "六、企業部門：係指學校承接計畫來自企業部門，而企業部門包括國營與民營企業。"
                                                      , "七、其他單位：係指學校承接計畫來自其他單位，包括其他大專校院及其附設醫院和育成中心、法人機構、學會、專業學術國體及其他非營利機構、國外機構等承接計畫，例如：財團法人工業技術研究院、各級醫療院所、農會、漁會、信用合作社…等。"
                                                      , "八、產學合作計畫/委訓計畫："
                                                      ,"1.	係以學校專任教師名義承接並擔任該計畫於校內之計畫主要主持人者或以學校名義與合作單位簽約之計畫，方可列入計算。"
                                                      ,"2.  以統計前一年度承接計畫案件數，並以合約生效首日為統計年度之基準。"
                                                      ,"3.  學校必須為合作之一方，如學校人員參與他校產學合作計畫或委訓計畫，而學校非為合作合約之一方者，不可列計。"
                                                      ,"4.  學校人員參與他校產學合作計畫或委訓計畫，未經過學校報支經費及簽訂合約者，不可列計。"
                                                      ,"5.  如為整合型計畫，以合約或核定清單可以明確分離者，各項計畫或子計畫可單獨計算。"
                                                      ,"6.  若學校基於管理考量，將一件產學合作計畫劃分為多個會計編號，其計畫件數仍以1件計算，不得以多件認列。"
                                                      , "九、資料來源：資料由【教育部高教司大學校院校務資料庫】之「研10.學校承接產學計畫案件數表」、【教育部技職司技專校院校務資料庫】之「表14-2學校承接產學計畫案件數表」提供，並以每年3月統計前一年度資料為主。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        , "政府部門-產學合作計畫", "政府部門-委訓計畫"
                        , "企業部門-產學合作計畫", "企業部門-委訓計畫"
                        , "其他單位-產學合作計畫", "其他單位-委訓計畫"
                };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "研8.學校承接產學計畫案件數表-以「校」統計";
        }

        public override IEnumerable<SirdIndustryCooperativeResearchProjectCaseViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdIndustryCooperativeResearchProjectCaseViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdIndustryCooperativeResearchProjectCaseParameterRequest parameters =
              ParameterTranslate.Deserialize<SirdIndustryCooperativeResearchProjectCaseParameterRequest>(Parameter);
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