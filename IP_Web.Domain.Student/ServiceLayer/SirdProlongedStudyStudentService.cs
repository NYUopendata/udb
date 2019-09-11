using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using System.Web;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class SirdProlongedStudyStudentService : ReadOnlyReportService<SirdProlongedStudyStudentViewModel, OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW>, ISirdProlongedStudyStudentService
    {
        public SirdProlongedStudyStudentService() : base(new SirdProlongedStudyStudent())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                    , "統計說明"
                                                    , "一、學年度：係指【學年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                    , "七、學制班別：係指日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                    ,"八、性別：係指學生性別【男、女】。"
                                                    ,"九、申請延長修業年限因素之學生人數："
                                                    ,"	1.	本表「申請延長修業年限之學生數」係指具正式學籍在學學生人數經學校依校內學則與相關教務章則規定核准得超過「一般修業期限」之延長修業年限主，將列計為延修生數。"
                                                    ,"2.  學生申請延長修業之因素，包括："
                                                    ,"(1) 因畢業學分未修滿因素，包括轉學生、轉系生、因休學而復學者。"
                                                    ,"(2) 因未通過畢業門檻(條件)因素：係指學生已修讀完畢業學分，但因畢業論文或畢業門檻之語文檢測或證照考試或實習或服務學習…等未完成，而申請延長修業年限。"
                                                    ,"(3) 因修讀雙主修因素：係指學生因修讀雙主修其他學系。"
                                                    ,"(4) 因修讀輔系因素：係指學生因修讀輔系其他學系。"
                                                    ,"(5) 因修讀跨校學位因素：係指學生因修讀國內跨校學位。"
                                                    ,"(6) 因出國學習因素：係指學生因出國當交換學生、交流訪問及雙聯學制等因素。"
                                                    ,"(7)	因修讀教育學程(學分學程)因素：係指學生因修讀教育學程或其他學分學程等因素。(107學年度增蒐)"
                                                    ,"(8) 其他因素：因病、因個人因素或非屬上述原因者歸之。"
                                                    ,"十、資料來源  ：  資料由【教育部高教司大學校院校務資料庫】之「學26.日間學制學士班(含副學士)學生延長修業年限統計表」、【教育部技職司技專校院校務資料庫】之「表4-4-2.學生延長修業年限統計表」提供，並以每年10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName
                    ,"學年度"/*,"學期"*/, "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別", "性別"
                    , "申請延長修業年限因素之學生人數-小計"
                    ,"申請延長修業年限因素之學生人數-因畢業學分未修滿因素"
                    ,"申請延長修業年限因素之學生人數-因未通過畢業門檻(條件)因素"
                    ,"申請延長修業年限因素之學生人數-因修讀雙主修因素"
                    ,"申請延長修業年限因素之學生人數-因修讀輔系因素"
                    ,"申請延長修業年限因素之學生人數-因修讀跨校學位因素"
                    ,"申請延長修業年限因素之學生人數-因出國學習因素"
                    ,"申請延長修業年限因素之學生人數-因修讀教育學程(學分學程)因素"
                    ,"申請延長修業年限因素之學生人數-其他因素"};
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "Year"/*,"Semester"*/, "University_Kind", "University_Type","University_ID", "University_Name"
                        ,"Department_ID", "Department_Name", "System_Name", "Gender"
                        , "Factor_count", "Factor1", "Factor2", "Factor3", "Factor4", "Factor5"
                         , "Factor6", "Factor8", "Factor7"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdProlongedStudyStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdProlongedStudyStudentParameterRequest parameters = ParameterTranslate.Deserialize<SirdProlongedStudyStudentParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.Year.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    AddCondition(x => x.Department_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                {
                    AddCondition(x => x.Department_Name.Contains(parameters.DepartmentName));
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
                //if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                //    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.Gender != null && parameters.Gender.Length > 0)
                    AddCondition(x => parameters.Gender.Contains(x.Gender_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.Year).ThenBy(x => x.University_ID)
                    .ThenBy(x => x.Department_ID).ThenBy(x => x.Department_Name).ThenByDescending(x => x.Gender_ID);
            return _FilterResult;
        }

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<SirdProlongedStudyStudentViewModel> FilterCard = FilterExecuting(Parameter, false);
            SirdProlongedStudyStudentCardModel card = new SirdProlongedStudyStudentCardModel();

            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                int Year = FilterCard.Max(x => x.Year);
                FilterCard = FilterCard.Where(x => x.Year.Equals(Year));
                if (FilterCard.Select(x => new { x.University_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card = (from filterdata in FilterCard
                            group filterdata by new { filterdata.Year, filterdata.UNIVERSITY_KEY } into TourCard
                            select new SirdProlongedStudyStudentCardModel()
                            {
                                Year = TourCard.Key.Year,
                                Total = TourCard.Sum(x => x.Factor_count.GetValueOrDefault()),
                                Definition = "",
                            }).OrderBy(x => x.Year).SingleOrDefault();
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "人";
            }
            card.HaveStatData = true;
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<SirdProlongedStudyStudentViewModel> source)
        {
            var sumList = source
                .GroupBy(x => new { x.Year, x.UNIVERSITY_KEY })
                .Select(m => new OpenDataSampleData { Year = m.Key.Year, ObjectId = m.Key.UNIVERSITY_KEY, Total = m.Sum(x => x.Factor_count.GetValueOrDefault()) })
                .ToList().OrderBy(p => p.Total);
            return sumList;
        }
    }
}