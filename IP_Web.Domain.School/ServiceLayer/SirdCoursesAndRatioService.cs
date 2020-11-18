using IP_Web.DataAccess.Heip;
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
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class SirdCoursesAndRatioService : ReadOnlyReportService<SirdCoursesAndRatioViewModel, OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW>
        , ISirdCoursesAndRatioService
    {
        public SirdCoursesAndRatioService(
            ISirdCoursesAndRatio sirdCoursesAndRatio
            , SirdCoursesAndRatioDefinitionCollection sirdCoursesAndRatioDefinitionCollection
            ) : base(sirdCoursesAndRatio, sirdCoursesAndRatioDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]   {FormName
            ,"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"學制班別(日間)"
                        ,"科目類別"
                        ,"必選修"
                        ,"每學期課程開課數"
                        ,"課程數-上課人數達100至199人"
                        ,"課程數-上課人數達200人以上"
                        };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME",
                        "HEIP_SYSTEM_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdCoursesAndRatioViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdCoursesAndRatioParameterRequest parameters = ParameterTranslate.Deserialize<SirdCoursesAndRatioParameterRequest>(Parameter);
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
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));
                if (parameters.SubjectCategory != null && parameters.SubjectCategory.Length > 0)
                    AddCondition(x => parameters.SubjectCategory.Contains(x.D_5_COUNT));
                if (parameters.CourseCategory != null && parameters.CourseCategory.Length > 0)
                    AddCondition(x => parameters.CourseCategory.Contains(x.D_6_COUNT));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID).ThenBy(x => x.ISCED_ID).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdCoursesAndRatioViewModel> source, string objectId)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Sumary",Total=m.Sum(x => double.Parse(x.D_7_COUNT.ToString())) },
                }).ToList();

            SirdCoursesAndRatioCardModel card = new SirdCoursesAndRatioCardModel(sumList, objectId);
            card.ReportName = "日間學士班以下學校課程授課人數及其比率";
            card.UnitOfMeasurement = "課程數";
            return card;
        }
    }
}