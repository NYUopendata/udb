using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData;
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
    public class StudbUniversityStudentSchoolAttendanceRateService : ReadOnlyReportService<StudbUniversityStudentSchoolAttendanceRateViewModel, OPENDATA_S_STUDB_UNIVERSITY_STUDENT_SCHOOL_ATTENDANCE_RATE_REPORT_VIEW>
        , IStudbUniversityStudentSchoolAttendanceRateService
    {
        public StudbUniversityStudentSchoolAttendanceRateService() : base(new StudbUniversityStudentSchoolAttendanceRate())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。例如：107學年度公布106學年度學校錄取具備正式學籍之1年級學生資料，以此類推。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】，本表以最新學年學校名稱為主呈現。"
                                                      , "五、學制班別：本表僅統計學校日間學制在學學生就學穩定率，包括【二專(日間)、五專、學士班(日間)】：其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      , "六、前一學年度錄取1年級在學學生人數(A)："
                                                      , "1.	係指學校前一學年度(10月15日)錄取具備正式學籍日間學士班以下「1年級」本國籍學生人數，不包括境外學生(外國學生、僑生、港澳生及大陸地區來臺學生等)、選讀生、學分班、無正式學籍學生及保留入學資格之學生、境外專班、外國專班、香港二技專班。例如：107學年度公布106學年度錄取具備正式學籍日間學士班以下「1年級」本國籍學生人數，以此類推。"
                                                      , "2.	本表不包括學校附設進修專校、附設進修學院、國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院之在學學生數人數。"
                                                      , "七、當學年度2年級在學學生數(B)："
                                                      , "1.	係指學校當學年度(10月15日)具備正式學籍日間學士班以下「2年級」本國籍學生人數，且於「前一學年度」錄取具備正式學籍日間學士班以下「1年級」本國籍學生者(亦即當學年度2年級在學學生且為前一學年度錄取為1年級學生之人數)，不包括境外學生(外國學生、僑生、港澳生及大陸地區來臺學生等)、選讀生、學分班、無正式學籍學生及保留入學資格之學生、境外專班、外國專班、香港二技專班。例如：107學年度公布107學年度具備正式學籍日間學士班以下「2年級」本國籍學生人數，以此類推。"
                                                      , "2.	本表不包括學校附設進修專校、附設進修學院、國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院之在學學生數人數。"
                                                      , "八、前一學年度學生就學穩定率(C)(C=B/A)*100％："
                                                      ,"1.	係指學校(當學年度2年級在學學生且為前一學年度錄取為1年級學生之人數/前一學年度錄取1年級在學學生人數)*100％。"
                                                      ,"2.	計算後之數值若超過100%者，將以100％呈現。"
                                                      ,"九、備註：大專校院學校升格改制等異動資訊，請逕至教育部統計處網站(https://depart.moe.edu.tw/ED4500/Default.aspx)→學校基本資料→各級學校名錄→歷年各級學校名錄及異動一覽表參考。"
                                                      ,"十、資料來源：資料由【大專校院學生基本資料庫】之「在學學生明細表」進行資訊勾稽與計算，並以每年10月15日為統計基準日"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]{FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "學制班別"
                    , "前一學年度錄取1年級在學學生人數(A)"  , "當學年度2年級在學學生數(B)", "前一學年度學生就學穩定率(%)(C)(C=B/A)" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "HEIP_SYSTEM_NAME"
                       ,"D_5_COUNT" , "D_6_COUNT", "D_7_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StudbUniversityStudentSchoolAttendanceRateViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StudbUniversityStudentSchoolAttendanceRateParameterRequest parameters = ParameterTranslate.Deserialize<StudbUniversityStudentSchoolAttendanceRateParameterRequest>(Parameter);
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
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                   .ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<StudbUniversityStudentSchoolAttendanceRateViewModel> FilterCard = FilterExecuting(Parameter, false);
            StudbUniversityStudentSchoolAttendanceRateCardModel card = new StudbUniversityStudentSchoolAttendanceRateCardModel();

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
                            group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY, } into TourCard
                            select new StudbUniversityStudentSchoolAttendanceRateCardModel()
                            {
                                Year = TourCard.Key.YEAR,
                                Rate = TourCard.Sum(x => x.D_7_COUNT),
                                Definition = "",
                            }).SingleOrDefault();
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "%";
            }
            card.HaveStatData = true;
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<StudbUniversityStudentSchoolAttendanceRateViewModel> source)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
            {
                Year = m.Key.YEAR,
                ObjectId = m.Key.UNIVERSITY_KEY,
                Total = m.Sum(x => double.Parse(x.D_7_COUNT.ToString()))
            }).ToList().OrderBy(p => p.Total);
            return sumList;
        }
    }
}