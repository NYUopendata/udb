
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

namespace IP_Web.Domain.Research.ServiceLayer
{
    public class SirdSpinOutAndCooperativeEmployeesService : ReadOnlyReportService<SirdSpinOutAndCooperativeEmployeesViewModel, OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW>, ISirdSpinOutAndCooperativeEmployeesService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private ISirdSpinOutAndCooperativeEmployees _sirdSpinOutAndCooperativeEmployees;
        private bool isNextVersionField;
        public SirdSpinOutAndCooperativeEmployeesService(
            ISirdSpinOutAndCooperativeEmployees sirdSpinOutAndCooperativeEmployees
             , IReportDisplayFormService reportDisplayFormService
            , SirdSpinOutAndCooperativeEmployeesDefinitionCollection sirdSpinOutAndCooperativeEmployeesDefinitionCollection
            ) : base(sirdSpinOutAndCooperativeEmployees, sirdSpinOutAndCooperativeEmployeesDefinitionCollection)
        {
            _sirdSpinOutAndCooperativeEmployees = sirdSpinOutAndCooperativeEmployees;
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
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Roc",Total=m.Sum(x => x.Roc_Total) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "US",Total=m.Sum(x => x.Us_Total) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Other",Total=m.Sum(x => x.Other_Total) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Authorized",Total=m.Sum(x => x.Authorised_Total) },
                }).ToList();

            SirdSpinOutAndCooperativeEmployeesCardModel card = new SirdSpinOutAndCooperativeEmployeesCardModel(sumList, objectId);
            card.ReportName = "學校申請專利、新品種及授權件數";
            card.UnitOfMeasurement = "件數";
            card.IsFiscalYear = true;
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Roc")), objectId, "中華民國有實體審查", "件");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("US")), objectId, "美國專利公告數", "件");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Other")), objectId, "其他國家有實體審查", "件");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Authorized")), objectId, "已授權", "件");
            return card;
        }           

    }
}