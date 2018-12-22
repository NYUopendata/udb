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
using IP_Web.Service.Student.OpenData.ToruCard;
using System.Web;

namespace IP_Web.Service.Student.OpenData
{
    public class StatDepartmentRegistrationRateService : FilterService<StatDepartmentRegistrationRateViewModel, OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW, StatDepartmentRegistrationRate>, IStatDepartmentRegistrationRateService
    {
        public StatDepartmentRegistrationRateService()
            : this(new StatDepartmentRegistrationRate())
        {
        }

        public StatDepartmentRegistrationRateService(StatDepartmentRegistrationRate obj)
            : base(obj)
        { }

        //public override StatDepartmentRegistrationRateViewModel GetSingle(string pk)
        //{
        //    StatDepartmentRegistrationRateViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
        //    return model;
        //}

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items = {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                      , "六、日間/進修：係指【日間部(學制)、進修部(學制)(含在職專班)】"
                                                      , "七、學制班別：係指【五專、二專、二年制大學(二技)、學士班(含四技)、碩士班、博士班、附設進院、附設進專】。"
                                                      , "八、當學年度總量內核定新生招生名額(A)：係指經教育部總量內核定當學年度各科系所【新生招生名額】，不包括各類外加名額。"
                                                      , "九、當學年度新生保留入學資格人數(B)：	係指當學年度應入學就讀新生，可能因服兵役或其他…等特殊情況向學校申請【保留入學資格者】；惟學生若屬於前學年度申請保留入學資格者，則不採計。"
                                                      , "十、當學年度總量內新生招生核定名額之實際註冊人數(C) ： "
                                                      , "1.  係指學校每年10月15日填報教育部總量內核定當學年度新生招生名額之【完成實際註冊程序之人數】，包括完成註冊之新生休學人數，但不包括各類外加名額人數、退學學生、當學年度新生保留入學資格者及前學年度新生保留入學資格之復學者。"
                                                      , "2.	本表「實際註冊人數(C)」應≦「總量內核定當學年度新生招生名額(A)」，惟實際註冊人數若有經教育部核定「增額錄取」時，該校「實際註冊人數(C)」得>「總量內核定當學年度新生招生名額(A)」。"
                                                      , "十一、當學年度新生註冊率(%)D=〔C/(A-B)〕＊100％ ：	"
                                                      , "1.  新生註冊率係指學校【新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】，同一系科所，不論分組或分部資料，均合併計算。"
                                                      , "2.  若學校因「增額錄取」因素造成學校實際註冊人數高於核定招生名額，其註冊率超過100％者，將以100％呈現。"
                                                      , "十二、系所招生特色說明：為使學生、家長同時瞭解學校各學制及系科所特色，將一併呈現學校各學制及系科所【招生特色說明及其資訊網】等資訊。"
                                                      , "十三、備註："
                                                      , "1.	本表104學年度前以【各校日間部各學制之系科所】為公開對象；105學年度起將調整為【各校各學制之系科所】及【各校各學制】為公開對象。"
                                                      , "2.  103學年度技專校院部分系科所開放高中生申請入學，系統分別計算2種註冊率，1為不含高中生申請入學，2僅含高中生申請入學；104學年度起將不再呈現僅含高中生申請入學之註冊率；105學年度技專校院增納「附設進修學院」及「附設進修專校」註冊情形。"
                                                      , "十四、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學24.大學學系、所、學位學程核定招生名額「總量內新生註冊率」統計表」、【教育部技職司技專校院校務資料庫】之「報表2-1-3-1技專校院學系、所、學位學程核定招生名額總量內新生註冊率統計表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items = {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                      , "六、日間/進修：係指【日間部(學制)、進修部(學制)(含在職專班)】"
                                                      , "七、學制班別：係指【五專、二專、二年制大學(二技)、學士班(含四技)、碩士班、博士班、附設進院、附設進專】。"
                                                      , "八、當學年度總量內核定新生招生名額(A)：係指經教育部總量內核定當學年度各科系所【新生招生名額】，不包括各類外加名額。"
                                                      , "九、當學年度新生保留入學資格人數(B)：	係指當學年度應入學就讀新生，可能因服兵役或其他…等特殊情況向學校申請【保留入學資格者】；惟學生若屬於前學年度申請保留入學資格者，則不採計。"
                                                      , "十、當學年度總量內新生招生核定名額之實際註冊人數(C) ： "
                                                      , "1.  係指學校每年10月15日填報教育部總量內核定當學年度新生招生名額之【完成實際註冊程序之人數】，包括完成註冊之新生休學人數，但不包括各類外加名額人數、退學學生、當學年度新生保留入學資格者及前學年度新生保留入學資格之復學者。"
                                                      , "2.  本表「實際註冊人數(C)」應≦「總量內核定106學年度新生招生名額(A)」，惟實際註冊人數若有經教育部核定「增額錄取」時，該校「實際註冊人數(C)」得>「總量內核定106學年度新生招生名額(A)」。"
                                                      , "十一、當學年度新生註冊率(%)D=〔C/(A-B)〕＊100％ ：	"
                                                      , "1.  新生註冊率係指學校【新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】，同一系科所，不論分組或分部資料，均合併計算。"
                                                      , "2.  若學校因「增額錄取」因素造成學校實際註冊人數高於核定招生名額，其註冊率超過100％者，將以100％呈現。"
                                                      , "十二、系所招生特色說明：為使學生、家長同時瞭解學校各學制及系科所特色，將一併呈現學校各學制及系科所【招生特色說明及其資訊網】等資訊。"
                                                      , "十三、備註："
                                                      , "1.	本表104學年度前以【各校日間部各學制之系科所】為公開對象；105學年度起將調整為【各校各學制之系科所】及【各校各學制】為公開對象。"
                                                      , "2.  103學年度技專校院部分系科所開放高中生申請入學，系統分別計算2種註冊率，1為不含高中生申請入學，2僅含高中生申請入學；104學年度起將不再呈現僅含高中生申請入學之註冊率；105學年度技專校院增納「附設進修學院」及「附設進修專校」註冊情形。"
                                                      , "十四、資料來源：資料由【教育部統計處】提供，以每年10月15日為統計基準日。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "日間/進修", "學制班別"
                    , "當學年度總量內核定新生招生名額(A)", "當學年度新生保留入學資格人數(B)","當學年度總量內新生招生核定名額之實際註冊人數(C)","當學年度新生註冊率(%)D=〔C/(A-B)〕＊100％","系所招生特色說明","招生特色說明資訊網" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "ISCED_ID", "ISCED_NAME", "DNS_NAME", "HEIP_SYSTEM_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "學12-1.新生註冊率-以「系(所)」統計";
        }

        private StatDepartmentRegistrationRatParameterRequest parameters;

        public override IEnumerable<StatDepartmentRegistrationRateViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<StatDepartmentRegistrationRateViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), (x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<StatDepartmentRegistrationRatParameterRequest>(Parameter);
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
            IEnumerable<StatDepartmentRegistrationRateViewModel> FilterCard = FilterExecuting(Parameter);
            StatDepartmentRegistrationRateCardModel card = new StatDepartmentRegistrationRateCardModel();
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
                            select new StatDepartmentRegistrationRateCardModel()
                            {
                                Year = filterdata.YEAR,
                                RegistrationRate = filterdata.D_8_COUNT,
                                Definition = "",
                            }).Skip(1).Take(1).SingleOrDefault();
                    card.IsCombine = true;
                }
            }
            return card;
        }
    }
}