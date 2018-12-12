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
    public class SirdParticipationService : FilterService<SirdParticipationViewModel, OPENDATA_S_SIRD_PARTICIPATION_REPORT_VIEW, SirdParticipation>, ISirdParticipationService
    {
        public SirdParticipationService()
            : this(new SirdParticipation())
        {
        }

        public SirdParticipationService(SirdParticipation obj)
            : base(obj)
        { }

        //public override SirdParticipationViewModel GetSingle(string pk)
        //{
        //    SirdParticipationViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
        //    return model;
        //}

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、系所名稱：係指【學校系、所、學位學程之名稱】。"
                                                      , "六、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      , "七、參與競獲獎人次：係指以學校名義參加競賽之獲獎人次，每場競賽至少3間學校(含)以上參與，並以獲獎日期落於統計時間內為計算基準。"
                                                      , "八、學生論文出版及展演活動：係指論文以專書出版或出版在具匿名審查制度之期刊、研討會發表(壁報)論文篇數及人次或校外展演活動數及人次，並以出版日期或實際展演日期落於統計時間內為計算基準。本表項目不包含學位論文、畢業展覽、系所自辦之研究生論文研討會。"
                                                      , "九、在學學生出席國際會議人次：係指學校【在學學生】出席國際會議之學生人次。以實際出席會議日期落於統計時間內為計算基準。"
                                                      , "十、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學19.學生參與競賽、論文出版等成效統計表」、【教育部技職司技專校院校務資料庫】之「表4-8-4.學生參與競賽、論文出版等成效統計表」提供，每年10月統計前一學年度資料。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "系所代碼", "系所名稱","學制班別", "參與競獲獎人次", "學生論文出版及展演活動篇數(場數)", "學生論文出版及展演活動人次"
                    , "在學學生出席國際會議人次" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "ISCED_ID", "ISCED_NAME","HEIP_SYSTEM_NAME"
                        , "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "學16.在學學生參與競賽、論文出版等成效-以「系(所)」統計";
        }

        public override IEnumerable<SirdParticipationViewModel> FilterExecuting(string Parameter)
        {
            SirdParticipationParameterRequest parameters = null;
            IEnumerable<SirdParticipationViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), (x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<SirdParticipationParameterRequest>(Parameter);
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
                    .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME).ThenBy(x => x.SORTING_CODE);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            throw new NotImplementedException();
        }
    }
}