using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class SirdSchoolEstablishForeighnLanguageTeachingService : ReadOnlyReportService<SirdSchoolEstablishForeighnLanguageTeachingViewModel, OPENDATA_U_SIRD_SCHOOL_ESTABLISH_FOREIGHN_LANGUAGE_TEACHING_STASTIC_VIEW>
        , ISirdSchoolEstablishForeighnLanguageTeachingService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<SirdSchoolEstablishForeighnLanguageTeachingViewModel> _currentStateSpecification;
        public SirdSchoolEstablishForeighnLanguageTeachingService(
            ISirdSchoolEstablishForeighnLanguageTeaching sirdSchoolEstablishForeighnLanguageTeaching
              , IReportDisplayFormService reportDisplayFormService
        , SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection DefinitionCollection
            ) : base(sirdSchoolEstablishForeighnLanguageTeaching, DefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<SirdSchoolEstablishForeighnLanguageTeachingViewModel>();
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

        public override IEnumerable<SirdSchoolEstablishForeighnLanguageTeachingViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdSchoolEstablishForeighnLanguageTeachingParameterRequest parameters = ParameterTranslate.Deserialize<SirdSchoolEstablishForeighnLanguageTeachingParameterRequest>(Parameter);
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
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    AddCondition(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.SYSTEM_ID.Equals(parameters.EduSystemId));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.SYSTEM_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdSchoolEstablishForeighnLanguageTeachingViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
               .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
               .SelectMany(m => new List<OpenDataSampleData>()
               {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Native",Total=m.Sum(x => x.DOMESTIC_STUDENT_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Foreign",Total=m.Sum(x => x.FOREIGN_STUDENT_COUNT) },
               }).ToList();
            SirdSchoolEstablishForeighnLanguageTeachingCardModel card = new SirdSchoolEstablishForeighnLanguageTeachingCardModel(sumList, objectId);
            card.ReportName = "學校開設全外語授課之院、系所、學位學程";
            card.UnitOfMeasurement = "人數";
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Native")), objectId, "本國學生", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Foreign")), objectId, "境外學生", "人");
            return card;
        }
    }
}