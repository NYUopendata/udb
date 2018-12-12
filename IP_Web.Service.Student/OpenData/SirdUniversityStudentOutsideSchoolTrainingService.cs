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
    public class SirdUniversityStudentOutsideSchoolTrainingService : FilterService<SirdUniversityStudentOutsideSchoolTrainingViewModel, OPENDATA_S_SIRD_UNIVERSITY_STUDENT_OUTSIDE_SCHOOL_TRAINING_REPORT_VIEW, SirdUniversityStudentOutsideSchoolTraining>, ISirdUniversityStudentOutsideSchoolTrainingService
    {
        public SirdUniversityStudentOutsideSchoolTrainingService()
            : this(new SirdUniversityStudentOutsideSchoolTraining())
        {
        }

        public SirdUniversityStudentOutsideSchoolTrainingService(SirdUniversityStudentOutsideSchoolTraining obj)
            : base(obj)
        { }

        //public override SirdUniversityStudentOutsideSchoolTrainingViewModel GetSingle(string pk)
        //{
        //    SirdUniversityStudentOutsideSchoolTrainingViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
                                                      , "七、實習屬性：係依實際開設實習課程之【必修、選修及其學分數】。"
                                                      , "八、實習場所國家(地區)區域別：包括【中華民國；東協地區；南亞地區；大陸地區；港澳地區；其他亞洲地區；北美洲地區；中南美洲地區；歐洲地區；非洲地區】之國家。"
                                                      , "九、實習場所：係指學生實習場所為【政府機構；企業機構；其他機構；就讀學校附屬機構】等："
                                                      , "1.	政府機構：係指學生至中央政府或地方政府進行實習，政府部門包含由科技部所訂定之「中華民國科技機構名錄」之總統府及行政院各部會所屬科技機構部分，例如：中央研究院、教育部、經濟部、農委會、科技部…等。"
                                                      , "2.	企業機構：係指實習之機構為企業部門，企業部門包括國營與民營企業。"
                                                      , "3.	其他機構：係指學生實習之機構為其他學會、專業學術團體及其他非營利機構、國外政府及國外機構，例如：財團法人工業技術研究院、各級醫療院所、農會、漁會、信用合作社、國民小學等。"
                                                      , "4.	就讀學校附屬機構實習：係指學生至就讀學校內所屬附設之醫院、實習會館、旅館及實習林場、附設實驗國民小學等場所實習者。"
                                                      , "十、實習時間：係指學生實習時間為【全學年；寒假實習；暑假實習；單一學期實習；學期期間實習】等類別。"
                                                      , "1.	全學年(人數)：係指學生全學年上、下學期修讀之所有學分(課程)均於校外或附屬機構實習，且學生全學年皆於校外單位實習或皆於學校附屬機構實習者。"
                                                      , "2.	全學年度係指【同一學年度上、下學期】，例如106全學年度係指【106學年度上學期及下學期】，非指【106學年度下學期、107學年度上學期】。"
                                                      , "3.	寒假期間、暑假期間、單一學期、學期期間(人次)：係指學生於調查期間內(106年8月1日至107年7月31日)因【學生實習課程之實際授課（開課）學年度】之課程進行部分學分實習者，時間為【寒假期間；暑假期間；單一學期；學期期間】等類別，其中【單一學期實習】係指學生實習時間為「整學期」皆於實習機構從事實習活動。"
                                                      , "4.	學生實習時間為【寒假實習；暑假實習；單一學期實習；學期期間實習】等皆屬於部分學分實習者。"
                                                      , "十一、實習人數(次)及時數：係指學生實習人數(人次)及其實習【總時數】。"
                                                      , "十二、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學10.學生實習人數及時數統計表」、【教育部技職司技專校院校務資料庫】之「表4-7-2.學生校外實習資料表」提供，每年10月統計前一學年度資料。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "系所代碼", "系所名稱","學制班別", "實習屬性", "實習場所國家(地區)區域別", "實習場所"
                    , "實習時間", "實習人數(次)", "實習總時數" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "ISCED_ID", "ISCED_NAME","HEIP_SYSTEM_NAME","TRAINING_CREDIT","AREA"
                        ,"TRAINING_AREA", "TRAINING_PERIOD", "D_6_COUNT", "D_7_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "學17-2.日間學士班以下學生校外實習情形-以「校(含學制班別)」統計";
        }

        public override IEnumerable<SirdUniversityStudentOutsideSchoolTrainingViewModel> FilterExecuting(string Parameter)
        {
            SirdUniversityStudentOutsideSchoolTrainingParameterRequest parameters = null;
            IEnumerable<SirdUniversityStudentOutsideSchoolTrainingViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), (x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<SirdUniversityStudentOutsideSchoolTrainingParameterRequest>(Parameter);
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
                    .ThenBy(x => x.AREA_ID).ThenBy(x => x.SORTING_CODE);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            throw new NotImplementedException();
        }
    }
}