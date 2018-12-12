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
    public class MoeTuitionsFeesWavierService : FilterService<MoeTuitionsFeesWavierViewModel, OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW, MoeTuitionsFeesWavier>, IMoeTuitionsFeesWavierService
    {
        public MoeTuitionsFeesWavierService()
            : this(new MoeTuitionsFeesWavier())
        {
        }

        public MoeTuitionsFeesWavierService(MoeTuitionsFeesWavier obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =   {" "
                                                    , "統計說明"
                                                    , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                    , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
                                                    , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "四、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "五、學校名稱：係指【學校校名】。"
                                                    , "六、學雜費減免人數：係指學校各類就學優待減免學雜費補助對象，包括【低收入戶學生、中低收入戶學生、身心障礙學生及身心障礙人士子女、特殊境遇家庭之子女及原住民學生】等分類。"
                                                    , "七、資料來源：資料由【教育部高教司】、【教育部技職司】提供，並以每年10月提供前一學年度資料。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "學期", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"小計","低收入戶學生","中低收入戶學生","身心障礙學生及身心障礙人士子女","特殊境遇家庭之子女","原住民學生"
                };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                    , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
                    };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "校12.學雜費減免人數-以「校」統計";
        }

        public override IEnumerable<MoeTuitionsFeesWavierViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<MoeTuitionsFeesWavierViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                MoeTuitionsFeesWavierParameterRequest parameters = ParameterTranslate.Deserialize<MoeTuitionsFeesWavierParameterRequest>(Parameter);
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
                if (parameters.Semester != null && parameters.Semester.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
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