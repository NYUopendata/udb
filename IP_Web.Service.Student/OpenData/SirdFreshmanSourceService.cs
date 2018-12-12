using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Extension.Pagination;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Student.OpenData.PageParameter;
using IP_Web.ReportBase.PageParameter;
using System.Web;

namespace IP_Web.Service.Student.OpenData
{
    public class SirdFreshmanSourceService : FilterService<SirdFreshmanSourceViewModel, OPENDATA_S_SIRD_FRESHMAN_SOURCE_REPORT_VIEW, SirdFreshmanSource>, ISirdFreshmanSourceService
    {
        public SirdFreshmanSourceService()
            : this(new SirdFreshmanSource())
        {
        }

        public SirdFreshmanSourceService(SirdFreshmanSource obj)
            : base(obj)
        { }

        //public override SirdFreshmanSourceViewModel GetSingle(string pk)
        //      {
        //          SirdFreshmanSourceViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
        //          return model;
        //      }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      , "六、縣市別：係指日間學制學士班(含副學士)一年級入學新生之戶籍地所屬縣市別。"
                                                      , "七、區/鄉/鎮/市：係指日間學制學士班(含副學士)一年級入學新生之戶籍地所屬區/鄉/鎮/市。"
                                                      , "八、日間學制學士班(含副學士)一年級入學新生人數：係指統計當學年度「日間學制學士班(含副學士)一年級」入學新生，且具備正式學籍之中華民國國籍【男、女】學生人數，不包括轉學生、選讀生、保留入學資格者、休學之復學生、學分班學生、外國學生、僑生、港澳生及大陸地區學生等。"
                                                      , "九、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學22.日間學制學士班(含副學士)一年級入學新生來源統計表」、【教育部技職司技專校院校務資料庫】之「表2-6.大專校院入學新生來源統計表」提供，並以每年10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","學制班別", "縣市別", "區/鄉/鎮/市", "日間學制學士班(含副學士)一年級入學新生人數小計"
                    , "日間學制學士班(含副學士)一年級入學新生人數男", "日間學制學士班(含副學士)一年級入學新生人數女" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","HEIP_SYSTEM_NAME", "CITY", "TOWN"
                        , "D_6_COUNT", "D_7_COUNT", "D_8_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "學15.日間學制學士班(含副學士)一年級入學新生來源表-以「校(含學制班別)」統計";
        }

        public override IEnumerable<SirdFreshmanSourceViewModel> FilterExecuting(string Parameter)
        {
            SirdFreshmanSourceParameterRequest parameters = null;
            IEnumerable<SirdFreshmanSourceViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), (x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<SirdFreshmanSourceParameterRequest>(Parameter);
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
                //StudentParameterRequest parameters = ParameterTranslate.Deserialize<StudentParameterRequest>(Parameter);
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
                //if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                //FilterData = FilterData.Where(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    FilterData = FilterData.Where(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));

                //if (!string.IsNullOrEmpty(parameters.DepartmentName))
                //{
                //FilterData = FilterData.Where(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                /// 模糊比對，待修正，需計算字符編輯距離，才能得出最正確結果
                //List<string> strArray = new List<string>();
                //IEnumerator stringArray = parameters.DepartmentName.GetEnumerator();
                //while (stringArray.MoveNext())
                //{
                //    //政{ 1,1}|\n | 資{ 1,1}|\n | 管{ 1,1}|\n
                //    string strregexmatch = "{1,1}|\n";
                //    strArray.Add(string.Format("{0}{1}", stringArray.Current.ToString(), strregexmatch));
                //}
                //string regexparameter = string.Join("|", strArray.ToArray());
                //var rx = new Regex(regexparameter, RegexOptions.IgnoreCase);

                //var deviceIds = FilterDate.Select(x => x.D_4_COUNT).AsEnumerable();
                //var matchingIds = deviceIds.Where(name => rx.IsMatch(name)).ToList();
                //FilterDate = FilterDate.Where(x => matchingIds.Contains(x.D_4_COUNT));
                //}
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    FilterData = FilterData.Where(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.CITY).ThenBy(x => x.TOWN).ThenBy(x => x.SORTING_CODE);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            throw new NotImplementedException();
        }
    }
}