using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.School.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.PageParameter;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.School.OpenData.Interface;
using IP_Web.Service.School.OpenData.ViewModel;
using IP_Web.Service.School.OpenDataPageParameter;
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
    public class SirdSchoolFeesChargesStandardsService : FilterService<SirdSchoolFeesChargesStandardsViewModel, OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW, SirdSchoolFeesChargesStandards>, ISirdSchoolFeesChargesStandardsService
    {
        public SirdSchoolFeesChargesStandardsService()
            : this(new SirdSchoolFeesChargesStandards())
        {
        }

        public SirdSchoolFeesChargesStandardsService(SirdSchoolFeesChargesStandards obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items = { " "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      ,"五、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                      ,"六、學制班別(日間)：係指本國籍日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      ,"七、學費收費基準："
                                                      ,"1.	學校依據大學法、私立學校法及專科以上學校學雜費收取辦法規定向學生收取【學費；雜費】等費用。"
                                                      ,"2.	係指學校向日間學士班以下之「新生」收取【學費】收費基準；「學費」係指與教學活動直接相關，用以支付學校教學、訓輔、研究、人事所需之費用，不包括境外學生之學費收費基準。"
                                                      ,"八、雜費收費基準：係指學校向日間學士班以下之「新生」收取【雜費】之收費基準；「雜費」指與教學活動間接相關，用以支付學校行政、業務、實驗、基本設備使用所需之費用，不包括境外學生之雜費收費基準。"
                                                      ,"九、資料來源：資料由【教育部高教司大學校院校務資料庫】之「校24.日間學制學士班以下學費、雜費收費基準-以「系(所)」統計」、【教育部技職司技專校院校務資料庫】之「表13-8.學校學制資料表」提供，以每年10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"系所名稱"
                        ,"學制班別(日間)"
                        ,"學費收費基準"
                        ,"雜費收費基準"
                        };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_NAME","HEIP_SYSTEM_NAME"
                        , "D_5_COUNT", "D_6_COUNT"
						//, "D_9_COUNT"
                        //, "D_10_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "校1-1.本國籍日間學士班以下學費、雜費收費基準-以「系(所)」統計";
        }

        public override IEnumerable<SirdSchoolFeesChargesStandardsViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdSchoolFeesChargesStandardsViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdSchoolFeesChargesStandardsParameterRequest parameters = ParameterTranslate.Deserialize<SirdSchoolFeesChargesStandardsParameterRequest>(Parameter);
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