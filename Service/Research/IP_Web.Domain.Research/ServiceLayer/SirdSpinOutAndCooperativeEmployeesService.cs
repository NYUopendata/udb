
using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Research.ServiceLayer.Interface;
using IP_Web.Domain.Research.ServiceLayer.PageParameter;
using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Research.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Domain.Research.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Research.ServiceLayer
{
    public class SirdSpinOutAndCooperativeEmployeesService : ReadOnlyReportService<SirdSpinOutAndCooperativeEmployeesViewModel, OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW>, ISirdSpinOutAndCooperativeEmployeesService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private ISirdSpinOutAndCooperativeEmployees _sirdSpinOutAndCooperativeEmployees;
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<SirdSpinOutAndCooperativeEmployeesViewModel> _currentStateSpecification;
        public SirdSpinOutAndCooperativeEmployeesService(
            ISirdSpinOutAndCooperativeEmployees sirdSpinOutAndCooperativeEmployees
             , IReportDisplayFormService reportDisplayFormService
            , SirdSpinOutAndCooperativeEmployeesDefinitionCollection sirdSpinOutAndCooperativeEmployeesDefinitionCollection
            ) : base(sirdSpinOutAndCooperativeEmployees, sirdSpinOutAndCooperativeEmployeesDefinitionCollection)
        {
            _sirdSpinOutAndCooperativeEmployees = sirdSpinOutAndCooperativeEmployees;
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<SirdSpinOutAndCooperativeEmployeesViewModel>();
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

        public override string MoneyUnit => "(單位：元)";

        public override IEnumerable<SirdSpinOutAndCooperativeEmployeesViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdSpinOutAndCooperativeEmployeesParameterRequest parameters =
              ParameterTranslate.Deserialize<SirdSpinOutAndCooperativeEmployeesParameterRequest>(Parameter);
                if (parameters.Category != null && parameters.Category.Length > 0)
                    AddCondition(x => parameters.Category.Contains(x.category.ToString()));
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
                if (parameters.Category != null && parameters.Category.Length > 0)
                    AddCondition(x => x.category.Equals(2));

            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdSpinOutAndCooperativeEmployeesViewModel> source, string objectId)
        {
            var sumList = source
                  .Where(_currentStateSpecification.IsSatisfiedBy)  
                .Where(x=>x.category.Equals(2))
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "count",Total=m.Sum(x => x.Count) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Feedback_Fund",Total=((double)m.Sum(x => x.Feedback_Fund)) },
                    
                }).ToList();

            SirdSpinOutAndCooperativeEmployeesCardModel card = new SirdSpinOutAndCooperativeEmployeesCardModel(sumList, objectId);
            card.ReportName = "學校合作企業新事業部門";
            card.UnitOfMeasurement = "";
            card.IsFiscalYear = true;
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("count")), objectId, "合作企業新事業部門總數", "個");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Feedback_Fund")), objectId, "合作企業新事業部門回饋學校之總金額", "元");
            return card;
        }           

    }
}