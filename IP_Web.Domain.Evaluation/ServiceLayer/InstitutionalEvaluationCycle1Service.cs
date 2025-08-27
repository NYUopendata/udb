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
    public class InstitutionalEvaluationCycle1Service : ReadOnlyReportService<InstitutionalEvaluationCycleViewModel, OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW>
        , IInstitutionalEvaluationCycle1Service
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<InstitutionalEvaluationCycleViewModel> _currentStateSpecification;
        public InstitutionalEvaluationCycle1Service(
            IInstitutionalEvaluationCycle1 iInstitutionalEvaluationCycle1
            , IReportDisplayFormService reportDisplayFormService
            , InstitutionalEvaluationCycle1DefinitionCollection institutionalEvaluationCycle1DefinitionCollection
            ) : base(iInstitutionalEvaluationCycle1, institutionalEvaluationCycle1DefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<InstitutionalEvaluationCycleViewModel>();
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

        public override IEnumerable<InstitutionalEvaluationCycleViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            AddCondition(x => x.BUILD_TYPE_ID.Equals("Public"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                InstitutionalEvaluationCycle1ParameterRequest parameters = ParameterTranslate.Deserialize<InstitutionalEvaluationCycle1ParameterRequest>(Parameter);
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            // _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            _FilterResult = _FilterResult.OrderBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public string GetFinUrlUpdateTime()
        {
            TaiwanCalendar cal = new TaiwanCalendar();
            string sUpdateTime = GetAll().Where(x => x.BUILD_TYPE_ID.Contains("Public")).Max(x => x.TRX_DATE);

            DateTime datetime = DateTime.Parse(sUpdateTime);
            sUpdateTime = $"{cal.GetYear(datetime)}年{datetime.Month}月{datetime.Day}日";

            return sUpdateTime;
        }

        public StatCardModel BuildSampleData(IEnumerable<InstitutionalEvaluationCycleViewModel> source, string objectId)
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
            card.ReportName = "國立學校財務公告網址";
            //card.UnitOfMeasurement = "人";
            //card.AddSampleData(sumList, objectId, "人數", "人");
            return card;
        }
    }
}