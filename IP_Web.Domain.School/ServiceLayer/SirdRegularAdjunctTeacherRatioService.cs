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
using IP_Web.Service.ReportBase.Interface;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class SirdRegularAdjunctTeacherRatioService : ReadOnlyReportService<SirdRegularAdjunctTeacherRatioViewModel, OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW>
        , ISirdRegularAdjunctTeacherRatioService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;

        public SirdRegularAdjunctTeacherRatioService(
            ISirdRegularAdjunctTeacherRatio SirdRegularAdjunctTeacherRatio
              , IReportDisplayFormService reportDisplayFormService
            , SirdRegularAdjunctTeacherRatioDefinitionCollection SirdRegularAdjunctTeacherRatioDefinitionCollection
            ) : base(SirdRegularAdjunctTeacherRatio, SirdRegularAdjunctTeacherRatioDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            if (IsAuthenticated & isNextVersionField)
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NEXT")).Select(x => x.SHEET_HEADER).ToList();
            else
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NOW")).Select(x => x.SHEET_HEADER).ToList();

            reportDisplayFormList.Insert(0, FormName);
            return reportDisplayFormList.ToArray();
        }
        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            if (IsAuthenticated & isNextVersionField)
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NEXT")).Select(x => x.SHEET_COLUMN).ToList();
            else
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NOW")).Select(x => x.SHEET_COLUMN).ToList();

            return reportDisplayFormList.ToArray();
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override string MoneyUnit => string.Empty;

        public override IEnumerable<SirdRegularAdjunctTeacherRatioViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdRegularAdjunctTeacherRatioParameterRequest parameters = ParameterTranslate.Deserialize<SirdRegularAdjunctTeacherRatioParameterRequest>(Parameter);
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
                //if (parameters.SubjectCategory != null && parameters.SubjectCategory.Length > 0)
                //    AddCondition(x => parameters.SubjectCategory.Contains(x.D_5_COUNT));
                //if (parameters.CourseCategory != null && parameters.CourseCategory.Length > 0)
                //    AddCondition(x => parameters.CourseCategory.Contains(x.D_6_COUNT));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID).ThenBy(x => x.ISCED_ID).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        //public StatCardModel BuildSampleData(IEnumerable<SirdRegularAdjunctTeacherRatioViewModel> source, string objectId)
        //{
        //    var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
        //        .SelectMany(m => new List<OpenDataSampleData>()
        //        {
        //            new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Sumary",Total=m.Sum(x => double.Parse(x.D_7_COUNT.ToString())) },
        //        }).ToList();

        //    SirdRegularAdjunctTeacherRatioCardModel card = new SirdRegularAdjunctTeacherRatioCardModel(sumList, objectId);
        //    card.ReportName = "日間學士班以下學校課程授課人數及其比率";
        //    card.UnitOfMeasurement = "課程數";
        //    return card;
        //}
    }
}