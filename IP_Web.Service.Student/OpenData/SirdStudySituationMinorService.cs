using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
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
using Newtonsoft.Json;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Student.OpenData.PageParameter;
using IP_Web.ReportBase.PageParameter;
using IP_Web.Service.Student.OpenData.ToruCard;
using System.Web;

namespace IP_Web.Service.Student.OpenData
{
    public class SirdStudySituationMinorService : FilterService<SirdStudySituationMinorViewModel, OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW, SirdStudySituationMinor>, ISirdStudySituationMinorService
    {
        public SirdStudySituationMinorService()
            : this(new SirdStudySituationMinor())
        {
        }

        public SirdStudySituationMinorService(SirdStudySituationMinor obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items ={" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
                                                      , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "四、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "五、學校名稱：係指【學校校名】。"
                                                      , "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                      , "七、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      , "八、修讀輔系人次：係指學生經行政單位或系所登記確認為具修讀輔系之【男、女】身份者，包括在學學生以前申請通過者(未達修業期滿)及新申請通過者之人次，但不包括中途放棄及已取得資格者。"
                                                      , "九、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學9.校際選課、輔系、雙主修及學分學程學生統計表」、【教育部技職司技專校院校務資料庫】之「表4-6.學學生修輔系、雙主修、修學程及修校際選課人次資料表」提供，每年3月及10月統計前一學期資料。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items ={" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
                                                      , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "四、學校類別：係指【一般大學、技專校院】等。"
                                                      , "五、學校名稱：係指【學校校名】。"
                                                      , "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                      , "七、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      , "八、修讀輔系人次：係指學生經行政單位或系所登記確認為具修讀輔系之【男、女】身份者，包括在學學生以前申請通過者(未達修業期滿)及新申請通過者之人次，但不包括中途放棄及已取得資格者。"
                                                      , "九、資料來源：資料由【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，每年3月及10月統計前一學期資料。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated)
                        ,"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別"
                        , "修讀輔系人次小計", "修讀輔系人次男", "修讀輔系人次女" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
                        , "D_6_COUNT", "D_7_COUNT", "D_8_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "學7.修讀輔系人次-以「系(所)」統計";
        }

        private SirdStudySituationMinorParameterRequest parameters;

        public override IEnumerable<SirdStudySituationMinorViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdStudySituationMinorViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<SirdStudySituationMinorParameterRequest>(Parameter);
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
                    FilterData = FilterData.Where(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    FilterData = FilterData.Where(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                {
                    FilterData = FilterData.Where(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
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
                }
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    FilterData = FilterData.Where(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME).ThenBy(x => x.SORTING_CODE);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<SirdStudySituationMinorViewModel> FilterCard = FilterExecuting(Parameter);
            SirdStudySituationMinorCardModel card = new SirdStudySituationMinorCardModel();
            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                if (FilterCard.Select(x => new { x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    if (FilterCard.Count() > 0)
                    {
                        card = (from filterdata in FilterCard
                                where filterdata.YEAR.Equals(FilterCard.Max(x => x.YEAR)) && filterdata.SEMESTER.Equals(2)
                                group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY, } into TourCard
                                select new SirdStudySituationMinorCardModel()
                                {
                                    Year = TourCard.Key.YEAR,
                                    Total = TourCard.Sum(x => x.D_6_COUNT),
                                    Definition = "",
                                }).SingleOrDefault();
                        card.IsCombine = true;
                    }
                }
            }
            return card;
        }
    }
}