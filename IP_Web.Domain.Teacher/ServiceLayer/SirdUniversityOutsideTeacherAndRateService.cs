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
    public class SirdUniversityOutsideTeacherAndRateService : ReadOnlyReportService<SirdUniversityOutsideTeacherAndRateViewModel, OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_VIEW>
        , ISirdUniversityOutsideTeacherAndRateService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<SirdUniversityOutsideTeacherAndRateViewModel> _currentStateSpecification;
        public SirdUniversityOutsideTeacherAndRateService(
            ISirdUniversityOutsideTeacherAndRate sirdUniversityOutsideTeacherAndRate
             , IReportDisplayFormService reportDisplayFormService
            , SirdUniversityOutsideTeacherAndRateDefinitionCollection sirdUniversityOutsideTeacherAndRateDefinitionCollection
            ) : base(sirdUniversityOutsideTeacherAndRate, sirdUniversityOutsideTeacherAndRateDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<SirdUniversityOutsideTeacherAndRateViewModel>();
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

        public override IEnumerable<SirdUniversityOutsideTeacherAndRateViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdUniversityOutsideTeacherAndRateParameterRequest parameters = ParameterTranslate.Deserialize<SirdUniversityOutsideTeacherAndRateParameterRequest>(Parameter);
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
            _FilterResult = _FilterResult.Where(x => x.YEAR < 112).OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdUniversityOutsideTeacherAndRateViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
            {
                Year = m.Key.YEAR,
                ObjectId = m.Key.UNIVERSITY_KEY,
                Total = m.Sum(x => double.Parse(x.OUT_TOTAL.ToString()))
            }).ToList().OrderBy(p => p.Total);
            SirdUniversityOutsideTeacherAndRateCardModel card = new SirdUniversityOutsideTeacherAndRateCardModel(sumList, objectId);
            card.ReportName = "編制外專任教師比率";
            card.UnitOfMeasurement = "%";
            card.AddSampleData(sumList, objectId, "比率", "%");
            return card;
        }
    }
}