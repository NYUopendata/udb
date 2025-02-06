using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using System;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPrivateBalanceSheetService : ReadOnlyReportService<AccountingPrivateBalanceSheetViewModel, OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW>, IAccountingPrivateBalanceSheetService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<AccountingPrivateBalanceSheetViewModel> _currentStateSpecification;
        public AccountingPrivateBalanceSheetService(
            IAccountingBalanceSheet accountingBalanceSheet
            , IReportDisplayFormService reportDisplayFormService
        , AccountingPrivateBalanceSheetDefinitionCollection accountingPrivateBalanceSheetDefinitionCollection
            ) : base(accountingBalanceSheet, accountingPrivateBalanceSheetDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<AccountingPrivateBalanceSheetViewModel>();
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

        public override IEnumerable<AccountingPrivateBalanceSheetViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            AddCondition(x => x.BUILD_TYPE_ID.Equals("Private"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingBalanceSheetParameterRequest parameters = ParameterTranslate.Deserialize<AccountingBalanceSheetParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.ComputationYear != null && parameters.ComputationYear.Length > 0)
                    AddCondition(x => parameters.ComputationYear.Contains(x.YEAR_TYPE));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<AccountingPrivateBalanceSheetViewModel> source, string objectId)
        {
            var sumList = source
                .Where(x => x.BUILD_TYPE_ID.Equals("Private"))
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    Total = m.Sum(x => double.Parse(x.BALANCE_PERCENT.ToString()))
                }).ToList().OrderBy(p => p.Total);
            AccountingBalanceSheetCardModel card = new AccountingBalanceSheetCardModel(sumList, objectId);
            card.ReportName = "負債占總資產比率";
            card.UnitOfMeasurement = "%";
            card.AddSampleData(sumList, objectId, "比率", "%");
            return card;
        }
    }
}