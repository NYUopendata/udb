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
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class SirdSchoolFeesChargesStandardsService : ReadOnlyReportService<SirdSchoolFeesChargesStandardsViewModel, OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW>, ISirdSchoolFeesChargesStandardsService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<SirdSchoolFeesChargesStandardsViewModel> _currentStateSpecification;
        public SirdSchoolFeesChargesStandardsService(
            ISirdSchoolFeesChargesStandards sirdSchoolFeesChargesStandards
              , IReportDisplayFormService reportDisplayFormService
            , SirdSchoolFeesChargesStandardsDefinitionCollection sirdSchoolFeesChargesStandardsDefinitionCollection
            ) : base(sirdSchoolFeesChargesStandards, sirdSchoolFeesChargesStandardsDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<SirdSchoolFeesChargesStandardsViewModel>();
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

        public override IEnumerable<SirdSchoolFeesChargesStandardsViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdSchoolFeesChargesStandardsParameterRequest parameters = ParameterTranslate.Deserialize<SirdSchoolFeesChargesStandardsParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdSchoolFeesChargesStandardsViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .Select(m => new OpenDataSampleData
            {
                Year = int.Parse(m.Key.YEAR),
                ObjectId = m.Key.UNIVERSITY_KEY,
                //Total = m.Sum(x => m.FirstOrDefault().D_5_COUNT)
                //card.MiscellaneousCharge = FilterCard.FirstOrDefault().D_6_COUNT;
            }).ToList().OrderBy(p => p.Total);

            SirdSchoolFeesChargesStandardsCardModel card = new SirdSchoolFeesChargesStandardsCardModel(sumList, objectId);
            card.ReportName = "日間學士班以下學費、雜費收費基準-以「系(所)」統計";
            card.UnitOfMeasurement = "";
            return card;
        }
    }
}