using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using IP_Web.Domain.Teacher.ServiceLayer.ToruCard;
using System.Web;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class SirdProfessionalCounselorService : ReadOnlyReportService<SirdProfessionalCounselorViewModel, OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW>, ISirdProfessionalCounselorService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<SirdProfessionalCounselorViewModel> _currentStateSpecification;
        public SirdProfessionalCounselorService(
            ISirdProfessionalCounselor sirdProfessionalCounselor
             , IReportDisplayFormService reportDisplayFormService
            , SirdProfessionalCounselorDefinitionCollection sirdProfessionalCounselorDefinitionCollection
            ) : base(sirdProfessionalCounselor, sirdProfessionalCounselorDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<SirdProfessionalCounselorViewModel>();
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

        public override IEnumerable<SirdProfessionalCounselorViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdProfessionalCounselorParameterRequest parameters = ParameterTranslate.Deserialize<SirdProfessionalCounselorParameterRequest>(Parameter);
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
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdProfessionalCounselorViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR,x.SEMESTER, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, Semester=m.Key.SEMESTER.ToString(), ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Total",Total=m.Sum(x => x.D_5_COUNT+x.D_6_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR,Semester=m.Key.SEMESTER.ToString(), ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "JobTotal",Total=m.Sum(x => x.D_7_COUNT+x.D_8_COUNT) },
                }).ToList();
            SirdProfessionalCounselorCardModel card = new SirdProfessionalCounselorCardModel(sumList, objectId);
            card.ReportName = "輔導人員數";
            card.UnitOfMeasurement = "人";
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Total") && x.Semester.Equals("1")), objectId, "上學期輔導人員", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Total") && x.Semester.Equals("2")), objectId, "下學期輔導人員", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("JobTotal") && x.Semester.Equals("1")), objectId, "上學期就業輔導人員", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("JobTotal") && x.Semester.Equals("2")), objectId, "下學期就業輔導人員", "人");
            return card;
        }
    }
}