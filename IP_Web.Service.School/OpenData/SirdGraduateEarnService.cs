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
    public class SirdGraduateEarnService : FilterService<SirdGraduateEarnViewModel, OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW, SirdGraduateEarn>, ISirdGraduateEarnService
    {
        public SirdGraduateEarnService()
            : this(new SirdGraduateEarn())
        {
        }

        public SirdGraduateEarnService(SirdGraduateEarn obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                    , "統計說明"
                                                    , "一、學年度：係指【學年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                    , "六、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                    ,"七、畢業專業學分數：係指系所規劃新生於入學時，應修習畢業之【專業必修；專業選修】學分數，惟不包括「畢業通識/共同學分數」及「實習學分」及「畢業實習學分數」等。"
                                                    ,"八、畢業通識/共同學分數："
                                                    ,"1.係指系所規劃新生於入學時，應修【畢業通識/共同(包括軍訓、體育、勞作教育等)】之必、選修學分數。"
                                                    ,"2.若學校系所未將「通識/共同學分數」之選修科目列為畢業條件者，則以0列計。"
                                                    ,"九、畢業實習學分數 ：係指系所規劃新生於入學時，應修【畢業實習學分數】，包括校內、校外之必修學分。"
                                                    ,"十、畢業其他畢業學分數 ：  係指包括「自由選修」等其他無法歸類之畢業學分數。"
                                                    ,"十一、畢業總學分數：  係指系所規劃新生於入學時之畢業總學分數。"
                                                    ,"十二、備註：  本表不呈現已停招之系所資訊。"
                                                    ,"十三、資料來源 ：   資料由【教育部高教司大學校院校務資料庫】之「校15.畢業學分結構表」、【教育部技職司技專校院校務資料庫】之「表3-1.新生入學的畢業學分結構統計表」提供，以每年10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼","系所名稱","學制班別(日間)"
                        ,"畢業專業學分數","畢業通識/共同學分數","畢業實習學分數","畢業其他畢業學分數","畢業總學分數"
                };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID","ISCED_NAME","HEIP_SYSTEM_NAME"
                        , "D_5_COUNT", "D_6_COUNT","D_7_COUNT","D_8_COUNT","D_9_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "校3.日間學士班以下畢業學分結構-以「系(所)」統計";
        }

        public override IEnumerable<SirdGraduateEarnViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdGraduateEarnViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdGraduateEarnParameterRequest parameters = ParameterTranslate.Deserialize<SirdGraduateEarnParameterRequest>(Parameter);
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
                //if (parameters.Semester != null && parameters.Semester.Length > 0)
                //    FilterData = FilterData.Where(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    FilterData = FilterData.Where(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    FilterData = FilterData.Where(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                    FilterData = FilterData.Where(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    FilterData = FilterData.Where(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID).ThenBy(x => x.ISCED_ID).ThenBy(x => x.SORTING_CODE);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            throw new NotImplementedException();
        }
    }
}