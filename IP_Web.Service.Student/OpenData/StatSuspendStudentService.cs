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
    public class StatSuspendStudentService : FilterService<StatSuspendStudentViewModel, OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW, StatSuspendStudent>, IStatSuspendStudentService
    {
        public StatSuspendStudentService()
            : this(new StatSuspendStudent())
        {
        }

        public StatSuspendStudentService(StatSuspendStudent obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items = {" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
                                                      , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "四、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "五、學校名稱：係指【學校校名】。"
                                                      , "六、系所名稱：係指【學校系、所、學位學程之名稱】。"
                                                      , "七、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      , "八、性別：係指學生性別【男、女】。"
                                                      , "九、在學學生數："
                                                      ,"1.	本表105學年度之在學學生人數係以學校當學年度上、下學期各該系(所)有實質休學生人數者，始呈現該系(所)當學年之學生人數。"
                                                      ,"2.	本表106學年度起在學學生人數，係以各該系(所)當學年上學期(10月15日)正式學籍之在學學生【男、女】數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來台就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"
                                                      , "十、學期內新辦理休學人數："
                                                      , "1.	學期內新辦理休學人數：係指於資料蒐集之學期內新申辦之休學人數，不包括本學期提出繼續休學者。"
                                                      , "2.  學期內新辦理休學人數之各類因素如下："
                                                      , "(1) 因病：係指因為身心狀況不佳而休學者。"
                                                      , "(2) 因經濟困難：係指考量經濟狀況而休學者。"
                                                      , "(3) 因學業成績：係指因學業困難而休學者（106年3月開始增蒐）。"
                                                      , "(4) 因志趣不合：係指因志趣不合(含重考、轉學)而休學者（106年3月開始增蒐）"
                                                      , "(5) 因工作需求：係指因工作而辦理休學者。"
                                                      , "(6) 因懷孕：係指女性因懷孕而辦理休學者。"
                                                      , "(7) 因育嬰：係指因育嬰而辦理休學者。"
                                                      ,"(8)	因兵役：係指因服兵役而辦理休學者。（107年3月開始增蒐）"
                                                      ,"(9) 因出國因素：係指因出國（如留學、遊學、海外志工、移民…等）而辦理休學者。（107年3月開始增蒐）"
                                                      ,"(10)    因論文因素：係指因論文撰寫而辦理休學者。（107年3月開始增蒐）"
                                                      ,"(11)    因適應不良因素：係指因人際互動、學校環境適應不良而辦理休學者。（107年3月開始增蒐）"
                                                      ,"(12)    因家人傷病因素：係指因家人傷病，照顧家人而辦理休學者。（107年3月開始增蒐）"
                                                      ,"(13)    因考試訓練因素：係指因準備研究所、公職、就業、證照考試或參加職業訓練而辦理休學者。(107年3月開始增蒐)"
                                                      , "(14) 其他：係指非屬上述原因者歸之。"
                                                      , "十一、至學期底總休學人數："
                                                      , "1.	至學期底總休學人數：係指至學期底仍為「休學」之學生人數，亦即包含本學期內新增辦理休學人數及以前學期休學尚未復學之人數。"
                                                      , "2.  本表無論全學年休學或僅休1個學期（亦即上學期或下學期休學）者，均列計入。"
                                                      , "十二、備註 ： "
                                                      , "1.  使用者如欲引用本表數據逕行計算各校各學制休學比率時，若該學制之在學人數甚少或有下列情形，可能造成休學比率失真，應予注意："
                                                      , "(1) 休學人數無法區分休學時間點，若學生於當年10月15日前辦理休學者，因學生數不包含當年10月15日前之休學生，可能產生休學人數高於在學學生人數的情形，例如某校日間部二專共有4位學生，其中3人於10月15日前休學(即8月1日至10月14日休學)，依定義學生數計為1人，第1學期內新增休學人數計為3人。"
                                                      , "(2) 學校部分學制已不招新生，累至當學年學生數為0，惟仍殘留當學期新增或以前年度休學尚未復學之學生，若學生復學後，該校可能以現有學制之相關科系所讓學生以隨班附讀方式上課，故可能產生無學生數，卻有休學人數的情況。"

                                                      , "十三、資料來源  ： 資料由【教育部高教司大學校院校務資料庫】之「學12. 學生休學人數統計表」、【教育部技職司技專校院校務資料庫】之「表4-4-1 休、退學人數暨原因資料表」產出，並由【教育部統計處】彙整提供，以每年3月、10月統計前一學期資料為基準。"
                        };
                return arStats_Items;
            }
            else //未登入
            {
                string[] arStats_Items = {" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
                                                      , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "四、學校類別：係指【一般大學、技專校院】等。"
                                                      , "五、學校名稱：係指【學校校名】。"
                                                      , "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                      , "七、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      , "八、性別：係指學生性別【男、女】。"
                                                      , "九、在學學生數：係指學校當學年度上、下學期各該系(所)有實質休學生人數者，始呈現該系(所)當學年10月15日正式學籍之在學學生【男、女】數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來台就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"
                                                      , "十、學期內新辦理休學人數："
                                                      , "1.	學期內新辦理休學人數：係指於資料蒐集之學期內新申辦之休學人數，不包括本學期提出繼續休學者。"
                                                      , "2.  學期內新辦理休學人數之各類因素如下："
                                                      , "(1) 因病：係指因為身心狀況不佳而辦理休學者。"
                                                      , "(2) 因經濟困難：係指考量經濟狀況而辦理休學者。"
                                                      , "(3) 因學業成績：係指因學業困難而辦理休學者（106年3月開始增蒐）。"
                                                      , "(4) 因志趣不合：係指因志趣不合而辦理休學者（106年3月開始增蒐）"
                                                      , "(5) 因工作需求：係指因工作而辦理休學者。"
                                                      , "(6) 因懷孕：係指女性因懷孕而辦理休學者。"
                                                      , "(7) 因育嬰：係指因育嬰而辦理休學者。"
                                                      , "(8) 其他：係指非屬上述原因者歸之。"
                                                      , "十一、至學期底總休學人數："
                                                      , "1.	至學期底總休學人數：係指至學期底仍為「休學」之學生人數，亦即除學期內新增辦理休學人數外，尚包括以前學期休學尚未復學之人數。"
                                                      , "2.  本表無論全學年休學或僅休1個學期（亦即上學期或下學期休學）者，均列計入。"
                                                      , "十二、備註 ： "
                                                      , "1.  使用者如欲引用本表數據逕行計算各校各學制休學比率時，若該學制之在學人數甚少或有下列情形，可能造成休學比率失真，應予注意："
                                                      , "(1) 休學人數無法區分休學時間點，若學生於當年10月15日前辦理休學者，因學生數不包含當年10月15日前之休學生，可能產生休學人數高於在學學生人數的情形，例如某校日間部二專共有4位學生，其中3人於10月15日前休學(即8月1日至10月14日休學)，依定義學生數計為1人，第1學期內新增休學人數計為3人。"
                                                      , "(2) 學校部分學制已不招新生，累至當學年學生數為0，惟仍殘留當學期新增或以前年度休學尚未復學之學生，若學生復學後，該校可能以現有學制之相關科系所讓學生以隨班附讀方式上課，故可能產生無學生數，卻有休學人數的情況。"

                                                      , "十三、資料來源  ： 資料由【教育部統計處】提供，以每年3月、10月統計前一學期資料為基準。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別", "性別"
                    , "在學學生數","學期內新辦理休學人數小計","因病學期內新辦理休學人數","因經濟困難學期內新辦理休學人數"
                    ,"因學業成績學期內新辦理休學人數" ,"因志趣不合學期內新辦理休學人數","因工作需求學期內新辦理休學人數"
                    ,"因懷孕學期內新辦理休學人數","因育嬰學期內新辦理休學人數"
                    ,"因兵役學期內新辦理休學人數","因出國學期內新辦理休學人數","因論文學期內新辦理休學人數","因適應不良學期內新辦理休學人數","因家人傷病學期內新辦理休學人數","因考試訓練學期內新辦理休學人數"
                    ,"其他學期內新辦理休學人數"
                ,"至學期底總休學人數小計","因病至學期底總休學人數","因經濟困難至學期底總休學人數","因學業成績至學期底總休學人數","因志趣不合至學期底總休學人數","因工作需求至學期底總休學人數"
                ,"因懷孕至學期底總休學人數","因育嬰至學期底總休學人數"
                ,"因兵役至學期底總休學人數","因出國至學期底總休學人數","因論文至學期底總休學人數","因適應不良至學期底總休學人數","因家人傷病至學期底總休學人數","因考試訓練至學期底總休學人數"
                ,"其他至學期底總休學人數"};
                return sheet_header;
            }
            else
            {
                string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別", "性別"
                    , "在學學生數","學期內新辦理休學人數小計","因病學期內新辦理休學人數","因經濟困難學期內新辦理休學人數"
                    ,"因學業成績學期內新辦理休學人數" ,"因志趣不合學期內新辦理休學人數","因工作需求學期內新辦理休學人數"
                    ,"因懷孕學期內新辦理休學人數","因育嬰學期內新辦理休學人數","其他學期內新辦理休學人數"
                ,"至學期底總休學人數小計","因病至學期底總休學人數","因經濟困難至學期底總休學人數"
                ,"因學業成績至學期底總休學人數","因志趣不合至學期底總休學人數","因工作需求至學期底總休學人數"
                ,"因懷孕至學期底總休學人數","因育嬰至學期底總休學人數","其他至學期底總休學人數"};
                return sheet_header;
            }
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] columnList = { "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME", "GENDER_NAME"
                        , "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT", "D_12_COUNT", "D_13_COUNT", "D_14_COUNT", "D_15_COUNT"
                        ,"D_26_COUNT","D_27_COUNT","D_28_COUNT","D_29_COUNT","D_30_COUNT","D_31_COUNT"
                        , "D_16_COUNT"
                        , "D_17_COUNT", "D_18_COUNT", "D_19_COUNT", "D_20_COUNT", "D_21_COUNT", "D_22_COUNT", "D_23_COUNT", "D_24_COUNT"
                        ,"D_32_COUNT","D_33_COUNT","D_34_COUNT","D_35_COUNT","D_36_COUNT","D_37_COUNT"
                        , "D_25_COUNT"
                };
                return columnList;
            }
            else
            {
                string[] columnList = { "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME", "GENDER_NAME"
                         , "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT", "D_12_COUNT"
                          , "D_13_COUNT", "D_14_COUNT", "D_15_COUNT", "D_16_COUNT", "D_17_COUNT", "D_18_COUNT"
                            , "D_19_COUNT", "D_20_COUNT", "D_21_COUNT", "D_22_COUNT", "D_23_COUNT", "D_24_COUNT", "D_25_COUNT"
                };
                return columnList;
            }
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "學13-1.休學人數-以「系(所)」統計";
        }

        private StatSuspendStudentParameterRequest parameters;

        public override IEnumerable<StatSuspendStudentViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<StatSuspendStudentViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<StatSuspendStudentParameterRequest>(Parameter);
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
                if (parameters.Gender != null && parameters.Gender.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Gender.Contains(x.GENDER_ID));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME).ThenByDescending(x => x.GENDER_ID).ThenBy(x => x.SORTING_CODE);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<StatSuspendStudentViewModel> FilterCard = FilterExecuting(Parameter);
            StatSuspendStudentCardModel card = new StatSuspendStudentCardModel();
            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                if (FilterCard.Select(x => new { x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card.CardList = (from filterdata in FilterCard
                                     where filterdata.YEAR.Equals(FilterCard.Max(x => x.YEAR))
                                     group filterdata by new { filterdata.YEAR, filterdata.SEMESTER, filterdata.UNIVERSITY_KEY, } into TourCard
                                     select new StatSuspendStudentCardModel()
                                     {
                                         Year = TourCard.Key.YEAR,
                                         Semester = TourCard.Key.SEMESTER == 1 ? "上" : "下",
                                         Total = TourCard.Sum(x => x.D_17_COUNT),
                                         Sick = TourCard.Sum(x => x.D_18_COUNT),
                                         Economic = TourCard.Sum(x => x.D_19_COUNT),
                                         Academic = TourCard.Sum(x => x.D_20_COUNT),
                                         Interest = TourCard.Sum(x => x.D_21_COUNT),
                                         Work = TourCard.Sum(x => x.D_22_COUNT),
                                         Pregnancy = TourCard.Sum(x => x.D_23_COUNT),
                                         MaternityLeave = TourCard.Sum(x => x.D_24_COUNT),
                                         Other = TourCard.Sum(x => x.D_25_COUNT),
                                         Definition = "",
                                     }).OrderBy(x => x.Semester).ToList<CardModel>();
                    card.IsCombine = true;
                }
            }
            return card;
        }
    }
}