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
using System;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class SirdAssistancesForStudentService : ReadOnlyReportService<SirdAssistancesForStudentViewModel, OPENDATA_U_SIRD_ASSISTANCES_FOR_STUDENT_REPORT_VIEW>, ISirdAssistancesForStudentService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<SirdAssistancesForStudentViewModel> _currentStateSpecification;
        public SirdAssistancesForStudentService(
            ISirdAssistancesForStudent sirdAssistancesForStudent
              , IReportDisplayFormService reportDisplayFormService
            , SirdAssistancesForStudentDefinitionCollection sirdAssistancesForStudentDefinitionCollection
            ) : base(sirdAssistancesForStudent, sirdAssistancesForStudentDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<SirdAssistancesForStudentViewModel>();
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

        public override IEnumerable<SirdAssistancesForStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdAssistancesForStudentParameterRequest parameters = ParameterTranslate.Deserialize<SirdAssistancesForStudentParameterRequest>(Parameter);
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
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdAssistancesForStudentViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "beneficiary",Total=m.Sum(x => x.VULNERABLE_TOTAL) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Ratio",Total=m.Sum(x => double.Parse(x.VULNERABLE_FINANCIAL_AD_RATE.ToString())) },
                }).ToList();
            SirdAssistancesForStudentCardModel card = new SirdAssistancesForStudentCardModel(sumList, objectId);
            card.ReportName = "獲弱勢學生助學計畫補助之受惠學生人數比率";
            card.UnitOfMeasurement = "人";
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("beneficiary")), objectId, "受惠人數", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Ratio")), objectId, "每千名學生獲弱勢學生助學計畫補助之受惠學生人數比率", "‰");
            return card;
        }
    }
}