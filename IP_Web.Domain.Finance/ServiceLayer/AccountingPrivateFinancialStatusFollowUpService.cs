using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Finance.ServiceLayer
{

    public class AccountingPrivateFinancialStatusFollowUpService : ReadOnlyReportService<AccountingPrivateFinancialStatusFollowUpViewModel, OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW>
        , IAccountingPrivateFinancialStatusFollowUpService
    {
        private const int RecentYearsCount = 3;
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<AccountingPrivateFinancialStatusFollowUpViewModel> _currentStateSpecification;
        public AccountingPrivateFinancialStatusFollowUpService(
            IAccountingPrivateFinancialStatusFollowUp accountingPrivateFinancialStatusFollowUp
            , IReportDisplayFormService reportDisplayFormService
        , AccountingPrivateFinancialStatusFollowUpDefinitionCollection accountingPrivateFinancialStatusFollowUpDefinitionCollection
            ) : base(accountingPrivateFinancialStatusFollowUp, accountingPrivateFinancialStatusFollowUpDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<AccountingPrivateFinancialStatusFollowUpViewModel>();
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

        public override IEnumerable<AccountingPrivateFinancialStatusFollowUpViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPrivateFinancialStatusFollowUpParameterRequest parameters = ParameterTranslate.Deserialize<AccountingPrivateFinancialStatusFollowUpParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                else
                {
                    var recentYears = _FilterResult.Select(x => x.YEAR).Distinct().OrderByDescending(y => y).Take(RecentYearsCount).ToList();
                    AddCondition(x => recentYears.Contains(x.YEAR));
                }
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            else
            {
                var recentYears = _FilterResult.Select(x => x.YEAR).Distinct().OrderByDescending(y => y).Take(RecentYearsCount).ToList();
                AddCondition(x => recentYears.Contains(x.YEAR));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<AccountingPrivateFinancialStatusFollowUpViewModel> source, string objectId)
        {
            var recentYears = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .Select(x => x.YEAR)
                .Distinct()
                .OrderByDescending(y => y)
                .Take(RecentYearsCount)
                .ToList();

            var sumList = source
                         .Where(_currentStateSpecification.IsSatisfiedBy)
                         .Where(x => recentYears.Contains(x.YEAR))
                         .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                         .Select(m => new OpenDataSampleData
                         {
                             Year = m.Key.YEAR,
                             ObjectId = m.Key.UNIVERSITY_KEY,
                             Total = m.Count()
                         })
                         .ToList().OrderBy(p => p.Total);
            AccountingPrivateFinancialStatusFollowUpCardModel card = new AccountingPrivateFinancialStatusFollowUpCardModel(sumList, objectId);
            card.ReportName = "查核私立各校財務狀況結果及追蹤辦理情形";
            //card.UnitOfMeasurement = "%";
            return card;
        }
    }
}