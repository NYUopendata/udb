using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StatStudentOverseasHKService : ReadOnlyReportService<StatStudentOverseasHKViewModel, OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW>, IStatStudentOverseasHKService
    {
        public StatStudentOverseasHKService() : base(new StatStudentOverseasHK())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =   {" "
                                                    , "統計說明"
                                                    , "一、學年度：係指【學年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                    , "六、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                    , "七、僑生："
                                                    , "係指符合「僑生回國就學及輔導辦法」或依國內一般升學管道入學，並具正式學籍之僑生【男、女】數，不包括國立臺灣師範大學僑生先修部人數。"

                                                    , "八、港澳生："
                                                    , "係指依「香港澳門居民來臺就學辦法」或依國內一般升學管道入學，並具正式學籍之港澳學生【男、女】數，不包括國立臺灣師範大學僑生先修部人數。"

                                                    ,"九、僑生及港澳生數之在學比率(%)：係指學校【日間學制僑生及港澳生人數】占【日間學制在學學生數】之比率。"
                                                    ,"十、資料來源：資料由【教育部統計處】提供，以每年10月15日為統計基準日，僑生、港澳生資料由「全國大專校院境外生資料管理資訊系統」產出。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]{FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別(日間)"
                        , "僑生小計", "僑生男", "僑生女"
                        , "港澳生小計", "港澳生男", "港澳生女"
                        ,"僑生及港澳生數之在學比率(%)" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT"
                        , "D_9_COUNT", "D_10_COUNT", "D_11_COUNT"
                        , "D_8_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatStudentOverseasHKViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatStudentOverseasHKParameterRequest parameters = ParameterTranslate.Deserialize<StatStudentOverseasHKParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    AddCondition(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                {
                    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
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
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<StatStudentOverseasHKViewModel> FilterCard = FilterExecuting(Parameter, false);
            StatStudentOverseasHKCardModel card = new StatStudentOverseasHKCardModel();
            card.UnitOfMeasurement = "人";
            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                int Year = FilterCard.Max(x => x.YEAR);
                FilterCard = FilterCard.Where(x => x.YEAR.Equals(Year));
                if (FilterCard.Select(x => new { x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card = (from filterdata in FilterCard
                            group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY, filterdata.SEMESTER } into TourCard
                            select new StatStudentOverseasHKCardModel()
                            {
                                Year = TourCard.Key.YEAR,
                                OverseasTotal = TourCard.Sum(x => x.D_5_COUNT),
                                HKTotal = TourCard.Sum(x => x.D_9_COUNT),
                                Definition = "",
                            }).OrderBy(x => x.Year).SingleOrDefault();
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "人";
            }
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<StatStudentOverseasHKViewModel> source)
        {
            throw new System.NotImplementedException();
        }
    }
}