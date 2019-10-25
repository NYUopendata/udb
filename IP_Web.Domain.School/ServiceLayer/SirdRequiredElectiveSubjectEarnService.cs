using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class SirdRequiredElectiveSubjectEarnService : ReadOnlyReportService<SirdRequiredElectiveSubjectEarnViewModel, OPENDATA_U_SIRD_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW>, ISirdRequiredElectiveSubjectEarnService
    {
        public SirdRequiredElectiveSubjectEarnService(
           ISirdRequiredElectiveSubjectEarn sirdRequiredElectiveSubjectEarn
        , SirdRequiredElectiveSubjectEarnDefinitionCollection sirdRequiredElectiveSubjectEarnDefinitionCollection
            ) : base(sirdRequiredElectiveSubjectEarn, sirdRequiredElectiveSubjectEarnDefinitionCollection)
        {
        }

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items =   {" "
        //                                            , "統計說明"
        //                                            , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
        //                                            , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
        //                                            , "三、設立別：係指【公立、私立】大學校院等分類。"
        //                                            , "四、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                            , "五、學校名稱：係指【學校校名】。"
        //                                            , "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
        //                                            , "七、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
        //                                            ,"八、專業必修實際開設學分數："
        //                                            ,"1.	專業必修實際開設學分數：係指前一學期該學制實際開設之專業必修總學分數。若為暑期開課之學分，則以「實際授課(開課)學年度」列計。"
        //                                            ,"2.  學期必修學分實際開設數中，若屬於合開之課程，將以「實際開設課程」之學制認列，如無法區分實際開設之學制，則規為「高年級」學分數。"
        //                                            ,"3.  若為學院共同必修之開課學分數或重補修課程，皆不列計入。"
        //                                            ,"九、專業選修實際開設學分數："
        //                                            ,"1.專業選修實際開設學分數：係指前一學期該學制實際開設之專業選修總學分數。若為暑期開課之學分，則以「實際授課(開課)學年度」列計。"
        //                                            ,"2.學期選修學分實際開設數中，若屬於合開之課程，將以「實際開設課程」之學制認列，如無法區分實際開設之學制，則規為「高年級」學分數。"
        //                                            ,"3.  若為學院共同選修之開課學分數或重補修課程，皆不列計入。"
        //                                            ,"十、資料來源：資料由【教育部高教司大學校院校務資料庫】之「校14.系所專業必、選修實際開設學分數統計表」、【教育部技職司技專校院校務資料庫】之「表3-5.實際開課結構統計表」提供，每年3月及10月統計前一學期資料。"
        //                };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName
            ,"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼","系所名稱","學制班別"
                        ,"專業必修實際開設學分數","專業選修實際開設學分數"};
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID","ISCED_NAME","SYSTEM_NAME"
                        , "COMPULSORY_CREDITS", "ELECTIVE_CREDITS"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdRequiredElectiveSubjectEarnViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdRequiredElectiveSubjectEarnParameterRequest parameters = ParameterTranslate.Deserialize<SirdRequiredElectiveSubjectEarnParameterRequest>(Parameter);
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
                    AddCondition(x => x.ISCED_NAME.StartsWith(parameters.IscedId));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.SYSTEM_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID).ThenBy(x => x.ISCED_ID).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdRequiredElectiveSubjectEarnViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "CompulsoryCredits",Total=m.Sum(x => double.Parse(x.COMPULSORY_CREDITS.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "ElectiveCredits",Total=m.Sum(x => double.Parse(x.ELECTIVE_CREDITS.ToString())) },
                }).ToList();

            SirdRequiredElectiveSubjectEarnCardModel card = new SirdRequiredElectiveSubjectEarnCardModel(sumList, objectId);
            card.ReportName = "日間學士班以下專業必、選修實際開設學分數";
            card.UnitOfMeasurement = "學分數";
            //if (card.HaveTargetData)
            //{
            //    card.AddSampleData(sumList.Where(x => x.ItemType.Equals("CompulsoryCredits")), objectId, "專業必修實際開設學分數");
            //    card.AddSampleData(sumList.Where(x => x.ItemType.Equals("ElectiveCredits")), objectId, "專業選修實際開設學分數");
            //}
            return card;
        }
    }
}