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
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Student.OpenData.PageParameter;
using IP_Web.ReportBase.PageParameter;
using Newtonsoft.Json;
using IP_Web.Service.Student.OpenData.ToruCard;
using System.Web;

namespace IP_Web.Service.Student.OpenData
{
    public class StatForeignStudentService : FilterService<StatForeignStudentViewModel, OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW, StatForeignStudent>, IStatForeignStudentService
    {
        public StatForeignStudentService()
            : this(new StatForeignStudent())
        {
        }

        public StatForeignStudentService(StatForeignStudent obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                      , "六、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      , "七、境外學位生數："
                                                      , "1.本表境外學位生數：包括學校【外國學生、僑生、港澳生、大陸地區】學位生之【男、女】加總。"
                                                      , "2.外國學生："
                                                      ,"(1)	外國學生：係指未具僑生身分，依「外國學生來臺就學辦法」或依國內一般升學管道入學，並具正式學籍之外國學生。"
                                                      ,"(2) 雙聯學制外國學生係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第6條修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位。"
                                                      , "3.	僑生：係指符合「僑生回國就學及輔導辦法」或依國內一般升學管道入學，並具正式學籍之僑生，不包括國立臺灣師範大學僑生先修部人數。"
                                                      , "4.	港澳生：係指依「香港澳門居民來臺就學辦法」或依國內一般升學管道入學，並具正式學籍之港澳學生。"
                                                      , "5.大陸地區來臺學位生：係指依「大陸地區人民來臺就讀專科以上學校辦法」入學並具正式學籍之大陸地區學生。"
                                                      , "八、境外學位生數之在學比率(%)：係指學校【日間學制境外學生人數】占【日間學制在學學生數】之比率。"
                                                      , "九、資料來源：資料由【教育部統計處】提供，以每年10月15日為統計基準日，其中外國學生（含雙聯學制生）、僑生、港澳生資料由「全國大專校院境外生資料管理資訊系統」產出；大陸地區來臺學位生數由「大學校院招收大陸地區學生聯合招生委員會」產出。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                      , "六、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      , "七、境外學位生數："
                                                      , "1.本表境外學位生數：包括學校【外國學生、僑生、港澳生、大陸地區】學位生之【男、女】加總。"
                                                      , "2.外國學生：(1) 外國學生：係指未具僑生身分，依「外國學生來臺就學辦法」入學，並具正式學籍之外國學生。(2) 雙聯學制外國學生係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第6條修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位。"
                                                      , "3.僑生：係指符合「僑生回國就學及輔導辦法」入學並具正式學籍之僑生，不包括國立臺灣師範大學僑生先修部人數。"
                                                      , "4.港澳生：係指依「香港澳門居民來臺就學辦法」入學並具正式學籍之港澳學生。"
                                                      , "5.大陸地區來臺學位生：係指依「大陸地區人民來臺就讀專科以上學校辦法」入學並具正式學籍之大陸地區學生。"
                                                      , "八、境外學位生數之在學比率：係指學校【日間學制境外學生人數】占【日間學制在學學生數】之比率。"
                                                      , "九、資料來源：資料由【教育部統計處】提供，以每年10月15日為統計基準日，其中外國學生（含雙聯學制生）、僑生、港澳生資料由「全國大專校院境外生資料管理資訊系統」產出；大陸地區來臺學位生數由「大學校院招收大陸地區學生聯合招生委員會」產出。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別(日間)", "境外學位生數小計"
                    , "境外學位生數男", "境外學位生數女","境外學位生數之在學比率(%)" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT"};
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "學3-1.境外學位生數及其在學比率-以「系(所)」統計";
        }

        private ForeignStudentParameterRequest parameters;

        public override IEnumerable<StatForeignStudentViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<StatForeignStudentViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<ForeignStudentParameterRequest>(Parameter);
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
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    FilterData = FilterData.Where(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    FilterData = FilterData.Where(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                {
                    FilterData = FilterData.Where(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                    /// 模糊比對，待修正，需計算字符編輯距離，才能得出最正確結果
                    //List<string> strArray = new List<string>();
                    //IEnumerator stringArray = departmentName.GetEnumerator();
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
            IEnumerable<StatForeignStudentViewModel> FilterCard = FilterExecuting(Parameter);
            StatForeignStudentCardModel card = new StatForeignStudentCardModel();
            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                if (FilterCard.Select(x => new { x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card = (from filterdata in FilterCard
                            where filterdata.YEAR.Equals(FilterCard.Max(x => x.YEAR))
                            group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY, } into TourCard
                            select new StatForeignStudentCardModel()
                            {
                                Year = TourCard.Key.YEAR,
                                Total = TourCard.Sum(x => x.D_5_COUNT),
                                Definition = "",
                            }).SingleOrDefault();
                    card.IsCombine = true;
                }
            }
            return card;
        }
    }
}