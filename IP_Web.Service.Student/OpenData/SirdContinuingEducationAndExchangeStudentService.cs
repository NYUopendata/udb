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
    public class SirdContinuingEducationAndExchangeStudentService : FilterService<SirdContinuingEducationAndExchangeStudentViewModel, OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW, SirdContinuingEducationAndExchangeStudent>, ISirdContinuingEducationAndExchangeStudentService
    {
        public SirdContinuingEducationAndExchangeStudentService()
            : this(new SirdContinuingEducationAndExchangeStudent())
        {
        }

        public SirdContinuingEducationAndExchangeStudentService(SirdContinuingEducationAndExchangeStudent obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
                                                      , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "四、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "五、學校名稱：係指【學校校名】。"
                                                      , "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                      , "七、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
					                                  // ,"在學學生數(日間)(107.12新增)："
													  //,"1.	係指學校當學年度(每年10月15日)具備正式學籍之各日間學制在學學生總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"
													  //,"2.  配合教育部統計處「學科標準分類」第5次修正作業，本欄數據修正為107.12新增公布。"
													  , "八、進修交流國家(地區)區域別 ：係指本國學生出國進修、交流之【對方學校(機構)之國家區域別】，包括【東協地區；南亞地區；大陸地區；港澳地區；其他亞洲地區；北美洲地區；中南美洲地區；歐洲地區；非洲地區】之國家。"
                                                      , "九、本國學生出國進修交流「至少1學期(修讀學分)」以上者及「未滿1學期(修讀學分)」者："
                                                      , "1.本國學生出國進修、交流情形，亦即學生若獲得「行政院科技部補助博士生赴國外研究補助」、「跨國產學合作交流及專業人才培訓計畫補助」、「學海飛颺」、「學海惜珠」或其他計畫經費補助出國進修、交流(包括科學)研習營隊，不包括出國參與競賽交流、進行實習、雙聯學制或海外志工及雙聯學制學生。"
                                                      , "(1) 本國學生出國進修、交流「至少1學期(修讀學分)」以上者：係指學校「日間學制」學生出國進修交流至少1學期以上(包括1學期者)，且修讀學分之【男；女】學生人數。"
                                                      , "(2) 本國學生出國進修、交流「未滿1學期(修讀學分)」者：係指學校「日間學制」學生出國進修交流未滿1學期，且修讀學分之【男；女】學生人數。"
                                                      , "十、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學8.本國學生出國進修、交流統計表」、【教育部技職司技專校院校務資料庫】之「表4-14.本國學生出國進修、交流人數統計表」提供，每年3月及10月統計前一學期資料。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items =  {" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
                                                      , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "四、學校類別：係指【一般大學、技專校院】等。"
                                                      , "五、學校名稱：係指【學校校名】。"
                                                      , "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                      , "七、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
					                                  // ,"在學學生數(日間)(107.12新增)："
													  //,"1.	係指學校當學年度(每年10月15日)具備正式學籍之各日間學制在學學生總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"
													  //,"2.  配合教育部統計處「學科標準分類」第5次修正作業，本欄數據修正為107.12新增公布。"
													  , "八、進修交流國家(地區)區域別 ：係指本國學生出國進修、交流之【對方學校(機構)之國家區域別】，包括【東協地區；南亞地區；大陸地區；港澳地區；其他亞洲地區；北美洲地區；中南美洲地區；歐洲地區；非洲地區】之國家。"
                                                      , "九、本國學生出國進修交流「至少1學期(修讀學分)」以上者及「未滿1學期(修讀學分)」者："
                                                      , "1.本國學生出國進修、交流情形，亦即學生若獲得「行政院科技部補助博士生赴國外研究補助」、「跨國產學合作交流及專業人才培訓計畫補助」、「學海飛颺」、「學海惜珠」或其他計畫經費補助出國進修、交流(包括科學)研習營隊，不包括出國參與競賽交流、進行實習、雙聯學制或海外志工及雙聯學制學生。"
                                                      , "(1) 本國學生出國進修、交流「至少1學期(修讀學分)」以上者：係指學校「日間學制」學生出國進修交流至少1學期以上(包括1學期者)，且修讀學分之【男；女】學生人數。"
                                                      , "(2) 本國學生出國進修、交流「未滿1學期(修讀學分)」者：係指學校「日間學制」學生出國進修交流未滿1學期，且修讀學分之【男；女】學生人數。"
                                                      , "十、資料來源：資料由【教育部統計處】(107.12新增)、【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，每年3月及10月統計前一學期資料。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated)
                    ,"學年度","學期"
                    , "設立別", "學校類別"
                    ,"學校統計處代碼",  "學校名稱","系所代碼", "系所名稱", "學制班別(日間)"
                    //,"在學學生數(日間)"
					, "進修交流國家(地區)區域別"
                    , "本國學生出國進修交流至少1學期(修讀學分)以上人數小計"
                    ,"本國學生出國進修交流至少1學期(修讀學分)以上人數男"
                    ,"本國學生出國進修交流至少1學期(修讀學分)以上人數女"
                    ,"本國學生出國進修交流未滿1學期(修讀學分)人數小計"
                    ,"本國學生出國進修交流未滿1學期(修讀學分)人數男"
                    ,"本國學生出國進修交流未滿1學期(修讀學分)人數女"
                };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "SEMESTER"
                        , "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME"
                        , "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
						//,"D_6_COUNT"
						, "AREA_NAME"
                        , "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
                        , "D_10_COUNT", "D_11_COUNT", "D_12_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "學5.日間學制本國學生出國進修交流人數-以「系(所)」統計";
        }

        private SirdContinuingEducationAndExchangeStudentParameterRequest parameters;

        public override IEnumerable<SirdContinuingEducationAndExchangeStudentViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdContinuingEducationAndExchangeStudentViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<SirdContinuingEducationAndExchangeStudentParameterRequest>(Parameter);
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
                    FilterData = FilterData.Where(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    FilterData = FilterData.Where(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME).ThenBy(x => x.AREA_ID).ThenBy(x => x.SORTING_CODE); ;
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<SirdContinuingEducationAndExchangeStudentViewModel> FilterCard = FilterExecuting(Parameter);
            SirdContinuingEducationAndExchangeStudentCardModel card = new SirdContinuingEducationAndExchangeStudentCardModel();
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
                            select new SirdContinuingEducationAndExchangeStudentCardModel()
                            {
                                Year = TourCard.Key.YEAR,
                                ExpiredTerm = TourCard.Sum(x => x.D_7_COUNT),
                                UnexpiredTerm = TourCard.Sum(x => x.D_10_COUNT),
                                Definition = "",
                            }).SingleOrDefault();
                    card.IsCombine = true;
                }
            }
            return card;
        }
    }
}