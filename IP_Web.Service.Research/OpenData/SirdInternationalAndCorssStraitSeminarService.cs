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
    public class SirdInternationalAndCorssStraitSeminarService : FilterService<SirdInternationalAndCorssStraitSeminarViewModel, OPENDATA_R_SIRD_INTERNATIONAL_AND_CORSS_STRAIT_SEMINAR_REPORT_VIEW, SirdInternationalAndCorssStraitSeminar>, ISirdInternationalAndCorssStraitSeminarService
    {
        public SirdInternationalAndCorssStraitSeminarService()
            : this(new SirdInternationalAndCorssStraitSeminar())
        {
        }

        public SirdInternationalAndCorssStraitSeminarService(SirdInternationalAndCorssStraitSeminar obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  { " "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、合作學校國別(地區)區域別：包括【東協地區；南亞地區；大陸地區；港澳地區；其他亞洲地區；北美洲地區；中南美洲地區；歐洲地區；非洲地區】之國家，詳細國家之區域別，請參閱後附表。"
                                                      , "六、與國外及兩岸大學建立姊妹校數：係指學校與國外及兩岸大學簽訂締結姊妹校協議書，進行交流合作或學術研究之外國學校數。"
                                                      , "七、與國外及兩岸學校進行學術合作交流計畫：係指學校教師參與【共同研究計畫、赴國外使用大型或貴重設施之專題研究計畫、屬國際大型方案計畫或專題計畫之子計畫及國際合作共同研究計畫】等；其「金額」係指計畫總經費。"
                                                      , "八、資料來源：資料由【教育部高教司大學校院校務資料庫】之「研8.學校辦理國際及兩岸學術交流活動統計表」、【教育部技職司技專校院校務資料庫】之「表4-12.雙聯學制學生人數統計表、表6-3學校辦理國內及國際合作與交流資料表」提供，並以每年10月統計前一學年度資料為主。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "合作學校國別(地區)區域別"
                        , "與國外及兩岸大學建立姊妹校數"/*, "建立跨國學位合作(雙聯學制)學校數"*/
					, "與國外及兩岸學校進行學術合作交流計畫件數", "與國外及兩岸學校進行學術合作交流計畫金額" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","AREA", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT"
                        };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "研7. 學校辦理國際及兩岸學術交流活動統計-以「校」統計";
        }

        public override IEnumerable<SirdInternationalAndCorssStraitSeminarViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdInternationalAndCorssStraitSeminarViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdInternationalAndCorssStraitSeminarParameterRequest parameters =
              ParameterTranslate.Deserialize<SirdInternationalAndCorssStraitSeminarParameterRequest>(Parameter);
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