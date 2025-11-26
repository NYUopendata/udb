using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Evaluation.ServiceLayer.Interface;
using IP_Web.Domain.Evaluation.ServiceLayer.PageParameter;
using IP_Web.Domain.Evaluation.ServiceLayer.ViewModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Evaluation.ServiceLayer.ToruCard;
using IP_Web.Domain.Evaluation.OpenData.Interface;
using IP_Web.Domain.Evaluation.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Evaluation.ServiceLayer
{
    public class InstitutionalEvaluationCycle1Service : ReadOnlyReportService<InstitutionalEvaluationCycle1ViewModel, OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE1_REPORT_VIEW>, IInstitutionalEvaluationCycle1Service
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<InstitutionalEvaluationCycle1ViewModel> _currentStateSpecification;
        public InstitutionalEvaluationCycle1Service(
            IInstitutionalEvaluationCycle1 institutionalEvaluationCycle1
              , IReportDisplayFormService reportDisplayFormService
            , InstitutionalEvaluationCycle1DefinitionCollection institutionalEvaluationCycle1DefinitionCollection
            ) : base(institutionalEvaluationCycle1, institutionalEvaluationCycle1DefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<InstitutionalEvaluationCycle1ViewModel>();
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

        public override IEnumerable<InstitutionalEvaluationCycle1ViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                InstitutionalEvaluationCycle1ParameterRequest parameters = ParameterTranslate.Deserialize<InstitutionalEvaluationCycle1ParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<InstitutionalEvaluationCycle1ViewModel> source, string objectId)
        {
           var sumList = source
                         .Where(_currentStateSpecification.IsSatisfiedBy)
                         .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                         .Select(m => new OpenDataSampleData
                         {
                             //Year = m.Key.YEAR,
                             ObjectId = m.Key.UNIVERSITY_KEY,
                             Total = m.Count()
                         })
                         .ToList().OrderBy(p => p.Total);

            InstitutionalEvaluationCycle1CardModel card = new InstitutionalEvaluationCycle1CardModel(sumList, objectId);
            card.ShowCurrentPeriod = false;
            card.ReportName = "大學校院校務評鑑第一週期(100年)認可結果";
            return card;
        }
    }
}