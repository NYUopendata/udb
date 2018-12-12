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
    public class SirdRequiredElectiveSubjectEarnService : FilterService<SirdRequiredElectiveSubjectEarnViewModel, OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW, SirdRequiredElectiveSubjectEarn>, ISirdRequiredElectiveSubjectEarnService
    {
        public SirdRequiredElectiveSubjectEarnService()
            : this(new SirdRequiredElectiveSubjectEarn())
        {
        }

        public SirdRequiredElectiveSubjectEarnService(SirdRequiredElectiveSubjectEarn obj)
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
                                                    , "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                    , "七、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                    ,"八、專業必修實際開設學分數："
                                                    ,"1.	專業必修實際開設學分數：係指前一學期該學制實際開設之專業必修總學分數。若為暑期開課之學分，則以「實際授課(開課)學年度」列計。"
                                                    ,"2.  學期必修學分實際開設數中，若屬於合開之課程，將以「實際開設課程」之學制認列，如無法區分實際開設之學制，則規為「高年級」學分數。"
                                                    ,"3.  若為學院共同必修之開課學分數或重補修課程，皆不列計入。"
                                                    ,"九、專業選修實際開設學分數："
                                                    ,"1.專業選修實際開設學分數：係指前一學期該學制實際開設之專業選修總學分數。若為暑期開課之學分，則以「實際授課(開課)學年度」列計。"
                                                    ,"2.學期選修學分實際開設數中，若屬於合開之課程，將以「實際開設課程」之學制認列，如無法區分實際開設之學制，則規為「高年級」學分數。"
                                                    ,"3.  若為學院共同選修之開課學分數或重補修課程，皆不列計入。"
                                                    ,"十、資料來源：資料由【教育部高教司大學校院校務資料庫】之「校14.系所專業必、選修實際開設學分數統計表」、【教育部技職司技專校院校務資料庫】之「表3-5.實際開課結構統計表」提供，每年3月及10月統計前一學期資料。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼","系所名稱","學制班別"
                        ,"專業必修實際開設學分數","專業選修實際開設學分數"
                };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID","ISCED_NAME","SYSTEM_NAME"
                        , "EARN_01", "EARN_02"
                };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "校2. 日間學士班以下專業必、選修實際開設學分數-「以系(所)」統計";
        }

        public override IEnumerable<SirdRequiredElectiveSubjectEarnViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdRequiredElectiveSubjectEarnViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdRequiredElectiveSubjectEarnParameterRequest parameters = ParameterTranslate.Deserialize<SirdRequiredElectiveSubjectEarnParameterRequest>(Parameter);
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
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    FilterData = FilterData.Where(x => x.ISCED_NAME.StartsWith(parameters.IscedId));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    FilterData = FilterData.Where(x => parameters.EduSystem.Contains(x.SYSTEM_ID));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID).ThenBy(x => x.ISCED_ID).ThenBy(x => x.SORTING_CODE);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            throw new NotImplementedException();
        }
    }
}