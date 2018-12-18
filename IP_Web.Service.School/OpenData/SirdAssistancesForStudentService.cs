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
    public class SirdAssistancesForStudentService : FilterService<SirdAssistancesForStudentViewModel, OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_REPORT_VIEW, SirdAssistancesForStudent>, ISirdAssistancesForStudentService
    {
        public SirdAssistancesForStudentService()
            : this(new SirdAssistancesForStudent())
        {
        }

        public SirdAssistancesForStudentService(SirdAssistancesForStudent obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、在學學生數：係指學校當學年度(10月15日)具備正式學籍之在學學生【男、女】總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"
                                                      , "六、獲弱勢學生助學計畫補助之受惠學生人數：係指依據「大專校院弱勢學生助學計畫」規定申請並獲補助之受惠學生【男、女】人數。"
                                                      , "七、每千名學生獲弱勢學生助學計畫補助之受惠學生人數比率：係指【獲弱勢學生助學計畫補助之受惠學生人數】占【每千名全校在學學生人數】之比率。受惠學生人數比率 = 受惠學生人數/(全校在學學生人數/1000)"
                                                      , "八、資料來源：資料由【教育部統計處】、【教育部高教司】、【教育部技職司】提供，並以每年10月提供前一學年度資料。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、在學學生數：係指學校當學年度(10月15日)具備正式學籍之在學學生【男、女】總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"
                                                      , "六、獲弱勢學生助學計畫補助之受惠學生人數：係指依據「大專校院弱勢學生助學計畫」規定申請並獲補助之受惠學生【男、女】人數。"
                                                      , "七、每千名學生獲弱勢學生助學計畫補助之受惠學生人數比率：係指【獲弱勢學生助學計畫補助之受惠學生人數】占【每千名全校在學學生人數】之比率。受惠學生人數比率 = 受惠學生人數/(全校在學學生人數/1000)"
                                                      , "八、資料來源：資料由【教育部統計處】、【教育部高教司】、【教育部技職司】提供，並以每年10月提供前一學年度資料。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated)
                        ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        , "在學學生數-小計"
                        , "在學學生數-男"
                        , "在學學生數-女"
                        , "獲弱勢學生助學計畫補助之受惠學生人數-小計"
                        , "獲弱勢學生助學計畫補助之受惠學生人數-男"
                        , "獲弱勢學生助學計畫補助之受惠學生人數-女"
                        , "每千名學生獲弱勢學生助學計畫補助之受惠學生人數比率(%)"
                     };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "校10.獲弱勢學生助學計畫補助之受惠學生人數及其比率-以「校」統計";
        }

        public override IEnumerable<SirdAssistancesForStudentViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdAssistancesForStudentViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdAssistancesForStudentParameterRequest parameters = ParameterTranslate.Deserialize<SirdAssistancesForStudentParameterRequest>(Parameter);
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