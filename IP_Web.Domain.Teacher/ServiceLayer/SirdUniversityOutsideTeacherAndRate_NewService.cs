using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using System.Web;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Teacher.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class SirdUniversityOutsideTeacherAndRate_NewService : ReadOnlyReportService<SirdUniversityOutsideTeacherAndRate_NewViewModel, OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_WITH_TEACHER_TYPE_VIEW>
        , ISirdUniversityOutsideTeacherAndRate_NewService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<SirdUniversityOutsideTeacherAndRate_NewViewModel> _currentStateSpecification;
        public SirdUniversityOutsideTeacherAndRate_NewService(
            ISirdUniversityOutsideTeacherAndRate_New SirdUniversityOutsideTeacherAndRate_New
             , IReportDisplayFormService reportDisplayFormService
            , SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection
            ) : base(SirdUniversityOutsideTeacherAndRate_New, SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<SirdUniversityOutsideTeacherAndRate_NewViewModel>();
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

        public override IEnumerable<SirdUniversityOutsideTeacherAndRate_NewViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdUniversityOutsideTeacherAndRate_NewParameterRequest parameters = ParameterTranslate.Deserialize<SirdUniversityOutsideTeacherAndRate_NewParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                //if (parameters.Semester != null && parameters.Semester.Length > 0)
                //    AddCondition(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdUniversityOutsideTeacherAndRate_NewViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    OpenDataSampleData.FromValue(m.Key.YEAR,string.Empty,string.Empty,"Project",m.Key.UNIVERSITY_KEY,m.Sum(x => double.Parse(x.PROJECT_RATIO.ToString()))),
                    OpenDataSampleData.FromValue(m.Key.YEAR,string.Empty,string.Empty,"Technical",m.Key.UNIVERSITY_KEY,m.Sum(x => double.Parse(x.TECHNICAL_RATIO.ToString()))),
                    OpenDataSampleData.FromValue(m.Key.YEAR,string.Empty,string.Empty,"TechnicalTeacher",m.Key.UNIVERSITY_KEY,m.Sum(x => double.Parse(x.TECHNICAL_TEACHER_RATIO.ToString())))
            }).ToList().OrderBy(p => p.Total);
            SirdUniversityOutsideTeacherAndRate_NewCardModel card = new SirdUniversityOutsideTeacherAndRate_NewCardModel(sumList, objectId);
            card.ReportName = "編制外專任教師比率";
            card.UnitOfMeasurement = "%";
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Project")), objectId, "專案教學人員比率", "%");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Technical")), objectId, "專業技術人員比率", "%");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("TechnicalTeacher")), objectId, "專業技術教師比率", "%");
            return card;
        }
    }
}