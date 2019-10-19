using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using System.Web;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class SirdContinuingEducationAndExchangeStudentService : ReadOnlyReportService<SirdContinuingEducationAndExchangeStudentViewModel, OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW>, ISirdContinuingEducationAndExchangeStudentService
    {
        public SirdContinuingEducationAndExchangeStudentService(
            ISirdContinuingEducationAndExchangeStudent sirdContinuingEducationAndExchangeStudent
        , SirdContinuingEducationAndExchangeStudentDefinitionCollection sirdContinuingEducationAndExchangeStudentDefinitionCollection
            ) : base(sirdContinuingEducationAndExchangeStudent, sirdContinuingEducationAndExchangeStudentDefinitionCollection)
        {
        }

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items =  {" "
        //                                              , "統計說明"
        //                                              , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
        //                                              , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
        //                                              , "三、設立別：係指【公立、私立】大學校院等分類。"
        //                                              , "四、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                              , "五、學校名稱：係指【學校校名】。"
        //                                              , "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
        //                                              , "七、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
        //                               // ,"在學學生數(日間)(107.12新增)："
        //					  //,"1.	係指學校當學年度(每年10月15日)具備正式學籍之各日間學制在學學生總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"
        //					  //,"2.  配合教育部統計處「學科標準分類」第5次修正作業，本欄數據修正為107.12新增公布。"
        //					  , "八、進修交流國家(地區)區域別 ：係指本國學生出國進修、交流之【對方學校(機構)之國家區域別】，包括【東協；南亞；大陸地區；港澳；其他亞洲地區；北美洲；中南美洲；歐洲；非洲】之國家。"
        //                                              , "九、本國學生出國進修交流「至少1學期(修讀學分)」以上者及「未滿1學期(修讀學分)」者："
        //                                              , "1.本國學生出國進修、交流情形，亦即學生若獲得「行政院科技部補助博士生赴國外研究補助」、「跨國產學合作交流及專業人才培訓計畫補助」、「學海飛颺」、「學海惜珠」或其他計畫經費補助出國進修、交流(包括科學)研習營隊，不包括出國參與競賽交流、進行實習、雙聯學制或海外志工及雙聯學制學生。"
        //                                              , "(1) 本國學生出國進修、交流「至少1學期(修讀學分)」以上者：係指學校「日間學制」學生出國進修交流至少1學期以上(包括1學期者)，且修讀學分之【男；女】學生人數。"
        //                                              , "(2) 本國學生出國進修、交流「未滿1學期(修讀學分)」者：係指學校「日間學制」學生出國進修交流未滿1學期，且修讀學分之【男；女】學生人數。"
        //                                              , "十、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學8.本國學生出國進修、交流統計表」、【教育部技職司技專校院校務資料庫】之「表4-14.本國學生出國進修、交流人數統計表」提供，每年3月及10月統計前一學期資料。"
        //                };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]  {FormName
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

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdContinuingEducationAndExchangeStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdContinuingEducationAndExchangeStudentParameterRequest parameters = ParameterTranslate.Deserialize<SirdContinuingEducationAndExchangeStudentParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.Semester != null && parameters.Semester.Length > 0)
                    AddCondition(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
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
                    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.AreaNation != null && parameters.AreaNation.Length > 0)
                    AddCondition(x => parameters.AreaNation.Contains(x.AREA_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME).ThenBy(x => x.AREA_ID).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdContinuingEducationAndExchangeStudentViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY, x.SEMESTER })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR,Semester= m.Key.SEMESTER== 1 ? "上" : "下", ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "ExpiredTerm",Total=m.Sum(x => x.D_7_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR,Semester= m.Key.SEMESTER== 1 ? "上" : "下", ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "UnexpiredTerm",Total=m.Sum(x => x.D_10_COUNT) },
                }).ToList();

            SirdContinuingEducationAndExchangeStudentCardModel card = new SirdContinuingEducationAndExchangeStudentCardModel(sumList, objectId)
            {
                ReportName = "日間學制本國學生出國進修交流人數",
                UnitOfMeasurement = "人"
            };
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("上") && x.ItemType.Equals("ExpiredTerm")), objectId, "上學期至少1學期(修讀學分)以上", "人");
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("上") && x.ItemType.Equals("UnexpiredTerm")), objectId, "上學期未滿1學期(修讀學分)", "人");
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("下") && x.ItemType.Equals("ExpiredTerm")), objectId, "下學期至少1學期(修讀學分)以上", "人");
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("下") && x.ItemType.Equals("UnexpiredTerm")), objectId, "下學期未滿1學期(修讀學分)", "人");
            return card;
        }
    }
}