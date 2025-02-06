using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPrivateCashFlowsStatementService : ReadOnlyReportService<AccountingPrivateCashFlowsStatementViewModel, OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW>, IAccountingPrivateCashFlowsStatementService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<AccountingPrivateCashFlowsStatementViewModel> _currentStateSpecification;
        public AccountingPrivateCashFlowsStatementService(
            IAccountingCashFlowsStatement accountingCashFlowsStatement
            , IReportDisplayFormService reportDisplayFormService
            , AccountingPrivateCashFlowsStatementDefinitionCollection accountingPrivateCashFlowsStatementDefinitionCollection
            ) : base(accountingCashFlowsStatement, accountingPrivateCashFlowsStatementDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<AccountingPrivateCashFlowsStatementViewModel>();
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

        public override string MoneyUnit => "(單位：千元)";

        public override IEnumerable<AccountingPrivateCashFlowsStatementViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            AddCondition(x => x.BUILD_TYPE_ID.Equals("Private"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingCashFlowsStatementParameterRequest parameters = ParameterTranslate.Deserialize<AccountingCashFlowsStatementParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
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

        public StatCardModel BuildSampleData(IEnumerable<AccountingPrivateCashFlowsStatementViewModel> source, string objectId)
        {
            var sumList = source
                .Where(x => x.BUILD_TYPE_ID.Equals("Private"))
                  .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    Total = m.Sum(x => double.Parse(x.AVAILABLE_FUNDS.ToString()))
                }).ToList().OrderBy(p => p.Total);
            PrivateAccountingCashFlowsStatementCardModel card = new PrivateAccountingCashFlowsStatementCardModel(sumList, objectId);
            card.ReportName = "私立學校可用資金";
            card.UnitOfMeasurement = "千元";
            card.AddSampleData(sumList, objectId, "金額", "千元");
            return card;
        }
    }
}